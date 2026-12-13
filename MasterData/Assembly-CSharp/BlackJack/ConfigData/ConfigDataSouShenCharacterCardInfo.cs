using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCharacterCardInfo : IMessage<ConfigDataSouShenCharacterCardInfo>, IMessage, IEquatable<ConfigDataSouShenCharacterCardInfo>, IDeepCloneable<ConfigDataSouShenCharacterCardInfo>
{
	private static Dictionary<int, ConfigDataSouShenCharacterCardInfo> s_allCharacterCards = new Dictionary<int, ConfigDataSouShenCharacterCardInfo>();

	private static readonly MessageParser<ConfigDataSouShenCharacterCardInfo> _parser = new MessageParser<ConfigDataSouShenCharacterCardInfo>(() => new ConfigDataSouShenCharacterCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIdFieldNumber = 3;

	private int CharacterId_;

	public const int OverridePropertiesTemplateGroupIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_OverridePropertiesTemplateGroupIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;

	public const int CostPropteriesFixFieldNumber = 5;

	private int CostPropteriesFix_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCharacterCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCharacterCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OverridePropertiesTemplateGroupIds => OverridePropertiesTemplateGroupIds_;

	[DebuggerNonUserCode]
	public int CostPropteriesFix
	{
		get
		{
			return CostPropteriesFix_;
		}
		set
		{
			CostPropteriesFix_ = value;
		}
	}

	public static void RegistCharacterCard(ConfigDataSouShenCharacterCardInfo _1)
	{
		s_allCharacterCards.set_Item(_1.CharacterId, _1);
	}

	public static ConfigDataSouShenCharacterCardInfo GetCharacterCardByCharId(int _1)
	{
		ConfigDataSouShenCharacterCardInfo value = null;
		if (!s_allCharacterCards.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public static void ClearConfigDataCacheForGM()
	{
		s_allCharacterCards.Clear();
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCharacterCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCharacterCardInfo(ConfigDataSouShenCharacterCardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterId_ = _1.CharacterId_;
		OverridePropertiesTemplateGroupIds_ = _1.OverridePropertiesTemplateGroupIds_.Clone();
		CostPropteriesFix_ = _1.CostPropteriesFix_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCharacterCardInfo Clone()
	{
		return new ConfigDataSouShenCharacterCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenCharacterCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCharacterCardInfo _1)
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
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (!OverridePropertiesTemplateGroupIds_.Equals(_1.OverridePropertiesTemplateGroupIds_))
		{
			return false;
		}
		if (CostPropteriesFix != _1.CostPropteriesFix)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		num ^= OverridePropertiesTemplateGroupIds_.GetHashCode();
		if (CostPropteriesFix != 0)
		{
			num ^= CostPropteriesFix.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharacterId);
		}
		OverridePropertiesTemplateGroupIds_.WriteTo(_1, _repeated_OverridePropertiesTemplateGroupIds_codec);
		if (CostPropteriesFix != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CostPropteriesFix);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		num += OverridePropertiesTemplateGroupIds_.CalculateSize(_repeated_OverridePropertiesTemplateGroupIds_codec);
		if (CostPropteriesFix != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostPropteriesFix);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenCharacterCardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CharacterId != 0)
		{
			CharacterId = _1.CharacterId;
		}
		if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
		{
			OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
			OverridePropertiesTemplateGroupIds_.Add(_1.OverridePropertiesTemplateGroupIds_);
			if (OverridePropertiesTemplateGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OverridePropertiesTemplateGroupIds_.Add(_1.OverridePropertiesTemplateGroupIds_);
		}
		if (_1.CostPropteriesFix != 0)
		{
			CostPropteriesFix = _1.CostPropteriesFix;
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
			case 24u:
				CharacterId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
				{
					OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(_1, _repeated_OverridePropertiesTemplateGroupIds_codec);
					if (OverridePropertiesTemplateGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(_1, _repeated_OverridePropertiesTemplateGroupIds_codec);
				}
				break;
			case 40u:
				CostPropteriesFix = _1.ReadInt32();
				break;
			}
		}
	}
}
