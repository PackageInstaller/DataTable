using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SpecialCharBufInfo : IMessage<SpecialCharBufInfo>, IMessage, IEquatable<SpecialCharBufInfo>, IDeepCloneable<SpecialCharBufInfo>
{
	private static readonly MessageParser<SpecialCharBufInfo> _parser = new MessageParser<SpecialCharBufInfo>(() => new SpecialCharBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int BufIdFieldNumber = 2;

	private int BufId_;

	[DebuggerNonUserCode]
	public static MessageParser<SpecialCharBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(197);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BufId
	{
		get
		{
			return BufId_;
		}
		set
		{
			BufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SpecialCharBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public SpecialCharBufInfo(SpecialCharBufInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		BufId_ = p1.BufId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpecialCharBufInfo Clone()
	{
		return new SpecialCharBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SpecialCharBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpecialCharBufInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (BufId != p1.BufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (BufId != 0)
		{
			num ^= BufId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (BufId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BufId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (BufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SpecialCharBufInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.BufId != 0)
			{
				BufId = p1.BufId;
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
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				BufId = p1.ReadInt32();
				break;
			}
		}
	}
}
