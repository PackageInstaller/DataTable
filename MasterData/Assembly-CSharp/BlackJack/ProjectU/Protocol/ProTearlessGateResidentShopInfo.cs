using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateResidentShopInfo : IMessage<ProTearlessGateResidentShopInfo>, IMessage, IEquatable<ProTearlessGateResidentShopInfo>, IDeepCloneable<ProTearlessGateResidentShopInfo>
{
	private static readonly MessageParser<ProTearlessGateResidentShopInfo> _parser = new MessageParser<ProTearlessGateResidentShopInfo>(() => new ProTearlessGateResidentShopInfo());

	private UnknownFieldSet _unknownFields;

	public const int StoreItemsFieldNumber = 1;

	private static readonly FieldCodec<ProTearlessGateStoreItemInfo> _repeated_StoreItems_codec = FieldCodec.ForMessage(10u, ProTearlessGateStoreItemInfo.Parser);

	private readonly RepeatedField<ProTearlessGateStoreItemInfo> StoreItems_ = new RepeatedField<ProTearlessGateStoreItemInfo>();

	public const int RefreshNumFieldNumber = 2;

	private int RefreshNum_;

	public const int RandomRuleIdFieldNumber = 3;

	private int RandomRuleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateResidentShopInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTearlessGateStoreItemInfo> StoreItems => StoreItems_;

	[DebuggerNonUserCode]
	public int RefreshNum
	{
		get
		{
			return RefreshNum_;
		}
		set
		{
			RefreshNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomRuleId
	{
		get
		{
			return RandomRuleId_;
		}
		set
		{
			RandomRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateResidentShopInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateResidentShopInfo(ProTearlessGateResidentShopInfo _1)
		: this()
	{
		StoreItems_ = _1.StoreItems_.Clone();
		RefreshNum_ = _1.RefreshNum_;
		RandomRuleId_ = _1.RandomRuleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateResidentShopInfo Clone()
	{
		return new ProTearlessGateResidentShopInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateResidentShopInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateResidentShopInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!StoreItems_.Equals(_1.StoreItems_))
		{
			return false;
		}
		if (RefreshNum != _1.RefreshNum)
		{
			return false;
		}
		if (RandomRuleId != _1.RandomRuleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= StoreItems_.GetHashCode();
		if (RefreshNum != 0)
		{
			num ^= RefreshNum.GetHashCode();
		}
		if (RandomRuleId != 0)
		{
			num ^= RandomRuleId.GetHashCode();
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
		StoreItems_.WriteTo(_1, _repeated_StoreItems_codec);
		if (RefreshNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RefreshNum);
		}
		if (RandomRuleId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RandomRuleId);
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
		num += StoreItems_.CalculateSize(_repeated_StoreItems_codec);
		if (RefreshNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshNum);
		}
		if (RandomRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomRuleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateResidentShopInfo _1)
	{
		if (_1 != null)
		{
			StoreItems_.Add(_1.StoreItems_);
			if (_1.RefreshNum != 0)
			{
				RefreshNum = _1.RefreshNum;
			}
			if (_1.RandomRuleId != 0)
			{
				RandomRuleId = _1.RandomRuleId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				StoreItems_.AddEntriesFrom(_1, _repeated_StoreItems_codec);
				break;
			case 16u:
				RefreshNum = _1.ReadInt32();
				break;
			case 24u:
				RandomRuleId = _1.ReadInt32();
				break;
			}
		}
	}
}
