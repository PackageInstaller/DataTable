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
	public FriendAllRecvReputationAck(FriendAllRecvReputationAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RecvList_ = p1.RecvList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAllRecvReputationAck Clone()
	{
		return new FriendAllRecvReputationAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendAllRecvReputationAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAllRecvReputationAck p1)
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
		if (!RecvList_.Equals(p1.RecvList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		RecvList_.WriteTo(p1, _repeated_RecvList_codec);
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
		num += RecvList_.CalculateSize(_repeated_RecvList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAllRecvReputationAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			RecvList_.Add(p1.RecvList_);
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
				RecvList_.AddEntriesFrom(p1, _repeated_RecvList_codec);
				break;
			}
		}
	}
}
