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
	public CSEventCondInfo(CSEventCondInfo _1)
		: this()
	{
		EventId_ = _1.EventId_;
		IsTrigged_ = _1.IsTrigged_;
		IsOr_ = _1.IsOr_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CSEventCondInfo Clone()
	{
		return new CSEventCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CSEventCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CSEventCondInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (IsTrigged != _1.IsTrigged)
		{
			return false;
		}
		if (IsOr != _1.IsOr)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EventId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventId);
		}
		if (IsTrigged)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsTrigged);
		}
		if (IsOr)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsOr);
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
	public void MergeFrom(CSEventCondInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.IsTrigged)
			{
				IsTrigged = _1.IsTrigged;
			}
			if (_1.IsOr)
			{
				IsOr = _1.IsOr;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				EventId = _1.ReadInt32();
				break;
			case 16u:
				IsTrigged = _1.ReadBool();
				break;
			case 24u:
				IsOr = _1.ReadBool();
				break;
			}
		}
	}
}
