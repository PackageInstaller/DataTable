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
	public EnchantmentScrollSelectReceiveRewardReq(EnchantmentScrollSelectReceiveRewardReq _1)
		: this()
	{
		SelectTimesRewardIndex_ = _1.SelectTimesRewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSelectReceiveRewardReq Clone()
	{
		return new EnchantmentScrollSelectReceiveRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EnchantmentScrollSelectReceiveRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnchantmentScrollSelectReceiveRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SelectTimesRewardIndex != _1.SelectTimesRewardIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SelectTimesRewardIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SelectTimesRewardIndex);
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
	public void MergeFrom(EnchantmentScrollSelectReceiveRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.SelectTimesRewardIndex != 0)
			{
				SelectTimesRewardIndex = _1.SelectTimesRewardIndex;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				SelectTimesRewardIndex = _1.ReadInt32();
			}
		}
	}
}
