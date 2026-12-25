using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProParticularBufInfo : IMessage<ProParticularBufInfo>, IMessage, IEquatable<ProParticularBufInfo>, IDeepCloneable<ProParticularBufInfo>
{
	private static readonly MessageParser<ProParticularBufInfo> _parser = new MessageParser<ProParticularBufInfo>(() => new ProParticularBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int BufSrcTypeFieldNumber = 2;

	private int BufSrcType_;

	public const int BufIdFieldNumber = 3;

	private int BufId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProParticularBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(44);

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
	public int BufSrcType
	{
		get
		{
			return BufSrcType_;
		}
		set
		{
			BufSrcType_ = value;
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
	public ProParticularBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProParticularBufInfo(ProParticularBufInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		BufSrcType_ = p1.BufSrcType_;
		BufId_ = p1.BufId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProParticularBufInfo Clone()
	{
		return new ProParticularBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProParticularBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProParticularBufInfo p1)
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
		if (BufSrcType != p1.BufSrcType)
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
		if (BufSrcType != 0)
		{
			num ^= BufSrcType.GetHashCode();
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
		if (BufSrcType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BufSrcType);
		}
		if (BufId != 0)
		{
			p1.WriteRawTag(24);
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
		if (BufSrcType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufSrcType);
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
	public void MergeFrom(ProParticularBufInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.BufSrcType != 0)
			{
				BufSrcType = p1.BufSrcType;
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
				BufSrcType = p1.ReadInt32();
				break;
			case 24u:
				BufId = p1.ReadInt32();
				break;
			}
		}
	}
}
