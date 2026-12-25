using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TaiWuXSHandBookInfo : IMessage<TaiWuXSHandBookInfo>, IMessage, IEquatable<TaiWuXSHandBookInfo>, IDeepCloneable<TaiWuXSHandBookInfo>
{
	private static readonly MessageParser<TaiWuXSHandBookInfo> _parser = new MessageParser<TaiWuXSHandBookInfo>(() => new TaiWuXSHandBookInfo());

	private UnknownFieldSet _unknownFields;

	public const int XiShuaiNumFieldNumber = 1;

	private int XiShuaiNum_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXSHandBookInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(218);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int XiShuaiNum
	{
		get
		{
			return XiShuaiNum_;
		}
		set
		{
			XiShuaiNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXSHandBookInfo()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXSHandBookInfo(TaiWuXSHandBookInfo p1)
		: this()
	{
		XiShuaiNum_ = p1.XiShuaiNum_;
		DropId_ = p1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXSHandBookInfo Clone()
	{
		return new TaiWuXSHandBookInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXSHandBookInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXSHandBookInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (XiShuaiNum != p1.XiShuaiNum)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (XiShuaiNum != 0)
		{
			num ^= XiShuaiNum.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (XiShuaiNum != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(XiShuaiNum);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DropId);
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
		if (XiShuaiNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(XiShuaiNum);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXSHandBookInfo p1)
	{
		if (p1 != null)
		{
			if (p1.XiShuaiNum != 0)
			{
				XiShuaiNum = p1.XiShuaiNum;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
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
				XiShuaiNum = p1.ReadInt32();
				break;
			case 16u:
				DropId = p1.ReadInt32();
				break;
			}
		}
	}
}
