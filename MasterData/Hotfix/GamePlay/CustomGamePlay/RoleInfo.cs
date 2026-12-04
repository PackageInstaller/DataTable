#define LOG_PUBLISH
using System;
using CSnap.Core;

namespace CustomGamePlay;

public class RoleInfo : ManagedContainerElement
{
	public uint RoleId;

	public int Level;

	public int AiId;

	public bool Owned = true;

	public VersionList<FRepPropertyInfo> Attrs = new VersionList<FRepPropertyInfo>();

	public int RoleSkinID;

	public VersionList<PWeaponSkin> WeaponSkin = new VersionList<PWeaponSkin>();

	public VersionList<int> WeaponSkinVariantIdList = new VersionList<int>();

	public VersionList<PWeaponSkin> MeleeWeaponSkin = new VersionList<PWeaponSkin>();

	public VersionList<int> MeleeWeaponSkinVariantIdList = new VersionList<int>();

	public VersionList<PDecorationInfo> DecorationInfos = new VersionList<PDecorationInfo>();

	public VersionList<int> EmotesAnimList = new VersionList<int>();

	public int TrailingEffectId;

	public VersionList<int> BDIdList = new VersionList<int>();

	public VersionList<int> BDGrpIdList = new VersionList<int>();

	public VersionList<int> AIBDIdList = new VersionList<int>();

	public override int SerializedId => 2132034436;

	public RoleInfo()
	{
	}

	public RoleInfo(RoleInfo other)
	{
		if (other == null)
		{
			Log.Error("[RoleInfo] Deep copy constructor: other RoleInfo is null.");
			return;
		}
		RoleId = other.RoleId;
		Level = other.Level;
		AiId = other.AiId;
		Owned = other.Owned;
		RoleSkinID = other.RoleSkinID;
		if (other.Attrs != null)
		{
			Attrs = new VersionList<FRepPropertyInfo>(other.Attrs);
		}
		else
		{
			Attrs = new VersionList<FRepPropertyInfo>();
		}
		if (other.WeaponSkin != null)
		{
			WeaponSkin = new VersionList<PWeaponSkin>(other.WeaponSkin);
		}
		else
		{
			WeaponSkin = new VersionList<PWeaponSkin>();
		}
		if (other.WeaponSkinVariantIdList != null)
		{
			WeaponSkinVariantIdList = new VersionList<int>(other.WeaponSkinVariantIdList);
		}
		else
		{
			WeaponSkinVariantIdList = new VersionList<int>();
		}
		if (other.EmotesAnimList != null)
		{
			EmotesAnimList = new VersionList<int>(other.EmotesAnimList);
		}
		else
		{
			EmotesAnimList = new VersionList<int>();
		}
		TrailingEffectId = other.TrailingEffectId;
		if (other.MeleeWeaponSkin != null)
		{
			MeleeWeaponSkin = new VersionList<PWeaponSkin>(other.MeleeWeaponSkin);
		}
		else
		{
			MeleeWeaponSkin = new VersionList<PWeaponSkin>();
		}
		if (other.MeleeWeaponSkinVariantIdList != null)
		{
			MeleeWeaponSkinVariantIdList = new VersionList<int>(other.MeleeWeaponSkinVariantIdList);
		}
		else
		{
			MeleeWeaponSkinVariantIdList = new VersionList<int>();
		}
		if (other.DecorationInfos != null)
		{
			DecorationInfos = new VersionList<PDecorationInfo>(other.DecorationInfos);
		}
		else
		{
			DecorationInfos = new VersionList<PDecorationInfo>();
		}
		BDIdList = ((other.BDIdList != null) ? new VersionList<int>(other.BDIdList) : new VersionList<int>());
		AIBDIdList = ((other.AIBDIdList != null) ? new VersionList<int>(other.AIBDIdList) : new VersionList<int>());
	}

	public void Clear()
	{
		RoleId = 0u;
		Level = 0;
		AiId = 0;
		RoleSkinID = 0;
		TrailingEffectId = 0;
		Owned = true;
		WeaponSkin?.Clear();
		MeleeWeaponSkin?.Clear();
		DecorationInfos?.Clear();
		EmotesAnimList?.Clear();
		BDIdList?.Clear();
		BDGrpIdList?.Clear();
		Attrs?.Clear();
		AIBDIdList?.Clear();
	}

