using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidGetCharacterListAck : IMessage<FriendAidGetCharacterListAck>, IMessage, IEquatable<FriendAidGetCharacterListAck>, IDeepCloneable<FriendAidGetCharacterListAck>
{
	private static readonly MessageParser<FriendAidGetCharacterListAck> _parser = new MessageParser<FriendAidGetCharacterListAck>(() => new FriendAidGetCharacterListAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IsRefreshFieldNumber = 2;

	private bool IsRefresh_;

	public const int FriendAidCharSimpleInfoListFieldNumber = 3;

	private static readonly FieldCodec<ProFriendAidCharSimpleInfo> _repeated_FriendAidCharSimpleInfoList_codec = FieldCodec.ForMessage(26u, ProFriendAidCharSimpleInfo.Parser);

	private readonly RepeatedField<ProFriendAidCharSimpleInfo> FriendAidCharSimpleInfoList_ = new RepeatedField<ProFriendAidCharSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidGetCharacterListAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(57);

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
	public RepeatedField<ProFriendAidCharSimpleInfo> FriendAidCharSimpleInfoList => FriendAidCharSimpleInfoList_;

	[DebuggerNonUserCode]
	public FriendAidGetCharacterListAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidGetCharacterListAck(FriendAidGetCharacterListAck _1)
		: this()
	{
		Result_ = _1.Result_;
		IsRefresh_ = _1.IsRefresh_;
		FriendAidCharSimpleInfoList_ = _1.FriendAidCharSimpleInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidGetCharacterListAck Clone()
	{
		return new FriendAidGetCharacterListAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAidGetCharacterListAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidGetCharacterListAck _1)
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
		if (IsRefresh != _1.IsRefresh)
		{
			return false;
		}
		if (!FriendAidCharSimpleInfoList_.Equals(_1.FriendAidCharSimpleInfoList_))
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
		if (IsRefresh)
		{
			num ^= IsRefresh.GetHashCode();
		}
		num ^= FriendAidCharSimpleInfoList_.GetHashCode();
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
		if (IsRefresh)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsRefresh);
		}
		FriendAidCharSimpleInfoList_.WriteTo(_1, _repeated_FriendAidCharSimpleInfoList_codec);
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
		if (IsRefresh)
		{
			num += 2;
		}
		num += FriendAidCharSimpleInfoList_.CalculateSize(_repeated_FriendAidCharSimpleInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidGetCharacterListAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.IsRefresh)
			{
				IsRefresh = _1.IsRefresh;
			}
			FriendAidCharSimpleInfoList_.Add(_1.FriendAidCharSimpleInfoList_);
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
			case 16u:
				IsRefresh = _1.ReadBool();
				break;
			case 26u:
				FriendAidCharSimpleInfoList_.AddEntriesFrom(_1, _repeated_FriendAidCharSimpleInfoList_codec);
				break;
			}
		}
	}
}
