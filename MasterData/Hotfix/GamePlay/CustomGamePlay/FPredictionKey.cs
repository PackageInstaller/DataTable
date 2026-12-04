#define LOG_PUBLISH
using System;
using CSnap.Core;

namespace CustomGamePlay;

public struct FPredictionKey
{
	public uint KeyReal;

	public const int ALL_BITS = 32;

	public const int SLOT_BITS = 6;

	public const int SLOT_END_BITS = 26;

	public const int TRIGGER_BITS = 1;

	public const int TRIGGER_END_BITS = 25;

	public const int VERSION_BITS = 9;

	public const int VERSION_END_BITS = 16;

	public const int SKILLID_BITS = 12;

	public const int SKILLID_END_BITS = 4;

	public const int SKILLSTATE_BITS = 4;

	private const uint SLOTMASK = 4227858432u;

	private const uint TRIGGERMASK = 33554432u;

	private const uint VERSIONMASK = 33488896u;

	private const uint SKILLIDMASK = 65520u;

	private const uint SKILLSTATEMASK = 15u;

	public uint Slot => (KeyReal & 0xFC000000u) >> 26;

	public uint Trigger => (KeyReal & 0x2000000) >> 25;

	public uint Version => (KeyReal & 0x1FF0000) >> 16;

	public uint SkillID => (KeyReal & 0xFFF0) >> 4;

	public uint SkillState => KeyReal & 0xF;

	public FPredictionKey(uint slot, uint trigger, uint version, uint sortSkillID, uint skillState)
	{
		ValidateRange(1, slot, 6);
		ValidateRange(1, trigger, 1);
		ValidateRange(2, version, 9);
		ValidateRange(3, sortSkillID, 12);
		ValidateRange(4, skillState, 4);
		KeyReal = (slot << 26) | (trigger << 25) | (version << 16) | (sortSkillID << 4) | skillState;
	}

	private static void ValidateRange(int keyType, uint value, int bits)
	{
		if (value >= (uint)(1 << bits))
		{
			Log.Error($"FPredictionKey解析:{keyType} 超出 {bits}-bit 范围 (最大值: {(uint)((1 << bits) - 1)})");
		}
	}

	public static implicit operator uint(FPredictionKey key)
	{
		return key.KeyReal;
	}

	public static implicit operator FPredictionKey(uint key)
	{
		return new FPredictionKey
		{
			KeyReal = key
		};
	}

	public override string ToString()
	{
		return $"PK[0x{KeyReal:X8}] => " + $"Slot={Slot} (0b{Convert.ToString(Slot, 2).PadLeft(6, '0')}), " + $"Trigger={Trigger} (0b{Convert.ToString(Trigger, 2).PadLeft(1, '0')}), " + $"Ver={Version} (0b{Convert.ToString(Version, 2).PadLeft(9, '0')}), " + $"SkillID=0x{SkillID:X3} (0b{Convert.ToString(SkillID, 2).PadLeft(12, '0')}), " + $"State=0x{SkillState:X1} (0b{Convert.ToString((int)SkillState, 2).PadLeft(4, '0')})";
	}

	public static bool TryParse(uint rawKey, out FPredictionKey key)
	{
		key = new FPredictionKey
		{
			KeyReal = rawKey
		};
		int num;
		if (key.Slot < 64 && key.Trigger < 2 && key.Version < 512 && key.SkillID < 4096)
		{
			num = ((key.SkillState < 16) ? 1 : 0);
			if (num != 0)
			{
				goto IL_005b;
			}
		}
		else
		{
			num = 0;
		}
		key = default;
		goto IL_005b;
		IL_005b:
		return (byte)num != 0;
	}

	public void Deconstruct(out uint slot, out uint trigger, out uint version, out uint skillId, out uint state)
	{
		slot = Slot;
		trigger = Trigger;
		version = Version;
		skillId = SkillID;
		state = SkillState;
	}
}
