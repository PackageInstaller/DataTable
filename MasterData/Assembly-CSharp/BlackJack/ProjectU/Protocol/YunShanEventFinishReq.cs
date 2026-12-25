using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanEventFinishReq : IMessage<YunShanEventFinishReq>, IMessage, IEquatable<YunShanEventFinishReq>, IDeepCloneable<YunShanEventFinishReq>
{
	private static readonly MessageParser<YunShanEventFinishReq> _parser = new MessageParser<YunShanEventFinishReq>(() => new YunShanEventFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int BattleParamFieldNumber = 2;

	private ProYunShanEventBattleParam BattleParam_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanEventFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(10);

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
	public ProYunShanEventBattleParam BattleParam
	{
		get
		{
			return BattleParam_;
		}
		set
		{
			BattleParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanEventFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public YunShanEventFinishReq(YunShanEventFinishReq p1)
		: this()
	{
		EventId_ = p1.EventId_;
		BattleParam_ = ((p1.BattleParam_ != null) ? p1.BattleParam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanEventFinishReq Clone()
	{
		return new YunShanEventFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanEventFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanEventFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (!object.Equals(BattleParam, p1.BattleParam))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (BattleParam_ != null)
		{
			num ^= BattleParam.GetHashCode();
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
		if (EventId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EventId);
		}
		if (BattleParam_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(BattleParam);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (BattleParam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(YunShanEventFinishReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		if (p1.BattleParam_ != null)
		{
			if (BattleParam_ == null)
			{
				BattleParam_ = new ProYunShanEventBattleParam();
			}
			BattleParam.MergeFrom(p1.BattleParam);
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
				EventId = p1.ReadInt32();
				break;
			case 18u:
				if (BattleParam_ == null)
				{
					BattleParam_ = new ProYunShanEventBattleParam();
				}
				p1.ReadMessage(BattleParam_);
				break;
			}
		}
	}
}
