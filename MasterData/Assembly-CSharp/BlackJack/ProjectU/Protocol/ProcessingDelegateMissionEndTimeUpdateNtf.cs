using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProcessingDelegateMissionEndTimeUpdateNtf : IMessage<ProcessingDelegateMissionEndTimeUpdateNtf>, IMessage, IEquatable<ProcessingDelegateMissionEndTimeUpdateNtf>, IDeepCloneable<ProcessingDelegateMissionEndTimeUpdateNtf>
{
	private static readonly MessageParser<ProcessingDelegateMissionEndTimeUpdateNtf> _parser = new MessageParser<ProcessingDelegateMissionEndTimeUpdateNtf>(() => new ProcessingDelegateMissionEndTimeUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int ConfigId_;

	public const int EndTimeFieldNumber = 2;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProcessingDelegateMissionEndTimeUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ConfigId
	{
		get
		{
			return ConfigId_;
		}
		set
		{
			ConfigId_ = value;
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
	public ProcessingDelegateMissionEndTimeUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public ProcessingDelegateMissionEndTimeUpdateNtf(ProcessingDelegateMissionEndTimeUpdateNtf _1)
		: this()
	{
		ConfigId_ = _1.ConfigId_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProcessingDelegateMissionEndTimeUpdateNtf Clone()
	{
		return new ProcessingDelegateMissionEndTimeUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProcessingDelegateMissionEndTimeUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProcessingDelegateMissionEndTimeUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ConfigId != _1.ConfigId)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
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
		if (ConfigId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ConfigId);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(16);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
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
	public void MergeFrom(ProcessingDelegateMissionEndTimeUpdateNtf _1)
	{
		if (_1 != null)
		{
			if (_1.ConfigId != 0)
			{
				ConfigId = _1.ConfigId;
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
				ConfigId = _1.ReadInt32();
				break;
			case 16u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
