using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class RoleSettlement : IMessage<RoleSettlement>, IMessage, IEquatable<RoleSettlement>, IDeepCloneable<RoleSettlement>
{
	private static readonly MessageParser<RoleSettlement> _parser = new MessageParser<RoleSettlement>(() => new RoleSettlement());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int PerformanceFieldNumber = 2;

	private int performance_;

	public const int StatisticFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_statistic_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> statistic_ = new MapField<int, long>();

	public const int BdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_bd_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> bd_ = new RepeatedField<int>();

	public const int OutFieldNumber = 5;

	private bool out_;

	public const int KillMonsterId2CountFieldNumber = 6;

	private static readonly MapField<int, long>.Codec _map_killMonsterId2Count_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 50u);

	private readonly MapField<int, long> killMonsterId2Count_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<RoleSettlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Performance
	{
		get
		{
			return performance_;
		}
		set
		{
			performance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Statistic => statistic_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Bd => bd_;

	[DebuggerNonUserCode]
	public bool Out
	{
		get
		{
			return out_;
		}
		set
		{
			out_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> KillMonsterId2Count => killMonsterId2Count_;

	[DebuggerNonUserCode]
	public RoleSettlement()
	{
	}

	[DebuggerNonUserCode]
	public RoleSettlement(RoleSettlement other)
		: this()
	{
		roleId_ = other.roleId_;
		performance_ = other.performance_;
		statistic_ = other.statistic_.Clone();
		bd_ = other.bd_.Clone();
		out_ = other.out_;
		killMonsterId2Count_ = other.killMonsterId2Count_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RoleSettlement Clone()
	{
		return new RoleSettlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSettlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(RoleSettlement other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (Performance != other.Performance)
		{
			return false;
		}
		if (!Statistic.Equals(other.Statistic))
		{
			return false;
		}
		if (!bd_.Equals(other.bd_))
		{
			return false;
		}
		if (Out != other.Out)
		{
			return false;
		}
		if (!KillMonsterId2Count.Equals(other.KillMonsterId2Count))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (Performance != 0)
		{
			num ^= Performance.GetHashCode();
		}
		num ^= Statistic.GetHashCode();
		num ^= bd_.GetHashCode();
		if (Out)
		{
			num ^= Out.GetHashCode();
		}
		num ^= KillMonsterId2Count.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RoleId);
		}
		if (Performance != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Performance);
		}
		statistic_.WriteTo(output, _map_statistic_codec);
		bd_.WriteTo(output, _repeated_bd_codec);
		if (Out)
		{
			output.WriteRawTag(40);
			output.WriteBool(Out);
		}
		killMonsterId2Count_.WriteTo(output, _map_killMonsterId2Count_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Performance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Performance);
		}
		num += statistic_.CalculateSize(_map_statistic_codec);
		num += bd_.CalculateSize(_repeated_bd_codec);
		if (Out)
		{
			num += 2;
		}
		num += killMonsterId2Count_.CalculateSize(_map_killMonsterId2Count_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RoleSettlement other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Performance != 0)
			{
				Performance = other.Performance;
			}
			statistic_.Add(other.statistic_);
			bd_.Add(other.bd_);
			if (other.Out)
			{
				Out = other.Out;
			}
			killMonsterId2Count_.Add(other.killMonsterId2Count_);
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				Performance = input.ReadInt32();
				break;
			case 26u:
				statistic_.AddEntriesFrom(input, _map_statistic_codec);
				break;
			case 32u:
			case 34u:
				bd_.AddEntriesFrom(input, _repeated_bd_codec);
				break;
			case 40u:
				Out = input.ReadBool();
				break;
			case 50u:
				killMonsterId2Count_.AddEntriesFrom(input, _map_killMonsterId2Count_codec);
				break;
			}
		}
	}
}
