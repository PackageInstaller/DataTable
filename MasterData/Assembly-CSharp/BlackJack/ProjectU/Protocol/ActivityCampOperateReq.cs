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
	public ActivityCampOperateReq(ActivityCampOperateReq _1)
		: this()
	{
		OperationInfo_ = ((_1.OperationInfo_ != null) ? _1.OperationInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCampOperateReq Clone()
	{
		return new ActivityCampOperateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ActivityCampOperateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCampOperateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(OperationInfo, _1.OperationInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (OperationInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(OperationInfo);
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
	public void MergeFrom(ActivityCampOperateReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.OperationInfo_ != null)
		{
			if (OperationInfo_ == null)
			{
				OperationInfo_ = new ProActivityOperationInfo();
			}
			OperationInfo.MergeFrom(_1.OperationInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (OperationInfo_ == null)
			{
				OperationInfo_ = new ProActivityOperationInfo();
			}
			_1.ReadMessage(OperationInfo_);
		}
	}
}
