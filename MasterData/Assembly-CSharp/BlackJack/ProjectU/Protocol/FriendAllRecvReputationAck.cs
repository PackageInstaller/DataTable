using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAllRecvReputationAck : IMessage<FriendAllRecvReputationAck>, IMessage, IEquatable<FriendAllRecvReputationAck>, IDeepCloneable<FriendAllRecvReputationAck>
{
	private static readonly MessageParser<FriendAllRecvReputationAck> _parser = new MessageParser<FriendAllRecvReputationAck>(() => new FriendAllRecvReputationAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RecvListFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_RecvList_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> RecvList_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<FriendAllRecvReputationAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(34);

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
	public RepeatedField<string> RecvList => RecvList_;

	[DebuggerNonUserCode]
	public FriendAllRecvReputationAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendAllRecvReputationAck(FriendAllRecvReputationAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RecvList_ = _1.RecvList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAllRecvReputationAck Clone()
	{
		return new FriendAllRecvReputationAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAllRecvReputationAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAllRecvReputationAck _1)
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
		if (!RecvList_.Equals(_1.RecvList_))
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
		num ^= RecvList_.GetHashCode();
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
		RecvList_.WriteTo(_1, _repeated_RecvList_codec);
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
		num += RecvList_.CalculateSize(_repeated_RecvList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAllRecvReputationAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			RecvList_.Add(_1.RecvList_);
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
				RecvList_.AddEntriesFrom(_1, _repeated_RecvList_codec);
				break;
			}
		}
	}
}
