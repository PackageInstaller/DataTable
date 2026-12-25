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
	public ProBotGameChampionRedisInfo(ProBotGameChampionRedisInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		Level_ = p1.Level_;
		HeadIcon_ = p1.HeadIcon_;
		Score_ = p1.Score_;
		UserId_ = p1.UserId_;
		Name_ = p1.Name_;
		EquipTitleId_ = p1.EquipTitleId_;
		FormationPosInfos_ = p1.FormationPosInfos_.Clone();
		JoinModeInfos_ = p1.JoinModeInfos_.Clone();
		BattleDisplayInfo_ = ((p1.BattleDisplayInfo_ != null) ? p1.BattleDisplayInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameChampionRedisInfo Clone()
	{
		return new ProBotGameChampionRedisInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameChampionRedisInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameChampionRedisInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (HeadIcon != p1.HeadIcon)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (EquipTitleId != p1.EquipTitleId)
		{
			return false;
		}
		if (!FormationPosInfos_.Equals(p1.FormationPosInfos_))
		{
			return false;
		}
		if (!JoinModeInfos_.Equals(p1.JoinModeInfos_))
		{
			return false;
		}
		if (!object.Equals(BattleDisplayInfo, p1.BattleDisplayInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (HeadIcon != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(HeadIcon);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Score);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Name);
		}
		if (EquipTitleId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EquipTitleId);
		}
		FormationPosInfos_.WriteTo(p1, _repeated_FormationPosInfos_codec);
		JoinModeInfos_.WriteTo(p1, _repeated_JoinModeInfos_codec);
		if (BattleDisplayInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(BattleDisplayInfo);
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
	public void MergeFrom(ProBotGameChampionRedisInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.HeadIcon != 0L)
		{
			HeadIcon = p1.HeadIcon;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (p1.EquipTitleId != 0)
		{
			EquipTitleId = p1.EquipTitleId;
		}
		FormationPosInfos_.Add(p1.FormationPosInfos_);
		JoinModeInfos_.Add(p1.JoinModeInfos_);
		if (p1.BattleDisplayInfo_ != null)
		{
			if (BattleDisplayInfo_ == null)
			{
				BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
			}
			BattleDisplayInfo.MergeFrom(p1.BattleDisplayInfo);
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
			case 8u:
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				HeadIcon = p1.ReadInt64();
				break;
			case 32u:
				Score = p1.ReadInt32();
				break;
			case 42u:
				UserId = p1.ReadString();
				break;
			case 50u:
				Name = p1.ReadString();
				break;
			case 56u:
				EquipTitleId = p1.ReadInt32();
				break;
			case 66u:
				FormationPosInfos_.AddEntriesFrom(p1, _repeated_FormationPosInfos_codec);
				break;
			case 74u:
				JoinModeInfos_.AddEntriesFrom(p1, _repeated_JoinModeInfos_codec);
				break;
			case 82u:
				if (BattleDisplayInfo_ == null)
				{
					BattleDisplayInfo_ = new ProBotGameBattleDisplayInfo();
				}
				p1.ReadMessage(BattleDisplayInfo_);
				break;
			}
		}
	}
}
