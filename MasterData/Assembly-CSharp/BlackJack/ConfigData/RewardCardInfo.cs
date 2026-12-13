using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class RewardCardInfo : IMessage<RewardCardInfo>, IMessage, IEquatable<RewardCardInfo>, IDeepCloneable<RewardCardInfo>
{
	private static readonly MessageParser<RewardCardInfo> _parser = new MessageParser<RewardCardInfo>(() => new RewardCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int CardIdFieldNumber = 1;

	private int CardId_;

	public const int WeightFieldNumber = 2;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<RewardCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(175);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CardId
	{
		get
		{
			return CardId_;
		}
		set
		{
			CardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RewardCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public RewardCardInfo(RewardCardInfo _1)
		: this()
	{
		CardId_ = _1.CardId_;
		Weight_ = _1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RewardCardInfo Clone()
	{
		return new RewardCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RewardCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RewardCardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CardId != _1.CardId)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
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
		if (CardId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CardId);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Weight);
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
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RewardCardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CardId != 0)
			{
				CardId = _1.CardId;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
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
				CardId = _1.ReadInt32();
				break;
			case 16u:
				Weight = _1.ReadInt32();
				break;
			}
		}
	}
}
