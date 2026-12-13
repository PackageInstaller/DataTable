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
	public ProNoviceSpeedBuffInfo(ProNoviceSpeedBuffInfo _1)
		: this()
	{
		SrcActivityId_ = _1.SrcActivityId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProNoviceSpeedBuffInfo Clone()
	{
		return new ProNoviceSpeedBuffInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProNoviceSpeedBuffInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProNoviceSpeedBuffInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SrcActivityId != _1.SrcActivityId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SrcActivityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SrcActivityId);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(EndTime);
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
	public void MergeFrom(ProNoviceSpeedBuffInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SrcActivityId != 0)
			{
				SrcActivityId = _1.SrcActivityId;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				SrcActivityId = _1.ReadInt32();
				break;
			case 16u:
				StartTime = _1.ReadInt64();
				break;
			case 24u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
