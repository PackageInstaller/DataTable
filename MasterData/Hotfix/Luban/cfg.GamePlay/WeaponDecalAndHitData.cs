using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class WeaponDecalAndHitData : BeanBase
{
	public readonly string Key;

	public readonly int DefaultDecal;

	public readonly List<int> EarthDecal;

	public readonly List<int> MetalDecal;

	public readonly List<int> WoodDecal;

	public readonly List<int> FabricDecal;

	public readonly List<int> GlassDecal;

	public readonly List<int> PlasticDecal;

	public readonly List<int> SandDecal;

	public readonly List<int> CementDecal;

	public readonly List<int> ConcreteDecal;

	public readonly List<int> GrassDecal;

	public readonly List<int> WaterDecal;

	public readonly List<int> GravelDecal;

	public readonly List<int> PaperDecal;

	public readonly bool PlayHitEffectWhenHitRole;

	public readonly int DefaultHitEffect;

	public readonly int HitPawnEffect;

	public readonly int HitPawnWeaknessEffect;

	public readonly int HitEarthEffect;

	public readonly int HitMetalEffect;

	public readonly int HitWoodEffect;

	public readonly int HitConcreteEffect;

	public readonly int HitFabricEffect;

	public readonly int HitGlassEffect;

	public readonly int HitGrassEffect;

	public readonly int HitWaterEffect;

	public readonly int HitPlasticEffect;

	public readonly int HitGravelEffect;

	public readonly int HitSandEffect;

	public readonly int HitCementEffect;

	public readonly int HitPaperEffect;

	public readonly string BodyHitSound;

	public readonly string HeadHitSound;

	public readonly string ShieldHitSound;

	public readonly string MeleeHitSound;

	public readonly string WallHitSound;

	public readonly string MetalHitSound;

	public const int __ID__ = 1790831663;

	public WeaponDecalAndHitData(ByteBuf _buf)
	{
		Key = _buf.ReadString();
		DefaultDecal = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EarthDecal = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			EarthDecal.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		MetalDecal = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			MetalDecal.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		WoodDecal = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			WoodDecal.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		FabricDecal = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			FabricDecal.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		GlassDecal = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			GlassDecal.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		PlasticDecal = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			PlasticDecal.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		SandDecal = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			SandDecal.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		CementDecal = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			CementDecal.Add(item8);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		ConcreteDecal = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item9 = _buf.ReadInt();
			ConcreteDecal.Add(item9);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		GrassDecal = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item10 = _buf.ReadInt();
			GrassDecal.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		WaterDecal = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item11 = _buf.ReadInt();
			WaterDecal.Add(item11);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		GravelDecal = new List<int>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int item12 = _buf.ReadInt();
			GravelDecal.Add(item12);
		}
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		PaperDecal = new List<int>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int item13 = _buf.ReadInt();
			PaperDecal.Add(item13);
		}
		PlayHitEffectWhenHitRole = _buf.ReadBool();
		DefaultHitEffect = _buf.ReadInt();
		HitPawnEffect = _buf.ReadInt();
		HitPawnWeaknessEffect = _buf.ReadInt();
		HitEarthEffect = _buf.ReadInt();
		HitMetalEffect = _buf.ReadInt();
		HitWoodEffect = _buf.ReadInt();
		HitConcreteEffect = _buf.ReadInt();
		HitFabricEffect = _buf.ReadInt();
		HitGlassEffect = _buf.ReadInt();
		HitGrassEffect = _buf.ReadInt();
		HitWaterEffect = _buf.ReadInt();
		HitPlasticEffect = _buf.ReadInt();
		HitGravelEffect = _buf.ReadInt();
		HitSandEffect = _buf.ReadInt();
		HitCementEffect = _buf.ReadInt();
		HitPaperEffect = _buf.ReadInt();
		BodyHitSound = _buf.ReadString();
		HeadHitSound = _buf.ReadString();
		ShieldHitSound = _buf.ReadString();
		MeleeHitSound = _buf.ReadString();
		WallHitSound = _buf.ReadString();
		MetalHitSound = _buf.ReadString();
	}

	public static WeaponDecalAndHitData DeserializeWeaponDecalAndHitData(ByteBuf _buf)
	{
		return new WeaponDecalAndHitData(_buf);
	}

	public override int GetTypeId()
	{
		return 1790831663;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",DefaultDecal:" + DefaultDecal + ",EarthDecal:" + StringUtil.CollectionToString(EarthDecal) + ",MetalDecal:" + StringUtil.CollectionToString(MetalDecal) + ",WoodDecal:" + StringUtil.CollectionToString(WoodDecal) + ",FabricDecal:" + StringUtil.CollectionToString(FabricDecal) + ",GlassDecal:" + StringUtil.CollectionToString(GlassDecal) + ",PlasticDecal:" + StringUtil.CollectionToString(PlasticDecal) + ",SandDecal:" + StringUtil.CollectionToString(SandDecal) + ",CementDecal:" + StringUtil.CollectionToString(CementDecal) + ",ConcreteDecal:" + StringUtil.CollectionToString(ConcreteDecal) + ",GrassDecal:" + StringUtil.CollectionToString(GrassDecal) + ",WaterDecal:" + StringUtil.CollectionToString(WaterDecal) + ",GravelDecal:" + StringUtil.CollectionToString(GravelDecal) + ",PaperDecal:" + StringUtil.CollectionToString(PaperDecal) + ",PlayHitEffectWhenHitRole:" + PlayHitEffectWhenHitRole + ",DefaultHitEffect:" + DefaultHitEffect + ",HitPawnEffect:" + HitPawnEffect + ",HitPawnWeaknessEffect:" + HitPawnWeaknessEffect + ",HitEarthEffect:" + HitEarthEffect + ",HitMetalEffect:" + HitMetalEffect + ",HitWoodEffect:" + HitWoodEffect + ",HitConcreteEffect:" + HitConcreteEffect + ",HitFabricEffect:" + HitFabricEffect + ",HitGlassEffect:" + HitGlassEffect + ",HitGrassEffect:" + HitGrassEffect + ",HitWaterEffect:" + HitWaterEffect + ",HitPlasticEffect:" + HitPlasticEffect + ",HitGravelEffect:" + HitGravelEffect + ",HitSandEffect:" + HitSandEffect + ",HitCementEffect:" + HitCementEffect + ",HitPaperEffect:" + HitPaperEffect + ",BodyHitSound:" + BodyHitSound + ",HeadHitSound:" + HeadHitSound + ",ShieldHitSound:" + ShieldHitSound + ",MeleeHitSound:" + MeleeHitSound + ",WallHitSound:" + WallHitSound + ",MetalHitSound:" + MetalHitSound + ",}";
	}
}
