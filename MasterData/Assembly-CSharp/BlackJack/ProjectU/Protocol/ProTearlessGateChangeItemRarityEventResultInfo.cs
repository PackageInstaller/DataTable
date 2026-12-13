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
	public ProTearlessGateChangeItemRarityEventResultInfo(ProTearlessGateChangeItemRarityEventResultInfo _1)
		: this()
	{
		BasicEventResultInfo_ = ((_1.BasicEventResultInfo_ != null) ? _1.BasicEventResultInfo_.Clone() : null);
		FromItemIdList_ = _1.FromItemIdList_.Clone();
		ToItemList_ = _1.ToItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChangeItemRarityEventResultInfo Clone()
	{
		return new ProTearlessGateChangeItemRarityEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateChangeItemRarityEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateChangeItemRarityEventResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicEventResultInfo, _1.BasicEventResultInfo))
		{
			return false;
		}
		if (!FromItemIdList_.Equals(_1.FromItemIdList_))
		{
			return false;
		}
		if (!ToItemList_.Equals(_1.ToItemList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicEventResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicEventResultInfo);
		}
		FromItemIdList_.WriteTo(_1, _repeated_FromItemIdList_codec);
		ToItemList_.WriteTo(_1, _repeated_ToItemList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTearlessGateChangeItemRarityEventResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicEventResultInfo_ != null)
		{
			if (BasicEventResultInfo_ == null)
			{
				BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			BasicEventResultInfo.MergeFrom(_1.BasicEventResultInfo);
		}
		FromItemIdList_.Add(_1.FromItemIdList_);
		ToItemList_.Add(_1.ToItemList_);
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
				if (BasicEventResultInfo_ == null)
				{
					BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				_1.ReadMessage(BasicEventResultInfo_);
				break;
			case 16u:
			case 18u:
				FromItemIdList_.AddEntriesFrom(_1, _repeated_FromItemIdList_codec);
				break;
			case 26u:
				ToItemList_.AddEntriesFrom(_1, _repeated_ToItemList_codec);
				break;
			}
		}
	}
}
