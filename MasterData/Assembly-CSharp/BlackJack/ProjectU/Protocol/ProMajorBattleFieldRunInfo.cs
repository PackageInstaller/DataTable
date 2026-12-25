using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldRunInfo : IMessage<ProMajorBattleFieldRunInfo>, IMessage, IEquatable<ProMajorBattleFieldRunInfo>, IDeepCloneable<ProMajorBattleFieldRunInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldRunInfo> _parser = new MessageParser<ProMajorBattleFieldRunInfo>(() => new ProMajorBattleFieldRunInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int IsFinishFieldNumber = 2;

	private bool IsFinish_;

	public const int DayFieldNumber = 3;

	private int Day_;

	public const int SupplyFieldNumber = 4;

	private int Supply_;

	public const int MaxSupplyFieldNumber = 5;

	private int MaxSupply_;

	public const int DifficultyFieldNumber = 6;

	private int Difficulty_;

	public const int CommanderCharIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_CommanderCharIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> CommanderCharIds_ = new RepeatedField<int>();

	public const int DeputyCharIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_DeputyCharIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> DeputyCharIds_ = new RepeatedField<int>();

	public const int TeamsFieldNumber = 9;

	private static readonly MapField<int, ProMajorBattleFieldTeamInfo>.Codec _map_Teams_codec = new MapField<int, ProMajorBattleFieldTeamInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProMajorBattleFieldTeamInfo.Parser), 74u);

	private readonly MapField<int, ProMajorBattleFieldTeamInfo> Teams_ = new MapField<int, ProMajorBattleFieldTeamInfo>();

	public const int GridsFieldNumber = 10;

	private static readonly MapField<int, ProMajorBattleFieldGridInfo>.Codec _map_Grids_codec = new MapField<int, ProMajorBattleFieldGridInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProMajorBattleFieldGridInfo.Parser), 82u);

	private readonly MapField<int, ProMajorBattleFieldGridInfo> Grids_ = new MapField<int, ProMajorBattleFieldGridInfo>();

	public const int RoutesFieldNumber = 11;

	private static readonly MapField<int, int>.Codec _map_Routes_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 90u);

	private readonly MapField<int, int> Routes_ = new MapField<int, int>();

	public const int EnemiesFieldNumber = 12;

	private static readonly MapField<int, ProMajorBattleFieldEnemyInfo>.Codec _map_Enemies_codec = new MapField<int, ProMajorBattleFieldEnemyInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProMajorBattleFieldEnemyInfo.Parser), 98u);

	private readonly MapField<int, ProMajorBattleFieldEnemyInfo> Enemies_ = new MapField<int, ProMajorBattleFieldEnemyInfo>();

	public const int CompletedEventIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_CompletedEventIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> CompletedEventIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldRunInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(2);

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
	public bool IsFinish
	{
		get
		{
			return IsFinish_;
		}
		set
		{
			IsFinish_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Day
	{
		get
		{
			return Day_;
		}
		set
		{
			Day_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Supply
	{
		get
		{
			return Supply_;
		}
		set
		{
			Supply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxSupply
	{
		get
		{
			return MaxSupply_;
		}
		set
		{
			MaxSupply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CommanderCharIds => CommanderCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DeputyCharIds => DeputyCharIds_;

	[DebuggerNonUserCode]
	public MapField<int, ProMajorBattleFieldTeamInfo> Teams => Teams_;

	[DebuggerNonUserCode]
	public MapField<int, ProMajorBattleFieldGridInfo> Grids => Grids_;

	[DebuggerNonUserCode]
	public MapField<int, int> Routes => Routes_;

	[DebuggerNonUserCode]
	public MapField<int, ProMajorBattleFieldEnemyInfo> Enemies => Enemies_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedEventIds => CompletedEventIds_;

	[DebuggerNonUserCode]
	public ProMajorBattleFieldRunInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldRunInfo(ProMajorBattleFieldRunInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		IsFinish_ = p1.IsFinish_;
		Day_ = p1.Day_;
		Supply_ = p1.Supply_;
		MaxSupply_ = p1.MaxSupply_;
		Difficulty_ = p1.Difficulty_;
		CommanderCharIds_ = p1.CommanderCharIds_.Clone();
		DeputyCharIds_ = p1.DeputyCharIds_.Clone();
		Teams_ = p1.Teams_.Clone();
		Grids_ = p1.Grids_.Clone();
		Routes_ = p1.Routes_.Clone();
		Enemies_ = p1.Enemies_.Clone();
		CompletedEventIds_ = p1.CompletedEventIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldRunInfo Clone()
	{
		return new ProMajorBattleFieldRunInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldRunInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldRunInfo p1)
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
		if (IsFinish != p1.IsFinish)
		{
			return false;
		}
		if (Day != p1.Day)
		{
			return false;
		}
		if (Supply != p1.Supply)
		{
			return false;
		}
		if (MaxSupply != p1.MaxSupply)
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (!CommanderCharIds_.Equals(p1.CommanderCharIds_))
		{
			return false;
		}
		if (!DeputyCharIds_.Equals(p1.DeputyCharIds_))
		{
			return false;
		}
		if (!Teams.Equals(p1.Teams))
		{
			return false;
		}
		if (!Grids.Equals(p1.Grids))
		{
			return false;
		}
		if (!Routes.Equals(p1.Routes))
		{
			return false;
		}
		if (!Enemies.Equals(p1.Enemies))
		{
			return false;
		}
		if (!CompletedEventIds_.Equals(p1.CompletedEventIds_))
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
		if (IsFinish)
		{
			num ^= IsFinish.GetHashCode();
		}
		if (Day != 0)
		{
			num ^= Day.GetHashCode();
		}
		if (Supply != 0)
		{
			num ^= Supply.GetHashCode();
		}
		if (MaxSupply != 0)
		{
			num ^= MaxSupply.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		num ^= CommanderCharIds_.GetHashCode();
		num ^= DeputyCharIds_.GetHashCode();
		num ^= Teams.GetHashCode();
		num ^= Grids.GetHashCode();
		num ^= Routes.GetHashCode();
		num ^= Enemies.GetHashCode();
		num ^= CompletedEventIds_.GetHashCode();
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
		if (IsFinish)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsFinish);
		}
		if (Day != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Day);
		}
		if (Supply != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Supply);
		}
		if (MaxSupply != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxSupply);
		}
		if (Difficulty != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Difficulty);
		}
		CommanderCharIds_.WriteTo(p1, _repeated_CommanderCharIds_codec);
		DeputyCharIds_.WriteTo(p1, _repeated_DeputyCharIds_codec);
		Teams_.WriteTo(p1, _map_Teams_codec);
		Grids_.WriteTo(p1, _map_Grids_codec);
		Routes_.WriteTo(p1, _map_Routes_codec);
		Enemies_.WriteTo(p1, _map_Enemies_codec);
		CompletedEventIds_.WriteTo(p1, _repeated_CompletedEventIds_codec);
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
		if (IsFinish)
		{
			num += 2;
		}
		if (Day != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Day);
		}
		if (Supply != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Supply);
		}
		if (MaxSupply != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSupply);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		num += CommanderCharIds_.CalculateSize(_repeated_CommanderCharIds_codec);
		num += DeputyCharIds_.CalculateSize(_repeated_DeputyCharIds_codec);
		num += Teams_.CalculateSize(_map_Teams_codec);
		num += Grids_.CalculateSize(_map_Grids_codec);
		num += Routes_.CalculateSize(_map_Routes_codec);
		num += Enemies_.CalculateSize(_map_Enemies_codec);
		num += CompletedEventIds_.CalculateSize(_repeated_CompletedEventIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMajorBattleFieldRunInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.IsFinish)
			{
				IsFinish = p1.IsFinish;
			}
			if (p1.Day != 0)
			{
				Day = p1.Day;
			}
			if (p1.Supply != 0)
			{
				Supply = p1.Supply;
			}
			if (p1.MaxSupply != 0)
			{
				MaxSupply = p1.MaxSupply;
			}
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			CommanderCharIds_.Add(p1.CommanderCharIds_);
			DeputyCharIds_.Add(p1.DeputyCharIds_);
			Teams_.Add(p1.Teams_);
			Grids_.Add(p1.Grids_);
			Routes_.Add(p1.Routes_);
			Enemies_.Add(p1.Enemies_);
			CompletedEventIds_.Add(p1.CompletedEventIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				IsFinish = p1.ReadBool();
				break;
			case 24u:
				Day = p1.ReadInt32();
				break;
			case 32u:
				Supply = p1.ReadInt32();
				break;
			case 40u:
				MaxSupply = p1.ReadInt32();
				break;
			case 48u:
				Difficulty = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				CommanderCharIds_.AddEntriesFrom(p1, _repeated_CommanderCharIds_codec);
				break;
			case 64u:
			case 66u:
				DeputyCharIds_.AddEntriesFrom(p1, _repeated_DeputyCharIds_codec);
				break;
			case 74u:
				Teams_.AddEntriesFrom(p1, _map_Teams_codec);
				break;
			case 82u:
				Grids_.AddEntriesFrom(p1, _map_Grids_codec);
				break;
			case 90u:
				Routes_.AddEntriesFrom(p1, _map_Routes_codec);
				break;
			case 98u:
				Enemies_.AddEntriesFrom(p1, _map_Enemies_codec);
				break;
			case 104u:
			case 106u:
				CompletedEventIds_.AddEntriesFrom(p1, _repeated_CompletedEventIds_codec);
				break;
			}
		}
	}
}
