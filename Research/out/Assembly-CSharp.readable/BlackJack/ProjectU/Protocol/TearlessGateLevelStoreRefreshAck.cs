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
	public TearlessGateLevelStoreRefreshAck(TearlessGateLevelStoreRefreshAck p1)
		: this()
	{
		Result_ = p1.Result_;
		StoreItems_ = p1.StoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateLevelStoreRefreshAck Clone()
	{
		return new TearlessGateLevelStoreRefreshAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateLevelStoreRefreshAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateLevelStoreRefreshAck p1)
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
		if (!StoreItems_.Equals(p1.StoreItems_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		StoreItems_.WriteTo(p1, _repeated_StoreItems_codec);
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
		num += StoreItems_.CalculateSize(_repeated_StoreItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateLevelStoreRefreshAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			StoreItems_.Add(p1.StoreItems_);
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
				StoreItems_.AddEntriesFrom(p1, _repeated_StoreItems_codec);
				break;
			}
		}
	}
}
