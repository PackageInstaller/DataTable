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
	public PullOrderRewardAck(PullOrderRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Id_ = p1.Id_;
		Reward_ = ((p1.Reward_ != null) ? p1.Reward_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PullOrderRewardAck Clone()
	{
		return new PullOrderRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PullOrderRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PullOrderRewardAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!object.Equals(Reward, p1.Reward))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Id.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Id);
		}
		if (Reward_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Reward);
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
	public void MergeFrom(PullOrderRewardAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Id.Length != 0)
		{
			Id = p1.Id;
		}
		if (p1.Reward_ != null)
		{
			if (Reward_ == null)
			{
				Reward_ = new ProOrderReward();
			}
			Reward.MergeFrom(p1.Reward);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				Id = p1.ReadString();
				break;
			case 26u:
				if (Reward_ == null)
				{
					Reward_ = new ProOrderReward();
				}
				p1.ReadMessage(Reward_);
				break;
			}
		}
	}
}
