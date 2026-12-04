using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class BattleHealNotifyKeyMsg : BattleKeyInfoBase
{
	public uint TargetEntityId;

	public uint CasterEntityId;

	public FHealNum HealNum;

	public EHealWay HealWay;

	public List<int> TagId = new List<int>();

	public uint OriginalSenderId;

	public FHealNum RealHealNum;

	public bool IsOverHealToArmor;

	public BDSource BdSource;

	public override int SerializedId => 518371691;

	public override void Reset()
	{
		TargetEntityId = 0u;
		CasterEntityId = 0u;
		HealNum = default;
		HealWay = EHealWay.Default;
		TagId.Clear();
		BdSource = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(TargetEntityId);
		stream.AddUInt(CasterEntityId);
		stream.AddValueType(HealNum);
		stream.AddByte((byte)HealWay);
		stream.AddValueList(TagId);
		stream.AddUInt(OriginalSenderId);
		stream.AddValueType(RealHealNum);
		stream.AddBool(IsOverHealToArmor);
		stream.AddValueType(BdSource);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		TargetEntityId = stream.ReadUInt();
		CasterEntityId = stream.ReadUInt();
		HealNum = stream.ReadValueType<FHealNum>();
		HealWay = (EHealWay)stream.ReadByte();
		stream.ReadValueList(TagId);
		OriginalSenderId = stream.ReadUInt();
		RealHealNum = stream.ReadValueType<FHealNum>();
		IsOverHealToArmor = stream.ReadBool();
		BdSource = stream.ReadValueType<BDSource>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleHealNotifyKeyMsg battleHealNotifyKeyMsg = (BattleHealNotifyKeyMsg)obj;
		if (TargetEntityId == battleHealNotifyKeyMsg.TargetEntityId && CasterEntityId == battleHealNotifyKeyMsg.CasterEntityId && HealNum.ValueEquals(battleHealNotifyKeyMsg.HealNum) && HealWay == battleHealNotifyKeyMsg.HealWay && TagId.Equals(battleHealNotifyKeyMsg.TagId) && OriginalSenderId == battleHealNotifyKeyMsg.OriginalSenderId && RealHealNum.ValueEquals(battleHealNotifyKeyMsg.RealHealNum) && IsOverHealToArmor == battleHealNotifyKeyMsg.IsOverHealToArmor && BdSource.ValueEquals(battleHealNotifyKeyMsg.BdSource))
		{
			return KeyID == battleHealNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(TargetEntityId, CasterEntityId, HealNum, HealWay, TagId, OriginalSenderId, RealHealNum, IsOverHealToArmor), HashCode.Combine(BdSource, KeyID));
	}
}
