using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanRepeatBattleSweepReq : IMessage<YunShanRepeatBattleSweepReq>, IMessage, IEquatable<YunShanRepeatBattleSweepReq>, IDeepCloneable<YunShanRepeatBattleSweepReq>
{
	private static readonly MessageParser<YunShanRepeatBattleSweepReq> _parser = new MessageParser<YunShanRepeatBattleSweepReq>(() => new YunShanRepeatBattleSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int RepeatIdFieldNumber = 1;

	private int RepeatId_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanRepeatBattleSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RepeatId
	{
		get
		{
			return RepeatId_;
		}
		set
		{
			RepeatId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanRepeatBattleSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public YunShanRepeatBattleSweepReq(YunShanRepeatBattleSweepReq p1)
		: this()
	{
		RepeatId_ = p1.RepeatId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanRepeatBattleSweepReq Clone()
	{
		return new YunShanRepeatBattleSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanRepeatBattleSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanRepeatBattleSweepReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RepeatId != p1.RepeatId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RepeatId != 0)
		{
			num ^= RepeatId.GetHashCode();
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
		if (RepeatId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RepeatId);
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
		if (RepeatId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RepeatId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(YunShanRepeatBattleSweepReq p1)
	{
		if (p1 != null)
		{
			if (p1.RepeatId != 0)
			{
				RepeatId = p1.RepeatId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				RepeatId = p1.ReadInt32();
			}
		}
	}
}
