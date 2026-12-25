using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeAutoCloseAck : IMessage<HomeAutoCloseAck>, IMessage, IEquatable<HomeAutoCloseAck>, IDeepCloneable<HomeAutoCloseAck>
{
	private static readonly MessageParser<HomeAutoCloseAck> _parser = new MessageParser<HomeAutoCloseAck>(() => new HomeAutoCloseAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Reward_ = new RepeatedField<ProBagItemInfo>();

	public const int CostFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Cost_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Cost_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeAutoCloseAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(73);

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
	public RepeatedField<ProBagItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Cost => Cost_;

	[DebuggerNonUserCode]
	public HomeAutoCloseAck()
	{
	}

	[DebuggerNonUserCode]
	public HomeAutoCloseAck(HomeAutoCloseAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Reward_ = p1.Reward_.Clone();
		Cost_ = p1.Cost_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeAutoCloseAck Clone()
	{
		return new HomeAutoCloseAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeAutoCloseAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeAutoCloseAck p1)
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
		if (!Reward_.Equals(p1.Reward_))
		{
			return false;
		}
		if (!Cost_.Equals(p1.Cost_))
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
		num ^= Reward_.GetHashCode();
		num ^= Cost_.GetHashCode();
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
		Reward_.WriteTo(p1, _repeated_Reward_codec);
		Cost_.WriteTo(p1, _repeated_Cost_codec);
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
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		num += Cost_.CalculateSize(_repeated_Cost_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeAutoCloseAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Reward_.Add(p1.Reward_);
			Cost_.Add(p1.Cost_);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				break;
			case 26u:
				Cost_.AddEntriesFrom(p1, _repeated_Cost_codec);
				break;
			}
		}
	}
}
