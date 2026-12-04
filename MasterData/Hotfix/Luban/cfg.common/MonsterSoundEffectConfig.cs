using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class MonsterSoundEffectConfig : BeanBase
{
	public readonly int ID;

	public readonly string Movesound;

	public readonly string JumpSound;

	public readonly string JumpLandSound;

	public readonly string BirthSound;

	public readonly Dictionary<int, string> NoArmorHitSoundTagMap;

	public readonly Dictionary<int, string> ArmorHitSoundTagMap;

	public readonly Dictionary<int, string> NoArmorHitSoundGroupMap;

	public readonly Dictionary<int, string> ArmorHitGroupSoundEffect;

	public readonly Dictionary<int, string> ArmorDestroyedSoundEffect;

	public readonly Dictionary<int, string> KilledSoundEffect;

	public readonly Dictionary<int, string> WeakKilledSoundEffect;

	public readonly Dictionary<int, string> Death3PSoundEffect;

	public const int __ID__ = 237804779;

	public MonsterSoundEffectConfig(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		Movesound = _buf.ReadString();
		JumpSound = _buf.ReadString();
		JumpLandSound = _buf.ReadString();
		BirthSound = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		NoArmorHitSoundTagMap = new Dictionary<int, string>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			string value = _buf.ReadString();
			NoArmorHitSoundTagMap.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ArmorHitSoundTagMap = new Dictionary<int, string>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			string value2 = _buf.ReadString();
			ArmorHitSoundTagMap.Add(key2, value2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		NoArmorHitSoundGroupMap = new Dictionary<int, string>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key3 = _buf.ReadInt();
			string value3 = _buf.ReadString();
			NoArmorHitSoundGroupMap.Add(key3, value3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ArmorHitGroupSoundEffect = new Dictionary<int, string>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key4 = _buf.ReadInt();
			string value4 = _buf.ReadString();
			ArmorHitGroupSoundEffect.Add(key4, value4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ArmorDestroyedSoundEffect = new Dictionary<int, string>(num5 * 3 / 2);
		for (int m = 0; m < num5; m++)
		{
			int key5 = _buf.ReadInt();
			string value5 = _buf.ReadString();
			ArmorDestroyedSoundEffect.Add(key5, value5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		KilledSoundEffect = new Dictionary<int, string>(num6 * 3 / 2);
		for (int n = 0; n < num6; n++)
		{
			int key6 = _buf.ReadInt();
			string value6 = _buf.ReadString();
			KilledSoundEffect.Add(key6, value6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		WeakKilledSoundEffect = new Dictionary<int, string>(num7 * 3 / 2);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int key7 = _buf.ReadInt();
			string value7 = _buf.ReadString();
			WeakKilledSoundEffect.Add(key7, value7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		Death3PSoundEffect = new Dictionary<int, string>(num9 * 3 / 2);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int key8 = _buf.ReadInt();
			string value8 = _buf.ReadString();
			Death3PSoundEffect.Add(key8, value8);
		}
	}

	public static MonsterSoundEffectConfig DeserializeMonsterSoundEffectConfig(ByteBuf _buf)
	{
		return new MonsterSoundEffectConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 237804779;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",Movesound:" + Movesound + ",JumpSound:" + JumpSound + ",JumpLandSound:" + JumpLandSound + ",BirthSound:" + BirthSound + ",noArmorHitSoundTagMap:" + StringUtil.CollectionToString(NoArmorHitSoundTagMap) + ",armorHitSoundTagMap:" + StringUtil.CollectionToString(ArmorHitSoundTagMap) + ",noArmorHitSoundGroupMap:" + StringUtil.CollectionToString(NoArmorHitSoundGroupMap) + ",armorHitGroupSoundEffect:" + StringUtil.CollectionToString(ArmorHitGroupSoundEffect) + ",armorDestroyedSoundEffect:" + StringUtil.CollectionToString(ArmorDestroyedSoundEffect) + ",killedSoundEffect:" + StringUtil.CollectionToString(KilledSoundEffect) + ",weakKilledSoundEffect:" + StringUtil.CollectionToString(WeakKilledSoundEffect) + ",Death3PSoundEffect:" + StringUtil.CollectionToString(Death3PSoundEffect) + ",}";
	}
}
