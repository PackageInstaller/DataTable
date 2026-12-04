using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MissionClient : IMessage<MissionClient>, IMessage, IEquatable<MissionClient>, IDeepCloneable<MissionClient>
{
	private static readonly MessageParser<MissionClient> _parser = new MessageParser<MissionClient>(() => new MissionClient());

	private UnknownFieldSet _unknownFields;

	public const int SystemTypeFieldNumber = 1;

	private int systemType_;

	public const int StatusFieldNumber = 2;

	private uint status_;

	public const int CfgIdFieldNumber = 3;

	private int cfgId_;

	public const int ConditionsFieldNumber = 4;

	private static readonly FieldCodec<ConditionClient> _repeated_conditions_codec = FieldCodec.ForMessage(34u, ConditionClient.Parser);

	private readonly RepeatedField<ConditionClient> conditions_ = new RepeatedField<ConditionClient>();

	[DebuggerNonUserCode]
	public static MessageParser<MissionClient> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SystemType
	{
		get
		{
			return systemType_;
		}
		set
		{
			systemType_ = value;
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
	public RepeatedField<ConditionClient> Conditions => conditions_;

	[DebuggerNonUserCode]
	public MissionClient()
	{
	}

	[DebuggerNonUserCode]
	public MissionClient(MissionClient other)
		: this()
	{
		systemType_ = other.systemType_;
		status_ = other.status_;
		cfgId_ = other.cfgId_;
		conditions_ = other.conditions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionClient Clone()
	{
		return new MissionClient(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MissionClient);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionClient other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SystemType != other.SystemType)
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
		if (!conditions_.Equals(other.conditions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SystemType != 0)
		{
			num ^= SystemType.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (CfgId != 0)
		{
			num ^= CfgId.GetHashCode();
		}
		num ^= conditions_.GetHashCode();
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
		if (SystemType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SystemType);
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
		conditions_.WriteTo(output, _repeated_conditions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SystemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SystemType);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Status);
		}
		if (CfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CfgId);
		}
		num += conditions_.CalculateSize(_repeated_conditions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionClient other)
	{
		if (other != null)
		{
			if (other.SystemType != 0)
			{
				SystemType = other.SystemType;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
			}
			if (other.CfgId != 0)
			{
				CfgId = other.CfgId;
			}
			conditions_.Add(other.conditions_);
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
				SystemType = input.ReadInt32();
				break;
			case 16u:
				Status = input.ReadUInt32();
				break;
			case 24u:
				CfgId = input.ReadInt32();
				break;
			case 34u:
				conditions_.AddEntriesFrom(input, _repeated_conditions_codec);
				break;
			}
		}
	}
}
