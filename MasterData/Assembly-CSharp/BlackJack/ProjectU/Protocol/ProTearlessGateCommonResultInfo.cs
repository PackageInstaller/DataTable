using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateCommonResultInfo : IMessage<ProTearlessGateCommonResultInfo>, IMessage, IEquatable<ProTearlessGateCommonResultInfo>, IDeepCloneable<ProTearlessGateCommonResultInfo>
{
	private static readonly MessageParser<ProTearlessGateCommonResultInfo> _parser = new MessageParser<ProTearlessGateCommonResultInfo>(() => new ProTearlessGateCommonResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int CommonResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo CommonResultInfo_;

	public const int CommonEventResultInfoFieldNumber = 10;

	private ProTearlessGateEventResultInfo CommonEventResultInfo_;

	public const int DestinationResultInfoFieldNumber = 11;

	private ProTearlessGateDestinationEventResultInfo DestinationResultInfo_;

	public const int DropResultInfoFieldNumber = 12;

	private ProTearlessGateDropEventResultInfo DropResultInfo_;

	public const int RevealGridResultInfoFieldNumber = 13;

	private ProTearlessGateRevealGridEventResultInfo RevealGridResultInfo_;

	public const int PerfectExplorationResultInfoFieldNumber = 14;

	private ProTearlessGatePerfectExplorationEventResultInfo PerfectExplorationResultInfo_;

	public const int ReviveCharacterEventResultInfoFieldNumber = 15;

	private ProTearlessGateReviveCharacterEventResultInfo ReviveCharacterEventResultInfo_;

	public const int BattleEventResultInfoFieldNumber = 16;

	private ProTearlessGateBattleEventResultInfo BattleEventResultInfo_;

	public const int PlaceEventEventResultInfoFieldNumber = 17;

	private ProTearlessGatePlaceEventEventResultInfo PlaceEventEventResultInfo_;

	public const int ChangeItemRarityEventResultInfoFieldNumber = 18;

	private ProTearlessGateChangeItemRarityEventResultInfo ChangeItemRarityEventResultInfo_;

	public const int DamageUnitResultInfoFieldNumber = 30;

	private ProTearlessGateDamageUnitResultInfo DamageUnitResultInfo_;

	public const int ReplaceGridResultInfoFieldNumber = 31;

	private ProTearlessGateReplaceGridResultInfo ReplaceGridResultInfo_;

	public const int HealResultInfoFieldNumber = 32;

	private ProTearlessGateHealResultInfo HealResultInfo_;

	public const int GameStartResultInfoFieldNumber = 33;

	private ProTearlessGateGameStartResultInfo GameStartResultInfo_;

	public const int EnterHiddenLevelResultInfoFieldNumber = 34;

	private ProTearlessGateEnterHiddenLevelResultInfo EnterHiddenLevelResultInfo_;

	public const int MonsterBufChangeResultInfoFieldNumber = 35;

	private ProTearlessGateMonsterBufChangeResultInfo MonsterBufChangeResultInfo_;

	public const int CurLevelBufChangeResultInfoFieldNumber = 36;

	private ProTearlessGateCurLevelBufChangeResultInfo CurLevelBufChangeResultInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateCommonResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo CommonResultInfo
	{
		get
		{
			return CommonResultInfo_;
		}
		set
		{
			CommonResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEventResultInfo CommonEventResultInfo
	{
		get
		{
			return CommonEventResultInfo_;
		}
		set
		{
			CommonEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDestinationEventResultInfo DestinationResultInfo
	{
		get
		{
			return DestinationResultInfo_;
		}
		set
		{
			DestinationResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDropEventResultInfo DropResultInfo
	{
		get
		{
			return DropResultInfo_;
		}
		set
		{
			DropResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateRevealGridEventResultInfo RevealGridResultInfo
	{
		get
		{
			return RevealGridResultInfo_;
		}
		set
		{
			RevealGridResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGatePerfectExplorationEventResultInfo PerfectExplorationResultInfo
	{
		get
		{
			return PerfectExplorationResultInfo_;
		}
		set
		{
			PerfectExplorationResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReviveCharacterEventResultInfo ReviveCharacterEventResultInfo
	{
		get
		{
			return ReviveCharacterEventResultInfo_;
		}
		set
		{
			ReviveCharacterEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateBattleEventResultInfo BattleEventResultInfo
	{
		get
		{
			return BattleEventResultInfo_;
		}
		set
		{
			BattleEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGatePlaceEventEventResultInfo PlaceEventEventResultInfo
	{
		get
		{
			return PlaceEventEventResultInfo_;
		}
		set
		{
			PlaceEventEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChangeItemRarityEventResultInfo ChangeItemRarityEventResultInfo
	{
		get
		{
			return ChangeItemRarityEventResultInfo_;
		}
		set
		{
			ChangeItemRarityEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageUnitResultInfo DamageUnitResultInfo
	{
		get
		{
			return DamageUnitResultInfo_;
		}
		set
		{
			DamageUnitResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReplaceGridResultInfo ReplaceGridResultInfo
	{
		get
		{
			return ReplaceGridResultInfo_;
		}
		set
		{
			ReplaceGridResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealResultInfo HealResultInfo
	{
		get
		{
			return HealResultInfo_;
		}
		set
		{
			HealResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGameStartResultInfo GameStartResultInfo
	{
		get
		{
			return GameStartResultInfo_;
		}
		set
		{
			GameStartResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEnterHiddenLevelResultInfo EnterHiddenLevelResultInfo
	{
		get
		{
			return EnterHiddenLevelResultInfo_;
		}
		set
		{
			EnterHiddenLevelResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateMonsterBufChangeResultInfo MonsterBufChangeResultInfo
	{
		get
		{
			return MonsterBufChangeResultInfo_;
		}
		set
		{
			MonsterBufChangeResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCurLevelBufChangeResultInfo CurLevelBufChangeResultInfo
	{
		get
		{
			return CurLevelBufChangeResultInfo_;
		}
		set
		{
			CurLevelBufChangeResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCommonResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCommonResultInfo(ProTearlessGateCommonResultInfo p1)
		: this()
	{
		CommonResultInfo_ = ((p1.CommonResultInfo_ != null) ? p1.CommonResultInfo_.Clone() : null);
		CommonEventResultInfo_ = ((p1.CommonEventResultInfo_ != null) ? p1.CommonEventResultInfo_.Clone() : null);
		DestinationResultInfo_ = ((p1.DestinationResultInfo_ != null) ? p1.DestinationResultInfo_.Clone() : null);
		DropResultInfo_ = ((p1.DropResultInfo_ != null) ? p1.DropResultInfo_.Clone() : null);
		RevealGridResultInfo_ = ((p1.RevealGridResultInfo_ != null) ? p1.RevealGridResultInfo_.Clone() : null);
		PerfectExplorationResultInfo_ = ((p1.PerfectExplorationResultInfo_ != null) ? p1.PerfectExplorationResultInfo_.Clone() : null);
		ReviveCharacterEventResultInfo_ = ((p1.ReviveCharacterEventResultInfo_ != null) ? p1.ReviveCharacterEventResultInfo_.Clone() : null);
		BattleEventResultInfo_ = ((p1.BattleEventResultInfo_ != null) ? p1.BattleEventResultInfo_.Clone() : null);
		PlaceEventEventResultInfo_ = ((p1.PlaceEventEventResultInfo_ != null) ? p1.PlaceEventEventResultInfo_.Clone() : null);
		ChangeItemRarityEventResultInfo_ = ((p1.ChangeItemRarityEventResultInfo_ != null) ? p1.ChangeItemRarityEventResultInfo_.Clone() : null);
		DamageUnitResultInfo_ = ((p1.DamageUnitResultInfo_ != null) ? p1.DamageUnitResultInfo_.Clone() : null);
		ReplaceGridResultInfo_ = ((p1.ReplaceGridResultInfo_ != null) ? p1.ReplaceGridResultInfo_.Clone() : null);
		HealResultInfo_ = ((p1.HealResultInfo_ != null) ? p1.HealResultInfo_.Clone() : null);
		GameStartResultInfo_ = ((p1.GameStartResultInfo_ != null) ? p1.GameStartResultInfo_.Clone() : null);
		EnterHiddenLevelResultInfo_ = ((p1.EnterHiddenLevelResultInfo_ != null) ? p1.EnterHiddenLevelResultInfo_.Clone() : null);
		MonsterBufChangeResultInfo_ = ((p1.MonsterBufChangeResultInfo_ != null) ? p1.MonsterBufChangeResultInfo_.Clone() : null);
		CurLevelBufChangeResultInfo_ = ((p1.CurLevelBufChangeResultInfo_ != null) ? p1.CurLevelBufChangeResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCommonResultInfo Clone()
	{
		return new ProTearlessGateCommonResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateCommonResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateCommonResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(CommonResultInfo, p1.CommonResultInfo))
		{
			return false;
		}
		if (!object.Equals(CommonEventResultInfo, p1.CommonEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(DestinationResultInfo, p1.DestinationResultInfo))
		{
			return false;
		}
		if (!object.Equals(DropResultInfo, p1.DropResultInfo))
		{
			return false;
		}
		if (!object.Equals(RevealGridResultInfo, p1.RevealGridResultInfo))
		{
			return false;
		}
		if (!object.Equals(PerfectExplorationResultInfo, p1.PerfectExplorationResultInfo))
		{
			return false;
		}
		if (!object.Equals(ReviveCharacterEventResultInfo, p1.ReviveCharacterEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(BattleEventResultInfo, p1.BattleEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(PlaceEventEventResultInfo, p1.PlaceEventEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(ChangeItemRarityEventResultInfo, p1.ChangeItemRarityEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(DamageUnitResultInfo, p1.DamageUnitResultInfo))
		{
			return false;
		}
		if (!object.Equals(ReplaceGridResultInfo, p1.ReplaceGridResultInfo))
		{
			return false;
		}
		if (!object.Equals(HealResultInfo, p1.HealResultInfo))
		{
			return false;
		}
		if (!object.Equals(GameStartResultInfo, p1.GameStartResultInfo))
		{
			return false;
		}
		if (!object.Equals(EnterHiddenLevelResultInfo, p1.EnterHiddenLevelResultInfo))
		{
			return false;
		}
		if (!object.Equals(MonsterBufChangeResultInfo, p1.MonsterBufChangeResultInfo))
		{
			return false;
		}
		if (!object.Equals(CurLevelBufChangeResultInfo, p1.CurLevelBufChangeResultInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CommonResultInfo_ != null)
		{
			num ^= CommonResultInfo.GetHashCode();
		}
		if (CommonEventResultInfo_ != null)
		{
			num ^= CommonEventResultInfo.GetHashCode();
		}
		if (DestinationResultInfo_ != null)
		{
			num ^= DestinationResultInfo.GetHashCode();
		}
		if (DropResultInfo_ != null)
		{
			num ^= DropResultInfo.GetHashCode();
		}
		if (RevealGridResultInfo_ != null)
		{
			num ^= RevealGridResultInfo.GetHashCode();
		}
		if (PerfectExplorationResultInfo_ != null)
		{
			num ^= PerfectExplorationResultInfo.GetHashCode();
		}
		if (ReviveCharacterEventResultInfo_ != null)
		{
			num ^= ReviveCharacterEventResultInfo.GetHashCode();
		}
		if (BattleEventResultInfo_ != null)
		{
			num ^= BattleEventResultInfo.GetHashCode();
		}
		if (PlaceEventEventResultInfo_ != null)
		{
			num ^= PlaceEventEventResultInfo.GetHashCode();
		}
		if (ChangeItemRarityEventResultInfo_ != null)
		{
			num ^= ChangeItemRarityEventResultInfo.GetHashCode();
		}
		if (DamageUnitResultInfo_ != null)
		{
			num ^= DamageUnitResultInfo.GetHashCode();
		}
		if (ReplaceGridResultInfo_ != null)
		{
			num ^= ReplaceGridResultInfo.GetHashCode();
		}
		if (HealResultInfo_ != null)
		{
			num ^= HealResultInfo.GetHashCode();
		}
		if (GameStartResultInfo_ != null)
		{
			num ^= GameStartResultInfo.GetHashCode();
		}
		if (EnterHiddenLevelResultInfo_ != null)
		{
			num ^= EnterHiddenLevelResultInfo.GetHashCode();
		}
		if (MonsterBufChangeResultInfo_ != null)
		{
			num ^= MonsterBufChangeResultInfo.GetHashCode();
		}
		if (CurLevelBufChangeResultInfo_ != null)
		{
			num ^= CurLevelBufChangeResultInfo.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (CommonResultInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(CommonResultInfo);
		}
		if (CommonEventResultInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(CommonEventResultInfo);
		}
		if (DestinationResultInfo_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(DestinationResultInfo);
		}
		if (DropResultInfo_ != null)
		{
			p1.WriteRawTag(98);
			p1.WriteMessage(DropResultInfo);
		}
		if (RevealGridResultInfo_ != null)
		{
			p1.WriteRawTag(106);
			p1.WriteMessage(RevealGridResultInfo);
		}
		if (PerfectExplorationResultInfo_ != null)
		{
			p1.WriteRawTag(114);
			p1.WriteMessage(PerfectExplorationResultInfo);
		}
		if (ReviveCharacterEventResultInfo_ != null)
		{
			p1.WriteRawTag(122);
			p1.WriteMessage(ReviveCharacterEventResultInfo);
		}
		if (BattleEventResultInfo_ != null)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteMessage(BattleEventResultInfo);
		}
		if (PlaceEventEventResultInfo_ != null)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteMessage(PlaceEventEventResultInfo);
		}
		if (ChangeItemRarityEventResultInfo_ != null)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteMessage(ChangeItemRarityEventResultInfo);
		}
		if (DamageUnitResultInfo_ != null)
		{
			p1.WriteRawTag(242, 1);
			p1.WriteMessage(DamageUnitResultInfo);
		}
		if (ReplaceGridResultInfo_ != null)
		{
			p1.WriteRawTag(250, 1);
			p1.WriteMessage(ReplaceGridResultInfo);
		}
		if (HealResultInfo_ != null)
		{
			p1.WriteRawTag(130, 2);
			p1.WriteMessage(HealResultInfo);
		}
		if (GameStartResultInfo_ != null)
		{
			p1.WriteRawTag(138, 2);
			p1.WriteMessage(GameStartResultInfo);
		}
		if (EnterHiddenLevelResultInfo_ != null)
		{
			p1.WriteRawTag(146, 2);
			p1.WriteMessage(EnterHiddenLevelResultInfo);
		}
		if (MonsterBufChangeResultInfo_ != null)
		{
			p1.WriteRawTag(154, 2);
			p1.WriteMessage(MonsterBufChangeResultInfo);
		}
		if (CurLevelBufChangeResultInfo_ != null)
		{
			p1.WriteRawTag(162, 2);
			p1.WriteMessage(CurLevelBufChangeResultInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CommonResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CommonResultInfo);
		}
		if (CommonEventResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CommonEventResultInfo);
		}
		if (DestinationResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DestinationResultInfo);
		}
		if (DropResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DropResultInfo);
		}
		if (RevealGridResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RevealGridResultInfo);
		}
		if (PerfectExplorationResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PerfectExplorationResultInfo);
		}
		if (ReviveCharacterEventResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ReviveCharacterEventResultInfo);
		}
		if (BattleEventResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BattleEventResultInfo);
		}
		if (PlaceEventEventResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PlaceEventEventResultInfo);
		}
		if (ChangeItemRarityEventResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ChangeItemRarityEventResultInfo);
		}
		if (DamageUnitResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DamageUnitResultInfo);
		}
		if (ReplaceGridResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ReplaceGridResultInfo);
		}
		if (HealResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HealResultInfo);
		}
		if (GameStartResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GameStartResultInfo);
		}
		if (EnterHiddenLevelResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EnterHiddenLevelResultInfo);
		}
		if (MonsterBufChangeResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MonsterBufChangeResultInfo);
		}
		if (CurLevelBufChangeResultInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CurLevelBufChangeResultInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateCommonResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CommonResultInfo_ != null)
		{
			if (CommonResultInfo_ == null)
			{
				CommonResultInfo_ = new ProTearlessGateResultInfo();
			}
			CommonResultInfo.MergeFrom(p1.CommonResultInfo);
		}
		if (p1.CommonEventResultInfo_ != null)
		{
			if (CommonEventResultInfo_ == null)
			{
				CommonEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			CommonEventResultInfo.MergeFrom(p1.CommonEventResultInfo);
		}
		if (p1.DestinationResultInfo_ != null)
		{
			if (DestinationResultInfo_ == null)
			{
				DestinationResultInfo_ = new ProTearlessGateDestinationEventResultInfo();
			}
			DestinationResultInfo.MergeFrom(p1.DestinationResultInfo);
		}
		if (p1.DropResultInfo_ != null)
		{
			if (DropResultInfo_ == null)
			{
				DropResultInfo_ = new ProTearlessGateDropEventResultInfo();
			}
			DropResultInfo.MergeFrom(p1.DropResultInfo);
		}
		if (p1.RevealGridResultInfo_ != null)
		{
			if (RevealGridResultInfo_ == null)
			{
				RevealGridResultInfo_ = new ProTearlessGateRevealGridEventResultInfo();
			}
			RevealGridResultInfo.MergeFrom(p1.RevealGridResultInfo);
		}
		if (p1.PerfectExplorationResultInfo_ != null)
		{
			if (PerfectExplorationResultInfo_ == null)
			{
				PerfectExplorationResultInfo_ = new ProTearlessGatePerfectExplorationEventResultInfo();
			}
			PerfectExplorationResultInfo.MergeFrom(p1.PerfectExplorationResultInfo);
		}
		if (p1.ReviveCharacterEventResultInfo_ != null)
		{
			if (ReviveCharacterEventResultInfo_ == null)
			{
				ReviveCharacterEventResultInfo_ = new ProTearlessGateReviveCharacterEventResultInfo();
			}
			ReviveCharacterEventResultInfo.MergeFrom(p1.ReviveCharacterEventResultInfo);
		}
		if (p1.BattleEventResultInfo_ != null)
		{
			if (BattleEventResultInfo_ == null)
			{
				BattleEventResultInfo_ = new ProTearlessGateBattleEventResultInfo();
			}
			BattleEventResultInfo.MergeFrom(p1.BattleEventResultInfo);
		}
		if (p1.PlaceEventEventResultInfo_ != null)
		{
			if (PlaceEventEventResultInfo_ == null)
			{
				PlaceEventEventResultInfo_ = new ProTearlessGatePlaceEventEventResultInfo();
			}
			PlaceEventEventResultInfo.MergeFrom(p1.PlaceEventEventResultInfo);
		}
		if (p1.ChangeItemRarityEventResultInfo_ != null)
		{
			if (ChangeItemRarityEventResultInfo_ == null)
			{
				ChangeItemRarityEventResultInfo_ = new ProTearlessGateChangeItemRarityEventResultInfo();
			}
			ChangeItemRarityEventResultInfo.MergeFrom(p1.ChangeItemRarityEventResultInfo);
		}
		if (p1.DamageUnitResultInfo_ != null)
		{
			if (DamageUnitResultInfo_ == null)
			{
				DamageUnitResultInfo_ = new ProTearlessGateDamageUnitResultInfo();
			}
			DamageUnitResultInfo.MergeFrom(p1.DamageUnitResultInfo);
		}
		if (p1.ReplaceGridResultInfo_ != null)
		{
			if (ReplaceGridResultInfo_ == null)
			{
				ReplaceGridResultInfo_ = new ProTearlessGateReplaceGridResultInfo();
			}
			ReplaceGridResultInfo.MergeFrom(p1.ReplaceGridResultInfo);
		}
		if (p1.HealResultInfo_ != null)
		{
			if (HealResultInfo_ == null)
			{
				HealResultInfo_ = new ProTearlessGateHealResultInfo();
			}
			HealResultInfo.MergeFrom(p1.HealResultInfo);
		}
		if (p1.GameStartResultInfo_ != null)
		{
			if (GameStartResultInfo_ == null)
			{
				GameStartResultInfo_ = new ProTearlessGateGameStartResultInfo();
			}
			GameStartResultInfo.MergeFrom(p1.GameStartResultInfo);
		}
		if (p1.EnterHiddenLevelResultInfo_ != null)
		{
			if (EnterHiddenLevelResultInfo_ == null)
			{
				EnterHiddenLevelResultInfo_ = new ProTearlessGateEnterHiddenLevelResultInfo();
			}
			EnterHiddenLevelResultInfo.MergeFrom(p1.EnterHiddenLevelResultInfo);
		}
		if (p1.MonsterBufChangeResultInfo_ != null)
		{
			if (MonsterBufChangeResultInfo_ == null)
			{
				MonsterBufChangeResultInfo_ = new ProTearlessGateMonsterBufChangeResultInfo();
			}
			MonsterBufChangeResultInfo.MergeFrom(p1.MonsterBufChangeResultInfo);
		}
		if (p1.CurLevelBufChangeResultInfo_ != null)
		{
			if (CurLevelBufChangeResultInfo_ == null)
			{
				CurLevelBufChangeResultInfo_ = new ProTearlessGateCurLevelBufChangeResultInfo();
			}
			CurLevelBufChangeResultInfo.MergeFrom(p1.CurLevelBufChangeResultInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				if (CommonResultInfo_ == null)
				{
					CommonResultInfo_ = new ProTearlessGateResultInfo();
				}
				p1.ReadMessage(CommonResultInfo_);
				break;
			case 82u:
				if (CommonEventResultInfo_ == null)
				{
					CommonEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				p1.ReadMessage(CommonEventResultInfo_);
				break;
			case 90u:
				if (DestinationResultInfo_ == null)
				{
					DestinationResultInfo_ = new ProTearlessGateDestinationEventResultInfo();
				}
				p1.ReadMessage(DestinationResultInfo_);
				break;
			case 98u:
				if (DropResultInfo_ == null)
				{
					DropResultInfo_ = new ProTearlessGateDropEventResultInfo();
				}
				p1.ReadMessage(DropResultInfo_);
				break;
			case 106u:
				if (RevealGridResultInfo_ == null)
				{
					RevealGridResultInfo_ = new ProTearlessGateRevealGridEventResultInfo();
				}
				p1.ReadMessage(RevealGridResultInfo_);
				break;
			case 114u:
				if (PerfectExplorationResultInfo_ == null)
				{
					PerfectExplorationResultInfo_ = new ProTearlessGatePerfectExplorationEventResultInfo();
				}
				p1.ReadMessage(PerfectExplorationResultInfo_);
				break;
			case 122u:
				if (ReviveCharacterEventResultInfo_ == null)
				{
					ReviveCharacterEventResultInfo_ = new ProTearlessGateReviveCharacterEventResultInfo();
				}
				p1.ReadMessage(ReviveCharacterEventResultInfo_);
				break;
			case 130u:
				if (BattleEventResultInfo_ == null)
				{
					BattleEventResultInfo_ = new ProTearlessGateBattleEventResultInfo();
				}
				p1.ReadMessage(BattleEventResultInfo_);
				break;
			case 138u:
				if (PlaceEventEventResultInfo_ == null)
				{
					PlaceEventEventResultInfo_ = new ProTearlessGatePlaceEventEventResultInfo();
				}
				p1.ReadMessage(PlaceEventEventResultInfo_);
				break;
			case 146u:
				if (ChangeItemRarityEventResultInfo_ == null)
				{
					ChangeItemRarityEventResultInfo_ = new ProTearlessGateChangeItemRarityEventResultInfo();
				}
				p1.ReadMessage(ChangeItemRarityEventResultInfo_);
				break;
			case 242u:
				if (DamageUnitResultInfo_ == null)
				{
					DamageUnitResultInfo_ = new ProTearlessGateDamageUnitResultInfo();
				}
				p1.ReadMessage(DamageUnitResultInfo_);
				break;
			case 250u:
				if (ReplaceGridResultInfo_ == null)
				{
					ReplaceGridResultInfo_ = new ProTearlessGateReplaceGridResultInfo();
				}
				p1.ReadMessage(ReplaceGridResultInfo_);
				break;
			case 258u:
				if (HealResultInfo_ == null)
				{
					HealResultInfo_ = new ProTearlessGateHealResultInfo();
				}
				p1.ReadMessage(HealResultInfo_);
				break;
			case 266u:
				if (GameStartResultInfo_ == null)
				{
					GameStartResultInfo_ = new ProTearlessGateGameStartResultInfo();
				}
				p1.ReadMessage(GameStartResultInfo_);
				break;
			case 274u:
				if (EnterHiddenLevelResultInfo_ == null)
				{
					EnterHiddenLevelResultInfo_ = new ProTearlessGateEnterHiddenLevelResultInfo();
				}
				p1.ReadMessage(EnterHiddenLevelResultInfo_);
				break;
			case 282u:
				if (MonsterBufChangeResultInfo_ == null)
				{
					MonsterBufChangeResultInfo_ = new ProTearlessGateMonsterBufChangeResultInfo();
				}
				p1.ReadMessage(MonsterBufChangeResultInfo_);
				break;
			case 290u:
				if (CurLevelBufChangeResultInfo_ == null)
				{
					CurLevelBufChangeResultInfo_ = new ProTearlessGateCurLevelBufChangeResultInfo();
				}
				p1.ReadMessage(CurLevelBufChangeResultInfo_);
				break;
			}
		}
	}
}
