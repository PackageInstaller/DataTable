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
	public HotSpringFinishGameReq(HotSpringFinishGameReq p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		StartRandomSeed_ = p1.StartRandomSeed_;
		Statistic_ = ((p1.Statistic_ != null) ? p1.Statistic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringFinishGameReq Clone()
	{
		return new HotSpringFinishGameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HotSpringFinishGameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringFinishGameReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (StartRandomSeed != p1.StartRandomSeed)
		{
			return false;
		}
		if (!object.Equals(Statistic, p1.Statistic))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (StartRandomSeed != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StartRandomSeed);
		}
		if (Statistic_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Statistic);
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
	public void MergeFrom(HotSpringFinishGameReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.StartRandomSeed != 0)
		{
			StartRandomSeed = p1.StartRandomSeed;
		}
		if (p1.Statistic_ != null)
		{
			if (Statistic_ == null)
			{
				Statistic_ = new ProHotSpringGameStatisticInfo();
			}
			Statistic.MergeFrom(p1.Statistic);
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				StartRandomSeed = p1.ReadInt32();
				break;
			case 26u:
				if (Statistic_ == null)
				{
					Statistic_ = new ProHotSpringGameStatisticInfo();
				}
				p1.ReadMessage(Statistic_);
				break;
			}
		}
	}
}
