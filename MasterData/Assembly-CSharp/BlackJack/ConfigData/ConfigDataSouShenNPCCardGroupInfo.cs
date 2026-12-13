using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenNPCCardGroupInfo : IMessage<ConfigDataSouShenNPCCardGroupInfo>, IMessage, IEquatable<ConfigDataSouShenNPCCardGroupInfo>, IDeepCloneable<ConfigDataSouShenNPCCardGroupInfo>
{
	private List<ConfigDataSouShenNPCCardGroupCharInfo> m_charInfos = new List<ConfigDataSouShenNPCCardGroupCharInfo>();

	private static readonly MessageParser<ConfigDataSouShenNPCCardGroupInfo> _parser = new MessageParser<ConfigDataSouShenNPCCardGroupInfo>(() => new ConfigDataSouShenNPCCardGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OriginalCardsInfoFieldNumber = 3;

	private static readonly FieldCodec<NPCOriginalCardInfo> _repeated_OriginalCardsInfo_codec = FieldCodec.ForMessage(26u, NPCOriginalCardInfo.Parser);

	private RepeatedField<NPCOriginalCardInfo> OriginalCardsInfo_ = CommonFields.DefaultNPCOriginalCardInfos;

	public const int CharCardsInfoFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CharCardsInfo_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> CharCardsInfo_ = CommonFields.DefaultInts;

	public const int FixedCardSequenceFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_FixedCardSequence_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> FixedCardSequence_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenNPCCardGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenNPCCardGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<NPCOriginalCardInfo> OriginalCardsInfo => OriginalCardsInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CharCardsInfo => CharCardsInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FixedCardSequence => FixedCardSequence_;

	public void RegistCharInfo(ConfigDataSouShenNPCCardGroupCharInfo _1)
	{
		m_charInfos.Add(_1);
	}

	public IEnumerable<ConfigDataSouShenNPCCardGroupCharInfo> GetCharInfos()
	{
		return m_charInfos;
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenNPCCardGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenNPCCardGroupInfo(ConfigDataSouShenNPCCardGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		OriginalCardsInfo_ = _1.OriginalCardsInfo_.Clone();
		CharCardsInfo_ = _1.CharCardsInfo_.Clone();
		FixedCardSequence_ = _1.FixedCardSequence_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenNPCCardGroupInfo Clone()
	{
		return new ConfigDataSouShenNPCCardGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenNPCCardGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenNPCCardGroupInfo _1)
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
		if (!OriginalCardsInfo_.Equals(_1.OriginalCardsInfo_))
		{
			return false;
		}
		if (!CharCardsInfo_.Equals(_1.CharCardsInfo_))
		{
			return false;
		}
		if (!FixedCardSequence_.Equals(_1.FixedCardSequence_))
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
		num ^= OriginalCardsInfo_.GetHashCode();
		num ^= CharCardsInfo_.GetHashCode();
		num ^= FixedCardSequence_.GetHashCode();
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
		OriginalCardsInfo_.WriteTo(_1, _repeated_OriginalCardsInfo_codec);
		CharCardsInfo_.WriteTo(_1, _repeated_CharCardsInfo_codec);
		FixedCardSequence_.WriteTo(_1, _repeated_FixedCardSequence_codec);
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
		num += OriginalCardsInfo_.CalculateSize(_repeated_OriginalCardsInfo_codec);
		num += CharCardsInfo_.CalculateSize(_repeated_CharCardsInfo_codec);
		num += FixedCardSequence_.CalculateSize(_repeated_FixedCardSequence_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenNPCCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (OriginalCardsInfo_ == CommonFields.DefaultNPCOriginalCardInfos)
		{
			OriginalCardsInfo_ = CommonFields.TempNPCOriginalCardInfos;
			OriginalCardsInfo_.Add(_1.OriginalCardsInfo_);
			if (OriginalCardsInfo_.Count != 0)
			{
				CommonFields.TempNPCOriginalCardInfos = new RepeatedField<NPCOriginalCardInfo>();
			}
			else
			{
				OriginalCardsInfo_ = CommonFields.DefaultNPCOriginalCardInfos;
			}
		}
		else
		{
			OriginalCardsInfo_.Add(_1.OriginalCardsInfo_);
		}
		if (CharCardsInfo_ == CommonFields.DefaultInts)
		{
			CharCardsInfo_ = CommonFields.TempInts;
			CharCardsInfo_.Add(_1.CharCardsInfo_);
			if (CharCardsInfo_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharCardsInfo_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharCardsInfo_.Add(_1.CharCardsInfo_);
		}
		if (FixedCardSequence_ == CommonFields.DefaultInts)
		{
			FixedCardSequence_ = CommonFields.TempInts;
			FixedCardSequence_.Add(_1.FixedCardSequence_);
			if (FixedCardSequence_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FixedCardSequence_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FixedCardSequence_.Add(_1.FixedCardSequence_);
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
				if (OriginalCardsInfo_ == CommonFields.DefaultNPCOriginalCardInfos)
				{
					OriginalCardsInfo_ = CommonFields.TempNPCOriginalCardInfos;
					OriginalCardsInfo_.AddEntriesFrom(_1, _repeated_OriginalCardsInfo_codec);
					if (OriginalCardsInfo_.Count != 0)
					{
						CommonFields.TempNPCOriginalCardInfos = new RepeatedField<NPCOriginalCardInfo>();
					}
					else
					{
						OriginalCardsInfo_ = CommonFields.DefaultNPCOriginalCardInfos;
					}
				}
				else
				{
					OriginalCardsInfo_.AddEntriesFrom(_1, _repeated_OriginalCardsInfo_codec);
				}
				break;
			case 32u:
			case 34u:
				if (CharCardsInfo_ == CommonFields.DefaultInts)
				{
					CharCardsInfo_ = CommonFields.TempInts;
					CharCardsInfo_.AddEntriesFrom(_1, _repeated_CharCardsInfo_codec);
					if (CharCardsInfo_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharCardsInfo_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharCardsInfo_.AddEntriesFrom(_1, _repeated_CharCardsInfo_codec);
				}
				break;
			case 40u:
			case 42u:
				if (FixedCardSequence_ == CommonFields.DefaultInts)
				{
					FixedCardSequence_ = CommonFields.TempInts;
					FixedCardSequence_.AddEntriesFrom(_1, _repeated_FixedCardSequence_codec);
					if (FixedCardSequence_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FixedCardSequence_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FixedCardSequence_.AddEntriesFrom(_1, _repeated_FixedCardSequence_codec);
				}
				break;
			}
		}
	}
}
