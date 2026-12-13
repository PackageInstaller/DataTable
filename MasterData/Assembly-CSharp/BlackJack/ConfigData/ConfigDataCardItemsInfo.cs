using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardItemsInfo : IMessage<ConfigDataCardItemsInfo>, IMessage, IEquatable<ConfigDataCardItemsInfo>, IDeepCloneable<ConfigDataCardItemsInfo>
{
	private static readonly MessageParser<ConfigDataCardItemsInfo> _parser = new MessageParser<ConfigDataCardItemsInfo>(() => new ConfigDataCardItemsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardItemsFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_CardItems_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> CardItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardItemsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardItemsInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> CardItems => CardItems_;

	[DebuggerNonUserCode]
	public ConfigDataCardItemsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardItemsInfo(ConfigDataCardItemsInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardItems_ = _1.CardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardItemsInfo Clone()
	{
		return new ConfigDataCardItemsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCardItemsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardItemsInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!CardItems_.Equals(_1.CardItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= CardItems_.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		CardItems_.WriteTo(_1, _repeated_CardItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += CardItems_.CalculateSize(_repeated_CardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardItemsInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CardItems_ == CommonFields.DefaultItemInfos)
		{
			CardItems_ = CommonFields.TempItemInfos;
			CardItems_.Add(_1.CardItems_);
			if (CardItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				CardItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			CardItems_.Add(_1.CardItems_);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				if (CardItems_ == CommonFields.DefaultItemInfos)
				{
					CardItems_ = CommonFields.TempItemInfos;
					CardItems_.AddEntriesFrom(_1, _repeated_CardItems_codec);
					if (CardItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						CardItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					CardItems_.AddEntriesFrom(_1, _repeated_CardItems_codec);
				}
				break;
			}
		}
	}
}
