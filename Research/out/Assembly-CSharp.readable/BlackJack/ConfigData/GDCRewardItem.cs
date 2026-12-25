using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GDCRewardItem : IMessage<GDCRewardItem>, IMessage, IEquatable<GDCRewardItem>, IDeepCloneable<GDCRewardItem>
{
	private static readonly MessageParser<GDCRewardItem> _parser = new MessageParser<GDCRewardItem>(() => new GDCRewardItem());

	private UnknownFieldSet _unknownFields;

	public const int UserNumFieldNumber = 1;

	private int UserNum_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<GDCRewardItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(104);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UserNum
	{
		get
		{
			return UserNum_;
		}
		set
		{
			UserNum_ = value;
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
	public GDCRewardItem()
	{
	}

	[DebuggerNonUserCode]
	public GDCRewardItem(GDCRewardItem p1)
		: this()
	{
		UserNum_ = p1.UserNum_;
		DropId_ = p1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDCRewardItem Clone()
	{
		return new GDCRewardItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDCRewardItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDCRewardItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserNum != p1.UserNum)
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
		if (UserNum != 0)
		{
			num ^= UserNum.GetHashCode();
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
		if (UserNum != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(UserNum);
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
		if (UserNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserNum);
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
	public void MergeFrom(GDCRewardItem p1)
	{
		if (p1 != null)
		{
			if (p1.UserNum != 0)
			{
				UserNum = p1.UserNum;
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
				UserNum = p1.ReadInt32();
				break;
			case 16u:
				DropId = p1.ReadInt32();
				break;
			}
		}
	}
}
