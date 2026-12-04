using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_FuzzySearchFriend : IMessage<SC_FuzzySearchFriend>, IMessage, IEquatable<SC_FuzzySearchFriend>, IDeepCloneable<SC_FuzzySearchFriend>
{
	private static readonly MessageParser<SC_FuzzySearchFriend> _parser = new MessageParser<SC_FuzzySearchFriend>(() => new SC_FuzzySearchFriend());

	private UnknownFieldSet _unknownFields;

	public const int SearchPrefixFieldNumber = 1;

	private string searchPrefix_ = "";

	public const int SearchFriendFieldNumber = 2;

	private static readonly FieldCodec<FriendBaseInfo> _repeated_searchFriend_codec = FieldCodec.ForMessage(18u, FriendBaseInfo.Parser);

	private readonly RepeatedField<FriendBaseInfo> searchFriend_ = new RepeatedField<FriendBaseInfo>();

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_FuzzySearchFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string SearchPrefix
	{
		get
		{
			return searchPrefix_;
		}
		set
		{
			searchPrefix_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FriendBaseInfo> SearchFriend => searchFriend_;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_FuzzySearchFriend()
	{
	}

	[DebuggerNonUserCode]
	public SC_FuzzySearchFriend(SC_FuzzySearchFriend other)
		: this()
	{
		searchPrefix_ = other.searchPrefix_;
		searchFriend_ = other.searchFriend_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_FuzzySearchFriend Clone()
	{
		return new SC_FuzzySearchFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_FuzzySearchFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_FuzzySearchFriend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SearchPrefix != other.SearchPrefix)
		{
			return false;
		}
		if (!searchFriend_.Equals(other.searchFriend_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SearchPrefix.Length != 0)
		{
			num ^= SearchPrefix.GetHashCode();
		}
		num ^= searchFriend_.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (SearchPrefix.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(SearchPrefix);
		}
		searchFriend_.WriteTo(output, _repeated_searchFriend_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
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
		if (SearchPrefix.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SearchPrefix);
		}
		num += searchFriend_.CalculateSize(_repeated_searchFriend_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_FuzzySearchFriend other)
	{
		if (other != null)
		{
			if (other.SearchPrefix.Length != 0)
			{
				SearchPrefix = other.SearchPrefix;
			}
			searchFriend_.Add(other.searchFriend_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				SearchPrefix = input.ReadString();
				break;
			case 18u:
				searchFriend_.AddEntriesFrom(input, _repeated_searchFriend_codec);
				break;
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
