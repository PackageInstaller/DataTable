using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProOrderReward : IMessage<ProOrderReward>, IMessage, IEquatable<ProOrderReward>, IDeepCloneable<ProOrderReward>
{
	private static readonly MessageParser<ProOrderReward> _parser = new MessageParser<ProOrderReward>(() => new ProOrderReward());

	private UnknownFieldSet _unknownFields;

	public const int OrderIdFieldNumber = 1;

	private string OrderId_ = "";

	public const int RewardsFieldNumber = 2;

	private static readonly FieldCodec<ProItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(18u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> Rewards_ = new RepeatedField<ProItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProOrderReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(182);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string OrderId
	{
		get
		{
			return OrderId_;
		}
		set
		{
			OrderId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ProOrderReward()
	{
	}

	[DebuggerNonUserCode]
	public ProOrderReward(ProOrderReward p1)
		: this()
	{
		OrderId_ = p1.OrderId_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProOrderReward Clone()
	{
		return new ProOrderReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProOrderReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProOrderReward p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (OrderId != p1.OrderId)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OrderId.Length != 0)
		{
			num ^= OrderId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (OrderId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(OrderId);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OrderId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OrderId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProOrderReward p1)
	{
		if (p1 != null)
		{
			if (p1.OrderId.Length != 0)
			{
				OrderId = p1.OrderId;
			}
			Rewards_.Add(p1.Rewards_);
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
			case 10u:
				OrderId = p1.ReadString();
				break;
			case 18u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
