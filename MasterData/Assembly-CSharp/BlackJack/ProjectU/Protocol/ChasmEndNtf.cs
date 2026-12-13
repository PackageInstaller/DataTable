using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChasmEndNtf : IMessage<ChasmEndNtf>, IMessage, IEquatable<ChasmEndNtf>, IDeepCloneable<ChasmEndNtf>
{
	private static readonly MessageParser<ChasmEndNtf> _parser = new MessageParser<ChasmEndNtf>(() => new ChasmEndNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChasmIdFieldNumber = 1;

	private int ChasmId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChasmEndNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChasmId
	{
		get
		{
			return ChasmId_;
		}
		set
		{
			ChasmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChasmEndNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChasmEndNtf(ChasmEndNtf _1)
		: this()
	{
		ChasmId_ = _1.ChasmId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmEndNtf Clone()
	{
		return new ChasmEndNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChasmEndNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmEndNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ChasmId != _1.ChasmId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChasmId != 0)
		{
			num ^= ChasmId.GetHashCode();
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
		if (ChasmId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ChasmId);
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
		if (ChasmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasmId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChasmEndNtf _1)
	{
		if (_1 != null)
		{
			if (_1.ChasmId != 0)
			{
				ChasmId = _1.ChasmId;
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
				ChasmId = _1.ReadInt32();
			}
		}
	}
}
