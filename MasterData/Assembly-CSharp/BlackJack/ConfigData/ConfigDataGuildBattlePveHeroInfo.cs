using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattlePveHeroInfo : IMessage<ConfigDataGuildBattlePveHeroInfo>, IMessage, IEquatable<ConfigDataGuildBattlePveHeroInfo>, IDeepCloneable<ConfigDataGuildBattlePveHeroInfo>
{
	private static readonly MessageParser<ConfigDataGuildBattlePveHeroInfo> _parser = new MessageParser<ConfigDataGuildBattlePveHeroInfo>(() => new ConfigDataGuildBattlePveHeroInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WeightFieldNumber = 3;

	private int Weight_;

	public const int HeroDataFieldNumber = 4;

	private static readonly FieldCodec<GuildBattleHeroData> _repeated_HeroData_codec = FieldCodec.ForMessage(34u, GuildBattleHeroData.Parser);

	private RepeatedField<GuildBattleHeroData> HeroData_ = CommonFields.DefaultGuildBattleHeroDatas;

	public const int BattleAssistIdFieldNumber = 5;

	private int BattleAssistId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattlePveHeroInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattlePveHeroInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GuildBattleHeroData> HeroData => HeroData_;

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveHeroInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveHeroInfo(ConfigDataGuildBattlePveHeroInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Weight_ = p1.Weight_;
		HeroData_ = p1.HeroData_.Clone();
		BattleAssistId_ = p1.BattleAssistId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveHeroInfo Clone()
	{
		return new ConfigDataGuildBattlePveHeroInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattlePveHeroInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattlePveHeroInfo p1)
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
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (!HeroData_.Equals(p1.HeroData_))
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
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
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		num ^= HeroData_.GetHashCode();
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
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
		if (Weight != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Weight);
		}
		HeroData_.WriteTo(p1, _repeated_HeroData_codec);
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleAssistId);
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
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		num += HeroData_.CalculateSize(_repeated_HeroData_codec);
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattlePveHeroInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (HeroData_ == CommonFields.DefaultGuildBattleHeroDatas)
		{
			HeroData_ = CommonFields.TempGuildBattleHeroDatas;
			HeroData_.Add(p1.HeroData_);
			if (HeroData_.Count != 0)
			{
				CommonFields.TempGuildBattleHeroDatas = new RepeatedField<GuildBattleHeroData>();
			}
			else
			{
				HeroData_ = CommonFields.DefaultGuildBattleHeroDatas;
			}
		}
		else
		{
			HeroData_.Add(p1.HeroData_);
		}
		if (p1.BattleAssistId != 0)
		{
			BattleAssistId = p1.BattleAssistId;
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
				Weight = p1.ReadInt32();
				break;
			case 34u:
				if (HeroData_ == CommonFields.DefaultGuildBattleHeroDatas)
				{
					HeroData_ = CommonFields.TempGuildBattleHeroDatas;
					HeroData_.AddEntriesFrom(p1, _repeated_HeroData_codec);
					if (HeroData_.Count != 0)
					{
						CommonFields.TempGuildBattleHeroDatas = new RepeatedField<GuildBattleHeroData>();
					}
					else
					{
						HeroData_ = CommonFields.DefaultGuildBattleHeroDatas;
					}
				}
				else
				{
					HeroData_.AddEntriesFrom(p1, _repeated_HeroData_codec);
				}
				break;
			case 40u:
				BattleAssistId = p1.ReadInt32();
				break;
			}
		}
	}
}
