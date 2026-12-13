using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendGetSocialRelationReq : IMessage<FriendGetSocialRelationReq>, IMessage, IEquatable<FriendGetSocialRelationReq>, IDeepCloneable<FriendGetSocialRelationReq>
{
	private static readonly MessageParser<FriendGetSocialRelationReq> _parser = new MessageParser<FriendGetSocialRelationReq>(() => new FriendGetSocialRelationReq());

	private UnknownFieldSet _unknownFields;

	public const int FlagFieldNumber = 1;

	private int Flag_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendGetSocialRelationReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Flag
	{
		get
		{
			return Flag_;
		}
		set
		{
			Flag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationReq()
	{
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationReq(FriendGetSocialRelationReq _1)
		: this()
	{
		Flag_ = _1.Flag_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationReq Clone()
	{
		return new FriendGetSocialRelationReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendGetSocialRelationReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendGetSocialRelationReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Flag != _1.Flag)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Flag != 0)
		{
			num ^= Flag.GetHashCode();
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
		if (Flag != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Flag);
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
		if (Flag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Flag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendGetSocialRelationReq _1)
	{
		if (_1 != null)
		{
			if (_1.Flag != 0)
			{
				Flag = _1.Flag;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Flag = _1.ReadInt32();
			}
		}
	}
}
