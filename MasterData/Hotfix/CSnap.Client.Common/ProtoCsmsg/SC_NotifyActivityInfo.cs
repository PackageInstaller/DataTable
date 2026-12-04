using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyActivityInfo : IMessage<SC_NotifyActivityInfo>, IMessage, IEquatable<SC_NotifyActivityInfo>, IDeepCloneable<SC_NotifyActivityInfo>
{
	private static readonly MessageParser<SC_NotifyActivityInfo> _parser = new MessageParser<SC_NotifyActivityInfo>(() => new SC_NotifyActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityInfoFieldNumber = 1;

	private ActivityInfo activityInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ActivityInfo ActivityInfo
	{
		get
		{
			return activityInfo_;
		}
		set
		{
			activityInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityInfo(SC_NotifyActivityInfo other)
		: this()
	{
		activityInfo_ = ((other.activityInfo_ != null) ? other.activityInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityInfo Clone()
	{
		return new SC_NotifyActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActivityInfo, other.ActivityInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (activityInfo_ != null)
		{
			num ^= ActivityInfo.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (activityInfo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(ActivityInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (activityInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ActivityInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.activityInfo_ != null)
		{
			if (activityInfo_ == null)
			{
				ActivityInfo = new ActivityInfo();
			}
			ActivityInfo.MergeFrom(other.ActivityInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (activityInfo_ == null)
			{
				ActivityInfo = new ActivityInfo();
			}
			input.ReadMessage(ActivityInfo);
		}
	}
}
