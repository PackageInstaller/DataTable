using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PullOrderRewardAck : IMessage<PullOrderRewardAck>, IMessage, IEquatable<PullOrderRewardAck>, IDeepCloneable<PullOrderRewardAck>
{
	private static readonly MessageParser<PullOrderRewardAck> _parser = new MessageParser<PullOrderRewardAck>(() => new PullOrderRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private string Id_ = "";

	public const int RewardFieldNumber = 3;

	private ProOrderReward Reward_;

	[DebuggerNonUserCode]
	public static MessageParser<PullOrderRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftStoreReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProOrderReward Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PullOrderRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public PullOrderRewardAck(PullOrderRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Id_ = _1.Id_;
		Reward_ = ((_1.Reward_ != null) ? _1.Reward_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PullOrderRewardAck Clone()
	{
		return new PullOrderRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PullOrderRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PullOrderRewardAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!object.Equals(Reward, _1.Reward))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Id.Length != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Reward_ != null)
		{
			num ^= Reward.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Id.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Id);
		}
		if (Reward_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Reward);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Id.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Id);
		}
		if (Reward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Reward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PullOrderRewardAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Id.Length != 0)
		{
			Id = _1.Id;
		}
		if (_1.Reward_ != null)
		{
			if (Reward_ == null)
			{
				Reward_ = new ProOrderReward();
			}
			Reward.MergeFrom(_1.Reward);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				Id = _1.ReadString();
				break;
			case 26u:
				if (Reward_ == null)
				{
					Reward_ = new ProOrderReward();
				}
				_1.ReadMessage(Reward_);
				break;
			}
		}
	}
}
