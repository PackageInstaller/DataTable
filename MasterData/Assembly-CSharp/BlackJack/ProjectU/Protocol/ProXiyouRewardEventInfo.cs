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
	public ProXiyouRewardEventInfo(ProXiyouRewardEventInfo p1)
		: this()
	{
		BaseInfo_ = ((p1.BaseInfo_ != null) ? p1.BaseInfo_.Clone() : null);
		RewardItems_ = p1.RewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouRewardEventInfo Clone()
	{
		return new ProXiyouRewardEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouRewardEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouRewardEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, p1.BaseInfo))
		{
			return false;
		}
		if (!RewardItems_.Equals(p1.RewardItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BaseInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BaseInfo);
		}
		RewardItems_.WriteTo(p1, _repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProXiyouRewardEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProXiyouEventInfo();
			}
			BaseInfo.MergeFrom(p1.BaseInfo);
		}
		RewardItems_.Add(p1.RewardItems_);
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
			case 10u:
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProXiyouEventInfo();
				}
				p1.ReadMessage(BaseInfo_);
				break;
			case 18u:
				RewardItems_.AddEntriesFrom(p1, _repeated_RewardItems_codec);
				break;
			}
		}
	}
}
