using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameChampionRedisInfo : IMessage<ProBotGameChampionRedisInfo>, IMessage, IEquatable<ProBotGameChampionRedisInfo>, IDeepCloneable<ProBotGameChampionRedisInfo>
{
	private static readonly MessageParser<ProBotGameChampionRedisInfo> _parser = new MessageParser<ProBotGameChampionRedisInfo>(() => new ProBotGameChampionRedisInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int HeadIconFieldNumber = 3;

	private long HeadIcon_;

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int UserIdFieldNumber = 5;

	private string UserId_ = "";

	public const int NameFieldNumber = 6;

	private string Name_ = "";

	public const int EquipTitleIdFieldNumber = 7;

	private int EquipTitleId_;

	public const int FormationPosInfosFieldNumber = 8;

	private static readonly FieldCodec<ProCharSimplestInfo> _repeated_FormationPosInfos_codec = FieldCodec.ForMessage(66u, ProCharSimplestInfo.Parser);

	private readonly RepeatedField<ProCharSimplestInfo> FormationPosInfos_ = new RepeatedField<ProCharSimplestInfo>();

	public const int JoinModeInfosFieldNumber = 9;

	private static readonly FieldCodec<ProBotGameJoinModeInfo> _repeated_JoinModeInfos_codec = FieldCodec.ForMessage(74u, ProBotGameJoinModeInfo.Parser);

	private readonly RepeatedField<ProBotGameJoinModeInfo> JoinModeInfos_ = new RepeatedField<ProBotGameJoinModeInfo>();

	public const int BattleDisplayInfoFieldNumber = 10;

	private ProBotGameBattleDisplayInfo BattleDisplayInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameChampionRedisInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(49);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EquipTitleId
	{
		get
		{
			return EquipTitleId_;
		}
		set
		{
			EquipTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimplestInfo> FormationPosInfos => FormationPosInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBotGameJoinModeInfo> JoinModeInfos => JoinModeInfos_;

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayInfo BattleDisplayInfo
	{
		get
		{
			return BattleDisplayInfo_;
		}
		set
		{
			BattleDisplayInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameChampionRedisInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameChampionRedisInfo(ProBotGameChampionRedisInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		Level_ = _1.Level_;
		HeadIcon_ = _1.HeadIcon_;
		Score_ = _1.Score_;
		UserId_ = _1.UserId_;
		Name_ = _1.Name_;
		EquipTitleId_ = _1.EquipTitleId_;
		FormationPosInfos_ = _1.FormationPosInfos_.Clone();
		JoinModeInfos_ = _1.JoinModeInfos_.Clone();
		BattleDisplayInfo_ = ((_1.BattleDisplayInfo_ != null) ? _1.BattleDisplayInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameChampionRedisInfo Clone()
	{
		return new ProBotGameChampionRedisInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameChampionRedisInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameChampionRedisInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (EquipTitleId != _1.EquipTitleId)
		{
			return false;
		}
		if (!FormationPosInfos_.Equals(_1.FormationPosInfos_))
		{
			return false;
		}
		if (!JoinModeInfos_.Equals(_1.JoinModeInfos_))
		{
			return false;
		}
		if (!object.Equals(BattleDisplayInfo, _1.BattleDisplayInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
		}
		num ^= FormationPosInfos_.GetHashCode();
		num ^= JoinModeInfos_.GetHashCode();
		if (BattleDisplayInfo_ != null)
		{
			num ^= BattleDisplayInfo.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(HeadIcon);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Score);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Name);
		}
		if (EquipTitleId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EquipTitleId);
		}
		FormationPosInfos_.WriteTo(_1, _repeated_FormationPosInfos_codec);
		JoinModeInfos_.WriteTo(_1, _repeated_JoinModeInfos_codec);
		if (BattleDisplayInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(BattleDisplayInfo);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (EquipTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		num += FormationPosInfos_.CalculateSize(_repeated_FormationPosInfos_codec);
		num += JoinModeInfos_.CalculateSize(_repeated_JoinModeInfos_codec);
		if (BattleDisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleDisplayInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameChampionRedisInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.HeadIcon != 0L)
		{
			HeadIcon = _1.HeadIcon;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.EquipTitleId != 0)
		{
			EquipTitleId = _1.EquipTitleId;
		}
		FormationPosInfos_.Add(_1.FormationPosInfos_);
		JoinModeInfos_.Add(_1.JoinModeInfos_);
		if (_1.BattleDisplayInfo_ != null)
		{
			if (BattleDisplayInfo_ == null)
			{
				BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
			}
			BattleDisplayInfo.MergeFrom(_1.BattleDisplayInfo);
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
			case 8u:
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				HeadIcon = _1.ReadInt64();
				break;
			case 32u:
				Score = _1.ReadInt32();
				break;
			case 42u:
				UserId = _1.ReadString();
				break;
			case 50u:
				Name = _1.ReadString();
				break;
			case 56u:
				EquipTitleId = _1.ReadInt32();
				break;
			case 66u:
				FormationPosInfos_.AddEntriesFrom(_1, _repeated_FormationPosInfos_codec);
				break;
			case 74u:
				JoinModeInfos_.AddEntriesFrom(_1, _repeated_JoinModeInfos_codec);
				break;
			case 82u:
				if (BattleDisplayInfo_ == null)
				{
					BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
				}
				_1.ReadMessage(BattleDisplayInfo_);
				break;
			}
		}
	}
}
