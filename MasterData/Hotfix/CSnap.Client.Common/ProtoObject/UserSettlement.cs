using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserSettlement : IMessage<UserSettlement>, IMessage, IEquatable<UserSettlement>, IDeepCloneable<UserSettlement>
{
	private static readonly MessageParser<UserSettlement> _parser = new MessageParser<UserSettlement>(() => new UserSettlement());

	private UnknownFieldSet _unknownFields;

	public const int RoleFieldNumber = 1;

	private static readonly FieldCodec<RoleSettlement> _repeated_role_codec = FieldCodec.ForMessage(10u, RoleSettlement.Parser);

	private readonly RepeatedField<RoleSettlement> role_ = new RepeatedField<RoleSettlement>();

	public const int ExpFieldNumber = 2;

	private int exp_;

	public const int RewardFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_reward_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> reward_ = new MapField<int, int>();

	public const int GradeFieldNumber = 5;

	private int grade_;

	public const int MvpFieldNumber = 6;

	private bool mvp_;

	public const int GradeScoreFieldNumber = 7;

	private int gradeScore_;

	public const int UserStatisticFieldNumber = 8;

	private static readonly MapField<int, long>.Codec _map_userStatistic_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 66u);

	private readonly MapField<int, long> userStatistic_ = new MapField<int, long>();

	public const int BoxOpenFieldNumber = 9;

	private static readonly MapField<int, int>.Codec _map_boxOpen_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 74u);

	private readonly MapField<int, int> boxOpen_ = new MapField<int, int>();

	public const int StageStatisticFieldNumber = 10;

	private static readonly FieldCodec<UserStageStatistic> _repeated_stageStatistic_codec = FieldCodec.ForMessage(82u, UserStageStatistic.Parser);

	private readonly RepeatedField<UserStageStatistic> stageStatistic_ = new RepeatedField<UserStageStatistic>();

	public const int LeaveMatchEarlyFieldNumber = 11;

	private bool leaveMatchEarly_;

	[DebuggerNonUserCode]
	public static MessageParser<UserSettlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<RoleSettlement> Role => role_;

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> Reward => reward_;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return grade_;
		}
		set
		{
			grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Mvp
	{
		get
		{
			return mvp_;
		}
		set
		{
			mvp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeScore
	{
		get
		{
			return gradeScore_;
		}
		set
		{
			gradeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> UserStatistic => userStatistic_;

	[DebuggerNonUserCode]
	public MapField<int, int> BoxOpen => boxOpen_;

	[DebuggerNonUserCode]
	public RepeatedField<UserStageStatistic> StageStatistic => stageStatistic_;

	[DebuggerNonUserCode]
	public bool LeaveMatchEarly
	{
		get
		{
			return leaveMatchEarly_;
		}
		set
		{
			leaveMatchEarly_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserSettlement()
	{
	}

	[DebuggerNonUserCode]
	public UserSettlement(UserSettlement other)
		: this()
	{
		role_ = other.role_.Clone();
		exp_ = other.exp_;
		reward_ = other.reward_.Clone();
		grade_ = other.grade_;
		mvp_ = other.mvp_;
		gradeScore_ = other.gradeScore_;
		userStatistic_ = other.userStatistic_.Clone();
		boxOpen_ = other.boxOpen_.Clone();
		stageStatistic_ = other.stageStatistic_.Clone();
		leaveMatchEarly_ = other.leaveMatchEarly_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSettlement Clone()
	{
		return new UserSettlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSettlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSettlement other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!role_.Equals(other.role_))
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (!Reward.Equals(other.Reward))
		{
			return false;
		}
		if (Grade != other.Grade)
		{
			return false;
		}
		if (Mvp != other.Mvp)
		{
			return false;
		}
		if (GradeScore != other.GradeScore)
		{
			return false;
		}
		if (!UserStatistic.Equals(other.UserStatistic))
		{
			return false;
		}
		if (!BoxOpen.Equals(other.BoxOpen))
		{
			return false;
		}
		if (!stageStatistic_.Equals(other.stageStatistic_))
		{
			return false;
		}
		if (LeaveMatchEarly != other.LeaveMatchEarly)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= role_.GetHashCode();
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= Reward.GetHashCode();
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Mvp)
		{
			num ^= Mvp.GetHashCode();
		}
		if (GradeScore != 0)
		{
			num ^= GradeScore.GetHashCode();
		}
		num ^= UserStatistic.GetHashCode();
		num ^= BoxOpen.GetHashCode();
		num ^= stageStatistic_.GetHashCode();
		if (LeaveMatchEarly)
		{
			num ^= LeaveMatchEarly.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		role_.WriteTo(output, _repeated_role_codec);
		if (Exp != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Exp);
		}
		reward_.WriteTo(output, _map_reward_codec);
		if (Grade != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Grade);
		}
		if (Mvp)
		{
			output.WriteRawTag(48);
			output.WriteBool(Mvp);
		}
		if (GradeScore != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(GradeScore);
		}
		userStatistic_.WriteTo(output, _map_userStatistic_codec);
		boxOpen_.WriteTo(output, _map_boxOpen_codec);
		stageStatistic_.WriteTo(output, _repeated_stageStatistic_codec);
		if (LeaveMatchEarly)
		{
			output.WriteRawTag(88);
			output.WriteBool(LeaveMatchEarly);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += role_.CalculateSize(_repeated_role_codec);
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		num += reward_.CalculateSize(_map_reward_codec);
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Mvp)
		{
			num += 2;
		}
		if (GradeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeScore);
		}
		num += userStatistic_.CalculateSize(_map_userStatistic_codec);
		num += boxOpen_.CalculateSize(_map_boxOpen_codec);
		num += stageStatistic_.CalculateSize(_repeated_stageStatistic_codec);
		if (LeaveMatchEarly)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSettlement other)
	{
		if (other != null)
		{
			role_.Add(other.role_);
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			reward_.Add(other.reward_);
			if (other.Grade != 0)
			{
				Grade = other.Grade;
			}
			if (other.Mvp)
			{
				Mvp = other.Mvp;
			}
			if (other.GradeScore != 0)
			{
				GradeScore = other.GradeScore;
			}
			userStatistic_.Add(other.userStatistic_);
			boxOpen_.Add(other.boxOpen_);
			stageStatistic_.Add(other.stageStatistic_);
			if (other.LeaveMatchEarly)
			{
				LeaveMatchEarly = other.LeaveMatchEarly;
			}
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
			case 10u:
				role_.AddEntriesFrom(input, _repeated_role_codec);
				break;
			case 16u:
				Exp = input.ReadInt32();
				break;
			case 26u:
				reward_.AddEntriesFrom(input, _map_reward_codec);
				break;
			case 40u:
				Grade = input.ReadInt32();
				break;
			case 48u:
				Mvp = input.ReadBool();
				break;
			case 56u:
				GradeScore = input.ReadInt32();
				break;
			case 66u:
				userStatistic_.AddEntriesFrom(input, _map_userStatistic_codec);
				break;
			case 74u:
				boxOpen_.AddEntriesFrom(input, _map_boxOpen_codec);
				break;
			case 82u:
				stageStatistic_.AddEntriesFrom(input, _repeated_stageStatistic_codec);
				break;
			case 88u:
				LeaveMatchEarly = input.ReadBool();
				break;
			}
		}
	}
}
