using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateHandbookItemRewardReceiveReq : IMessage<TearlessGateHandbookItemRewardReceiveReq>, IMessage, IEquatable<TearlessGateHandbookItemRewardReceiveReq>, IDeepCloneable<TearlessGateHandbookItemRewardReceiveReq>
{
	private static readonly MessageParser<TearlessGateHandbookItemRewardReceiveReq> _parser = new MessageParser<TearlessGateHandbookItemRewardReceiveReq>(() => new TearlessGateHandbookItemRewardReceiveReq());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateHandbookItemRewardReceiveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(62);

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
	public TearlessGateHandbookItemRewardReceiveReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookItemRewardReceiveReq(TearlessGateHandbookItemRewardReceiveReq p1)
		: this()
	{
		ItemId_ = p1.ItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookItemRewardReceiveReq Clone()
	{
		return new TearlessGateHandbookItemRewardReceiveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateHandbookItemRewardReceiveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateHandbookItemRewardReceiveReq p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateHandbookItemRewardReceiveReq p1)
	{
		if (p1 != null)
		{
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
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
				ItemId = p1.ReadInt32();
			}
		}
	}
}
