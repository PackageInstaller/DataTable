using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HotSpringFinishGameAck : IMessage<HotSpringFinishGameAck>, IMessage, IEquatable<HotSpringFinishGameAck>, IDeepCloneable<HotSpringFinishGameAck>
{
	private static readonly MessageParser<HotSpringFinishGameAck> _parser = new MessageParser<HotSpringFinishGameAck>(() => new HotSpringFinishGameAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int StatisticFieldNumber = 3;

	private ProHotSpringGameStatisticInfo Statistic_;

	[DebuggerNonUserCode]
	public static MessageParser<HotSpringFinishGameAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HotSpringReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHotSpringGameStatisticInfo Statistic
	{
		get
		{
			return Statistic_;
		}
		set
		{
			Statistic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HotSpringFinishGameAck()
	{
	}

	[DebuggerNonUserCode]
	public HotSpringFinishGameAck(HotSpringFinishGameAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		Statistic_ = ((_1.Statistic_ != null) ? _1.Statistic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringFinishGameAck Clone()
	{
		return new HotSpringFinishGameAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HotSpringFinishGameAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringFinishGameAck _1)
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
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (!object.Equals(Statistic, _1.Statistic))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (Statistic_ != null)
		{
			num ^= Statistic.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (Statistic_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Statistic);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (Statistic_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Statistic);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HotSpringFinishGameAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.Statistic_ != null)
		{
			if (Statistic_ == null)
			{
				Statistic_ = new ProHotSpringGameStatisticInfo();
			}
			Statistic.MergeFrom(_1.Statistic);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				LevelId = _1.ReadInt32();
				break;
			case 26u:
				if (Statistic_ == null)
				{
					Statistic_ = new ProHotSpringGameStatisticInfo();
				}
				_1.ReadMessage(Statistic_);
				break;
			}
		}
	}
}
