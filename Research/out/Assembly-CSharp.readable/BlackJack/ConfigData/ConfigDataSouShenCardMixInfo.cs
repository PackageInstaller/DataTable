using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCardMixInfo : IMessage<ConfigDataSouShenCardMixInfo>, IMessage, IEquatable<ConfigDataSouShenCardMixInfo>, IDeepCloneable<ConfigDataSouShenCardMixInfo>
{
	private Dictionary<int, int> CardCountDict;

	private static readonly MessageParser<ConfigDataSouShenCardMixInfo> _parser = new MessageParser<ConfigDataSouShenCardMixInfo>(() => new ConfigDataSouShenCardMixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CardIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CardIds_ = CommonFields.DefaultInts;

	public const int MixedCardIdFieldNumber = 4;

	private int MixedCardId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCardMixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCardMixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CardIds => CardIds_;

	[DebuggerNonUserCode]
	public int MixedCardId
	{
		get
		{
			return MixedCardId_;
		}
		set
		{
			MixedCardId_ = value;
		}
	}

	public Dictionary<int, int> GetMixCardCountDict()
	{
		if (CardCountDict == null)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int cardId in CardIds)
			{
				if (dictionary.ContainsKey(cardId))
				{
					dictionary.get_Item(cardId)++;
				}
				else
				{
					dictionary.set_Item(cardId, 1);
				}
			}
			CardCountDict = dictionary;
		}
		return CardCountDict;
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardMixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardMixInfo(ConfigDataSouShenCardMixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardIds_ = p1.CardIds_.Clone();
		MixedCardId_ = p1.MixedCardId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardMixInfo Clone()
	{
		return new ConfigDataSouShenCardMixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenCardMixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardMixInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!CardIds_.Equals(p1.CardIds_))
		{
			return false;
		}
		if (MixedCardId != p1.MixedCardId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= CardIds_.GetHashCode();
		if (MixedCardId != 0)
		{
			num ^= MixedCardId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		CardIds_.WriteTo(p1, _repeated_CardIds_codec);
		if (MixedCardId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MixedCardId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += CardIds_.CalculateSize(_repeated_CardIds_codec);
		if (MixedCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MixedCardId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenCardMixInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CardIds_ == CommonFields.DefaultInts)
		{
			CardIds_ = CommonFields.TempInts;
			CardIds_.Add(p1.CardIds_);
			if (CardIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardIds_.Add(p1.CardIds_);
		}
		if (p1.MixedCardId != 0)
		{
			MixedCardId = p1.MixedCardId;
		}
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (CardIds_ == CommonFields.DefaultInts)
				{
					CardIds_ = CommonFields.TempInts;
					CardIds_.AddEntriesFrom(p1, _repeated_CardIds_codec);
					if (CardIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardIds_.AddEntriesFrom(p1, _repeated_CardIds_codec);
				}
				break;
			case 32u:
				MixedCardId = p1.ReadInt32();
				break;
			}
		}
	}
}
