using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanRefineDemonSingleFinishReq : IMessage<YunShanRefineDemonSingleFinishReq>, IMessage, IEquatable<YunShanRefineDemonSingleFinishReq>, IDeepCloneable<YunShanRefineDemonSingleFinishReq>
{
	private static readonly MessageParser<YunShanRefineDemonSingleFinishReq> _parser = new MessageParser<YunShanRefineDemonSingleFinishReq>(() => new YunShanRefineDemonSingleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int GameStatisticFieldNumber = 2;

	private ProYunShanRefineDemonSingleGameStatistic GameStatistic_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanRefineDemonSingleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public YunShanRefineDemonSingleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public YunShanRefineDemonSingleFinishReq(YunShanRefineDemonSingleFinishReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		GameStatistic_ = ((_1.GameStatistic_ != null) ? _1.GameStatistic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanRefineDemonSingleFinishReq Clone()
	{
		return new YunShanRefineDemonSingleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as YunShanRefineDemonSingleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanRefineDemonSingleFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (GameStatistic_ != null)
		{
			_1.WriteRawTag(18);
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
	public void MergeFrom(YunShanRefineDemonSingleFinishReq _1)
	{
		if (_1 == null)
		{
			return;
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
				EntryId = _1.ReadInt32();
				break;
			case 18u:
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
