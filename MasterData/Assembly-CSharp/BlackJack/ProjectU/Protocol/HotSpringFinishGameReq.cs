using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HotSpringFinishGameReq : IMessage<HotSpringFinishGameReq>, IMessage, IEquatable<HotSpringFinishGameReq>, IDeepCloneable<HotSpringFinishGameReq>
{
	private static readonly MessageParser<HotSpringFinishGameReq> _parser = new MessageParser<HotSpringFinishGameReq>(() => new HotSpringFinishGameReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int StartRandomSeedFieldNumber = 2;

	private int StartRandomSeed_;

	public const int StatisticFieldNumber = 3;

	private ProHotSpringGameStatisticInfo Statistic_;

	[DebuggerNonUserCode]
	public static MessageParser<HotSpringFinishGameReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HotSpringReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int StartRandomSeed
	{
		get
		{
			return StartRandomSeed_;
		}
		set
		{
			StartRandomSeed_ = value;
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
	public HotSpringFinishGameReq()
	{
	}

	[DebuggerNonUserCode]
	public HotSpringFinishGameReq(HotSpringFinishGameReq _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		StartRandomSeed_ = _1.StartRandomSeed_;
		Statistic_ = ((_1.Statistic_ != null) ? _1.Statistic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringFinishGameReq Clone()
	{
		return new HotSpringFinishGameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HotSpringFinishGameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringFinishGameReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (StartRandomSeed != _1.StartRandomSeed)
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (StartRandomSeed != 0)
		{
			num ^= StartRandomSeed.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (StartRandomSeed != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StartRandomSeed);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (StartRandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartRandomSeed);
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
	public void MergeFrom(HotSpringFinishGameReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.StartRandomSeed != 0)
		{
			StartRandomSeed = _1.StartRandomSeed;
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				StartRandomSeed = _1.ReadInt32();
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
