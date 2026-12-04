using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class AccountLoginMgr : IMessage<AccountLoginMgr>, IMessage, IEquatable<AccountLoginMgr>, IDeepCloneable<AccountLoginMgr>
{
	private static readonly MessageParser<AccountLoginMgr> _parser = new MessageParser<AccountLoginMgr>(() => new AccountLoginMgr());

	private UnknownFieldSet _unknownFields;

	public const int WhiteListFieldNumber = 1;

	private WhiteList whiteList_;

	public const int BlackListFieldNumber = 2;

	private BlackList blackList_;

	public const int SpecialListFieldNumber = 3;

	private SpecialAccountList specialList_;

	[DebuggerNonUserCode]
	public static MessageParser<AccountLoginMgr> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public WhiteList WhiteList
	{
		get
		{
			return whiteList_;
		}
		set
		{
			whiteList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BlackList BlackList
	{
		get
		{
			return blackList_;
		}
		set
		{
			blackList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SpecialAccountList SpecialList
	{
		get
		{
			return specialList_;
		}
		set
		{
			specialList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AccountLoginMgr()
	{
	}

	[DebuggerNonUserCode]
	public AccountLoginMgr(AccountLoginMgr other)
		: this()
	{
		whiteList_ = ((other.whiteList_ != null) ? other.whiteList_.Clone() : null);
		blackList_ = ((other.blackList_ != null) ? other.blackList_.Clone() : null);
		specialList_ = ((other.specialList_ != null) ? other.specialList_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AccountLoginMgr Clone()
	{
		return new AccountLoginMgr(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AccountLoginMgr);
	}

	[DebuggerNonUserCode]
	public bool Equals(AccountLoginMgr other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(WhiteList, other.WhiteList))
		{
			return false;
		}
		if (!object.Equals(BlackList, other.BlackList))
		{
			return false;
		}
		if (!object.Equals(SpecialList, other.SpecialList))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (whiteList_ != null)
		{
			num ^= WhiteList.GetHashCode();
		}
		if (blackList_ != null)
		{
			num ^= BlackList.GetHashCode();
		}
		if (specialList_ != null)
		{
			num ^= SpecialList.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (whiteList_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(WhiteList);
		}
		if (blackList_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(BlackList);
		}
		if (specialList_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(SpecialList);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (whiteList_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WhiteList);
		}
		if (blackList_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BlackList);
		}
		if (specialList_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SpecialList);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AccountLoginMgr other)
	{
		if (other == null)
		{
			return;
		}
		if (other.whiteList_ != null)
		{
			if (whiteList_ == null)
			{
				WhiteList = new WhiteList();
			}
			WhiteList.MergeFrom(other.WhiteList);
		}
		if (other.blackList_ != null)
		{
			if (blackList_ == null)
			{
				BlackList = new BlackList();
			}
			BlackList.MergeFrom(other.BlackList);
		}
		if (other.specialList_ != null)
		{
			if (specialList_ == null)
			{
				SpecialList = new SpecialAccountList();
			}
			SpecialList.MergeFrom(other.SpecialList);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				if (whiteList_ == null)
				{
					WhiteList = new WhiteList();
				}
				input.ReadMessage(WhiteList);
				break;
			case 18u:
				if (blackList_ == null)
				{
					BlackList = new BlackList();
				}
				input.ReadMessage(BlackList);
				break;
			case 26u:
				if (specialList_ == null)
				{
					SpecialList = new SpecialAccountList();
				}
				input.ReadMessage(SpecialList);
				break;
			}
		}
	}
}
