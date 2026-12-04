using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ItemLoginDataNotify : IMessage<SC_ItemLoginDataNotify>, IMessage, IEquatable<SC_ItemLoginDataNotify>, IDeepCloneable<SC_ItemLoginDataNotify>
{
	private static readonly MessageParser<SC_ItemLoginDataNotify> _parser = new MessageParser<SC_ItemLoginDataNotify>(() => new SC_ItemLoginDataNotify());

	private UnknownFieldSet _unknownFields;

	public const int ItemFieldNumber = 1;

	private UserItem item_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ItemLoginDataNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserItem Item
	{
		get
		{
			return item_;
		}
		set
		{
			item_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ItemLoginDataNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_ItemLoginDataNotify(SC_ItemLoginDataNotify other)
		: this()
	{
		item_ = ((other.item_ != null) ? other.item_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ItemLoginDataNotify Clone()
	{
		return new SC_ItemLoginDataNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ItemLoginDataNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ItemLoginDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Item, other.Item))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (item_ != null)
		{
			num ^= Item.GetHashCode();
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
		if (item_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Item);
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
		if (item_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Item);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ItemLoginDataNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.item_ != null)
		{
			if (item_ == null)
			{
				Item = new UserItem();
			}
			Item.MergeFrom(other.Item);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				continue;
			}
			if (item_ == null)
			{
				Item = new UserItem();
			}
			input.ReadMessage(Item);
		}
	}
}
