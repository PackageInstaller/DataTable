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
	public YunShanRefineDemonSingleFinishAck(YunShanRefineDemonSingleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		GameStatistic_ = ((p1.GameStatistic_ != null) ? p1.GameStatistic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanRefineDemonSingleFinishAck Clone()
	{
		return new YunShanRefineDemonSingleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanRefineDemonSingleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanRefineDemonSingleFinishAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!object.Equals(GameStatistic, p1.GameStatistic))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (GameStatistic_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(GameStatistic);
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
	public void MergeFrom(YunShanRefineDemonSingleFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.GameStatistic_ != null)
		{
			if (GameStatistic_ == null)
			{
				GameStatistic_ = new ProYunShanRefineDemonSingleGameStatistic();
			}
			GameStatistic.MergeFrom(p1.GameStatistic);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 26u:
				if (GameStatistic_ == null)
				{
					GameStatistic_ = new ProYunShanRefineDemonSingleGameStatistic();
				}
				p1.ReadMessage(GameStatistic_);
				break;
			}
		}
	}
}
