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
	public GetRechargeBenefitInfoAck(GetRechargeBenefitInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceId_ = _1.InstanceId_;
		ActivityInfo_ = ((_1.ActivityInfo_ != null) ? _1.ActivityInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetRechargeBenefitInfoAck Clone()
	{
		return new GetRechargeBenefitInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetRechargeBenefitInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetRechargeBenefitInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(ActivityInfo, _1.ActivityInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
		}
		if (ActivityInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(ActivityInfo);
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
	public void MergeFrom(GetRechargeBenefitInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.ActivityInfo_ != null)
		{
			if (ActivityInfo_ == null)
			{
				ActivityInfo_ = new ProRechargeBenefitOperationalActivityInfo();
			}
			ActivityInfo.MergeFrom(_1.ActivityInfo);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				InstanceId = _1.ReadUInt64();
				break;
			case 26u:
				if (ActivityInfo_ == null)
				{
					ActivityInfo_ = new ProRechargeBenefitOperationalActivityInfo();
				}
				_1.ReadMessage(ActivityInfo_);
				break;
			}
		}
	}
}
