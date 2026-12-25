using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetCompeteUsersReq : IMessage<BotGameGetCompeteUsersReq>, IMessage, IEquatable<BotGameGetCompeteUsersReq>, IDeepCloneable<BotGameGetCompeteUsersReq>
{
	private static readonly MessageParser<BotGameGetCompeteUsersReq> _parser = new MessageParser<BotGameGetCompeteUsersReq>(() => new BotGameGetCompeteUsersReq());

	private UnknownFieldSet _unknownFields;

	public const int UserNumFieldNumber = 2;

	private int UserNum_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetCompeteUsersReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UserNum
	{
		get
		{
			return UserNum_;
		}
		set
		{
			UserNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersReq(BotGameGetCompeteUsersReq p1)
		: this()
	{
		UserNum_ = p1.UserNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersReq Clone()
	{
		return new BotGameGetCompeteUsersReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetCompeteUsersReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetCompeteUsersReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserNum != p1.UserNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserNum != 0)
		{
			num ^= UserNum.GetHashCode();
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
		if (UserNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(UserNum);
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
		if (UserNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetCompeteUsersReq p1)
	{
		if (p1 != null)
		{
			if (p1.UserNum != 0)
			{
				UserNum = p1.UserNum;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				UserNum = p1.ReadInt32();
			}
		}
	}
}