	public override string ToString()
	{
		string empty = string.Empty;
		empty += $"[RoleEntity] ,{GetHashCode()} SpawnRoleEntity:RoleId:{RoleId},Level:{Level},roleskin:{RoleSkinID} ---|--- WeaponSkinList:";
		if (WeaponSkin != null)
		{
			for (int i = 0; i < WeaponSkin.Count; i++)
			{
				empty += $"index:{i},{WeaponSkin.get_Item(i).id},{WeaponSkin.get_Item(i).SkinVariantID}";
			}
		}
		empty += "---|--- MeleeWeaponSkinList:";
		if (MeleeWeaponSkin != null)
		{
			for (int j = 0; j < MeleeWeaponSkin.Count; j++)
			{
				empty += $" index:{j},{MeleeWeaponSkin.get_Item(j).id},{MeleeWeaponSkin.get_Item(j).SkinVariantID}";
			}
		}
		empty += "---|--- DecorationList:";
		if (DecorationInfos != null)
		{
			for (int k = 0; k < DecorationInfos.Count; k++)
			{
				empty += $"[RoleEntity][Spawn]:Decoration Index:{k},Id:{DecorationInfos.get_Item(k).Id},Part:{DecorationInfos.get_Item(k).SocketID}";
			}
		}
		empty += "---|--- BDIdList:";
		if (BDIdList != null)
		{
			for (int l = 0; l < BDIdList.Count; l++)
			{
				empty += $"[RoleEntity][Spawn]:BDIdList index:{l},{BDIdList.get_Item(l)}";
			}
		}
		empty += "---|--- AIBDIdList:";
		if (AIBDIdList != null)
		{
			for (int m = 0; m < AIBDIdList.Count; m++)
			{
				empty += $"[RoleEntity][Spawn]:AIBDIdList index:{m},{AIBDIdList.get_Item(m)}";
			}
		}
		empty += "---|--- AttrsList:";
		if (Attrs != null)
		{
			for (int n = 0; n < Attrs.Count; n++)
			{
				empty += $"[RoleEntity][Spawn]:Attrs index:{n},{Attrs.get_Item(n).PropertyEnum},val:{Attrs.get_Item(n).CurrentValue}";
			}
		}
		return empty;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(RoleId);
		stream.AddInt(Level);
		stream.AddInt(AiId);
		stream.AddBool(Owned);
		stream.AddValueVersionList(Attrs);
		stream.AddInt(RoleSkinID);
		stream.AddValueVersionList(WeaponSkin);
		stream.AddValueVersionList(WeaponSkinVariantIdList);
		stream.AddValueVersionList(MeleeWeaponSkin);
		stream.AddValueVersionList(MeleeWeaponSkinVariantIdList);
		stream.AddValueVersionList(DecorationInfos);
		stream.AddValueVersionList(EmotesAnimList);
		stream.AddInt(TrailingEffectId);
		stream.AddValueVersionList(BDIdList);
		stream.AddValueVersionList(BDGrpIdList);
		stream.AddValueVersionList(AIBDIdList);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		RoleId = stream.ReadUInt();
		Level = stream.ReadInt();
		AiId = stream.ReadInt();
		Owned = stream.ReadBool();
		stream.ReadValueVersionList(Attrs);
		RoleSkinID = stream.ReadInt();
		stream.ReadValueVersionList(WeaponSkin);
		stream.ReadValueVersionList(WeaponSkinVariantIdList);
		stream.ReadValueVersionList(MeleeWeaponSkin);
		stream.ReadValueVersionList(MeleeWeaponSkinVariantIdList);
		stream.ReadValueVersionList(DecorationInfos);
		stream.ReadValueVersionList(EmotesAnimList);
		TrailingEffectId = stream.ReadInt();
		stream.ReadValueVersionList(BDIdList);
		stream.ReadValueVersionList(BDGrpIdList);
		stream.ReadValueVersionList(AIBDIdList);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		RoleInfo roleInfo = (RoleInfo)obj;
		if (RoleId == roleInfo.RoleId && Level == roleInfo.Level && AiId == roleInfo.AiId && Owned == roleInfo.Owned && Attrs.Version == roleInfo.Attrs.Version && RoleSkinID == roleInfo.RoleSkinID && WeaponSkin.Version == roleInfo.WeaponSkin.Version && WeaponSkinVariantIdList.Version == roleInfo.WeaponSkinVariantIdList.Version && MeleeWeaponSkin.Version == roleInfo.MeleeWeaponSkin.Version && MeleeWeaponSkinVariantIdList.Version == roleInfo.MeleeWeaponSkinVariantIdList.Version && DecorationInfos.Version == roleInfo.DecorationInfos.Version && EmotesAnimList.Version == roleInfo.EmotesAnimList.Version && TrailingEffectId == roleInfo.TrailingEffectId && BDIdList.Version == roleInfo.BDIdList.Version && BDGrpIdList.Version == roleInfo.BDGrpIdList.Version)
		{
			return AIBDIdList.Version == roleInfo.AIBDIdList.Version;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(RoleId, Level, AiId, Owned, Attrs, RoleSkinID, WeaponSkin, WeaponSkinVariantIdList), HashCode.Combine(MeleeWeaponSkin, MeleeWeaponSkinVariantIdList, DecorationInfos, EmotesAnimList, TrailingEffectId, BDIdList, BDGrpIdList, AIBDIdList));
	}
}
