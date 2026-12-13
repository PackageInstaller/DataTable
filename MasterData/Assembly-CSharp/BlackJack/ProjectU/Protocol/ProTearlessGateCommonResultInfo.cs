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
	public ProTearlessGateCommonResultInfo(ProTearlessGateCommonResultInfo _1)
		: this()
	{
		CommonResultInfo_ = ((_1.CommonResultInfo_ != null) ? _1.CommonResultInfo_.Clone() : null);
		CommonEventResultInfo_ = ((_1.CommonEventResultInfo_ != null) ? _1.CommonEventResultInfo_.Clone() : null);
		DestinationResultInfo_ = ((_1.DestinationResultInfo_ != null) ? _1.DestinationResultInfo_.Clone() : null);
		DropResultInfo_ = ((_1.DropResultInfo_ != null) ? _1.DropResultInfo_.Clone() : null);
		RevealGridResultInfo_ = ((_1.RevealGridResultInfo_ != null) ? _1.RevealGridResultInfo_.Clone() : null);
		PerfectExplorationResultInfo_ = ((_1.PerfectExplorationResultInfo_ != null) ? _1.PerfectExplorationResultInfo_.Clone() : null);
		ReviveCharacterEventResultInfo_ = ((_1.ReviveCharacterEventResultInfo_ != null) ? _1.ReviveCharacterEventResultInfo_.Clone() : null);
		BattleEventResultInfo_ = ((_1.BattleEventResultInfo_ != null) ? _1.BattleEventResultInfo_.Clone() : null);
		PlaceEventEventResultInfo_ = ((_1.PlaceEventEventResultInfo_ != null) ? _1.PlaceEventEventResultInfo_.Clone() : null);
		ChangeItemRarityEventResultInfo_ = ((_1.ChangeItemRarityEventResultInfo_ != null) ? _1.ChangeItemRarityEventResultInfo_.Clone() : null);
		DamageUnitResultInfo_ = ((_1.DamageUnitResultInfo_ != null) ? _1.DamageUnitResultInfo_.Clone() : null);
		ReplaceGridResultInfo_ = ((_1.ReplaceGridResultInfo_ != null) ? _1.ReplaceGridResultInfo_.Clone() : null);
		HealResultInfo_ = ((_1.HealResultInfo_ != null) ? _1.HealResultInfo_.Clone() : null);
		GameStartResultInfo_ = ((_1.GameStartResultInfo_ != null) ? _1.GameStartResultInfo_.Clone() : null);
		EnterHiddenLevelResultInfo_ = ((_1.EnterHiddenLevelResultInfo_ != null) ? _1.EnterHiddenLevelResultInfo_.Clone() : null);
		MonsterBufChangeResultInfo_ = ((_1.MonsterBufChangeResultInfo_ != null) ? _1.MonsterBufChangeResultInfo_.Clone() : null);
		CurLevelBufChangeResultInfo_ = ((_1.CurLevelBufChangeResultInfo_ != null) ? _1.CurLevelBufChangeResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCommonResultInfo Clone()
	{
		return new ProTearlessGateCommonResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateCommonResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateCommonResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(CommonResultInfo, _1.CommonResultInfo))
		{
			return false;
		}
		if (!object.Equals(CommonEventResultInfo, _1.CommonEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(DestinationResultInfo, _1.DestinationResultInfo))
		{
			return false;
		}
		if (!object.Equals(DropResultInfo, _1.DropResultInfo))
		{
			return false;
		}
		if (!object.Equals(RevealGridResultInfo, _1.RevealGridResultInfo))
		{
			return false;
		}
		if (!object.Equals(PerfectExplorationResultInfo, _1.PerfectExplorationResultInfo))
		{
			return false;
		}
		if (!object.Equals(ReviveCharacterEventResultInfo, _1.ReviveCharacterEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(BattleEventResultInfo, _1.BattleEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(PlaceEventEventResultInfo, _1.PlaceEventEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(ChangeItemRarityEventResultInfo, _1.ChangeItemRarityEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(DamageUnitResultInfo, _1.DamageUnitResultInfo))
		{
			return false;
		}
		if (!object.Equals(ReplaceGridResultInfo, _1.ReplaceGridResultInfo))
		{
			return false;
		}
		if (!object.Equals(HealResultInfo, _1.HealResultInfo))
		{
			return false;
		}
		if (!object.Equals(GameStartResultInfo, _1.GameStartResultInfo))
		{
			return false;
		}
		if (!object.Equals(EnterHiddenLevelResultInfo, _1.EnterHiddenLevelResultInfo))
		{
			return false;
		}
		if (!object.Equals(MonsterBufChangeResultInfo, _1.MonsterBufChangeResultInfo))
		{
			return false;
		}
		if (!object.Equals(CurLevelBufChangeResultInfo, _1.CurLevelBufChangeResultInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CommonResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(CommonResultInfo);
		}
		if (CommonEventResultInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(CommonEventResultInfo);
		}
		if (DestinationResultInfo_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(DestinationResultInfo);
		}
		if (DropResultInfo_ != null)
		{
			_1.WriteRawTag(98);
			_1.WriteMessage(DropResultInfo);
		}
		if (RevealGridResultInfo_ != null)
		{
			_1.WriteRawTag(106);
			_1.WriteMessage(RevealGridResultInfo);
		}
		if (PerfectExplorationResultInfo_ != null)
		{
			_1.WriteRawTag(114);
			_1.WriteMessage(PerfectExplorationResultInfo);
		}
		if (ReviveCharacterEventResultInfo_ != null)
		{
			_1.WriteRawTag(122);
			_1.WriteMessage(ReviveCharacterEventResultInfo);
		}
		if (BattleEventResultInfo_ != null)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteMessage(BattleEventResultInfo);
		}
		if (PlaceEventEventResultInfo_ != null)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteMessage(PlaceEventEventResultInfo);
		}
		if (ChangeItemRarityEventResultInfo_ != null)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteMessage(ChangeItemRarityEventResultInfo);
		}
		if (DamageUnitResultInfo_ != null)
		{
			_1.WriteRawTag(242, 1);
			_1.WriteMessage(DamageUnitResultInfo);
		}
		if (ReplaceGridResultInfo_ != null)
		{
			_1.WriteRawTag(250, 1);
			_1.WriteMessage(ReplaceGridResultInfo);
		}
		if (HealResultInfo_ != null)
		{
			_1.WriteRawTag(130, 2);
			_1.WriteMessage(HealResultInfo);
		}
		if (GameStartResultInfo_ != null)
		{
			_1.WriteRawTag(138, 2);
			_1.WriteMessage(GameStartResultInfo);
		}
		if (EnterHiddenLevelResultInfo_ != null)
		{
			_1.WriteRawTag(146, 2);
			_1.WriteMessage(EnterHiddenLevelResultInfo);
		}
		if (MonsterBufChangeResultInfo_ != null)
		{
			_1.WriteRawTag(154, 2);
			_1.WriteMessage(MonsterBufChangeResultInfo);
		}
		if (CurLevelBufChangeResultInfo_ != null)
		{
			_1.WriteRawTag(162, 2);
			_1.WriteMessage(CurLevelBufChangeResultInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTearlessGateCommonResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CommonResultInfo_ != null)
		{
			if (CommonResultInfo_ == null)
			{
				CommonResultInfo_ = new ProTearlessGateResultInfo();
			}
			CommonResultInfo.MergeFrom(_1.CommonResultInfo);
		}
		if (_1.CommonEventResultInfo_ != null)
		{
			if (CommonEventResultInfo_ == null)
			{
				CommonEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			CommonEventResultInfo.MergeFrom(_1.CommonEventResultInfo);
		}
		if (_1.DestinationResultInfo_ != null)
		{
			if (DestinationResultInfo_ == null)
			{
				DestinationResultInfo_ = new ProTearlessGateDestinationEventResultInfo();
			}
			DestinationResultInfo.MergeFrom(_1.DestinationResultInfo);
		}
		if (_1.DropResultInfo_ != null)
		{
			if (DropResultInfo_ == null)
			{
				DropResultInfo_ = new ProTearlessGateDropEventResultInfo();
			}
			DropResultInfo.MergeFrom(_1.DropResultInfo);
		}
		if (_1.RevealGridResultInfo_ != null)
		{
			if (RevealGridResultInfo_ == null)
			{
				RevealGridResultInfo_ = new ProTearlessGateRevealGridEventResultInfo();
			}
			RevealGridResultInfo.MergeFrom(_1.RevealGridResultInfo);
		}
		if (_1.PerfectExplorationResultInfo_ != null)
		{
			if (PerfectExplorationResultInfo_ == null)
			{
				PerfectExplorationResultInfo_ = new ProTearlessGatePerfectExplorationEventResultInfo();
			}
			PerfectExplorationResultInfo.MergeFrom(_1.PerfectExplorationResultInfo);
		}
		if (_1.ReviveCharacterEventResultInfo_ != null)
		{
			if (ReviveCharacterEventResultInfo_ == null)
			{
				ReviveCharacterEventResultInfo_ = new ProTearlessGateReviveCharacterEventResultInfo();
			}
			ReviveCharacterEventResultInfo.MergeFrom(_1.ReviveCharacterEventResultInfo);
		}
		if (_1.BattleEventResultInfo_ != null)
		{
			if (BattleEventResultInfo_ == null)
			{
				BattleEventResultInfo_ = new ProTearlessGateBattleEventResultInfo();
			}
			BattleEventResultInfo.MergeFrom(_1.BattleEventResultInfo);
		}
		if (_1.PlaceEventEventResultInfo_ != null)
		{
			if (PlaceEventEventResultInfo_ == null)
			{
				PlaceEventEventResultInfo_ = new ProTearlessGatePlaceEventEventResultInfo();
			}
			PlaceEventEventResultInfo.MergeFrom(_1.PlaceEventEventResultInfo);
		}
		if (_1.ChangeItemRarityEventResultInfo_ != null)
		{
			if (ChangeItemRarityEventResultInfo_ == null)
			{
				ChangeItemRarityEventResultInfo_ = new ProTearlessGateChangeItemRarityEventResultInfo();
			}
			ChangeItemRarityEventResultInfo.MergeFrom(_1.ChangeItemRarityEventResultInfo);
		}
		if (_1.DamageUnitResultInfo_ != null)
		{
			if (DamageUnitResultInfo_ == null)
			{
				DamageUnitResultInfo_ = new ProTearlessGateDamageUnitResultInfo();
			}
			DamageUnitResultInfo.MergeFrom(_1.DamageUnitResultInfo);
		}
		if (_1.ReplaceGridResultInfo_ != null)
		{
			if (ReplaceGridResultInfo_ == null)
			{
				ReplaceGridResultInfo_ = new ProTearlessGateReplaceGridResultInfo();
			}
			ReplaceGridResultInfo.MergeFrom(_1.ReplaceGridResultInfo);
		}
		if (_1.HealResultInfo_ != null)
		{
			if (HealResultInfo_ == null)
			{
				HealResultInfo_ = new ProTearlessGateHealResultInfo();
			}
			HealResultInfo.MergeFrom(_1.HealResultInfo);
		}
		if (_1.GameStartResultInfo_ != null)
		{
			if (GameStartResultInfo_ == null)
			{
				GameStartResultInfo_ = new ProTearlessGateGameStartResultInfo();
			}
			GameStartResultInfo.MergeFrom(_1.GameStartResultInfo);
		}
		if (_1.EnterHiddenLevelResultInfo_ != null)
		{
			if (EnterHiddenLevelResultInfo_ == null)
			{
				EnterHiddenLevelResultInfo_ = new ProTearlessGateEnterHiddenLevelResultInfo();
			}
			EnterHiddenLevelResultInfo.MergeFrom(_1.EnterHiddenLevelResultInfo);
		}
		if (_1.MonsterBufChangeResultInfo_ != null)
		{
			if (MonsterBufChangeResultInfo_ == null)
			{
				MonsterBufChangeResultInfo_ = new ProTearlessGateMonsterBufChangeResultInfo();
			}
			MonsterBufChangeResultInfo.MergeFrom(_1.MonsterBufChangeResultInfo);
		}
		if (_1.CurLevelBufChangeResultInfo_ != null)
		{
			if (CurLevelBufChangeResultInfo_ == null)
			{
				CurLevelBufChangeResultInfo_ = new ProTearlessGateCurLevelBufChangeResultInfo();
			}
			CurLevelBufChangeResultInfo.MergeFrom(_1.CurLevelBufChangeResultInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				if (CommonResultInfo_ == null)
				{
					CommonResultInfo_ = new ProTearlessGateResultInfo();
				}
				_1.ReadMessage(CommonResultInfo_);
				break;
			case 82u:
				if (CommonEventResultInfo_ == null)
				{
					CommonEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				_1.ReadMessage(CommonEventResultInfo_);
				break;
			case 90u:
				if (DestinationResultInfo_ == null)
				{
					DestinationResultInfo_ = new ProTearlessGateDestinationEventResultInfo();
				}
				_1.ReadMessage(DestinationResultInfo_);
				break;
			case 98u:
				if (DropResultInfo_ == null)
				{
					DropResultInfo_ = new ProTearlessGateDropEventResultInfo();
				}
				_1.ReadMessage(DropResultInfo_);
				break;
			case 106u:
				if (RevealGridResultInfo_ == null)
				{
					RevealGridResultInfo_ = new ProTearlessGateRevealGridEventResultInfo();
				}
				_1.ReadMessage(RevealGridResultInfo_);
				break;
			case 114u:
				if (PerfectExplorationResultInfo_ == null)
				{
					PerfectExplorationResultInfo_ = new ProTearlessGatePerfectExplorationEventResultInfo();
				}
				_1.ReadMessage(PerfectExplorationResultInfo_);
				break;
			case 122u:
				if (ReviveCharacterEventResultInfo_ == null)
				{
					ReviveCharacterEventResultInfo_ = new ProTearlessGateReviveCharacterEventResultInfo();
				}
				_1.ReadMessage(ReviveCharacterEventResultInfo_);
				break;
			case 130u:
				if (BattleEventResultInfo_ == null)
				{
					BattleEventResultInfo_ = new ProTearlessGateBattleEventResultInfo();
				}
				_1.ReadMessage(BattleEventResultInfo_);
				break;
			case 138u:
				if (PlaceEventEventResultInfo_ == null)
				{
					PlaceEventEventResultInfo_ = new ProTearlessGatePlaceEventEventResultInfo();
				}
				_1.ReadMessage(PlaceEventEventResultInfo_);
				break;
			case 146u:
				if (ChangeItemRarityEventResultInfo_ == null)
				{
					ChangeItemRarityEventResultInfo_ = new ProTearlessGateChangeItemRarityEventResultInfo();
				}
				_1.ReadMessage(ChangeItemRarityEventResultInfo_);
				break;
			case 242u:
				if (DamageUnitResultInfo_ == null)
				{
					DamageUnitResultInfo_ = new ProTearlessGateDamageUnitResultInfo();
				}
				_1.ReadMessage(DamageUnitResultInfo_);
				break;
			case 250u:
				if (ReplaceGridResultInfo_ == null)
				{
					ReplaceGridResultInfo_ = new ProTearlessGateReplaceGridResultInfo();
				}
				_1.ReadMessage(ReplaceGridResultInfo_);
				break;
			case 258u:
				if (HealResultInfo_ == null)
				{
					HealResultInfo_ = new ProTearlessGateHealResultInfo();
				}
				_1.ReadMessage(HealResultInfo_);
				break;
			case 266u:
				if (GameStartResultInfo_ == null)
				{
					GameStartResultInfo_ = new ProTearlessGateGameStartResultInfo();
				}
				_1.ReadMessage(GameStartResultInfo_);
				break;
			case 274u:
				if (EnterHiddenLevelResultInfo_ == null)
				{
					EnterHiddenLevelResultInfo_ = new ProTearlessGateEnterHiddenLevelResultInfo();
				}
				_1.ReadMessage(EnterHiddenLevelResultInfo_);
				break;
			case 282u:
				if (MonsterBufChangeResultInfo_ == null)
				{
					MonsterBufChangeResultInfo_ = new ProTearlessGateMonsterBufChangeResultInfo();
				}
				_1.ReadMessage(MonsterBufChangeResultInfo_);
				break;
			case 290u:
				if (CurLevelBufChangeResultInfo_ == null)
				{
					CurLevelBufChangeResultInfo_ = new ProTearlessGateCurLevelBufChangeResultInfo();
				}
				_1.ReadMessage(CurLevelBufChangeResultInfo_);
				break;
			}
		}
	}
}
