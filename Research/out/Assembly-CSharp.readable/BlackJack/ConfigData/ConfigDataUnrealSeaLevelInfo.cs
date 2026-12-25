using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaLevelInfo : IMessage<ConfigDataUnrealSeaLevelInfo>, IMessage, IEquatable<ConfigDataUnrealSeaLevelInfo>, IDeepCloneable<ConfigDataUnrealSeaLevelInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaLevelInfo> _parser = new MessageParser<ConfigDataUnrealSeaLevelInfo>(() => new ConfigDataUnrealSeaLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int NextFieldNumber = 4;

	private int Next_;

	public const int DialogBeforeIdFieldNumber = 5;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 6;

	private int DialogAfterId_;

	public const int FirstEnergySuccessFieldNumber = 7;

	private int FirstEnergySuccess_;

	public const int EnergySuccessFieldNumber = 8;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 9;

	private int EnergyFail_;

	public const int BattleSceneIdFieldNumber = 10;

	private int BattleSceneId_;

	public const int FirstCharExpFieldNumber = 11;

	private int FirstCharExp_;

	public const int CharExpFieldNumber = 12;

	private int CharExp_;

	public const int FirstPlayerExpFieldNumber = 13;

	private int FirstPlayerExp_;

	public const int PlayerExpFieldNumber = 14;

	private int PlayerExp_;

	public const int DropIdFieldNumber = 15;

	private int DropId_;

	public const int FirstRewardDropIdFieldNumber = 16;

	private int FirstRewardDropId_;

	public const int CommonFirstRewardDropIdFieldNumber = 17;

	private int CommonFirstRewardDropId_;

	public const int LoopStageFieldNumber = 18;

	private bool LoopStage_;

	public const int ItemIdFieldNumber = 19;

	private int ItemId_;

	public const int BuffFieldNumber = 20;

	private static readonly FieldCodec<int> _repeated_Buff_codec = FieldCodec.ForInt32(162u);

	private RepeatedField<int> Buff_ = CommonFields.DefaultInts;

	public const int UIFieldNumber = 21;

	private UnrealSeaUI UI_;

	public const int CutInVideoBefIdFieldNumber = 22;

	private int CutInVideoBefId_;

	public const int CutInVideoIdFieldNumber = 23;

	private int CutInVideoId_;

	public const int ShowTypeFieldNumber = 24;

	private UnrealSeaLevelInfotShowType ShowType_;

	public const int DescStrKeyFieldNumber = 25;

	private string DescStrKey_ = "";

	public ConfigDataUnrealSeaLevelInfo PreLevel { get; set; }

	public ConfigDataUnrealSeaBattleSectionInfo Belong { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Next
	{
		get
		{
			return Next_;
		}
		set
		{
			Next_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstEnergySuccess
	{
		get
		{
			return FirstEnergySuccess_;
		}
		set
		{
			FirstEnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergySuccess
	{
		get
		{
			return EnergySuccess_;
		}
		set
		{
			EnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyFail
	{
		get
		{
			return EnergyFail_;
		}
		set
		{
			EnergyFail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstCharExp
	{
		get
		{
			return FirstCharExp_;
		}
		set
		{
			FirstCharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPlayerExp
	{
		get
		{
			return FirstPlayerExp_;
		}
		set
		{
			FirstPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CommonFirstRewardDropId
	{
		get
		{
			return CommonFirstRewardDropId_;
		}
		set
		{
			CommonFirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LoopStage
	{
		get
		{
			return LoopStage_;
		}
		set
		{
			LoopStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Buff => Buff_;

	[DebuggerNonUserCode]
	public UnrealSeaUI UI
	{
		get
		{
			return UI_;
		}
		set
		{
			UI_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoBefId
	{
		get
		{
			return CutInVideoBefId_;
		}
		set
		{
			CutInVideoBefId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoId
	{
		get
		{
			return CutInVideoId_;
		}
		set
		{
			CutInVideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaLevelInfotShowType ShowType
	{
		get
		{
			return ShowType_;
		}
		set
		{
			ShowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLevelInfo(ConfigDataUnrealSeaLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		Next_ = p1.Next_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		BattleSceneId_ = p1.BattleSceneId_;
		FirstCharExp_ = p1.FirstCharExp_;
		CharExp_ = p1.CharExp_;
		FirstPlayerExp_ = p1.FirstPlayerExp_;
		PlayerExp_ = p1.PlayerExp_;
		DropId_ = p1.DropId_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		CommonFirstRewardDropId_ = p1.CommonFirstRewardDropId_;
		LoopStage_ = p1.LoopStage_;
		ItemId_ = p1.ItemId_;
		Buff_ = p1.Buff_.Clone();
		UI_ = p1.UI_;
		CutInVideoBefId_ = p1.CutInVideoBefId_;
		CutInVideoId_ = p1.CutInVideoId_;
		ShowType_ = p1.ShowType_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLevelInfo Clone()
	{
		return new ConfigDataUnrealSeaLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (Next != p1.Next)
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (FirstEnergySuccess != p1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != p1.EnergyFail)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (FirstCharExp != p1.FirstCharExp)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (FirstPlayerExp != p1.FirstPlayerExp)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (CommonFirstRewardDropId != p1.CommonFirstRewardDropId)
		{
			return false;
		}
		if (LoopStage != p1.LoopStage)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (!Buff_.Equals(p1.Buff_))
		{
			return false;
		}
		if (UI != p1.UI)
		{
			return false;
		}
		if (CutInVideoBefId != p1.CutInVideoBefId)
		{
			return false;
		}
		if (CutInVideoId != p1.CutInVideoId)
		{
			return false;
		}
		if (ShowType != p1.ShowType)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Next != 0)
		{
			num ^= Next.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (FirstEnergySuccess != 0)
		{
			num ^= FirstEnergySuccess.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (EnergyFail != 0)
		{
			num ^= EnergyFail.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (FirstCharExp != 0)
		{
			num ^= FirstCharExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (FirstPlayerExp != 0)
		{
			num ^= FirstPlayerExp.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		if (CommonFirstRewardDropId != 0)
		{
			num ^= CommonFirstRewardDropId.GetHashCode();
		}
		if (LoopStage)
		{
			num ^= LoopStage.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		num ^= Buff_.GetHashCode();
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			num ^= UI.GetHashCode();
		}
		if (CutInVideoBefId != 0)
		{
			num ^= CutInVideoBefId.GetHashCode();
		}
		if (CutInVideoId != 0)
		{
			num ^= CutInVideoId.GetHashCode();
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			num ^= ShowType.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (Next != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Next);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DialogAfterId);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(EnergyFail);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(BattleSceneId);
		}
		if (FirstCharExp != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FirstCharExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CharExp);
		}
		if (FirstPlayerExp != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(PlayerExp);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(DropId);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(FirstRewardDropId);
		}
		if (CommonFirstRewardDropId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(CommonFirstRewardDropId);
		}
		if (LoopStage)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteBool(LoopStage);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(ItemId);
		}
		Buff_.WriteTo(p1, _repeated_Buff_codec);
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteEnum((int)UI);
		}
		if (CutInVideoBefId != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(CutInVideoBefId);
		}
		if (CutInVideoId != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(CutInVideoId);
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteEnum((int)ShowType);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(202, 1);
			p1.WriteString(DescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Next != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Next);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (FirstEnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyFail);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (FirstCharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (FirstPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (FirstRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (CommonFirstRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CommonFirstRewardDropId);
		}
		if (LoopStage)
		{
			num += 3;
		}
		if (ItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		num += Buff_.CalculateSize(_repeated_Buff_codec);
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)UI);
		}
		if (CutInVideoBefId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CutInVideoBefId);
		}
		if (CutInVideoId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CutInVideoId);
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ShowType);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.Next != 0)
		{
			Next = p1.Next;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = p1.FirstEnergySuccess;
		}
		if (p1.EnergySuccess != 0)
		{
			EnergySuccess = p1.EnergySuccess;
		}
		if (p1.EnergyFail != 0)
		{
			EnergyFail = p1.EnergyFail;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.FirstCharExp != 0)
		{
			FirstCharExp = p1.FirstCharExp;
		}
		if (p1.CharExp != 0)
		{
			CharExp = p1.CharExp;
		}
		if (p1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = p1.FirstPlayerExp;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (p1.CommonFirstRewardDropId != 0)
		{
			CommonFirstRewardDropId = p1.CommonFirstRewardDropId;
		}
		if (p1.LoopStage)
		{
			LoopStage = p1.LoopStage;
		}
		if (p1.ItemId != 0)
		{
			ItemId = p1.ItemId;
		}
		if (Buff_ == CommonFields.DefaultInts)
		{
			Buff_ = CommonFields.TempInts;
			Buff_.Add(p1.Buff_);
			if (Buff_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Buff_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Buff_.Add(p1.Buff_);
		}
		if (p1.UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			UI = p1.UI;
		}
		if (p1.CutInVideoBefId != 0)
		{
			CutInVideoBefId = p1.CutInVideoBefId;
		}
		if (p1.CutInVideoId != 0)
		{
			CutInVideoId = p1.CutInVideoId;
		}
		if (p1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			ShowType = p1.ShowType;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				Next = p1.ReadInt32();
				break;
			case 40u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 48u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 56u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 64u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 72u:
				EnergyFail = p1.ReadInt32();
				break;
			case 80u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 88u:
				FirstCharExp = p1.ReadInt32();
				break;
			case 96u:
				CharExp = p1.ReadInt32();
				break;
			case 104u:
				FirstPlayerExp = p1.ReadInt32();
				break;
			case 112u:
				PlayerExp = p1.ReadInt32();
				break;
			case 120u:
				DropId = p1.ReadInt32();
				break;
			case 128u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 136u:
				CommonFirstRewardDropId = p1.ReadInt32();
				break;
			case 144u:
				LoopStage = p1.ReadBool();
				break;
			case 152u:
				ItemId = p1.ReadInt32();
				break;
			case 160u:
			case 162u:
				if (Buff_ == CommonFields.DefaultInts)
				{
					Buff_ = CommonFields.TempInts;
					Buff_.AddEntriesFrom(p1, _repeated_Buff_codec);
					if (Buff_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Buff_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Buff_.AddEntriesFrom(p1, _repeated_Buff_codec);
				}
				break;
			case 168u:
				UI_ = (UnrealSeaUI)p1.ReadEnum();
				break;
			case 176u:
				CutInVideoBefId = p1.ReadInt32();
				break;
			case 184u:
				CutInVideoId = p1.ReadInt32();
				break;
			case 192u:
				ShowType_ = (UnrealSeaLevelInfotShowType)p1.ReadEnum();
				break;
			case 202u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
