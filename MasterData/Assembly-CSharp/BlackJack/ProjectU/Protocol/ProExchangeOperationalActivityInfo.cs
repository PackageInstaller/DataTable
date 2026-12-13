using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProExchangeOperationalActivityInfo : IMessage<ProExchangeOperationalActivityInfo>, IMessage, IEquatable<ProExchangeOperationalActivityInfo>, IDeepCloneable<ProExchangeOperationalActivityInfo>
{
	private static readonly MessageParser<ProExchangeOperationalActivityInfo> _parser = new MessageParser<ProExchangeOperationalActivityInfo>(() => new ProExchangeOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int Test1FieldNumber = 1;

	private int Test1_;

	[DebuggerNonUserCode]
	public static MessageParser<ProExchangeOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(148);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Test1
	{
		get
		{
			return Test1_;
		}
		set
		{
			Test1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProExchangeOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProExchangeOperationalActivityInfo(ProExchangeOperationalActivityInfo _1)
		: this()
	{
		Test1_ = _1.Test1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProExchangeOperationalActivityInfo Clone()
	{
		return new ProExchangeOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProExchangeOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProExchangeOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Test1 != _1.Test1)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Test1 != 0)
		{
			num ^= Test1.GetHashCode();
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
		if (Test1 != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Test1);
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
		if (Test1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Test1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProExchangeOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Test1 != 0)
			{
				Test1 = _1.Test1;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Test1 = _1.ReadInt32();
			}
		}
	}
}
