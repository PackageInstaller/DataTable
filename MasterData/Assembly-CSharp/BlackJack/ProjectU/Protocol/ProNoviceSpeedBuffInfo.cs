using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProNoviceSpeedBuffInfo : IMessage<ProNoviceSpeedBuffInfo>, IMessage, IEquatable<ProNoviceSpeedBuffInfo>, IDeepCloneable<ProNoviceSpeedBuffInfo>
{
	private static readonly MessageParser<ProNoviceSpeedBuffInfo> _parser = new MessageParser<ProNoviceSpeedBuffInfo>(() => new ProNoviceSpeedBuffInfo());

	private UnknownFieldSet _unknownFields;

	public const int SrcActivityIdFieldNumber = 1;

	private int SrcActivityId_;

	public const int StartTimeFieldNumber = 2;

	private long StartTime_;

	public const int EndTimeFieldNumber = 3;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProNoviceSpeedBuffInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SrcActivityId
	{
		get
		{
			return SrcActivityId_;
		}
		set
		{
			SrcActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProNoviceSpeedBuffInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProNoviceSpeedBuffInfo(ProNoviceSpeedBuffInfo p1)
		: this()
	{
		SrcActivityId_ = p1.SrcActivityId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProNoviceSpeedBuffInfo Clone()
	{
		return new ProNoviceSpeedBuffInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProNoviceSpeedBuffInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProNoviceSpeedBuffInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SrcActivityId != p1.SrcActivityId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SrcActivityId != 0)
		{
			num ^= SrcActivityId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		if (SrcActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SrcActivityId);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(EndTime);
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
		if (SrcActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SrcActivityId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProNoviceSpeedBuffInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SrcActivityId != 0)
			{
				SrcActivityId = p1.SrcActivityId;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				SrcActivityId = p1.ReadInt32();
				break;
			case 16u:
				StartTime = p1.ReadInt64();
				break;
			case 24u:
				EndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
