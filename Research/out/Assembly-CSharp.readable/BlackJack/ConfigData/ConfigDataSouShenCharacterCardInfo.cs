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

	public static void RegistCharacterCard(ConfigDataSouShenCharacterCardInfo p1)
	{
		s_allCharacterCards.set_Item(p1.CharacterId, p1);
	}

	public static ConfigDataSouShenCharacterCardInfo GetCharacterCardByCharId(int p1)
	{
		ConfigDataSouShenCharacterCardInfo value = null;
		if (!s_allCharacterCards.TryGetValue(p1, out value))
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
	public ConfigDataSouShenCharacterCardInfo(ConfigDataSouShenCharacterCardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterId_ = p1.CharacterId_;
		OverridePropertiesTemplateGroupIds_ = p1.OverridePropertiesTemplateGroupIds_.Clone();
		CostPropteriesFix_ = p1.CostPropteriesFix_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCharacterCardInfo Clone()
	{
		return new ConfigDataSouShenCharacterCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenCharacterCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCharacterCardInfo p1)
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
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (!OverridePropertiesTemplateGroupIds_.Equals(p1.OverridePropertiesTemplateGroupIds_))
		{
			return false;
		}
		if (CostPropteriesFix != p1.CostPropteriesFix)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterId);
		}
		OverridePropertiesTemplateGroupIds_.WriteTo(p1, _repeated_OverridePropertiesTemplateGroupIds_codec);
		if (CostPropteriesFix != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CostPropteriesFix);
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
	public void MergeFrom(ConfigDataSouShenCharacterCardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharacterId != 0)
		{
			CharacterId = p1.CharacterId;
		}
		if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
		{
			OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
			OverridePropertiesTemplateGroupIds_.Add(p1.OverridePropertiesTemplateGroupIds_);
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
			OverridePropertiesTemplateGroupIds_.Add(p1.OverridePropertiesTemplateGroupIds_);
		}
		if (p1.CostPropteriesFix != 0)
		{
			CostPropteriesFix = p1.CostPropteriesFix;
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
				CharacterId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
				{
					OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(p1, _repeated_OverridePropertiesTemplateGroupIds_codec);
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
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(p1, _repeated_OverridePropertiesTemplateGroupIds_codec);
				}
				break;
			case 40u:
				CostPropteriesFix = p1.ReadInt32();
				break;
			}
		}
	}
}
