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
	public ChasmEndNtf(ChasmEndNtf p1)
		: this()
	{
		ChasmId_ = p1.ChasmId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmEndNtf Clone()
	{
		return new ChasmEndNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChasmEndNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmEndNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChasmId != p1.ChasmId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ChasmId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChasmId);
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
	public void MergeFrom(ChasmEndNtf p1)
	{
		if (p1 != null)
		{
			if (p1.ChasmId != 0)
			{
				ChasmId = p1.ChasmId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ChasmId = p1.ReadInt32();
			}
		}
	}
}
