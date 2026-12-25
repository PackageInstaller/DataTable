using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CSEventCondInfo : IMessage<CSEventCondInfo>, IMessage, IEquatable<CSEventCondInfo>, IDeepCloneable<CSEventCondInfo>
{
	private static readonly MessageParser<CSEventCondInfo> _parser = new MessageParser<CSEventCondInfo>(() => new CSEventCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int IsTriggedFieldNumber = 2;

	private bool IsTrigged_;

	public const int IsOrFieldNumber = 3;

	private bool IsOr_;

	[DebuggerNonUserCode]
	public static MessageParser<CSEventCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(66);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTrigged
	{
		get
		{
			return IsTrigged_;
		}
		set
		{
			IsTrigged_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOr
	{
		get
		{
			return IsOr_;
		}
		set
		{
			IsOr_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CSEventCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public CSEventCondInfo(CSEventCondInfo p1)
		: this()
	{
		EventId_ = p1.EventId_;
		IsTrigged_ = p1.IsTrigged_;
		IsOr_ = p1.IsOr_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CSEventCondInfo Clone()
	{
		return new CSEventCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CSEventCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CSEventCondInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (IsTrigged != p1.IsTrigged)
		{
			return false;
		}
		if (IsOr != p1.IsOr)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (IsTrigged)
		{
			num ^= IsTrigged.GetHashCode();
		}
		if (IsOr)
		{
			num ^= IsOr.GetHashCode();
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
		if (EventId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EventId);
		}
		if (IsTrigged)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsTrigged);
		}
		if (IsOr)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsOr);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (IsTrigged)
		{
			num += 2;
		}
		if (IsOr)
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
	public void MergeFrom(CSEventCondInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.IsTrigged)
			{
				IsTrigged = p1.IsTrigged;
			}
			if (p1.IsOr)
			{
				IsOr = p1.IsOr;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				EventId = p1.ReadInt32();
				break;
			case 16u:
				IsTrigged = p1.ReadBool();
				break;
			case 24u:
				IsOr = p1.ReadBool();
				break;
			}
		}
	}
}
