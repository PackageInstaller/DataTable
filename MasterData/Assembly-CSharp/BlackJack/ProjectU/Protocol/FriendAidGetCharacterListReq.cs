using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidGetCharacterListReq : IMessage<FriendAidGetCharacterListReq>, IMessage, IEquatable<FriendAidGetCharacterListReq>, IDeepCloneable<FriendAidGetCharacterListReq>
{
	private static readonly MessageParser<FriendAidGetCharacterListReq> _parser = new MessageParser<FriendAidGetCharacterListReq>(() => new FriendAidGetCharacterListReq());

	private UnknownFieldSet _unknownFields;

	public const int IsRefreshFieldNumber = 1;

	private bool IsRefresh_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidGetCharacterListReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsRefresh
	{
		get
		{
			return IsRefresh_;
		}
		set
		{
			IsRefresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendAidGetCharacterListReq()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidGetCharacterListReq(FriendAidGetCharacterListReq _1)
		: this()
	{
		IsRefresh_ = _1.IsRefresh_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidGetCharacterListReq Clone()
	{
		return new FriendAidGetCharacterListReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAidGetCharacterListReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidGetCharacterListReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsRefresh != _1.IsRefresh)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsRefresh)
		{
			num ^= IsRefresh.GetHashCode();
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
		if (IsRefresh)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsRefresh);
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
		if (IsRefresh)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidGetCharacterListReq _1)
	{
		if (_1 != null)
		{
			if (_1.IsRefresh)
			{
				IsRefresh = _1.IsRefresh;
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
				IsRefresh = _1.ReadBool();
			}
		}
	}
}
