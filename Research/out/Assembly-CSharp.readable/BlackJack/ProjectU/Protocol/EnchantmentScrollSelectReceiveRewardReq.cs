using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EnchantmentScrollSelectReceiveRewardReq : IMessage<EnchantmentScrollSelectReceiveRewardReq>, IMessage, IEquatable<EnchantmentScrollSelectReceiveRewardReq>, IDeepCloneable<EnchantmentScrollSelectReceiveRewardReq>
{
	private static readonly MessageParser<EnchantmentScrollSelectReceiveRewardReq> _parser = new MessageParser<EnchantmentScrollSelectReceiveRewardReq>(() => new EnchantmentScrollSelectReceiveRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectTimesRewardIndexFieldNumber = 1;

	private int SelectTimesRewardIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<EnchantmentScrollSelectReceiveRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SelectTimesRewardIndex
	{
		get
		{
			return SelectTimesRewardIndex_;
		}
		set
		{
			SelectTimesRewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSelectReceiveRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSelectReceiveRewardReq(EnchantmentScrollSelectReceiveRewardReq p1)
		: this()
	{
		SelectTimesRewardIndex_ = p1.SelectTimesRewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSelectReceiveRewardReq Clone()
	{
		return new EnchantmentScrollSelectReceiveRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EnchantmentScrollSelectReceiveRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnchantmentScrollSelectReceiveRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SelectTimesRewardIndex != p1.SelectTimesRewardIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectTimesRewardIndex != 0)
		{
			num ^= SelectTimesRewardIndex.GetHashCode();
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
		if (SelectTimesRewardIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SelectTimesRewardIndex);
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
		if (SelectTimesRewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectTimesRewardIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EnchantmentScrollSelectReceiveRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.SelectTimesRewardIndex != 0)
			{
				SelectTimesRewardIndex = p1.SelectTimesRewardIndex;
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
				SelectTimesRewardIndex = p1.ReadInt32();
			}
		}
	}
}
