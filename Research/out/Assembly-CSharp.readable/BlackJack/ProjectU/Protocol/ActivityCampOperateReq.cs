using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ActivityCampOperateReq : IMessage<ActivityCampOperateReq>, IMessage, IEquatable<ActivityCampOperateReq>, IDeepCloneable<ActivityCampOperateReq>
{
	private static readonly MessageParser<ActivityCampOperateReq> _parser = new MessageParser<ActivityCampOperateReq>(() => new ActivityCampOperateReq());

	private UnknownFieldSet _unknownFields;

	public const int OperationInfoFieldNumber = 1;

	private ProActivityOperationInfo OperationInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityCampOperateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityCampReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProActivityOperationInfo OperationInfo
	{
		get
		{
			return OperationInfo_;
		}
		set
		{
			OperationInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityCampOperateReq()
	{
	}

	[DebuggerNonUserCode]
	public ActivityCampOperateReq(ActivityCampOperateReq p1)
		: this()
	{
		OperationInfo_ = ((p1.OperationInfo_ != null) ? p1.OperationInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCampOperateReq Clone()
	{
		return new ActivityCampOperateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ActivityCampOperateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCampOperateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(OperationInfo, p1.OperationInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OperationInfo_ != null)
		{
			num ^= OperationInfo.GetHashCode();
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
		if (OperationInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(OperationInfo);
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
		if (OperationInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OperationInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityCampOperateReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.OperationInfo_ != null)
		{
			if (OperationInfo_ == null)
			{
				OperationInfo_ = new ProActivityOperationInfo();
			}
			OperationInfo.MergeFrom(p1.OperationInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (OperationInfo_ == null)
			{
				OperationInfo_ = new ProActivityOperationInfo();
			}
			p1.ReadMessage(OperationInfo_);
		}
	}
}
