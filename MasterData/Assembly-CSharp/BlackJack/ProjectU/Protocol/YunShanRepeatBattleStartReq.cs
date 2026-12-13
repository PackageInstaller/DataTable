using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanRepeatBattleStartReq : IMessage<YunShanRepeatBattleStartReq>, IMessage, IEquatable<YunShanRepeatBattleStartReq>, IDeepCloneable<YunShanRepeatBattleStartReq>
{
	private static readonly MessageParser<YunShanRepeatBattleStartReq> _parser = new MessageParser<YunShanRepeatBattleStartReq>(() => new YunShanRepeatBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int RepeatIdFieldNumber = 1;

	private int RepeatId_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanRepeatBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(16);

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
	public YunShanRepeatBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public YunShanRepeatBattleStartReq(YunShanRepeatBattleStartReq _1)
		: this()
	{
		RepeatId_ = _1.RepeatId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanRepeatBattleStartReq Clone()
	{
		return new YunShanRepeatBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as YunShanRepeatBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanRepeatBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RepeatId != _1.RepeatId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RepeatId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RepeatId);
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
	public void MergeFrom(YunShanRepeatBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.RepeatId != 0)
			{
				RepeatId = _1.RepeatId;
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
				RepeatId = _1.ReadInt32();
			}
		}
	}
}
