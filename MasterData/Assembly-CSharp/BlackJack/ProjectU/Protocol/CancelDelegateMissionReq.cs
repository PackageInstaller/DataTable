using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CancelDelegateMissionReq : IMessage<CancelDelegateMissionReq>, IMessage, IEquatable<CancelDelegateMissionReq>, IDeepCloneable<CancelDelegateMissionReq>
{
	private static readonly MessageParser<CancelDelegateMissionReq> _parser = new MessageParser<CancelDelegateMissionReq>(() => new CancelDelegateMissionReq());

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int ConfigId_;

	[DebuggerNonUserCode]
	public static MessageParser<CancelDelegateMissionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ConfigId
	{
		get
		{
			return ConfigId_;
		}
		set
		{
			ConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CancelDelegateMissionReq()
	{
	}

	[DebuggerNonUserCode]
	public CancelDelegateMissionReq(CancelDelegateMissionReq _1)
		: this()
	{
		ConfigId_ = _1.ConfigId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CancelDelegateMissionReq Clone()
	{
		return new CancelDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CancelDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CancelDelegateMissionReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ConfigId != _1.ConfigId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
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
		if (ConfigId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ConfigId);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CancelDelegateMissionReq _1)
	{
		if (_1 != null)
		{
			if (_1.ConfigId != 0)
			{
				ConfigId = _1.ConfigId;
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
				ConfigId = _1.ReadInt32();
			}
		}
	}
}
