using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardComposeReq : IMessage<SouShenCardComposeReq>, IMessage, IEquatable<SouShenCardComposeReq>, IDeepCloneable<SouShenCardComposeReq>
{
	private static readonly MessageParser<SouShenCardComposeReq> _parser = new MessageParser<SouShenCardComposeReq>(() => new SouShenCardComposeReq());

	private UnknownFieldSet _unknownFields;

	public const int ComposeNumFieldNumber = 1;

	private int ComposeNum_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardComposeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ComposeNum
	{
		get
		{
			return ComposeNum_;
		}
		set
		{
			ComposeNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenCardComposeReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardComposeReq(SouShenCardComposeReq p1)
		: this()
	{
		ComposeNum_ = p1.ComposeNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardComposeReq Clone()
	{
		return new SouShenCardComposeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardComposeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardComposeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ComposeNum != p1.ComposeNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ComposeNum != 0)
		{
			num ^= ComposeNum.GetHashCode();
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
		if (ComposeNum != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ComposeNum);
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
		if (ComposeNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComposeNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardComposeReq p1)
	{
		if (p1 != null)
		{
			if (p1.ComposeNum != 0)
			{
				ComposeNum = p1.ComposeNum;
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
				ComposeNum = p1.ReadInt32();
			}
		}
	}
}
