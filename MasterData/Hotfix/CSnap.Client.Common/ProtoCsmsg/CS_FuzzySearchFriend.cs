using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_FuzzySearchFriend : IMessage<CS_FuzzySearchFriend>, IMessage, IEquatable<CS_FuzzySearchFriend>, IDeepCloneable<CS_FuzzySearchFriend>
{
	private static readonly MessageParser<CS_FuzzySearchFriend> _parser = new MessageParser<CS_FuzzySearchFriend>(() => new CS_FuzzySearchFriend());

	private UnknownFieldSet _unknownFields;

	public const int SearchPrefixFieldNumber = 1;

	private string searchPrefix_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CS_FuzzySearchFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(31);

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
	public CS_FuzzySearchFriend()
	{
	}

	[DebuggerNonUserCode]
	public CS_FuzzySearchFriend(CS_FuzzySearchFriend other)
		: this()
	{
		searchPrefix_ = other.searchPrefix_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_FuzzySearchFriend Clone()
	{
		return new CS_FuzzySearchFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_FuzzySearchFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_FuzzySearchFriend other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_FuzzySearchFriend other)
	{
		if (other != null)
		{
			if (other.SearchPrefix.Length != 0)
			{
				SearchPrefix = other.SearchPrefix;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				SearchPrefix = input.ReadString();
			}
		}
	}
}
