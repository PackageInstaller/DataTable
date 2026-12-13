using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanRefineDemonSingleFinishAck : IMessage<YunShanRefineDemonSingleFinishAck>, IMessage, IEquatable<YunShanRefineDemonSingleFinishAck>, IDeepCloneable<YunShanRefineDemonSingleFinishAck>
{
	private static readonly MessageParser<YunShanRefineDemonSingleFinishAck> _parser = new MessageParser<YunShanRefineDemonSingleFinishAck>(() => new YunShanRefineDemonSingleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int GameStatisticFieldNumber = 3;

	private ProYunShanRefineDemonSingleGameStatistic GameStatistic_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanRefineDemonSingleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(30);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonSingleGameStatistic GameStatistic
	{
		get
		{
			return GameStatistic_;
		}
		set
		{
			GameStatistic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanRefineDemonSingleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public YunShanRefineDemonSingleFinishAck(YunShanRefineDemonSingleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		GameStatistic_ = ((_1.GameStatistic_ != null) ? _1.GameStatistic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanRefineDemonSingleFinishAck Clone()
	{
		return new YunShanRefineDemonSingleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as YunShanRefineDemonSingleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanRefineDemonSingleFinishAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!object.Equals(GameStatistic, _1.GameStatistic))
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (GameStatistic_ != null)
		{
			num ^= GameStatistic.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (GameStatistic_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(GameStatistic);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (GameStatistic_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameStatistic);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(YunShanRefineDemonSingleFinishAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.GameStatistic_ != null)
		{
			if (GameStatistic_ == null)
			{
				GameStatistic_ = new ProYunShanRefineDemonSingleGameStatistic();
			}
			GameStatistic.MergeFrom(_1.GameStatistic);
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
				EntryId = _1.ReadInt32();
				break;
			case 26u:
				if (GameStatistic_ == null)
				{
					GameStatistic_ = new ProYunShanRefineDemonSingleGameStatistic();
				}
				_1.ReadMessage(GameStatistic_);
				break;
			}
		}
	}
}
