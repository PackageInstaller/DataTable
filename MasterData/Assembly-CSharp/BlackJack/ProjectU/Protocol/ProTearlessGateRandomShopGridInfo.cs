using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateRandomShopGridInfo : IMessage<ProTearlessGateRandomShopGridInfo>, IMessage, IEquatable<ProTearlessGateRandomShopGridInfo>, IDeepCloneable<ProTearlessGateRandomShopGridInfo>
{
	private static readonly MessageParser<ProTearlessGateRandomShopGridInfo> _parser = new MessageParser<ProTearlessGateRandomShopGridInfo>(() => new ProTearlessGateRandomShopGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int RandomRuleIdFieldNumber = 1;

	private int RandomRuleId_;

	public const int StoreItemsFieldNumber = 2;

	private static readonly FieldCodec<ProTearlessGateStoreItemInfo> _repeated_StoreItems_codec = FieldCodec.ForMessage(18u, ProTearlessGateStoreItemInfo.Parser);

	private readonly RepeatedField<ProTearlessGateStoreItemInfo> StoreItems_ = new RepeatedField<ProTearlessGateStoreItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateRandomShopGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<ProTearlessGateStoreItemInfo> StoreItems => StoreItems_;

	[DebuggerNonUserCode]
	public ProTearlessGateRandomShopGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateRandomShopGridInfo(ProTearlessGateRandomShopGridInfo _1)
		: this()
	{
		RandomRuleId_ = _1.RandomRuleId_;
		StoreItems_ = _1.StoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateRandomShopGridInfo Clone()
	{
		return new ProTearlessGateRandomShopGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateRandomShopGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateRandomShopGridInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RandomRuleId != _1.RandomRuleId)
		{
			return false;
		}
		if (!StoreItems_.Equals(_1.StoreItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RandomRuleId != 0)
		{
			num ^= RandomRuleId.GetHashCode();
		}
		num ^= StoreItems_.GetHashCode();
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
		if (RandomRuleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RandomRuleId);
		}
		StoreItems_.WriteTo(_1, _repeated_StoreItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RandomRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomRuleId);
		}
		num += StoreItems_.CalculateSize(_repeated_StoreItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateRandomShopGridInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RandomRuleId != 0)
			{
				RandomRuleId = _1.RandomRuleId;
			}
			StoreItems_.Add(_1.StoreItems_);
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
			case 8u:
				RandomRuleId = _1.ReadInt32();
				break;
			case 18u:
				StoreItems_.AddEntriesFrom(_1, _repeated_StoreItems_codec);
				break;
			}
		}
	}
}
