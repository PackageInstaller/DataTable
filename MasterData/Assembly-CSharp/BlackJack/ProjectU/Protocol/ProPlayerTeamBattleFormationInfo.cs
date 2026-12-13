using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerTeamBattleFormationInfo : IMessage<ProPlayerTeamBattleFormationInfo>, IMessage, IEquatable<ProPlayerTeamBattleFormationInfo>, IDeepCloneable<ProPlayerTeamBattleFormationInfo>
{
	private static readonly MessageParser<ProPlayerTeamBattleFormationInfo> _parser = new MessageParser<ProPlayerTeamBattleFormationInfo>(() => new ProPlayerTeamBattleFormationInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerCtxKeyFieldNumber = 1;

	private string PlayerCtxKey_ = "";

	public const int FormationItemsFieldNumber = 2;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationMember> _repeated_FormationItems_codec = FieldCodec.ForMessage(18u, ProPlayerTeamBattleFormationMember.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationMember> FormationItems_ = new RepeatedField<ProPlayerTeamBattleFormationMember>();

	public const int BattleCampFieldNumber = 3;

	private int BattleCamp_;

	public const int ControllerIdFieldNumber = 4;

	private int ControllerId_;

	public const int PlayerInfoFieldNumber = 5;

	private ProFormationPlayerInfo PlayerInfo_;

	public const int IsRealPlayerFieldNumber = 6;

	private bool IsRealPlayer_;

	public const int InitBattleAssistFieldNumber = 7;

	private int InitBattleAssist_;

	public const int FormationFaBaoItemsFieldNumber = 8;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationFaBaoItem> _repeated_FormationFaBaoItems_codec = FieldCodec.ForMessage(66u, ProPlayerTeamBattleFormationFaBaoItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationFaBaoItem> FormationFaBaoItems_ = new RepeatedField<ProPlayerTeamBattleFormationFaBaoItem>();

	public const int HuanShouItemFieldNumber = 9;

	private ProPlayerTeamBattleFormationHuanShouItem HuanShouItem_;

	public const int CardGroupInfoFieldNumber = 10;

	private ProSouShenCardGroupInfo CardGroupInfo_;

	public const int SouShenNPCMonsterRefinerIdFieldNumber = 11;

	private int SouShenNPCMonsterRefinerId_;

	public const int XiyouRelicInfoFieldNumber = 12;

	private static readonly FieldCodec<ProXiyouRelicInfo> _repeated_XiyouRelicInfo_codec = FieldCodec.ForMessage(98u, ProXiyouRelicInfo.Parser);

	private readonly RepeatedField<ProXiyouRelicInfo> XiyouRelicInfo_ = new RepeatedField<ProXiyouRelicInfo>();

	public const int FaBaoRuleIdFieldNumber = 13;

	private int FaBaoRuleId_;

	public const int FabaoCarryIdFieldNumber = 14;

	private int FabaoCarryId_;

	public const int FabaoAttachEnergyIdFieldNumber = 15;

	private int FabaoAttachEnergyId_;

	public const int FabaoCustomizedFieldNumber = 16;

	private static readonly FieldCodec<ProDictionary> _repeated_FabaoCustomized_codec = FieldCodec.ForMessage(130u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> FabaoCustomized_ = new RepeatedField<ProDictionary>();

	public const int FormationReInforceItemsFieldNumber = 17;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_FormationReInforceItems_codec = FieldCodec.ForMessage(138u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> FormationReInforceItems_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerTeamBattleFormationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string PlayerCtxKey
	{
		get
		{
			return PlayerCtxKey_;
		}
		set
		{
			PlayerCtxKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationMember> FormationItems => FormationItems_;

	[DebuggerNonUserCode]
	public int BattleCamp
	{
		get
		{
			return BattleCamp_;
		}
		set
		{
			BattleCamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFormationPlayerInfo PlayerInfo
	{
		get
		{
			return PlayerInfo_;
		}
		set
		{
			PlayerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRealPlayer
	{
		get
		{
			return IsRealPlayer_;
		}
		set
		{
			IsRealPlayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitBattleAssist
	{
		get
		{
			return InitBattleAssist_;
		}
		set
		{
			InitBattleAssist_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationFaBaoItem> FormationFaBaoItems => FormationFaBaoItems_;

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationHuanShouItem HuanShouItem
	{
		get
		{
			return HuanShouItem_;
		}
		set
		{
			HuanShouItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupInfo CardGroupInfo
	{
		get
		{
			return CardGroupInfo_;
		}
		set
		{
			CardGroupInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SouShenNPCMonsterRefinerId
	{
		get
		{
			return SouShenNPCMonsterRefinerId_;
		}
		set
		{
			SouShenNPCMonsterRefinerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouRelicInfo> XiyouRelicInfo => XiyouRelicInfo_;

	[DebuggerNonUserCode]
	public int FaBaoRuleId
	{
		get
		{
			return FaBaoRuleId_;
		}
		set
		{
			FaBaoRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FabaoCarryId
	{
		get
		{
			return FabaoCarryId_;
		}
		set
		{
			FabaoCarryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FabaoAttachEnergyId
	{
		get
		{
			return FabaoAttachEnergyId_;
		}
		set
		{
			FabaoAttachEnergyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> FabaoCustomized => FabaoCustomized_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> FormationReInforceItems => FormationReInforceItems_;

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationInfo(ProPlayerTeamBattleFormationInfo _1)
		: this()
	{
		PlayerCtxKey_ = _1.PlayerCtxKey_;
		FormationItems_ = _1.FormationItems_.Clone();
		BattleCamp_ = _1.BattleCamp_;
		ControllerId_ = _1.ControllerId_;
		PlayerInfo_ = ((_1.PlayerInfo_ != null) ? _1.PlayerInfo_.Clone() : null);
		IsRealPlayer_ = _1.IsRealPlayer_;
		InitBattleAssist_ = _1.InitBattleAssist_;
		FormationFaBaoItems_ = _1.FormationFaBaoItems_.Clone();
		HuanShouItem_ = ((_1.HuanShouItem_ != null) ? _1.HuanShouItem_.Clone() : null);
		CardGroupInfo_ = ((_1.CardGroupInfo_ != null) ? _1.CardGroupInfo_.Clone() : null);
		SouShenNPCMonsterRefinerId_ = _1.SouShenNPCMonsterRefinerId_;
		XiyouRelicInfo_ = _1.XiyouRelicInfo_.Clone();
		FaBaoRuleId_ = _1.FaBaoRuleId_;
		FabaoCarryId_ = _1.FabaoCarryId_;
		FabaoAttachEnergyId_ = _1.FabaoAttachEnergyId_;
		FabaoCustomized_ = _1.FabaoCustomized_.Clone();
		FormationReInforceItems_ = _1.FormationReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationInfo Clone()
	{
		return new ProPlayerTeamBattleFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerTeamBattleFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PlayerCtxKey != _1.PlayerCtxKey)
		{
			return false;
		}
		if (!FormationItems_.Equals(_1.FormationItems_))
		{
			return false;
		}
		if (BattleCamp != _1.BattleCamp)
		{
			return false;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (!object.Equals(PlayerInfo, _1.PlayerInfo))
		{
			return false;
		}
		if (IsRealPlayer != _1.IsRealPlayer)
		{
			return false;
		}
		if (InitBattleAssist != _1.InitBattleAssist)
		{
			return false;
		}
		if (!FormationFaBaoItems_.Equals(_1.FormationFaBaoItems_))
		{
			return false;
		}
		if (!object.Equals(HuanShouItem, _1.HuanShouItem))
		{
			return false;
		}
		if (!object.Equals(CardGroupInfo, _1.CardGroupInfo))
		{
			return false;
		}
		if (SouShenNPCMonsterRefinerId != _1.SouShenNPCMonsterRefinerId)
		{
			return false;
		}
		if (!XiyouRelicInfo_.Equals(_1.XiyouRelicInfo_))
		{
			return false;
		}
		if (FaBaoRuleId != _1.FaBaoRuleId)
		{
			return false;
		}
		if (FabaoCarryId != _1.FabaoCarryId)
		{
			return false;
		}
		if (FabaoAttachEnergyId != _1.FabaoAttachEnergyId)
		{
			return false;
		}
		if (!FabaoCustomized_.Equals(_1.FabaoCustomized_))
		{
			return false;
		}
		if (!FormationReInforceItems_.Equals(_1.FormationReInforceItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerCtxKey.Length != 0)
		{
			num ^= PlayerCtxKey.GetHashCode();
		}
		num ^= FormationItems_.GetHashCode();
		if (BattleCamp != 0)
		{
			num ^= BattleCamp.GetHashCode();
		}
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (PlayerInfo_ != null)
		{
			num ^= PlayerInfo.GetHashCode();
		}
		if (IsRealPlayer)
		{
			num ^= IsRealPlayer.GetHashCode();
		}
		if (InitBattleAssist != 0)
		{
			num ^= InitBattleAssist.GetHashCode();
		}
		num ^= FormationFaBaoItems_.GetHashCode();
		if (HuanShouItem_ != null)
		{
			num ^= HuanShouItem.GetHashCode();
		}
		if (CardGroupInfo_ != null)
		{
			num ^= CardGroupInfo.GetHashCode();
		}
		if (SouShenNPCMonsterRefinerId != 0)
		{
			num ^= SouShenNPCMonsterRefinerId.GetHashCode();
		}
		num ^= XiyouRelicInfo_.GetHashCode();
		if (FaBaoRuleId != 0)
		{
			num ^= FaBaoRuleId.GetHashCode();
		}
		if (FabaoCarryId != 0)
		{
			num ^= FabaoCarryId.GetHashCode();
		}
		if (FabaoAttachEnergyId != 0)
		{
			num ^= FabaoAttachEnergyId.GetHashCode();
		}
		num ^= FabaoCustomized_.GetHashCode();
		num ^= FormationReInforceItems_.GetHashCode();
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
		if (PlayerCtxKey.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(PlayerCtxKey);
		}
		FormationItems_.WriteTo(_1, _repeated_FormationItems_codec);
		if (BattleCamp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleCamp);
		}
		if (ControllerId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ControllerId);
		}
		if (PlayerInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(PlayerInfo);
		}
		if (IsRealPlayer)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsRealPlayer);
		}
		if (InitBattleAssist != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(InitBattleAssist);
		}
		FormationFaBaoItems_.WriteTo(_1, _repeated_FormationFaBaoItems_codec);
		if (HuanShouItem_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(HuanShouItem);
		}
		if (CardGroupInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(CardGroupInfo);
		}
		if (SouShenNPCMonsterRefinerId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(SouShenNPCMonsterRefinerId);
		}
		XiyouRelicInfo_.WriteTo(_1, _repeated_XiyouRelicInfo_codec);
		if (FaBaoRuleId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(FaBaoRuleId);
		}
		if (FabaoCarryId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(FabaoCarryId);
		}
		if (FabaoAttachEnergyId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(FabaoAttachEnergyId);
		}
		FabaoCustomized_.WriteTo(_1, _repeated_FabaoCustomized_codec);
		FormationReInforceItems_.WriteTo(_1, _repeated_FormationReInforceItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PlayerCtxKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerCtxKey);
		}
		num += FormationItems_.CalculateSize(_repeated_FormationItems_codec);
		if (BattleCamp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleCamp);
		}
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (PlayerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlayerInfo);
		}
		if (IsRealPlayer)
		{
			num += 2;
		}
		if (InitBattleAssist != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitBattleAssist);
		}
		num += FormationFaBaoItems_.CalculateSize(_repeated_FormationFaBaoItems_codec);
		if (HuanShouItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HuanShouItem);
		}
		if (CardGroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CardGroupInfo);
		}
		if (SouShenNPCMonsterRefinerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SouShenNPCMonsterRefinerId);
		}
		num += XiyouRelicInfo_.CalculateSize(_repeated_XiyouRelicInfo_codec);
		if (FaBaoRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoRuleId);
		}
		if (FabaoCarryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FabaoCarryId);
		}
		if (FabaoAttachEnergyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FabaoAttachEnergyId);
		}
		num += FabaoCustomized_.CalculateSize(_repeated_FabaoCustomized_codec);
		num += FormationReInforceItems_.CalculateSize(_repeated_FormationReInforceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerTeamBattleFormationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.PlayerCtxKey.Length != 0)
		{
			PlayerCtxKey = _1.PlayerCtxKey;
		}
		FormationItems_.Add(_1.FormationItems_);
		if (_1.BattleCamp != 0)
		{
			BattleCamp = _1.BattleCamp;
		}
		if (_1.ControllerId != 0)
		{
			ControllerId = _1.ControllerId;
		}
		if (_1.PlayerInfo_ != null)
		{
			if (PlayerInfo_ == null)
			{
				PlayerInfo_ = new ProFormationPlayerInfo();
			}
			PlayerInfo.MergeFrom(_1.PlayerInfo);
		}
		if (_1.IsRealPlayer)
		{
			IsRealPlayer = _1.IsRealPlayer;
		}
		if (_1.InitBattleAssist != 0)
		{
			InitBattleAssist = _1.InitBattleAssist;
		}
		FormationFaBaoItems_.Add(_1.FormationFaBaoItems_);
		if (_1.HuanShouItem_ != null)
		{
			if (HuanShouItem_ == null)
			{
				HuanShouItem_ = new ProPlayerTeamBattleFormationHuanShouItem();
			}
			HuanShouItem.MergeFrom(_1.HuanShouItem);
		}
		if (_1.CardGroupInfo_ != null)
		{
			if (CardGroupInfo_ == null)
			{
				CardGroupInfo_ = new ProSouShenCardGroupInfo();
			}
			CardGroupInfo.MergeFrom(_1.CardGroupInfo);
		}
		if (_1.SouShenNPCMonsterRefinerId != 0)
		{
			SouShenNPCMonsterRefinerId = _1.SouShenNPCMonsterRefinerId;
		}
		XiyouRelicInfo_.Add(_1.XiyouRelicInfo_);
		if (_1.FaBaoRuleId != 0)
		{
			FaBaoRuleId = _1.FaBaoRuleId;
		}
		if (_1.FabaoCarryId != 0)
		{
			FabaoCarryId = _1.FabaoCarryId;
		}
		if (_1.FabaoAttachEnergyId != 0)
		{
			FabaoAttachEnergyId = _1.FabaoAttachEnergyId;
		}
		FabaoCustomized_.Add(_1.FabaoCustomized_);
		FormationReInforceItems_.Add(_1.FormationReInforceItems_);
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
				PlayerCtxKey = _1.ReadString();
				break;
			case 18u:
				FormationItems_.AddEntriesFrom(_1, _repeated_FormationItems_codec);
				break;
			case 24u:
				BattleCamp = _1.ReadInt32();
				break;
			case 32u:
				ControllerId = _1.ReadInt32();
				break;
			case 42u:
				if (PlayerInfo_ == null)
				{
					PlayerInfo_ = new ProFormationPlayerInfo();
				}
				_1.ReadMessage(PlayerInfo_);
				break;
			case 48u:
				IsRealPlayer = _1.ReadBool();
				break;
			case 56u:
				InitBattleAssist = _1.ReadInt32();
				break;
			case 66u:
				FormationFaBaoItems_.AddEntriesFrom(_1, _repeated_FormationFaBaoItems_codec);
				break;
			case 74u:
				if (HuanShouItem_ == null)
				{
					HuanShouItem_ = new ProPlayerTeamBattleFormationHuanShouItem();
				}
				_1.ReadMessage(HuanShouItem_);
				break;
			case 82u:
				if (CardGroupInfo_ == null)
				{
					CardGroupInfo_ = new ProSouShenCardGroupInfo();
				}
				_1.ReadMessage(CardGroupInfo_);
				break;
			case 88u:
				SouShenNPCMonsterRefinerId = _1.ReadInt32();
				break;
			case 98u:
				XiyouRelicInfo_.AddEntriesFrom(_1, _repeated_XiyouRelicInfo_codec);
				break;
			case 104u:
				FaBaoRuleId = _1.ReadInt32();
				break;
			case 112u:
				FabaoCarryId = _1.ReadInt32();
				break;
			case 120u:
				FabaoAttachEnergyId = _1.ReadInt32();
				break;
			case 130u:
				FabaoCustomized_.AddEntriesFrom(_1, _repeated_FabaoCustomized_codec);
				break;
			case 138u:
				FormationReInforceItems_.AddEntriesFrom(_1, _repeated_FormationReInforceItems_codec);
				break;
			}
		}
	}
}
