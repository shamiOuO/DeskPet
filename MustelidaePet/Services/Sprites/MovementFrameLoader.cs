using MustelidaePet.Models.Animation;
using MustelidaePet.Models.Sprites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;

namespace MustelidaePet.Services.Sprites
{
    // 載入指定動作動畫幀，讀取失敗時自動回退到預設幀
    public sealed class MovementFrameLoader
    {
        private const int FallbackFrameSize = 32;
        private const int FallbackFrameCount = 8;
        private const int FallbackDurationMs = 33;

        private static readonly Dictionary<string, int> FallbackActionY = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Idle"] = 0,
            ["Idle2"] = 32,
            ["Movement"] = 64,
            ["Dig"] = 96,
            ["Disappear"] = 128,
            ["Jump"] = 160,
            ["Emerge"] = 192,
            ["Sleep"] = 224,
            ["Death"] = 256,
        };

        // 從幀名稱尾巴擷取索引，例如 "... 7.ase" -> 7
        private static readonly Regex FrameIndexRegex = new(@"(\d+)\.ase$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public List<AnimationFrame> LoadFromJson(string jsonPath)
        {
            return LoadActionFromJson(jsonPath, "Movement");
        }

        public List<AnimationFrame> LoadActionFromJson(string jsonPath, string actionName)
        {
            try
            {
                if (!File.Exists(jsonPath))
                {
                    return BuildFallbackFrames(actionName);
                }

                var json = File.ReadAllText(jsonPath);
                var spriteSheet = JsonSerializer.Deserialize<SpriteSheetData>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (spriteSheet?.Frames == null || spriteSheet.Frames.Count == 0)
                {
                    return BuildFallbackFrames(actionName);
                }

                var parsedFrames = new List<(int Index, AnimationFrame Frame)>();
                foreach (var entry in spriteSheet.Frames)
                {
                    // 載入指定動作，例如 (Movement)、(Dig)、(Emerge)
                    if (!entry.Key.Contains($"({actionName})", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var frameIndex = ExtractFrameIndex(entry.Key);
                    if (frameIndex < 0)
                    {
                        continue;
                    }

                    var frame = entry.Value?.Frame;
                    if (frame == null)
                    {
                        continue;
                    }

                    // duration 為 0 或缺失時使用預設值
                    var duration = entry.Value!.Duration > 0 ? entry.Value.Duration : FallbackDurationMs;
                    parsedFrames.Add((
                        frameIndex,
                        new AnimationFrame(new Rect(frame.X, frame.Y, frame.W, frame.H), duration)));
                }

                if (parsedFrames.Count == 0)
                {
                    return BuildFallbackFrames(actionName);
                }

                parsedFrames.Sort((a, b) => a.Index.CompareTo(b.Index));
                var result = new List<AnimationFrame>(parsedFrames.Count);
                foreach (var parsedFrame in parsedFrames)
                {
                    result.Add(parsedFrame.Frame);
                }

                return result;
            }
            catch
            {
                return BuildFallbackFrames(actionName);
            }
        }

        private static List<AnimationFrame> BuildFallbackFrames(string actionName)
        {
            var fallbackY = FallbackActionY.TryGetValue(actionName, out var y) ? y : FallbackActionY["Movement"];
            var fallbackFrames = new List<AnimationFrame>(FallbackFrameCount);
            for (var i = 0; i < FallbackFrameCount; i++)
            {
                var xOffset = i * FallbackFrameSize;
                fallbackFrames.Add(new AnimationFrame(
                    new Rect(xOffset, fallbackY, FallbackFrameSize, FallbackFrameSize),
                    FallbackDurationMs));
            }

            return fallbackFrames;
        }

        private static int ExtractFrameIndex(string frameName)
        {
            var match = FrameIndexRegex.Match(frameName);
            if (!match.Success)
            {
                return -1;
            }

            return int.TryParse(match.Groups[1].Value, out var index) ? index : -1;
        }
    }
}
