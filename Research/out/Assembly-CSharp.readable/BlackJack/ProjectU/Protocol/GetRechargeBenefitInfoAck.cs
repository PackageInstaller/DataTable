using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetRechargeBenefitInfoAck : IMessage<GetRechargeBenefitInfoAck>, IMessage, IEquatable<GetRechargeBenefitInfoAck>, IDeepCloneable<GetRechargeBenefitInfoAck>
{
	private static readonly MessageParser<GetRechargeBenefitInfoAck> _parser = new MessageParser<GetRechargeBenefitInfoAck>(() => new GetRechargeBenefitInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int ActivityInfoFieldNumber = 3;

	private ProRechargeBenefitOperationalActivityInfo ActivityInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GetRechargeBenefitInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRechargeBenefitOperationalActivityInfo ActivityInfo
	{
		get
		{
			return ActivityInfo_;
		}
		set
		{
			ActivityInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetRechargeBenefitInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GetRechargeBenefitInfoAck(GetRechargeBenefitInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		InstanceId_ = p1.InstanceId_;
		ActivityInfo_ = ((p1.ActivityInfo_ != null) ? p1.ActivityInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetRechargeBenefitInfoAck Clone()
	{
		return new GetRechargeBenefitInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetRechargeBenefitInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetRechargeBenefitInfoAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(ActivityInfo, p1.ActivityInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (ActivityInfo_ != null)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(InstanceId);
		}
		if (ActivityInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(ActivityInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (ActivityInfo_ != null)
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
	public void MergeFrom(GetRechargeBenefitInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.ActivityInfo_ != null)
		{
			if (ActivityInfo_ == null)
			{
				ActivityInfo_ = new ProRechargeBenefitOperationalActivityInfo();
			}
			ActivityInfo.MergeFrom(p1.ActivityInfo);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				InstanceId = p1.ReadUInt64();
				break;
			case 26u:
				if (ActivityInfo_ == null)
				{
					ActivityInfo_ = new ProRechargeBenefitOperationalActivityInfo();
				}
				p1.ReadMessage(ActivityInfo_);
				break;
			}
		}
	}
}
