using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterEquipSuitInfo : IMessage<ConfigDataCharacterEquipSuitInfo>, IMessage, IEquatable<ConfigDataCharacterEquipSuitInfo>, IDeepCloneable<ConfigDataCharacterEquipSuitInfo>
{
	private static readonly MessageParser<ConfigDataCharacterEquipSuitInfo> _parser = new MessageParser<ConfigDataCharacterEquipSuitInfo>(() => new ConfigDataCharacterEquipSuitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SectionFieldNumber = 3;

	private int Section_;

	public const int PropertiesFieldNumber = 4;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(34u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int ActorBuffIdFieldNumber = 5;

	private int ActorBuffId_;

	public const int BattlePowerFieldNumber = 6;

	private int BattlePower_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterEquipSuitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterEquipSuitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Section
	{
		get
		{
			return Section_;
		}
		set
		{
			Section_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public int ActorBuffId
	{
		get
		{
			return ActorBuffId_;
		}
		set
		{
			ActorBuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipSuitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipSuitInfo(ConfigDataCharacterEquipSuitInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Section_ = p1.Section_;
		Properties_ = p1.Properties_.Clone();
		ActorBuffId_ = p1.ActorBuffId_;
		BattlePower_ = p1.BattlePower_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipSuitInfo Clone()
	{
		return new ConfigDataCharacterEquipSuitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterEquipSuitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEquipSuitInfo p1)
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
		if (Section != p1.Section)
		{
			return false;
		}
		if (!Properties_.Equals(p1.Properties_))
		{
			return false;
		}
		if (ActorBuffId != p1.ActorBuffId)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (Section != 0)
		{
			num ^= Section.GetHashCode();
		}
		num ^= Properties_.GetHashCode();
		if (ActorBuffId != 0)
		{
			num ^= ActorBuffId.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (Section != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Section);
		}
		Properties_.WriteTo(p1, _repeated_Properties_codec);
		if (ActorBuffId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ActorBuffId);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattlePower);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescStrKey);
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
		if (Section != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Section);
		}
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		if (ActorBuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorBuffId);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterEquipSuitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Section != 0)
		{
			Section = p1.Section;
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(p1.Properties_);
			if (Properties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				Properties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			Properties_.Add(p1.Properties_);
		}
		if (p1.ActorBuffId != 0)
		{
			ActorBuffId = p1.ActorBuffId;
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				Section = p1.ReadInt32();
				break;
			case 34u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
					if (Properties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						Properties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
				}
				break;
			case 40u:
				ActorBuffId = p1.ReadInt32();
				break;
			case 48u:
				BattlePower = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
