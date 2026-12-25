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
	public ProPlayerTeamBattleFormationInfo(ProPlayerTeamBattleFormationInfo p1)
		: this()
	{
		PlayerCtxKey_ = p1.PlayerCtxKey_;
		FormationItems_ = p1.FormationItems_.Clone();
		BattleCamp_ = p1.BattleCamp_;
		ControllerId_ = p1.ControllerId_;
		PlayerInfo_ = ((p1.PlayerInfo_ != null) ? p1.PlayerInfo_.Clone() : null);
		IsRealPlayer_ = p1.IsRealPlayer_;
		InitBattleAssist_ = p1.InitBattleAssist_;
		FormationFaBaoItems_ = p1.FormationFaBaoItems_.Clone();
		HuanShouItem_ = ((p1.HuanShouItem_ != null) ? p1.HuanShouItem_.Clone() : null);
		CardGroupInfo_ = ((p1.CardGroupInfo_ != null) ? p1.CardGroupInfo_.Clone() : null);
		SouShenNPCMonsterRefinerId_ = p1.SouShenNPCMonsterRefinerId_;
		XiyouRelicInfo_ = p1.XiyouRelicInfo_.Clone();
		FaBaoRuleId_ = p1.FaBaoRuleId_;
		FabaoCarryId_ = p1.FabaoCarryId_;
		FabaoAttachEnergyId_ = p1.FabaoAttachEnergyId_;
		FabaoCustomized_ = p1.FabaoCustomized_.Clone();
		FormationReInforceItems_ = p1.FormationReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationInfo Clone()
	{
		return new ProPlayerTeamBattleFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerTeamBattleFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PlayerCtxKey != p1.PlayerCtxKey)
		{
			return false;
		}
		if (!FormationItems_.Equals(p1.FormationItems_))
		{
			return false;
		}
		if (BattleCamp != p1.BattleCamp)
		{
			return false;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (!object.Equals(PlayerInfo, p1.PlayerInfo))
		{
			return false;
		}
		if (IsRealPlayer != p1.IsRealPlayer)
		{
			return false;
		}
		if (InitBattleAssist != p1.InitBattleAssist)
		{
			return false;
		}
		if (!FormationFaBaoItems_.Equals(p1.FormationFaBaoItems_))
		{
			return false;
		}
		if (!object.Equals(HuanShouItem, p1.HuanShouItem))
		{
			return false;
		}
		if (!object.Equals(CardGroupInfo, p1.CardGroupInfo))
		{
			return false;
		}
		if (SouShenNPCMonsterRefinerId != p1.SouShenNPCMonsterRefinerId)
		{
			return false;
		}
		if (!XiyouRelicInfo_.Equals(p1.XiyouRelicInfo_))
		{
			return false;
		}
		if (FaBaoRuleId != p1.FaBaoRuleId)
		{
			return false;
		}
		if (FabaoCarryId != p1.FabaoCarryId)
		{
			return false;
		}
		if (FabaoAttachEnergyId != p1.FabaoAttachEnergyId)
		{
			return false;
		}
		if (!FabaoCustomized_.Equals(p1.FabaoCustomized_))
		{
			return false;
		}
		if (!FormationReInforceItems_.Equals(p1.FormationReInforceItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (PlayerCtxKey.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(PlayerCtxKey);
		}
		FormationItems_.WriteTo(p1, _repeated_FormationItems_codec);
		if (BattleCamp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleCamp);
		}
		if (ControllerId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ControllerId);
		}
		if (PlayerInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(PlayerInfo);
		}
		if (IsRealPlayer)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsRealPlayer);
		}
		if (InitBattleAssist != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(InitBattleAssist);
		}
		FormationFaBaoItems_.WriteTo(p1, _repeated_FormationFaBaoItems_codec);
		if (HuanShouItem_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(HuanShouItem);
		}
		if (CardGroupInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(CardGroupInfo);
		}
		if (SouShenNPCMonsterRefinerId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SouShenNPCMonsterRefinerId);
		}
		XiyouRelicInfo_.WriteTo(p1, _repeated_XiyouRelicInfo_codec);
		if (FaBaoRuleId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(FaBaoRuleId);
		}
		if (FabaoCarryId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(FabaoCarryId);
		}
		if (FabaoAttachEnergyId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(FabaoAttachEnergyId);
		}
		FabaoCustomized_.WriteTo(p1, _repeated_FabaoCustomized_codec);
		FormationReInforceItems_.WriteTo(p1, _repeated_FormationReInforceItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPlayerTeamBattleFormationInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.PlayerCtxKey.Length != 0)
		{
			PlayerCtxKey = p1.PlayerCtxKey;
		}
		FormationItems_.Add(p1.FormationItems_);
		if (p1.BattleCamp != 0)
		{
			BattleCamp = p1.BattleCamp;
		}
		if (p1.ControllerId != 0)
		{
			ControllerId = p1.ControllerId;
		}
		if (p1.PlayerInfo_ != null)
		{
			if (PlayerInfo_ == null)
			{
				PlayerInfo_ = new ProFormationPlayerInfo();
			}
			PlayerInfo.MergeFrom(p1.PlayerInfo);
		}
		if (p1.IsRealPlayer)
		{
			IsRealPlayer = p1.IsRealPlayer;
		}
		if (p1.InitBattleAssist != 0)
		{
			InitBattleAssist = p1.InitBattleAssist;
		}
		FormationFaBaoItems_.Add(p1.FormationFaBaoItems_);
		if (p1.HuanShouItem_ != null)
		{
			if (HuanShouItem_ == null)
			{
				HuanShouItem_ = new ProPlayerTeamBattleFormationHuanShouItem();
			}
			HuanShouItem.MergeFrom(p1.HuanShouItem);
		}
		if (p1.CardGroupInfo_ != null)
		{
			if (CardGroupInfo_ == null)
			{
				CardGroupInfo_ = new ProSouShenCardGroupInfo();
			}
			CardGroupInfo.MergeFrom(p1.CardGroupInfo);
		}
		if (p1.SouShenNPCMonsterRefinerId != 0)
		{
			SouShenNPCMonsterRefinerId = p1.SouShenNPCMonsterRefinerId;
		}
		XiyouRelicInfo_.Add(p1.XiyouRelicInfo_);
		if (p1.FaBaoRuleId != 0)
		{
			FaBaoRuleId = p1.FaBaoRuleId;
		}
		if (p1.FabaoCarryId != 0)
		{
			FabaoCarryId = p1.FabaoCarryId;
		}
		if (p1.FabaoAttachEnergyId != 0)
		{
			FabaoAttachEnergyId = p1.FabaoAttachEnergyId;
		}
		FabaoCustomized_.Add(p1.FabaoCustomized_);
		FormationReInforceItems_.Add(p1.FormationReInforceItems_);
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
				PlayerCtxKey = p1.ReadString();
				break;
			case 18u:
				FormationItems_.AddEntriesFrom(p1, _repeated_FormationItems_codec);
				break;
			case 24u:
				BattleCamp = p1.ReadInt32();
				break;
			case 32u:
				ControllerId = p1.ReadInt32();
				break;
			case 42u:
				if (PlayerInfo_ == null)
				{
					PlayerInfo_ = new ProFormationPlayerInfo();
				}
				p1.ReadMessage(PlayerInfo_);
				break;
			case 48u:
				IsRealPlayer = p1.ReadBool();
				break;
			case 56u:
				InitBattleAssist = p1.ReadInt32();
				break;
			case 66u:
				FormationFaBaoItems_.AddEntriesFrom(p1, _repeated_FormationFaBaoItems_codec);
				break;
			case 74u:
				if (HuanShouItem_ == null)
				{
					HuanShouItem_ = new ProPlayerTeamBattleFormationHuanShouItem();
				}
				p1.ReadMessage(HuanShouItem_);
				break;
			case 82u:
				if (CardGroupInfo_ == null)
				{
					CardGroupInfo_ = new ProSouShenCardGroupInfo();
				}
				p1.ReadMessage(CardGroupInfo_);
				break;
			case 88u:
				SouShenNPCMonsterRefinerId = p1.ReadInt32();
				break;
			case 98u:
				XiyouRelicInfo_.AddEntriesFrom(p1, _repeated_XiyouRelicInfo_codec);
				break;
			case 104u:
				FaBaoRuleId = p1.ReadInt32();
				break;
			case 112u:
				FabaoCarryId = p1.ReadInt32();
				break;
			case 120u:
				FabaoAttachEnergyId = p1.ReadInt32();
				break;
			case 130u:
				FabaoCustomized_.AddEntriesFrom(p1, _repeated_FabaoCustomized_codec);
				break;
			case 138u:
				FormationReInforceItems_.AddEntriesFrom(p1, _repeated_FormationReInforceItems_codec);
				break;
			}
		}
	}
}
