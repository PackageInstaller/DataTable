using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class StartBattleParam : IMessage<StartBattleParam>, IMessage, IEquatable<StartBattleParam>, IDeepCloneable<StartBattleParam>
{
	private static readonly MessageParser<StartBattleParam> _parser = new MessageParser<StartBattleParam>(() => new StartBattleParam());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int version_;

	public const int EntryTypeFieldNumber = 2;

	private string entryType_ = "";

	public const int GameTypeFieldNumber = 3;

	private string gameType_ = "";

	public const int MatchRoomTypeFieldNumber = 4;

	private string matchRoomType_ = "";

	public const int GroupIdFieldNumber = 5;

	private int groupId_;

	public const int MapGroupIdFieldNumber = 6;

	private int mapGroupId_;

	public const int ModeParamFieldNumber = 7;

	private int modeParam_;

	public const int InitMemberCountFieldNumber = 8;

	private int initMemberCount_;

	public const int FillCampAiMaxCountFieldNumber = 9;

	private int fillCampAiMaxCount_;

	public const int AllAiTestFieldNumber = 10;

	private bool allAiTest_;

	public const int GameWayFieldNumber = 11;

	private int gameWay_;

	public const int LobbyControlFieldNumber = 12;

	private static readonly MapField<int, int>.Codec _map_lobbyControl_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 98u);

	private readonly MapField<int, int> lobbyControl_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<StartBattleParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EntryType
	{
		get
		{
			return entryType_;
		}
		set
		{
			entryType_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GameType
	{
		get
		{
			return gameType_;
		}
		set
		{
			gameType_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MatchRoomType
	{
		get
		{
			return matchRoomType_;
		}
		set
		{
			matchRoomType_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return groupId_;
		}
		set
		{
			groupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapGroupId
	{
		get
		{
			return mapGroupId_;
		}
		set
		{
			mapGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModeParam
	{
		get
		{
			return modeParam_;
		}
		set
		{
			modeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitMemberCount
	{
		get
		{
			return initMemberCount_;
		}
		set
		{
			initMemberCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FillCampAiMaxCount
	{
		get
		{
			return fillCampAiMaxCount_;
		}
		set
		{
			fillCampAiMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AllAiTest
	{
		get
		{
			return allAiTest_;
		}
		set
		{
			allAiTest_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameWay
	{
		get
		{
			return gameWay_;
		}
		set
		{
			gameWay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> LobbyControl => lobbyControl_;

	[DebuggerNonUserCode]
	public StartBattleParam()
	{
	}

	[DebuggerNonUserCode]
	public StartBattleParam(StartBattleParam other)
		: this()
	{
		version_ = other.version_;
		entryType_ = other.entryType_;
		gameType_ = other.gameType_;
		matchRoomType_ = other.matchRoomType_;
		groupId_ = other.groupId_;
		mapGroupId_ = other.mapGroupId_;
		modeParam_ = other.modeParam_;
		initMemberCount_ = other.initMemberCount_;
		fillCampAiMaxCount_ = other.fillCampAiMaxCount_;
		allAiTest_ = other.allAiTest_;
		gameWay_ = other.gameWay_;
		lobbyControl_ = other.lobbyControl_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public StartBattleParam Clone()
	{
		return new StartBattleParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as StartBattleParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(StartBattleParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (EntryType != other.EntryType)
		{
			return false;
		}
		if (GameType != other.GameType)
		{
			return false;
		}
		if (MatchRoomType != other.MatchRoomType)
		{
			return false;
		}
		if (GroupId != other.GroupId)
		{
			return false;
		}
		if (MapGroupId != other.MapGroupId)
		{
			return false;
		}
		if (ModeParam != other.ModeParam)
		{
			return false;
		}
		if (InitMemberCount != other.InitMemberCount)
		{
			return false;
		}
		if (FillCampAiMaxCount != other.FillCampAiMaxCount)
		{
			return false;
		}
		if (AllAiTest != other.AllAiTest)
		{
			return false;
		}
		if (GameWay != other.GameWay)
		{
			return false;
		}
		if (!LobbyControl.Equals(other.LobbyControl))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (EntryType.Length != 0)
		{
			num ^= EntryType.GetHashCode();
		}
		if (GameType.Length != 0)
		{
			num ^= GameType.GetHashCode();
		}
		if (MatchRoomType.Length != 0)
		{
			num ^= MatchRoomType.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (MapGroupId != 0)
		{
			num ^= MapGroupId.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		if (InitMemberCount != 0)
		{
			num ^= InitMemberCount.GetHashCode();
		}
		if (FillCampAiMaxCount != 0)
		{
			num ^= FillCampAiMaxCount.GetHashCode();
		}
		if (AllAiTest)
		{
			num ^= AllAiTest.GetHashCode();
		}
		if (GameWay != 0)
		{
			num ^= GameWay.GetHashCode();
		}
		num ^= LobbyControl.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Version != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Version);
		}
		if (EntryType.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(EntryType);
		}
		if (GameType.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(GameType);
		}
		if (MatchRoomType.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(MatchRoomType);
		}
		if (GroupId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(GroupId);
		}
		if (MapGroupId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(MapGroupId);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(ModeParam);
		}
		if (InitMemberCount != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(InitMemberCount);
		}
		if (FillCampAiMaxCount != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(FillCampAiMaxCount);
		}
		if (AllAiTest)
		{
			output.WriteRawTag(80);
			output.WriteBool(AllAiTest);
		}
		if (GameWay != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(GameWay);
		}
		lobbyControl_.WriteTo(output, _map_lobbyControl_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (EntryType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EntryType);
		}
		if (GameType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GameType);
		}
		if (MatchRoomType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MatchRoomType);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (MapGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapGroupId);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		if (InitMemberCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitMemberCount);
		}
		if (FillCampAiMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FillCampAiMaxCount);
		}
		if (AllAiTest)
		{
			num += 2;
		}
		if (GameWay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameWay);
		}
		num += lobbyControl_.CalculateSize(_map_lobbyControl_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StartBattleParam other)
	{
		if (other != null)
		{
			if (other.Version != 0)
			{
				Version = other.Version;
			}
			if (other.EntryType.Length != 0)
			{
				EntryType = other.EntryType;
			}
			if (other.GameType.Length != 0)
			{
				GameType = other.GameType;
			}
			if (other.MatchRoomType.Length != 0)
			{
				MatchRoomType = other.MatchRoomType;
			}
			if (other.GroupId != 0)
			{
				GroupId = other.GroupId;
			}
			if (other.MapGroupId != 0)
			{
				MapGroupId = other.MapGroupId;
			}
			if (other.ModeParam != 0)
			{
				ModeParam = other.ModeParam;
			}
			if (other.InitMemberCount != 0)
			{
				InitMemberCount = other.InitMemberCount;
			}
			if (other.FillCampAiMaxCount != 0)
			{
				FillCampAiMaxCount = other.FillCampAiMaxCount;
			}
			if (other.AllAiTest)
			{
				AllAiTest = other.AllAiTest;
			}
			if (other.GameWay != 0)
			{
				GameWay = other.GameWay;
			}
			lobbyControl_.Add(other.lobbyControl_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Version = input.ReadInt32();
				break;
			case 18u:
				EntryType = input.ReadString();
				break;
			case 26u:
				GameType = input.ReadString();
				break;
			case 34u:
				MatchRoomType = input.ReadString();
				break;
			case 40u:
				GroupId = input.ReadInt32();
				break;
			case 48u:
				MapGroupId = input.ReadInt32();
				break;
			case 56u:
				ModeParam = input.ReadInt32();
				break;
			case 64u:
				InitMemberCount = input.ReadInt32();
				break;
			case 72u:
				FillCampAiMaxCount = input.ReadInt32();
				break;
			case 80u:
				AllAiTest = input.ReadBool();
				break;
			case 88u:
				GameWay = input.ReadInt32();
				break;
			case 98u:
				lobbyControl_.AddEntriesFrom(input, _map_lobbyControl_codec);
				break;
			}
		}
	}
}
