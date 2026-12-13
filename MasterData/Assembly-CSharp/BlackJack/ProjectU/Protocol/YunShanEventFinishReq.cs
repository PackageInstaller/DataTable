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
	public YunShanEventFinishReq(YunShanEventFinishReq _1)
		: this()
	{
		EventId_ = _1.EventId_;
		BattleParam_ = ((_1.BattleParam_ != null) ? _1.BattleParam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanEventFinishReq Clone()
	{
		return new YunShanEventFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as YunShanEventFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanEventFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (!object.Equals(BattleParam, _1.BattleParam))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EventId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventId);
		}
		if (BattleParam_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BattleParam);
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
	public void MergeFrom(YunShanEventFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.BattleParam_ != null)
		{
			if (BattleParam_ == null)
			{
				BattleParam_ = new ProYunShanEventBattleParam();
			}
			BattleParam.MergeFrom(_1.BattleParam);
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
				EventId = _1.ReadInt32();
				break;
			case 18u:
				if (BattleParam_ == null)
				{
					BattleParam_ = new ProYunShanEventBattleParam();
				}
				_1.ReadMessage(BattleParam_);
				break;
			}
		}
	}
}
