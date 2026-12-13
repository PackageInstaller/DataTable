using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateLevelStoreRefreshAck : IMessage<TearlessGateLevelStoreRefreshAck>, IMessage, IEquatable<TearlessGateLevelStoreRefreshAck>, IDeepCloneable<TearlessGateLevelStoreRefreshAck>
{
	private static readonly MessageParser<TearlessGateLevelStoreRefreshAck> _parser = new MessageParser<TearlessGateLevelStoreRefreshAck>(() => new TearlessGateLevelStoreRefreshAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StoreItemsFieldNumber = 2;

	private static readonly FieldCodec<ProTearlessGateStoreItemInfo> _repeated_StoreItems_codec = FieldCodec.ForMessage(18u, ProTearlessGateStoreItemInfo.Parser);

	private readonly RepeatedField<ProTearlessGateStoreItemInfo> StoreItems_ = new RepeatedField<ProTearlessGateStoreItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateLevelStoreRefreshAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(59);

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
	public RepeatedField<ProTearlessGateStoreItemInfo> StoreItems => StoreItems_;

	[DebuggerNonUserCode]
	public TearlessGateLevelStoreRefreshAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateLevelStoreRefreshAck(TearlessGateLevelStoreRefreshAck _1)
		: this()
	{
		Result_ = _1.Result_;
		StoreItems_ = _1.StoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateLevelStoreRefreshAck Clone()
	{
		return new TearlessGateLevelStoreRefreshAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateLevelStoreRefreshAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateLevelStoreRefreshAck _1)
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
		if (!StoreItems_.Equals(_1.StoreItems_))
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
		num ^= StoreItems_.GetHashCode();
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
		StoreItems_.WriteTo(_1, _repeated_StoreItems_codec);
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
		num += StoreItems_.CalculateSize(_repeated_StoreItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateLevelStoreRefreshAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			StoreItems_.Add(_1.StoreItems_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				StoreItems_.AddEntriesFrom(_1, _repeated_StoreItems_codec);
				break;
			}
		}
	}
}
