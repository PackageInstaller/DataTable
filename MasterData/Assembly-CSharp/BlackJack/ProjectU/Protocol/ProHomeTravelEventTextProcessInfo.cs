using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelEventTextProcessInfo : IMessage<ProHomeTravelEventTextProcessInfo>, IMessage, IEquatable<ProHomeTravelEventTextProcessInfo>, IDeepCloneable<ProHomeTravelEventTextProcessInfo>
{
	private static readonly MessageParser<ProHomeTravelEventTextProcessInfo> _parser = new MessageParser<ProHomeTravelEventTextProcessInfo>(() => new ProHomeTravelEventTextProcessInfo());

	private UnknownFieldSet _unknownFields;

	public const int TextIdFieldNumber = 1;

	private int TextId_;

	public const int EndTimeFieldNumber = 2;

	private long EndTime_;

	public const int IsCompletedFieldNumber = 3;

	private bool IsCompleted_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelEventTextProcessInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(286);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TextId
	{
		get
		{
			return TextId_;
		}
		set
		{
			TextId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCompleted
	{
		get
		{
			return IsCompleted_;
		}
		set
		{
			IsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeTravelEventTextProcessInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelEventTextProcessInfo(ProHomeTravelEventTextProcessInfo _1)
		: this()
	{
		TextId_ = _1.TextId_;
		EndTime_ = _1.EndTime_;
		IsCompleted_ = _1.IsCompleted_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelEventTextProcessInfo Clone()
	{
		return new ProHomeTravelEventTextProcessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeTravelEventTextProcessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelEventTextProcessInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TextId != _1.TextId)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (IsCompleted != _1.IsCompleted)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TextId != 0)
		{
			num ^= TextId.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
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
		if (TextId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TextId);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(EndTime);
		}
		if (IsCompleted)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsCompleted);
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
		if (TextId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TextId);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (IsCompleted)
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
	public void MergeFrom(ProHomeTravelEventTextProcessInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TextId != 0)
			{
				TextId = _1.TextId;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
			if (_1.IsCompleted)
			{
				IsCompleted = _1.IsCompleted;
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
				TextId = _1.ReadInt32();
				break;
			case 16u:
				EndTime = _1.ReadInt64();
				break;
			case 24u:
				IsCompleted = _1.ReadBool();
				break;
			}
		}
	}
}
