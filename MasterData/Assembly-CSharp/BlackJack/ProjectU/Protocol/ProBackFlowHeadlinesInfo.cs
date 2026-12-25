using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBackFlowHeadlinesInfo : IMessage<ProBackFlowHeadlinesInfo>, IMessage, IEquatable<ProBackFlowHeadlinesInfo>, IDeepCloneable<ProBackFlowHeadlinesInfo>
{
	private static readonly MessageParser<ProBackFlowHeadlinesInfo> _parser = new MessageParser<ProBackFlowHeadlinesInfo>(() => new ProBackFlowHeadlinesInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int ItemIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ItemIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ItemIds_ = new RepeatedField<int>();

	public const int ReceivedRewardItemIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ReceivedRewardItemIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ReceivedRewardItemIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBackFlowHeadlinesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(335);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ItemIds => ItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedRewardItemIds => ReceivedRewardItemIds_;

	[DebuggerNonUserCode]
	public ProBackFlowHeadlinesInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBackFlowHeadlinesInfo(ProBackFlowHeadlinesInfo p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		ItemIds_ = p1.ItemIds_.Clone();
		ReceivedRewardItemIds_ = p1.ReceivedRewardItemIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBackFlowHeadlinesInfo Clone()
	{
		return new ProBackFlowHeadlinesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBackFlowHeadlinesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBackFlowHeadlinesInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (!ItemIds_.Equals(p1.ItemIds_))
		{
			return false;
		}
		if (!ReceivedRewardItemIds_.Equals(p1.ReceivedRewardItemIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ItemIds_.GetHashCode();
		num ^= ReceivedRewardItemIds_.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
		}
		ItemIds_.WriteTo(p1, _repeated_ItemIds_codec);
		ReceivedRewardItemIds_.WriteTo(p1, _repeated_ReceivedRewardItemIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += ItemIds_.CalculateSize(_repeated_ItemIds_codec);
		num += ReceivedRewardItemIds_.CalculateSize(_repeated_ReceivedRewardItemIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBackFlowHeadlinesInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			ItemIds_.Add(p1.ItemIds_);
			ReceivedRewardItemIds_.Add(p1.ReceivedRewardItemIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				ActivityId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				ItemIds_.AddEntriesFrom(p1, _repeated_ItemIds_codec);
				break;
			case 24u:
			case 26u:
				ReceivedRewardItemIds_.AddEntriesFrom(p1, _repeated_ReceivedRewardItemIds_codec);
				break;
			}
		}
	}
}
