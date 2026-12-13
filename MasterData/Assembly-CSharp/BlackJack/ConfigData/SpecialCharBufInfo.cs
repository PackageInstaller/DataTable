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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(194);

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
	public SpecialCharBufInfo(SpecialCharBufInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		BufId_ = _1.BufId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpecialCharBufInfo Clone()
	{
		return new SpecialCharBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SpecialCharBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpecialCharBufInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (BufId != _1.BufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (BufId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BufId);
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
	public void MergeFrom(SpecialCharBufInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.BufId != 0)
			{
				BufId = _1.BufId;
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
			case 8u:
				CharId = _1.ReadInt32();
				break;
			case 16u:
				BufId = _1.ReadInt32();
				break;
			}
		}
	}
}
