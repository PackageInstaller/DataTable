using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouRewardEventInfo : IMessage<ProXiyouRewardEventInfo>, IMessage, IEquatable<ProXiyouRewardEventInfo>, IDeepCloneable<ProXiyouRewardEventInfo>
{
	private static readonly MessageParser<ProXiyouRewardEventInfo> _parser = new MessageParser<ProXiyouRewardEventInfo>(() => new ProXiyouRewardEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseInfoFieldNumber = 1;

	private ProXiyouEventInfo BaseInfo_;

	public const int RewardItemsFieldNumber = 2;

	private static readonly FieldCodec<ProXiyouRewardEventItemInfo> _repeated_RewardItems_codec = FieldCodec.ForMessage(18u, ProXiyouRewardEventItemInfo.Parser);

	private readonly RepeatedField<ProXiyouRewardEventItemInfo> RewardItems_ = new RepeatedField<ProXiyouRewardEventItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouRewardEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(365);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProXiyouEventInfo BaseInfo
	{
		get
		{
			return BaseInfo_;
		}
		set
		{
			BaseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouRewardEventItemInfo> RewardItems => RewardItems_;

	[DebuggerNonUserCode]
	public ProXiyouRewardEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouRewardEventInfo(ProXiyouRewardEventInfo _1)
		: this()
	{
		BaseInfo_ = ((_1.BaseInfo_ != null) ? _1.BaseInfo_.Clone() : null);
		RewardItems_ = _1.RewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouRewardEventInfo Clone()
	{
		return new ProXiyouRewardEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouRewardEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouRewardEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, _1.BaseInfo))
		{
			return false;
		}
		if (!RewardItems_.Equals(_1.RewardItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BaseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
		}
		num ^= RewardItems_.GetHashCode();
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
		if (BaseInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BaseInfo);
		}
		RewardItems_.WriteTo(_1, _repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BaseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		num += RewardItems_.CalculateSize(_repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouRewardEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProXiyouEventInfo();
			}
			BaseInfo.MergeFrom(_1.BaseInfo);
		}
		RewardItems_.Add(_1.RewardItems_);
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
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProXiyouEventInfo();
				}
				_1.ReadMessage(BaseInfo_);
				break;
			case 18u:
				RewardItems_.AddEntriesFrom(_1, _repeated_RewardItems_codec);
				break;
			}
		}
	}
}
