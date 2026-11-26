using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.PS5;

namespace Lens.Gameplay.Manager.GamepadLight;

internal static class GamepadLightOutputFactory
{
	private sealed class OutputEntry
	{
		public GamepadLightPlatform platform;

		public IGamepadLightOutput output;
	}

	private static readonly Dictionary<Gamepad, OutputEntry> s_outputCache = new Dictionary<Gamepad, OutputEntry>();

	public static IGamepadLightOutput Create(Gamepad gamepad, out GamepadLightPlatform? platform)
	{
		if (gamepad == null)
		{
			platform = null;
			return null;
		}
		if (s_outputCache.TryGetValue(gamepad, out var value))
		{
			platform = value.platform;
			return value.output;
		}
		GamepadLightPlatform platform2 = DetectPlatform(gamepad);
		OutputEntry outputEntry = new OutputEntry
		{
			platform = platform2,
			output = CreateOutput(gamepad, platform2)
		};
		s_outputCache.Add(gamepad, outputEntry);
		platform = outputEntry.platform;
		return outputEntry.output;
	}

	private static GamepadLightPlatform DetectPlatform(Gamepad gamepad)
	{
		if (gamepad is DualSenseGamepadPC)
		{
			return GamepadLightPlatform.PS5_PC;
		}
		if (gamepad is DualSenseGamepadHID)
		{
			return GamepadLightPlatform.PS5;
		}
		InputDeviceDescription description = gamepad.description;
		if (ContainsXbox(description.product) || ContainsXbox(description.manufacturer) || ContainsXbox(gamepad.layout))
		{
			return GamepadLightPlatform.Xbox;
		}
		return GamepadLightPlatform.Other;
	}

	private static IGamepadLightOutput CreateOutput(Gamepad gamepad, GamepadLightPlatform platform)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		return platform switch
		{
			GamepadLightPlatform.PS5 => (IGamepadLightOutput)new PS5GamepadLightOutput((DualShockGamepad)(DualSenseGamepadHID)gamepad), 
			GamepadLightPlatform.PS5_PC => new PS5GamepadLightOutput((DualShockGamepad)(DualSenseGamepadPC)gamepad), 
			GamepadLightPlatform.Xbox => new XboxGamepadLightOutput(), 
			_ => new OtherGamepadLightOutput(), 
		};
	}

	private static bool ContainsXbox(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			if (value.IndexOf("Xbox", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return value.IndexOf("XInput", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}
}
