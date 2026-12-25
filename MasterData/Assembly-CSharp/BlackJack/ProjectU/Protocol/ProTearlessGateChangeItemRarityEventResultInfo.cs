using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateChangeItemRarityEventResultInfo : IMessage<ProTearlessGateChangeItemRarityEventResultInfo>, IMessage, IEquatable<ProTearlessGateChangeItemRarityEventResultInfo>, IDeepCloneable<ProTearlessGateChangeItemRarityEventResultInfo>
{
	private static readonly MessageParser<ProTearlessGateChangeItemRarityEventResultInfo> _parser = new MessageParser<ProTearlessGateChangeItemRarityEventResultInfo>(() => new ProTearlessGateChangeItemRarityEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicEventResultInfoFieldNumber = 1;

	private ProTearlessGateEventResultInfo BasicEventResultInfo_;

	public const int FromItemIdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FromItemIdList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FromItemIdList_ = new RepeatedField<int>();

	public const int ToItemListFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ToItemList_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ToItemList_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateChangeItemRarityEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateEventResultInfo BasicEventResultInfo
	{
		get
		{
			return BasicEventResultInfo_;
		}
		set
		{
			BasicEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FromItemIdList => FromItemIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ToItemList => ToItemList_;

	[DebuggerNonUserCode]
	public ProTearlessGateChangeItemRarityEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChangeItemRarityEventResultInfo(ProTearlessGateChangeItemRarityEventResultInfo p1)
		: this()
	{
		BasicEventResultInfo_ = ((p1.BasicEventResultInfo_ != null) ? p1.BasicEventResultInfo_.Clone() : null);
		FromItemIdList_ = p1.FromItemIdList_.Clone();
		ToItemList_ = p1.ToItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChangeItemRarityEventResultInfo Clone()
	{
		return new ProTearlessGateChangeItemRarityEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateChangeItemRarityEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateChangeItemRarityEventResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicEventResultInfo, p1.BasicEventResultInfo))
		{
			return false;
		}
		if (!FromItemIdList_.Equals(p1.FromItemIdList_))
		{
			return false;
		}
		if (!ToItemList_.Equals(p1.ToItemList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicEventResultInfo_ != null)
		{
			num ^= BasicEventResultInfo.GetHashCode();
		}
		num ^= FromItemIdList_.GetHashCode();
		num ^= ToItemList_.GetHashCode();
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
		if (BasicEventResultInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicEventResultInfo);
		}
		FromItemIdList_.WriteTo(p1, _repeated_FromItemIdList_codec);
		ToItemList_.WriteTo(p1, _repeated_ToItemList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BasicEventResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicEventResultInfo);
		}
		num += FromItemIdList_.CalculateSize(_repeated_FromItemIdList_codec);
		num += ToItemList_.CalculateSize(_repeated_ToItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateChangeItemRarityEventResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicEventResultInfo_ != null)
		{
			if (BasicEventResultInfo_ == null)
			{
				BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			BasicEventResultInfo.MergeFrom(p1.BasicEventResultInfo);
		}
		FromItemIdList_.Add(p1.FromItemIdList_);
		ToItemList_.Add(p1.ToItemList_);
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
				if (BasicEventResultInfo_ == null)
				{
					BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				p1.ReadMessage(BasicEventResultInfo_);
				break;
			case 16u:
			case 18u:
				FromItemIdList_.AddEntriesFrom(p1, _repeated_FromItemIdList_codec);
				break;
			case 26u:
				ToItemList_.AddEntriesFrom(p1, _repeated_ToItemList_codec);
				break;
			}
		}
	}
}
