using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ActiveRewardInfo : IMessage<ActiveRewardInfo>, IMessage, IEquatable<ActiveRewardInfo>, IDeepCloneable<ActiveRewardInfo>
{
	private static readonly MessageParser<ActiveRewardInfo> _parser = new MessageParser<ActiveRewardInfo>(() => new ActiveRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int NumFieldNumber = 2;

	private int Num_;

	[DebuggerNonUserCode]
	public static MessageParser<ActiveRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Num
	{
		get
		{
			return Num_;
		}
		set
		{
			Num_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActiveRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ActiveRewardInfo(ActiveRewardInfo p1)
		: this()
	{
		ItemId_ = p1.ItemId_;
		Num_ = p1.Num_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActiveRewardInfo Clone()
	{
		return new ActiveRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ActiveRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActiveRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (Num != p1.Num)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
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
		if (ItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ItemId);
		}
		if (Num != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Num);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActiveRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.Num != 0)
			{
				Num = p1.Num;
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
				ItemId = p1.ReadInt32();
				break;
			case 16u:
				Num = p1.ReadInt32();
				break;
			}
		}
	}
}
