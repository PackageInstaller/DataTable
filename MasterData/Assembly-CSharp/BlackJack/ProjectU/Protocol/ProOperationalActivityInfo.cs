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
	public ProOperationalActivityInfo(ProOperationalActivityInfo p1)
		: this()
	{
		OperationalActivityBasInfo_ = ((p1.OperationalActivityBasInfo_ != null) ? p1.OperationalActivityBasInfo_.Clone() : null);
		MissionInfo_ = ((p1.MissionInfo_ != null) ? p1.MissionInfo_.Clone() : null);
		ExchangeInfo_ = ((p1.ExchangeInfo_ != null) ? p1.ExchangeInfo_.Clone() : null);
		TurntableInfo_ = ((p1.TurntableInfo_ != null) ? p1.TurntableInfo_.Clone() : null);
		ShowInfo_ = ((p1.ShowInfo_ != null) ? p1.ShowInfo_.Clone() : null);
		RechargeBenefitInfo_ = ((p1.RechargeBenefitInfo_ != null) ? p1.RechargeBenefitInfo_.Clone() : null);
		ShareInfo_ = ((p1.ShareInfo_ != null) ? p1.ShareInfo_.Clone() : null);
		SpringFestivalInfo_ = ((p1.SpringFestivalInfo_ != null) ? p1.SpringFestivalInfo_.Clone() : null);
		MakeMoneyInfo_ = ((p1.MakeMoneyInfo_ != null) ? p1.MakeMoneyInfo_.Clone() : null);
		LionDanceInfo_ = ((p1.LionDanceInfo_ != null) ? p1.LionDanceInfo_.Clone() : null);
		BackFlowInfo_ = ((p1.BackFlowInfo_ != null) ? p1.BackFlowInfo_.Clone() : null);
		EnchantmentScrollSelectInfo_ = ((p1.EnchantmentScrollSelectInfo_ != null) ? p1.EnchantmentScrollSelectInfo_.Clone() : null);
		ConveneInfo_ = ((p1.ConveneInfo_ != null) ? p1.ConveneInfo_.Clone() : null);
		FreeTenSelectInfo_ = ((p1.FreeTenSelectInfo_ != null) ? p1.FreeTenSelectInfo_.Clone() : null);
		RechargeSignInfo_ = ((p1.RechargeSignInfo_ != null) ? p1.RechargeSignInfo_.Clone() : null);
		LinearGiftInfo_ = ((p1.LinearGiftInfo_ != null) ? p1.LinearGiftInfo_.Clone() : null);
		AccumulateSelectCard_ = ((p1.AccumulateSelectCard_ != null) ? p1.AccumulateSelectCard_.Clone() : null);
		SelectWishJewelryInfo_ = ((p1.SelectWishJewelryInfo_ != null) ? p1.SelectWishJewelryInfo_.Clone() : null);
		CharacterSkinReClaimInfo_ = ((p1.CharacterSkinReClaimInfo_ != null) ? p1.CharacterSkinReClaimInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityInfo Clone()
	{
		return new ProOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(OperationalActivityBasInfo, p1.OperationalActivityBasInfo))
		{
			return false;
		}
		if (!object.Equals(MissionInfo, p1.MissionInfo))
		{
			return false;
		}
		if (!object.Equals(ExchangeInfo, p1.ExchangeInfo))
		{
			return false;
		}
		if (!object.Equals(TurntableInfo, p1.TurntableInfo))
		{
			return false;
		}
		if (!object.Equals(ShowInfo, p1.ShowInfo))
		{
			return false;
		}
		if (!object.Equals(RechargeBenefitInfo, p1.RechargeBenefitInfo))
		{
			return false;
		}
		if (!object.Equals(ShareInfo, p1.ShareInfo))
		{
			return false;
		}
		if (!object.Equals(SpringFestivalInfo, p1.SpringFestivalInfo))
		{
			return false;
		}
		if (!object.Equals(MakeMoneyInfo, p1.MakeMoneyInfo))
		{
			return false;
		}
		if (!object.Equals(LionDanceInfo, p1.LionDanceInfo))
		{
			return false;
		}
		if (!object.Equals(BackFlowInfo, p1.BackFlowInfo))
		{
			return false;
		}
		if (!object.Equals(EnchantmentScrollSelectInfo, p1.EnchantmentScrollSelectInfo))
		{
			return false;
		}
		if (!object.Equals(ConveneInfo, p1.ConveneInfo))
		{
			return false;
		}
		if (!object.Equals(FreeTenSelectInfo, p1.FreeTenSelectInfo))
		{
			return false;
		}
		if (!object.Equals(RechargeSignInfo, p1.RechargeSignInfo))
		{
			return false;
		}
		if (!object.Equals(LinearGiftInfo, p1.LinearGiftInfo))
		{
			return false;
		}
		if (!object.Equals(AccumulateSelectCard, p1.AccumulateSelectCard))
		{
			return false;
		}
		if (!object.Equals(SelectWishJewelryInfo, p1.SelectWishJewelryInfo))
		{
			return false;
		}
		if (!object.Equals(CharacterSkinReClaimInfo, p1.CharacterSkinReClaimInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (OperationalActivityBasInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(OperationalActivityBasInfo);
		}
		if (MissionInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(MissionInfo);
		}
		if (ExchangeInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(ExchangeInfo);
		}
		if (TurntableInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(TurntableInfo);
		}
		if (ShowInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(ShowInfo);
		}
		if (RechargeBenefitInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(RechargeBenefitInfo);
		}
		if (ShareInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(ShareInfo);
		}
		if (SpringFestivalInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(SpringFestivalInfo);
		}
		if (MakeMoneyInfo_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(MakeMoneyInfo);
		}
		if (LionDanceInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(LionDanceInfo);
		}
		if (BackFlowInfo_ != null)
		{
			p1.WriteRawTag(106);
			p1.WriteMessage(BackFlowInfo);
		}
		if (EnchantmentScrollSelectInfo_ != null)
		{
			p1.WriteRawTag(114);
			p1.WriteMessage(EnchantmentScrollSelectInfo);
		}
		if (ConveneInfo_ != null)
		{
			p1.WriteRawTag(122);
			p1.WriteMessage(ConveneInfo);
		}
		if (FreeTenSelectInfo_ != null)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteMessage(FreeTenSelectInfo);
		}
		if (RechargeSignInfo_ != null)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteMessage(RechargeSignInfo);
		}
		if (LinearGiftInfo_ != null)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteMessage(LinearGiftInfo);
		}
		if (AccumulateSelectCard_ != null)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteMessage(AccumulateSelectCard);
		}
		if (SelectWishJewelryInfo_ != null)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteMessage(SelectWishJewelryInfo);
		}
		if (CharacterSkinReClaimInfo_ != null)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteMessage(CharacterSkinReClaimInfo);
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
	public void MergeFrom(ProOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.OperationalActivityBasInfo_ != null)
		{
			if (OperationalActivityBasInfo_ == null)
			{
				OperationalActivityBasInfo_ = new ProOperationalActivityBasInfo();
			}
			OperationalActivityBasInfo.MergeFrom(p1.OperationalActivityBasInfo);
		}
		if (p1.MissionInfo_ != null)
		{
			if (MissionInfo_ == null)
			{
				MissionInfo_ = new ProMissionOperationalActivityInfo();
			}
			MissionInfo.MergeFrom(p1.MissionInfo);
		}
		if (p1.ExchangeInfo_ != null)
		{
			if (ExchangeInfo_ == null)
			{
				ExchangeInfo_ = new ProExchangeOperationalActivityInfo();
			}
			ExchangeInfo.MergeFrom(p1.ExchangeInfo);
		}
		if (p1.TurntableInfo_ != null)
		{
			if (TurntableInfo_ == null)
			{
				TurntableInfo_ = new ProTurntableOperationalActivityInfo();
			}
			TurntableInfo.MergeFrom(p1.TurntableInfo);
		}
		if (p1.ShowInfo_ != null)
		{
			if (ShowInfo_ == null)
			{
				ShowInfo_ = new ProShowOperationalActivityInfo();
			}
			ShowInfo.MergeFrom(p1.ShowInfo);
		}
		if (p1.RechargeBenefitInfo_ != null)
		{
			if (RechargeBenefitInfo_ == null)
			{
				RechargeBenefitInfo_ = new ProRechargeBenefitOperationalActivityInfo();
			}
			RechargeBenefitInfo.MergeFrom(p1.RechargeBenefitInfo);
		}
		if (p1.ShareInfo_ != null)
		{
			if (ShareInfo_ == null)
			{
				ShareInfo_ = new ProShareOperationalActivity();
			}
			ShareInfo.MergeFrom(p1.ShareInfo);
		}
		if (p1.SpringFestivalInfo_ != null)
		{
			if (SpringFestivalInfo_ == null)
			{
				SpringFestivalInfo_ = new ProSpringFestivalOperationalActivityInfo();
			}
			SpringFestivalInfo.MergeFrom(p1.SpringFestivalInfo);
		}
		if (p1.MakeMoneyInfo_ != null)
		{
			if (MakeMoneyInfo_ == null)
			{
				MakeMoneyInfo_ = new ProMakeMoneyInfo();
			}
			MakeMoneyInfo.MergeFrom(p1.MakeMoneyInfo);
		}
		if (p1.LionDanceInfo_ != null)
		{
			if (LionDanceInfo_ == null)
			{
				LionDanceInfo_ = new ProLionDanceInfo();
			}
			LionDanceInfo.MergeFrom(p1.LionDanceInfo);
		}
		if (p1.BackFlowInfo_ != null)
		{
			if (BackFlowInfo_ == null)
			{
				BackFlowInfo_ = new ProBackFlowOperationalActivity();
			}
			BackFlowInfo.MergeFrom(p1.BackFlowInfo);
		}
		if (p1.EnchantmentScrollSelectInfo_ != null)
		{
			if (EnchantmentScrollSelectInfo_ == null)
			{
				EnchantmentScrollSelectInfo_ = new ProEnchantmentScrollSelectActivityInfo();
			}
			EnchantmentScrollSelectInfo.MergeFrom(p1.EnchantmentScrollSelectInfo);
		}
		if (p1.ConveneInfo_ != null)
		{
			if (ConveneInfo_ == null)
			{
				ConveneInfo_ = new ProConveneOperationalActivityInfo();
			}
			ConveneInfo.MergeFrom(p1.ConveneInfo);
		}
		if (p1.FreeTenSelectInfo_ != null)
		{
			if (FreeTenSelectInfo_ == null)
			{
				FreeTenSelectInfo_ = new ProFreeTenSelectOperationalActivityInfo();
			}
			FreeTenSelectInfo.MergeFrom(p1.FreeTenSelectInfo);
		}
		if (p1.RechargeSignInfo_ != null)
		{
			if (RechargeSignInfo_ == null)
			{
				RechargeSignInfo_ = new ProRechargeSignOperationalActivityInfo();
			}
			RechargeSignInfo.MergeFrom(p1.RechargeSignInfo);
		}
		if (p1.LinearGiftInfo_ != null)
		{
			if (LinearGiftInfo_ == null)
			{
				LinearGiftInfo_ = new ProLinearGiftOperationalActivityInfo();
			}
			LinearGiftInfo.MergeFrom(p1.LinearGiftInfo);
		}
		if (p1.AccumulateSelectCard_ != null)
		{
			if (AccumulateSelectCard_ == null)
			{
				AccumulateSelectCard_ = new ProAccumulateSelectCardOperationalActivityInfo();
			}
			AccumulateSelectCard.MergeFrom(p1.AccumulateSelectCard);
		}
		if (p1.SelectWishJewelryInfo_ != null)
		{
			if (SelectWishJewelryInfo_ == null)
			{
				SelectWishJewelryInfo_ = new ProSelectWishJewelryActivityInfo();
			}
			SelectWishJewelryInfo.MergeFrom(p1.SelectWishJewelryInfo);
		}
		if (p1.CharacterSkinReClaimInfo_ != null)
		{
			if (CharacterSkinReClaimInfo_ == null)
			{
				CharacterSkinReClaimInfo_ = new ProCharacterSkinReClaimActivityInfo();
			}
			CharacterSkinReClaimInfo.MergeFrom(p1.CharacterSkinReClaimInfo);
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
				if (OperationalActivityBasInfo_ == null)
				{
					OperationalActivityBasInfo_ = new ProOperationalActivityBasInfo();
				}
				p1.ReadMessage(OperationalActivityBasInfo_);
				break;
			case 18u:
				if (MissionInfo_ == null)
				{
					MissionInfo_ = new ProMissionOperationalActivityInfo();
				}
				p1.ReadMessage(MissionInfo_);
				break;
			case 26u:
				if (ExchangeInfo_ == null)
				{
					ExchangeInfo_ = new ProExchangeOperationalActivityInfo();
				}
				p1.ReadMessage(ExchangeInfo_);
				break;
			case 34u:
				if (TurntableInfo_ == null)
				{
					TurntableInfo_ = new ProTurntableOperationalActivityInfo();
				}
				p1.ReadMessage(TurntableInfo_);
				break;
			case 42u:
				if (ShowInfo_ == null)
				{
					ShowInfo_ = new ProShowOperationalActivityInfo();
				}
				p1.ReadMessage(ShowInfo_);
				break;
			case 50u:
				if (RechargeBenefitInfo_ == null)
				{
					RechargeBenefitInfo_ = new ProRechargeBenefitOperationalActivityInfo();
				}
				p1.ReadMessage(RechargeBenefitInfo_);
				break;
			case 58u:
				if (ShareInfo_ == null)
				{
					ShareInfo_ = new ProShareOperationalActivity();
				}
				p1.ReadMessage(ShareInfo_);
				break;
			case 66u:
				if (SpringFestivalInfo_ == null)
				{
					SpringFestivalInfo_ = new ProSpringFestivalOperationalActivityInfo();
				}
				p1.ReadMessage(SpringFestivalInfo_);
				break;
			case 74u:
				if (MakeMoneyInfo_ == null)
				{
					MakeMoneyInfo_ = new ProMakeMoneyInfo();
				}
				p1.ReadMessage(MakeMoneyInfo_);
				break;
			case 82u:
				if (LionDanceInfo_ == null)
				{
					LionDanceInfo_ = new ProLionDanceInfo();
				}
				p1.ReadMessage(LionDanceInfo_);
				break;
			case 106u:
				if (BackFlowInfo_ == null)
				{
					BackFlowInfo_ = new ProBackFlowOperationalActivity();
				}
				p1.ReadMessage(BackFlowInfo_);
				break;
			case 114u:
				if (EnchantmentScrollSelectInfo_ == null)
				{
					EnchantmentScrollSelectInfo_ = new ProEnchantmentScrollSelectActivityInfo();
				}
				p1.ReadMessage(EnchantmentScrollSelectInfo_);
				break;
			case 122u:
				if (ConveneInfo_ == null)
				{
					ConveneInfo_ = new ProConveneOperationalActivityInfo();
				}
				p1.ReadMessage(ConveneInfo_);
				break;
			case 130u:
				if (FreeTenSelectInfo_ == null)
				{
					FreeTenSelectInfo_ = new ProFreeTenSelectOperationalActivityInfo();
				}
				p1.ReadMessage(FreeTenSelectInfo_);
				break;
			case 138u:
				if (RechargeSignInfo_ == null)
				{
					RechargeSignInfo_ = new ProRechargeSignOperationalActivityInfo();
				}
				p1.ReadMessage(RechargeSignInfo_);
				break;
			case 146u:
				if (LinearGiftInfo_ == null)
				{
					LinearGiftInfo_ = new ProLinearGiftOperationalActivityInfo();
				}
				p1.ReadMessage(LinearGiftInfo_);
				break;
			case 154u:
				if (AccumulateSelectCard_ == null)
				{
					AccumulateSelectCard_ = new ProAccumulateSelectCardOperationalActivityInfo();
				}
				p1.ReadMessage(AccumulateSelectCard_);
				break;
			case 162u:
				if (SelectWishJewelryInfo_ == null)
				{
					SelectWishJewelryInfo_ = new ProSelectWishJewelryActivityInfo();
				}
				p1.ReadMessage(SelectWishJewelryInfo_);
				break;
			case 170u:
				if (CharacterSkinReClaimInfo_ == null)
				{
					CharacterSkinReClaimInfo_ = new ProCharacterSkinReClaimActivityInfo();
				}
				p1.ReadMessage(CharacterSkinReClaimInfo_);
				break;
			}
		}
	}
}
