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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLevelInfo(ConfigDataUnrealSeaLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		Next_ = _1.Next_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogAfterId_ = _1.DialogAfterId_;
		FirstEnergySuccess_ = _1.FirstEnergySuccess_;
		EnergySuccess_ = _1.EnergySuccess_;
		EnergyFail_ = _1.EnergyFail_;
		BattleSceneId_ = _1.BattleSceneId_;
		FirstCharExp_ = _1.FirstCharExp_;
		CharExp_ = _1.CharExp_;
		FirstPlayerExp_ = _1.FirstPlayerExp_;
		PlayerExp_ = _1.PlayerExp_;
		DropId_ = _1.DropId_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		CommonFirstRewardDropId_ = _1.CommonFirstRewardDropId_;
		LoopStage_ = _1.LoopStage_;
		ItemId_ = _1.ItemId_;
		Buff_ = _1.Buff_.Clone();
		UI_ = _1.UI_;
		CutInVideoBefId_ = _1.CutInVideoBefId_;
		CutInVideoId_ = _1.CutInVideoId_;
		ShowType_ = _1.ShowType_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLevelInfo Clone()
	{
		return new ConfigDataUnrealSeaLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (Next != _1.Next)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != _1.DialogAfterId)
		{
			return false;
		}
		if (FirstEnergySuccess != _1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != _1.EnergyFail)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (FirstCharExp != _1.FirstCharExp)
		{
			return false;
		}
		if (CharExp != _1.CharExp)
		{
			return false;
		}
		if (FirstPlayerExp != _1.FirstPlayerExp)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (CommonFirstRewardDropId != _1.CommonFirstRewardDropId)
		{
			return false;
		}
		if (LoopStage != _1.LoopStage)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (!Buff_.Equals(_1.Buff_))
		{
			return false;
		}
		if (UI != _1.UI)
		{
			return false;
		}
		if (CutInVideoBefId != _1.CutInVideoBefId)
		{
			return false;
		}
		if (CutInVideoId != _1.CutInVideoId)
		{
			return false;
		}
		if (ShowType != _1.ShowType)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (Next != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Next);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DialogAfterId);
		}
		if (FirstEnergySuccess != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(EnergyFail);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(BattleSceneId);
		}
		if (FirstCharExp != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FirstCharExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CharExp);
		}
		if (FirstPlayerExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(PlayerExp);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(DropId);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (CommonFirstRewardDropId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(CommonFirstRewardDropId);
		}
		if (LoopStage)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteBool(LoopStage);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(ItemId);
		}
		Buff_.WriteTo(_1, _repeated_Buff_codec);
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteEnum((int)UI);
		}
		if (CutInVideoBefId != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(CutInVideoBefId);
		}
		if (CutInVideoId != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(CutInVideoId);
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteEnum((int)ShowType);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(202, 1);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.Next != 0)
		{
			Next = _1.Next;
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (_1.DialogAfterId != 0)
		{
			DialogAfterId = _1.DialogAfterId;
		}
		if (_1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = _1.FirstEnergySuccess;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.EnergyFail != 0)
		{
			EnergyFail = _1.EnergyFail;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.FirstCharExp != 0)
		{
			FirstCharExp = _1.FirstCharExp;
		}
		if (_1.CharExp != 0)
		{
			CharExp = _1.CharExp;
		}
		if (_1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = _1.FirstPlayerExp;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (_1.CommonFirstRewardDropId != 0)
		{
			CommonFirstRewardDropId = _1.CommonFirstRewardDropId;
		}
		if (_1.LoopStage)
		{
			LoopStage = _1.LoopStage;
		}
		if (_1.ItemId != 0)
		{
			ItemId = _1.ItemId;
		}
		if (Buff_ == CommonFields.DefaultInts)
		{
			Buff_ = CommonFields.TempInts;
			Buff_.Add(_1.Buff_);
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
			Buff_.Add(_1.Buff_);
		}
		if (_1.UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			UI = _1.UI;
		}
		if (_1.CutInVideoBefId != 0)
		{
			CutInVideoBefId = _1.CutInVideoBefId;
		}
		if (_1.CutInVideoId != 0)
		{
			CutInVideoId = _1.CutInVideoId;
		}
		if (_1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			ShowType = _1.ShowType;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				Next = _1.ReadInt32();
				break;
			case 40u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 48u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 56u:
				FirstEnergySuccess = _1.ReadInt32();
				break;
			case 64u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 72u:
				EnergyFail = _1.ReadInt32();
				break;
			case 80u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 88u:
				FirstCharExp = _1.ReadInt32();
				break;
			case 96u:
				CharExp = _1.ReadInt32();
				break;
			case 104u:
				FirstPlayerExp = _1.ReadInt32();
				break;
			case 112u:
				PlayerExp = _1.ReadInt32();
				break;
			case 120u:
				DropId = _1.ReadInt32();
				break;
			case 128u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 136u:
				CommonFirstRewardDropId = _1.ReadInt32();
				break;
			case 144u:
				LoopStage = _1.ReadBool();
				break;
			case 152u:
				ItemId = _1.ReadInt32();
				break;
			case 160u:
			case 162u:
				if (Buff_ == CommonFields.DefaultInts)
				{
					Buff_ = CommonFields.TempInts;
					Buff_.AddEntriesFrom(_1, _repeated_Buff_codec);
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
					Buff_.AddEntriesFrom(_1, _repeated_Buff_codec);
				}
				break;
			case 168u:
				UI_ = (UnrealSeaUI)_1.ReadEnum();
				break;
			case 176u:
				CutInVideoBefId = _1.ReadInt32();
				break;
			case 184u:
				CutInVideoId = _1.ReadInt32();
				break;
			case 192u:
				ShowType_ = (UnrealSeaLevelInfotShowType)_1.ReadEnum();
				break;
			case 202u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
