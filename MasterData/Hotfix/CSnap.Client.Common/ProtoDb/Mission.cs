using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class Mission : IMessage<Mission>, IMessage, IEquatable<Mission>, IDeepCloneable<Mission>
{
	private static readonly MessageParser<Mission> _parser = new MessageParser<Mission>(() => new Mission());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private ulong id_;

	public const int StatusFieldNumber = 2;

	private uint status_;

	public const int CfgIdFieldNumber = 3;

	private int cfgId_;

	public const int ArgsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_args_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> args_ = new RepeatedField<int>();

	public const int ConditionsFieldNumber = 5;

	private static readonly FieldCodec<Condition> _repeated_conditions_codec = FieldCodec.ForMessage(42u, Condition.Parser);

	private readonly RepeatedField<Condition> conditions_ = new RepeatedField<Condition>();

	public const int ConditionsCfgFieldNumber = 6;

	private static readonly FieldCodec<ConditionCfg> _repeated_conditionsCfg_codec = FieldCodec.ForMessage(50u, ConditionCfg.Parser);

	private readonly RepeatedField<ConditionCfg> conditionsCfg_ = new RepeatedField<ConditionCfg>();

	[DebuggerNonUserCode]
	public static MessageParser<Mission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CfgId
	{
		get
		{
			return cfgId_;
		}
		set
		{
			cfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Args => args_;

	[DebuggerNonUserCode]
	public RepeatedField<Condition> Conditions => conditions_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionCfg> ConditionsCfg => conditionsCfg_;

	[DebuggerNonUserCode]
	public Mission()
	{
	}

	[DebuggerNonUserCode]
	public Mission(Mission other)
		: this()
	{
		id_ = other.id_;
		status_ = other.status_;
		cfgId_ = other.cfgId_;
		args_ = other.args_.Clone();
		conditions_ = other.conditions_.Clone();
		conditionsCfg_ = other.conditionsCfg_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Mission Clone()
	{
		return new Mission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Mission);
	}

	[DebuggerNonUserCode]
	public bool Equals(Mission other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (CfgId != other.CfgId)
		{
			return false;
		}
		if (!args_.Equals(other.args_))
		{
			return false;
		}
		if (!conditions_.Equals(other.conditions_))
		{
			return false;
		}
		if (!conditionsCfg_.Equals(other.conditionsCfg_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (CfgId != 0)
		{
			num ^= CfgId.GetHashCode();
		}
		num ^= args_.GetHashCode();
		num ^= conditions_.GetHashCode();
		num ^= conditionsCfg_.GetHashCode();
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
		if (Id != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Id);
		}
		if (Status != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Status);
		}
		if (CfgId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(CfgId);
		}
		args_.WriteTo(output, _repeated_args_codec);
		conditions_.WriteTo(output, _repeated_conditions_codec);
		conditionsCfg_.WriteTo(output, _repeated_conditionsCfg_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Id);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Status);
		}
		if (CfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CfgId);
		}
		num += args_.CalculateSize(_repeated_args_codec);
		num += conditions_.CalculateSize(_repeated_conditions_codec);
		num += conditionsCfg_.CalculateSize(_repeated_conditionsCfg_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Mission other)
	{
		if (other != null)
		{
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
			}
			if (other.CfgId != 0)
			{
				CfgId = other.CfgId;
			}
			args_.Add(other.args_);
			conditions_.Add(other.conditions_);
			conditionsCfg_.Add(other.conditionsCfg_);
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
				Id = input.ReadUInt64();
				break;
			case 16u:
				Status = input.ReadUInt32();
				break;
			case 24u:
				CfgId = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				args_.AddEntriesFrom(input, _repeated_args_codec);
				break;
			case 42u:
				conditions_.AddEntriesFrom(input, _repeated_conditions_codec);
				break;
			case 50u:
				conditionsCfg_.AddEntriesFrom(input, _repeated_conditionsCfg_codec);
				break;
			}
		}
	}
}
