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
	public EventParam(EventParam _1)
		: this()
	{
		ParamDesc_ = _1.ParamDesc_;
		ParamWeight_ = _1.ParamWeight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EventParam Clone()
	{
		return new EventParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EventParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(EventParam _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ParamDesc != _1.ParamDesc)
		{
			return false;
		}
		if (ParamWeight != _1.ParamWeight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ParamDesc.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(ParamDesc);
		}
		if (ParamWeight != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ParamWeight);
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
	public void MergeFrom(EventParam _1)
	{
		if (_1 != null)
		{
			if (_1.ParamDesc.Length != 0)
			{
				ParamDesc = _1.ParamDesc;
			}
			if (_1.ParamWeight != 0)
			{
				ParamWeight = _1.ParamWeight;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 10u:
				ParamDesc = string.Intern(_1.ReadString());
				break;
			case 16u:
				ParamWeight = _1.ReadInt32();
				break;
			}
		}
	}
}
