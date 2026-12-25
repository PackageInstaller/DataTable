using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class EventParam : IMessage<EventParam>, IMessage, IEquatable<EventParam>, IDeepCloneable<EventParam>
{
	private static readonly MessageParser<EventParam> _parser = new MessageParser<EventParam>(() => new EventParam());

	private UnknownFieldSet _unknownFields;

	public const int ParamDescFieldNumber = 1;

	private string ParamDesc_ = "";

	public const int ParamWeightFieldNumber = 2;

	private int ParamWeight_;

	[DebuggerNonUserCode]
	public static MessageParser<EventParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(87);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string ParamDesc
	{
		get
		{
			return ParamDesc_;
		}
		set
		{
			ParamDesc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ParamWeight
	{
		get
		{
			return ParamWeight_;
		}
		set
		{
			ParamWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EventParam()
	{
	}

	[DebuggerNonUserCode]
	public EventParam(EventParam p1)
		: this()
	{
		ParamDesc_ = p1.ParamDesc_;
		ParamWeight_ = p1.ParamWeight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EventParam Clone()
	{
		return new EventParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EventParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(EventParam p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ParamDesc != p1.ParamDesc)
		{
			return false;
		}
		if (ParamWeight != p1.ParamWeight)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ParamDesc.Length != 0)
		{
			num ^= ParamDesc.GetHashCode();
		}
		if (ParamWeight != 0)
		{
			num ^= ParamWeight.GetHashCode();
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
		if (ParamDesc.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(ParamDesc);
		}
		if (ParamWeight != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ParamWeight);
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
		if (ParamDesc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ParamDesc);
		}
		if (ParamWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamWeight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EventParam p1)
	{
		if (p1 != null)
		{
			if (p1.ParamDesc.Length != 0)
			{
				ParamDesc = p1.ParamDesc;
			}
			if (p1.ParamWeight != 0)
			{
				ParamWeight = p1.ParamWeight;
			}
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
			case 10u:
				ParamDesc = string.Intern(p1.ReadString());
				break;
			case 16u:
				ParamWeight = p1.ReadInt32();
				break;
			}
		}
	}
}
