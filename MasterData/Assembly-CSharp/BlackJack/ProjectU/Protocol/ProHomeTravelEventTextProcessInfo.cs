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
	public ProHomeTravelEventTextProcessInfo(ProHomeTravelEventTextProcessInfo p1)
		: this()
	{
		TextId_ = p1.TextId_;
		EndTime_ = p1.EndTime_;
		IsCompleted_ = p1.IsCompleted_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelEventTextProcessInfo Clone()
	{
		return new ProHomeTravelEventTextProcessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelEventTextProcessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelEventTextProcessInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TextId != p1.TextId)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (TextId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TextId);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(EndTime);
		}
		if (IsCompleted)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsCompleted);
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
	public void MergeFrom(ProHomeTravelEventTextProcessInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TextId != 0)
			{
				TextId = p1.TextId;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			if (p1.IsCompleted)
			{
				IsCompleted = p1.IsCompleted;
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
				TextId = p1.ReadInt32();
				break;
			case 16u:
				EndTime = p1.ReadInt64();
				break;
			case 24u:
				IsCompleted = p1.ReadBool();
				break;
			}
		}
	}
}
