using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TripodSelectAck : IMessage<TripodSelectAck>, IMessage, IEquatable<TripodSelectAck>, IDeepCloneable<TripodSelectAck>
{
	private static readonly MessageParser<TripodSelectAck> _parser = new MessageParser<TripodSelectAck>(() => new TripodSelectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PoolIdFieldNumber = 2;

	private int PoolId_;

	public const int SingleFieldNumber = 3;

	private bool Single_;

	public const int NormalItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NormalItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NormalItems_ = new RepeatedField<ProBagItemInfo>();

	public const int BetterItemsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BetterItems_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BetterItems_ = new RepeatedField<ProBagItemInfo>();

	public const int BestItemsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BestItems_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BestItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TripodSelectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Single
	{
		get
		{
			return Single_;
		}
		set
		{
			Single_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> NormalItems => NormalItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BetterItems => BetterItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BestItems => BestItems_;

	[DebuggerNonUserCode]
	public TripodSelectAck()
	{
	}

	[DebuggerNonUserCode]
	public TripodSelectAck(TripodSelectAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PoolId_ = p1.PoolId_;
		Single_ = p1.Single_;
		NormalItems_ = p1.NormalItems_.Clone();
		BetterItems_ = p1.BetterItems_.Clone();
		BestItems_ = p1.BestItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TripodSelectAck Clone()
	{
		return new TripodSelectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TripodSelectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TripodSelectAck p1)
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
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (Single != p1.Single)
		{
			return false;
		}
		if (!NormalItems_.Equals(p1.NormalItems_))
		{
			return false;
		}
		if (!BetterItems_.Equals(p1.BetterItems_))
		{
			return false;
		}
		if (!BestItems_.Equals(p1.BestItems_))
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
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (Single)
		{
			num ^= Single.GetHashCode();
		}
		num ^= NormalItems_.GetHashCode();
		num ^= BetterItems_.GetHashCode();
		num ^= BestItems_.GetHashCode();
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
		if (PoolId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PoolId);
		}
		if (Single)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(Single);
		}
		NormalItems_.WriteTo(p1, _repeated_NormalItems_codec);
		BetterItems_.WriteTo(p1, _repeated_BetterItems_codec);
		BestItems_.WriteTo(p1, _repeated_BestItems_codec);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (Single)
		{
			num += 2;
		}
		num += NormalItems_.CalculateSize(_repeated_NormalItems_codec);
		num += BetterItems_.CalculateSize(_repeated_BetterItems_codec);
		num += BestItems_.CalculateSize(_repeated_BestItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TripodSelectAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			if (p1.Single)
			{
				Single = p1.Single;
			}
			NormalItems_.Add(p1.NormalItems_);
			BetterItems_.Add(p1.BetterItems_);
			BestItems_.Add(p1.BestItems_);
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
			case 16u:
				PoolId = p1.ReadInt32();
				break;
			case 24u:
				Single = p1.ReadBool();
				break;
			case 34u:
				NormalItems_.AddEntriesFrom(p1, _repeated_NormalItems_codec);
				break;
			case 42u:
				BetterItems_.AddEntriesFrom(p1, _repeated_BetterItems_codec);
				break;
			case 50u:
				BestItems_.AddEntriesFrom(p1, _repeated_BestItems_codec);
				break;
			}
		}
	}
}
