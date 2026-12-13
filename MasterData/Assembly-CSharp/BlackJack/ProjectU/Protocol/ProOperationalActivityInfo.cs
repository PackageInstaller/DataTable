using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProOperationalActivityInfo : IMessage<ProOperationalActivityInfo>, IMessage, IEquatable<ProOperationalActivityInfo>, IDeepCloneable<ProOperationalActivityInfo>
{
	private static readonly MessageParser<ProOperationalActivityInfo> _parser = new MessageParser<ProOperationalActivityInfo>(() => new ProOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int OperationalActivityBasInfoFieldNumber = 1;

	private ProOperationalActivityBasInfo OperationalActivityBasInfo_;

	public const int MissionInfoFieldNumber = 2;

	private ProMissionOperationalActivityInfo MissionInfo_;

	public const int ExchangeInfoFieldNumber = 3;

	private ProExchangeOperationalActivityInfo ExchangeInfo_;

	public const int TurntableInfoFieldNumber = 4;

	private ProTurntableOperationalActivityInfo TurntableInfo_;

	public const int ShowInfoFieldNumber = 5;

	private ProShowOperationalActivityInfo ShowInfo_;

	public const int RechargeBenefitInfoFieldNumber = 6;

	private ProRechargeBenefitOperationalActivityInfo RechargeBenefitInfo_;

	public const int ShareInfoFieldNumber = 7;

	private ProShareOperationalActivity ShareInfo_;

	public const int SpringFestivalInfoFieldNumber = 8;

	private ProSpringFestivalOperationalActivityInfo SpringFestivalInfo_;

	public const int MakeMoneyInfoFieldNumber = 9;

	private ProMakeMoneyInfo MakeMoneyInfo_;

	public const int LionDanceInfoFieldNumber = 10;

	private ProLionDanceInfo LionDanceInfo_;

	public const int BackFlowInfoFieldNumber = 13;

	private ProBackFlowOperationalActivity BackFlowInfo_;

	public const int EnchantmentScrollSelectInfoFieldNumber = 14;

	private ProEnchantmentScrollSelectActivityInfo EnchantmentScrollSelectInfo_;

	public const int ConveneInfoFieldNumber = 15;

	private ProConveneOperationalActivityInfo ConveneInfo_;

	public const int FreeTenSelectInfoFieldNumber = 16;

	private ProFreeTenSelectOperationalActivityInfo FreeTenSelectInfo_;

	public const int RechargeSignInfoFieldNumber = 17;

	private ProRechargeSignOperationalActivityInfo RechargeSignInfo_;

	public const int LinearGiftInfoFieldNumber = 18;

	private ProLinearGiftOperationalActivityInfo LinearGiftInfo_;

	public const int AccumulateSelectCardFieldNumber = 19;

	private ProAccumulateSelectCardOperationalActivityInfo AccumulateSelectCard_;

	public const int SelectWishJewelryInfoFieldNumber = 20;

	private ProSelectWishJewelryActivityInfo SelectWishJewelryInfo_;

	public const int CharacterSkinReClaimInfoFieldNumber = 21;

	private ProCharacterSkinReClaimActivityInfo CharacterSkinReClaimInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(173);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProOperationalActivityBasInfo OperationalActivityBasInfo
	{
		get
		{
			return OperationalActivityBasInfo_;
		}
		set
		{
			OperationalActivityBasInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMissionOperationalActivityInfo MissionInfo
	{
		get
		{
			return MissionInfo_;
		}
		set
		{
			MissionInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProExchangeOperationalActivityInfo ExchangeInfo
	{
		get
		{
			return ExchangeInfo_;
		}
		set
		{
			ExchangeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTurntableOperationalActivityInfo TurntableInfo
	{
		get
		{
			return TurntableInfo_;
		}
		set
		{
			TurntableInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProShowOperationalActivityInfo ShowInfo
	{
		get
		{
			return ShowInfo_;
		}
		set
		{
			ShowInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRechargeBenefitOperationalActivityInfo RechargeBenefitInfo
	{
		get
		{
			return RechargeBenefitInfo_;
		}
		set
		{
			RechargeBenefitInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProShareOperationalActivity ShareInfo
	{
		get
		{
			return ShareInfo_;
		}
		set
		{
			ShareInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSpringFestivalOperationalActivityInfo SpringFestivalInfo
	{
		get
		{
			return SpringFestivalInfo_;
		}
		set
		{
			SpringFestivalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMakeMoneyInfo MakeMoneyInfo
	{
		get
		{
			return MakeMoneyInfo_;
		}
		set
		{
			MakeMoneyInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProLionDanceInfo LionDanceInfo
	{
		get
		{
			return LionDanceInfo_;
		}
		set
		{
			LionDanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBackFlowOperationalActivity BackFlowInfo
	{
		get
		{
			return BackFlowInfo_;
		}
		set
		{
			BackFlowInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProEnchantmentScrollSelectActivityInfo EnchantmentScrollSelectInfo
	{
		get
		{
			return EnchantmentScrollSelectInfo_;
		}
		set
		{
			EnchantmentScrollSelectInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProConveneOperationalActivityInfo ConveneInfo
	{
		get
		{
			return ConveneInfo_;
		}
		set
		{
			ConveneInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFreeTenSelectOperationalActivityInfo FreeTenSelectInfo
	{
		get
		{
			return FreeTenSelectInfo_;
		}
		set
		{
			FreeTenSelectInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRechargeSignOperationalActivityInfo RechargeSignInfo
	{
		get
		{
			return RechargeSignInfo_;
		}
		set
		{
			RechargeSignInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProLinearGiftOperationalActivityInfo LinearGiftInfo
	{
		get
		{
			return LinearGiftInfo_;
		}
		set
		{
			LinearGiftInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardOperationalActivityInfo AccumulateSelectCard
	{
		get
		{
			return AccumulateSelectCard_;
		}
		set
		{
			AccumulateSelectCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSelectWishJewelryActivityInfo SelectWishJewelryInfo
	{
		get
		{
			return SelectWishJewelryInfo_;
		}
		set
		{
			SelectWishJewelryInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterSkinReClaimActivityInfo CharacterSkinReClaimInfo
	{
		get
		{
			return CharacterSkinReClaimInfo_;
		}
		set
		{
			CharacterSkinReClaimInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityInfo(ProOperationalActivityInfo _1)
		: this()
	{
		OperationalActivityBasInfo_ = ((_1.OperationalActivityBasInfo_ != null) ? _1.OperationalActivityBasInfo_.Clone() : null);
		MissionInfo_ = ((_1.MissionInfo_ != null) ? _1.MissionInfo_.Clone() : null);
		ExchangeInfo_ = ((_1.ExchangeInfo_ != null) ? _1.ExchangeInfo_.Clone() : null);
		TurntableInfo_ = ((_1.TurntableInfo_ != null) ? _1.TurntableInfo_.Clone() : null);
		ShowInfo_ = ((_1.ShowInfo_ != null) ? _1.ShowInfo_.Clone() : null);
		RechargeBenefitInfo_ = ((_1.RechargeBenefitInfo_ != null) ? _1.RechargeBenefitInfo_.Clone() : null);
		ShareInfo_ = ((_1.ShareInfo_ != null) ? _1.ShareInfo_.Clone() : null);
		SpringFestivalInfo_ = ((_1.SpringFestivalInfo_ != null) ? _1.SpringFestivalInfo_.Clone() : null);
		MakeMoneyInfo_ = ((_1.MakeMoneyInfo_ != null) ? _1.MakeMoneyInfo_.Clone() : null);
		LionDanceInfo_ = ((_1.LionDanceInfo_ != null) ? _1.LionDanceInfo_.Clone() : null);
		BackFlowInfo_ = ((_1.BackFlowInfo_ != null) ? _1.BackFlowInfo_.Clone() : null);
		EnchantmentScrollSelectInfo_ = ((_1.EnchantmentScrollSelectInfo_ != null) ? _1.EnchantmentScrollSelectInfo_.Clone() : null);
		ConveneInfo_ = ((_1.ConveneInfo_ != null) ? _1.ConveneInfo_.Clone() : null);
		FreeTenSelectInfo_ = ((_1.FreeTenSelectInfo_ != null) ? _1.FreeTenSelectInfo_.Clone() : null);
		RechargeSignInfo_ = ((_1.RechargeSignInfo_ != null) ? _1.RechargeSignInfo_.Clone() : null);
		LinearGiftInfo_ = ((_1.LinearGiftInfo_ != null) ? _1.LinearGiftInfo_.Clone() : null);
		AccumulateSelectCard_ = ((_1.AccumulateSelectCard_ != null) ? _1.AccumulateSelectCard_.Clone() : null);
		SelectWishJewelryInfo_ = ((_1.SelectWishJewelryInfo_ != null) ? _1.SelectWishJewelryInfo_.Clone() : null);
		CharacterSkinReClaimInfo_ = ((_1.CharacterSkinReClaimInfo_ != null) ? _1.CharacterSkinReClaimInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityInfo Clone()
	{
		return new ProOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(OperationalActivityBasInfo, _1.OperationalActivityBasInfo))
		{
			return false;
		}
		if (!object.Equals(MissionInfo, _1.MissionInfo))
		{
			return false;
		}
		if (!object.Equals(ExchangeInfo, _1.ExchangeInfo))
		{
			return false;
		}
		if (!object.Equals(TurntableInfo, _1.TurntableInfo))
		{
			return false;
		}
		if (!object.Equals(ShowInfo, _1.ShowInfo))
		{
			return false;
		}
		if (!object.Equals(RechargeBenefitInfo, _1.RechargeBenefitInfo))
		{
			return false;
		}
		if (!object.Equals(ShareInfo, _1.ShareInfo))
		{
			return false;
		}
		if (!object.Equals(SpringFestivalInfo, _1.SpringFestivalInfo))
		{
			return false;
		}
		if (!object.Equals(MakeMoneyInfo, _1.MakeMoneyInfo))
		{
			return false;
		}
		if (!object.Equals(LionDanceInfo, _1.LionDanceInfo))
		{
			return false;
		}
		if (!object.Equals(BackFlowInfo, _1.BackFlowInfo))
		{
			return false;
		}
		if (!object.Equals(EnchantmentScrollSelectInfo, _1.EnchantmentScrollSelectInfo))
		{
			return false;
		}
		if (!object.Equals(ConveneInfo, _1.ConveneInfo))
		{
			return false;
		}
		if (!object.Equals(FreeTenSelectInfo, _1.FreeTenSelectInfo))
		{
			return false;
		}
		if (!object.Equals(RechargeSignInfo, _1.RechargeSignInfo))
		{
			return false;
		}
		if (!object.Equals(LinearGiftInfo, _1.LinearGiftInfo))
		{
			return false;
		}
		if (!object.Equals(AccumulateSelectCard, _1.AccumulateSelectCard))
		{
			return false;
		}
		if (!object.Equals(SelectWishJewelryInfo, _1.SelectWishJewelryInfo))
		{
			return false;
		}
		if (!object.Equals(CharacterSkinReClaimInfo, _1.CharacterSkinReClaimInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OperationalActivityBasInfo_ != null)
		{
			num ^= OperationalActivityBasInfo.GetHashCode();
		}
		if (MissionInfo_ != null)
		{
			num ^= MissionInfo.GetHashCode();
		}
		if (ExchangeInfo_ != null)
		{
			num ^= ExchangeInfo.GetHashCode();
		}
		if (TurntableInfo_ != null)
		{
			num ^= TurntableInfo.GetHashCode();
		}
		if (ShowInfo_ != null)
		{
			num ^= ShowInfo.GetHashCode();
		}
		if (RechargeBenefitInfo_ != null)
		{
			num ^= RechargeBenefitInfo.GetHashCode();
		}
		if (ShareInfo_ != null)
		{
			num ^= ShareInfo.GetHashCode();
		}
		if (SpringFestivalInfo_ != null)
		{
			num ^= SpringFestivalInfo.GetHashCode();
		}
		if (MakeMoneyInfo_ != null)
		{
			num ^= MakeMoneyInfo.GetHashCode();
		}
		if (LionDanceInfo_ != null)
		{
			num ^= LionDanceInfo.GetHashCode();
		}
		if (BackFlowInfo_ != null)
		{
			num ^= BackFlowInfo.GetHashCode();
		}
		if (EnchantmentScrollSelectInfo_ != null)
		{
			num ^= EnchantmentScrollSelectInfo.GetHashCode();
		}
		if (ConveneInfo_ != null)
		{
			num ^= ConveneInfo.GetHashCode();
		}
		if (FreeTenSelectInfo_ != null)
		{
			num ^= FreeTenSelectInfo.GetHashCode();
		}
		if (RechargeSignInfo_ != null)
		{
			num ^= RechargeSignInfo.GetHashCode();
		}
		if (LinearGiftInfo_ != null)
		{
			num ^= LinearGiftInfo.GetHashCode();
		}
		if (AccumulateSelectCard_ != null)
		{
			num ^= AccumulateSelectCard.GetHashCode();
		}
		if (SelectWishJewelryInfo_ != null)
		{
			num ^= SelectWishJewelryInfo.GetHashCode();
		}
		if (CharacterSkinReClaimInfo_ != null)
		{
			num ^= CharacterSkinReClaimInfo.GetHashCode();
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
		if (OperationalActivityBasInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(OperationalActivityBasInfo);
		}
		if (MissionInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(MissionInfo);
		}
		if (ExchangeInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(ExchangeInfo);
		}
		if (TurntableInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(TurntableInfo);
		}
		if (ShowInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(ShowInfo);
		}
		if (RechargeBenefitInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(RechargeBenefitInfo);
		}
		if (ShareInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(ShareInfo);
		}
		if (SpringFestivalInfo_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(SpringFestivalInfo);
		}
		if (MakeMoneyInfo_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(MakeMoneyInfo);
		}
		if (LionDanceInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(LionDanceInfo);
		}
		if (BackFlowInfo_ != null)
		{
			_1.WriteRawTag(106);
			_1.WriteMessage(BackFlowInfo);
		}
		if (EnchantmentScrollSelectInfo_ != null)
		{
			_1.WriteRawTag(114);
			_1.WriteMessage(EnchantmentScrollSelectInfo);
		}
		if (ConveneInfo_ != null)
		{
			_1.WriteRawTag(122);
			_1.WriteMessage(ConveneInfo);
		}
		if (FreeTenSelectInfo_ != null)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteMessage(FreeTenSelectInfo);
		}
		if (RechargeSignInfo_ != null)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteMessage(RechargeSignInfo);
		}
		if (LinearGiftInfo_ != null)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteMessage(LinearGiftInfo);
		}
		if (AccumulateSelectCard_ != null)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteMessage(AccumulateSelectCard);
		}
		if (SelectWishJewelryInfo_ != null)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteMessage(SelectWishJewelryInfo);
		}
		if (CharacterSkinReClaimInfo_ != null)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteMessage(CharacterSkinReClaimInfo);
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
		if (OperationalActivityBasInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OperationalActivityBasInfo);
		}
		if (MissionInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MissionInfo);
		}
		if (ExchangeInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ExchangeInfo);
		}
		if (TurntableInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TurntableInfo);
		}
		if (ShowInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ShowInfo);
		}
		if (RechargeBenefitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RechargeBenefitInfo);
		}
		if (ShareInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ShareInfo);
		}
		if (SpringFestivalInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SpringFestivalInfo);
		}
		if (MakeMoneyInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MakeMoneyInfo);
		}
		if (LionDanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LionDanceInfo);
		}
		if (BackFlowInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BackFlowInfo);
		}
		if (EnchantmentScrollSelectInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EnchantmentScrollSelectInfo);
		}
		if (ConveneInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ConveneInfo);
		}
		if (FreeTenSelectInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FreeTenSelectInfo);
		}
		if (RechargeSignInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(RechargeSignInfo);
		}
		if (LinearGiftInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LinearGiftInfo);
		}
		if (AccumulateSelectCard_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AccumulateSelectCard);
		}
		if (SelectWishJewelryInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(SelectWishJewelryInfo);
		}
		if (CharacterSkinReClaimInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CharacterSkinReClaimInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.OperationalActivityBasInfo_ != null)
		{
			if (OperationalActivityBasInfo_ == null)
			{
				OperationalActivityBasInfo_ = new ProOperationalActivityBasInfo();
			}
			OperationalActivityBasInfo.MergeFrom(_1.OperationalActivityBasInfo);
		}
		if (_1.MissionInfo_ != null)
		{
			if (MissionInfo_ == null)
			{
				MissionInfo_ = new ProMissionOperationalActivityInfo();
			}
			MissionInfo.MergeFrom(_1.MissionInfo);
		}
		if (_1.ExchangeInfo_ != null)
		{
			if (ExchangeInfo_ == null)
			{
				ExchangeInfo_ = new ProExchangeOperationalActivityInfo();
			}
			ExchangeInfo.MergeFrom(_1.ExchangeInfo);
		}
		if (_1.TurntableInfo_ != null)
		{
			if (TurntableInfo_ == null)
			{
				TurntableInfo_ = new ProTurntableOperationalActivityInfo();
			}
			TurntableInfo.MergeFrom(_1.TurntableInfo);
		}
		if (_1.ShowInfo_ != null)
		{
			if (ShowInfo_ == null)
			{
				ShowInfo_ = new ProShowOperationalActivityInfo();
			}
			ShowInfo.MergeFrom(_1.ShowInfo);
		}
		if (_1.RechargeBenefitInfo_ != null)
		{
			if (RechargeBenefitInfo_ == null)
			{
				RechargeBenefitInfo_ = new ProRechargeBenefitOperationalActivityInfo();
			}
			RechargeBenefitInfo.MergeFrom(_1.RechargeBenefitInfo);
		}
		if (_1.ShareInfo_ != null)
		{
			if (ShareInfo_ == null)
			{
				ShareInfo_ = new ProShareOperationalActivity();
			}
			ShareInfo.MergeFrom(_1.ShareInfo);
		}
		if (_1.SpringFestivalInfo_ != null)
		{
			if (SpringFestivalInfo_ == null)
			{
				SpringFestivalInfo_ = new ProSpringFestivalOperationalActivityInfo();
			}
			SpringFestivalInfo.MergeFrom(_1.SpringFestivalInfo);
		}
		if (_1.MakeMoneyInfo_ != null)
		{
			if (MakeMoneyInfo_ == null)
			{
				MakeMoneyInfo_ = new ProMakeMoneyInfo();
			}
			MakeMoneyInfo.MergeFrom(_1.MakeMoneyInfo);
		}
		if (_1.LionDanceInfo_ != null)
		{
			if (LionDanceInfo_ == null)
			{
				LionDanceInfo_ = new ProLionDanceInfo();
			}
			LionDanceInfo.MergeFrom(_1.LionDanceInfo);
		}
		if (_1.BackFlowInfo_ != null)
		{
			if (BackFlowInfo_ == null)
			{
				BackFlowInfo_ = new ProBackFlowOperationalActivity();
			}
			BackFlowInfo.MergeFrom(_1.BackFlowInfo);
		}
		if (_1.EnchantmentScrollSelectInfo_ != null)
		{
			if (EnchantmentScrollSelectInfo_ == null)
			{
				EnchantmentScrollSelectInfo_ = new ProEnchantmentScrollSelectActivityInfo();
			}
			EnchantmentScrollSelectInfo.MergeFrom(_1.EnchantmentScrollSelectInfo);
		}
		if (_1.ConveneInfo_ != null)
		{
			if (ConveneInfo_ == null)
			{
				ConveneInfo_ = new ProConveneOperationalActivityInfo();
			}
			ConveneInfo.MergeFrom(_1.ConveneInfo);
		}
		if (_1.FreeTenSelectInfo_ != null)
		{
			if (FreeTenSelectInfo_ == null)
			{
				FreeTenSelectInfo_ = new ProFreeTenSelectOperationalActivityInfo();
			}
			FreeTenSelectInfo.MergeFrom(_1.FreeTenSelectInfo);
		}
		if (_1.RechargeSignInfo_ != null)
		{
			if (RechargeSignInfo_ == null)
			{
				RechargeSignInfo_ = new ProRechargeSignOperationalActivityInfo();
			}
			RechargeSignInfo.MergeFrom(_1.RechargeSignInfo);
		}
		if (_1.LinearGiftInfo_ != null)
		{
			if (LinearGiftInfo_ == null)
			{
				LinearGiftInfo_ = new ProLinearGiftOperationalActivityInfo();
			}
			LinearGiftInfo.MergeFrom(_1.LinearGiftInfo);
		}
		if (_1.AccumulateSelectCard_ != null)
		{
			if (AccumulateSelectCard_ == null)
			{
				AccumulateSelectCard_ = new ProAccumulateSelectCardOperationalActivityInfo();
			}
			AccumulateSelectCard.MergeFrom(_1.AccumulateSelectCard);
		}
		if (_1.SelectWishJewelryInfo_ != null)
		{
			if (SelectWishJewelryInfo_ == null)
			{
				SelectWishJewelryInfo_ = new ProSelectWishJewelryActivityInfo();
			}
			SelectWishJewelryInfo.MergeFrom(_1.SelectWishJewelryInfo);
		}
		if (_1.CharacterSkinReClaimInfo_ != null)
		{
			if (CharacterSkinReClaimInfo_ == null)
			{
				CharacterSkinReClaimInfo_ = new ProCharacterSkinReClaimActivityInfo();
			}
			CharacterSkinReClaimInfo.MergeFrom(_1.CharacterSkinReClaimInfo);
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
				if (OperationalActivityBasInfo_ == null)
				{
					OperationalActivityBasInfo_ = new ProOperationalActivityBasInfo();
				}
				_1.ReadMessage(OperationalActivityBasInfo_);
				break;
			case 18u:
				if (MissionInfo_ == null)
				{
					MissionInfo_ = new ProMissionOperationalActivityInfo();
				}
				_1.ReadMessage(MissionInfo_);
				break;
			case 26u:
				if (ExchangeInfo_ == null)
				{
					ExchangeInfo_ = new ProExchangeOperationalActivityInfo();
				}
				_1.ReadMessage(ExchangeInfo_);
				break;
			case 34u:
				if (TurntableInfo_ == null)
				{
					TurntableInfo_ = new ProTurntableOperationalActivityInfo();
				}
				_1.ReadMessage(TurntableInfo_);
				break;
			case 42u:
				if (ShowInfo_ == null)
				{
					ShowInfo_ = new ProShowOperationalActivityInfo();
				}
				_1.ReadMessage(ShowInfo_);
				break;
			case 50u:
				if (RechargeBenefitInfo_ == null)
				{
					RechargeBenefitInfo_ = new ProRechargeBenefitOperationalActivityInfo();
				}
				_1.ReadMessage(RechargeBenefitInfo_);
				break;
			case 58u:
				if (ShareInfo_ == null)
				{
					ShareInfo_ = new ProShareOperationalActivity();
				}
				_1.ReadMessage(ShareInfo_);
				break;
			case 66u:
				if (SpringFestivalInfo_ == null)
				{
					SpringFestivalInfo_ = new ProSpringFestivalOperationalActivityInfo();
				}
				_1.ReadMessage(SpringFestivalInfo_);
				break;
			case 74u:
				if (MakeMoneyInfo_ == null)
				{
					MakeMoneyInfo_ = new ProMakeMoneyInfo();
				}
				_1.ReadMessage(MakeMoneyInfo_);
				break;
			case 82u:
				if (LionDanceInfo_ == null)
				{
					LionDanceInfo_ = new ProLionDanceInfo();
				}
				_1.ReadMessage(LionDanceInfo_);
				break;
			case 106u:
				if (BackFlowInfo_ == null)
				{
					BackFlowInfo_ = new ProBackFlowOperationalActivity();
				}
				_1.ReadMessage(BackFlowInfo_);
				break;
			case 114u:
				if (EnchantmentScrollSelectInfo_ == null)
				{
					EnchantmentScrollSelectInfo_ = new ProEnchantmentScrollSelectActivityInfo();
				}
				_1.ReadMessage(EnchantmentScrollSelectInfo_);
				break;
			case 122u:
				if (ConveneInfo_ == null)
				{
					ConveneInfo_ = new ProConveneOperationalActivityInfo();
				}
				_1.ReadMessage(ConveneInfo_);
				break;
			case 130u:
				if (FreeTenSelectInfo_ == null)
				{
					FreeTenSelectInfo_ = new ProFreeTenSelectOperationalActivityInfo();
				}
				_1.ReadMessage(FreeTenSelectInfo_);
				break;
			case 138u:
				if (RechargeSignInfo_ == null)
				{
					RechargeSignInfo_ = new ProRechargeSignOperationalActivityInfo();
				}
				_1.ReadMessage(RechargeSignInfo_);
				break;
			case 146u:
				if (LinearGiftInfo_ == null)
				{
					LinearGiftInfo_ = new ProLinearGiftOperationalActivityInfo();
				}
				_1.ReadMessage(LinearGiftInfo_);
				break;
			case 154u:
				if (AccumulateSelectCard_ == null)
				{
					AccumulateSelectCard_ = new ProAccumulateSelectCardOperationalActivityInfo();
				}
				_1.ReadMessage(AccumulateSelectCard_);
				break;
			case 162u:
				if (SelectWishJewelryInfo_ == null)
				{
					SelectWishJewelryInfo_ = new ProSelectWishJewelryActivityInfo();
				}
				_1.ReadMessage(SelectWishJewelryInfo_);
				break;
			case 170u:
				if (CharacterSkinReClaimInfo_ == null)
				{
					CharacterSkinReClaimInfo_ = new ProCharacterSkinReClaimActivityInfo();
				}
				_1.ReadMessage(CharacterSkinReClaimInfo_);
				break;
			}
		}
	}
}
