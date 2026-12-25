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
	public YunShanRefineDemonSingleFinishReq(YunShanRefineDemonSingleFinishReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		GameStatistic_ = ((p1.GameStatistic_ != null) ? p1.GameStatistic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanRefineDemonSingleFinishReq Clone()
	{
		return new YunShanRefineDemonSingleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanRefineDemonSingleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanRefineDemonSingleFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (GameStatistic_ != null)
		{
			p1.WriteRawTag(18);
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
	public void MergeFrom(YunShanRefineDemonSingleFinishReq p1)
	{
		if (p1 == null)
		{
			return;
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
				EntryId = p1.ReadInt32();
				break;
			case 18u:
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
