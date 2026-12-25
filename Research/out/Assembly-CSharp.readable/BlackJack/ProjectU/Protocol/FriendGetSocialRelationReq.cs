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
	public FriendGetSocialRelationReq(FriendGetSocialRelationReq p1)
		: this()
	{
		Flag_ = p1.Flag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationReq Clone()
	{
		return new FriendGetSocialRelationReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendGetSocialRelationReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendGetSocialRelationReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Flag != p1.Flag)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Flag != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Flag);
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
	public void MergeFrom(FriendGetSocialRelationReq p1)
	{
		if (p1 != null)
		{
			if (p1.Flag != 0)
			{
				Flag = p1.Flag;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Flag = p1.ReadInt32();
			}
		}
	}
}
