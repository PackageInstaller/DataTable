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
	public BotGameGetCompeteUsersReq(BotGameGetCompeteUsersReq _1)
		: this()
	{
		UserNum_ = _1.UserNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersReq Clone()
	{
		return new BotGameGetCompeteUsersReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameGetCompeteUsersReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetCompeteUsersReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserNum != _1.UserNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UserNum);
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
	public void MergeFrom(BotGameGetCompeteUsersReq _1)
	{
		if (_1 != null)
		{
			if (_1.UserNum != 0)
			{
				UserNum = _1.UserNum;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				UserNum = _1.ReadInt32();
			}
		}
	}
}
