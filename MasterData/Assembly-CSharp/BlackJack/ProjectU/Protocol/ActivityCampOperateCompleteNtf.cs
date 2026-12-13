using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ActivityCampOperateCompleteNtf : IMessage<ActivityCampOperateCompleteNtf>, IMessage, IEquatable<ActivityCampOperateCompleteNtf>, IDeepCloneable<ActivityCampOperateCompleteNtf>
{
	private static readonly MessageParser<ActivityCampOperateCompleteNtf> _parser = new MessageParser<ActivityCampOperateCompleteNtf>(() => new ActivityCampOperateCompleteNtf());

	private UnknownFieldSet _unknownFields;

	public const int OperationInfoFieldNumber = 1;

	private ProActivityOperationInfo OperationInfo_;

	public const int RewardsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ActivityCampOperateCompleteNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityCampReflection.Descriptor.MessageTypes.get_Item(6);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ActivityCampOperateCompleteNtf()
	{
	}

	[DebuggerNonUserCode]
	public ActivityCampOperateCompleteNtf(ActivityCampOperateCompleteNtf _1)
		: this()
	{
		OperationInfo_ = ((_1.OperationInfo_ != null) ? _1.OperationInfo_.Clone() : null);
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCampOperateCompleteNtf Clone()
	{
		return new ActivityCampOperateCompleteNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ActivityCampOperateCompleteNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCampOperateCompleteNtf _1)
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
		if (!Rewards_.Equals(_1.Rewards_))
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
		num ^= Rewards_.GetHashCode();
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
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityCampOperateCompleteNtf _1)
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
		Rewards_.Add(_1.Rewards_);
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
			case 10u:
				if (OperationInfo_ == null)
				{
					OperationInfo_ = new ProActivityOperationInfo();
				}
				_1.ReadMessage(OperationInfo_);
				break;
			case 18u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
