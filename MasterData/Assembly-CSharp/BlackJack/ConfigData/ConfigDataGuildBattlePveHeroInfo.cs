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
	public ConfigDataGuildBattlePveHeroInfo(ConfigDataGuildBattlePveHeroInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Weight_ = _1.Weight_;
		HeroData_ = _1.HeroData_.Clone();
		BattleAssistId_ = _1.BattleAssistId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveHeroInfo Clone()
	{
		return new ConfigDataGuildBattlePveHeroInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattlePveHeroInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattlePveHeroInfo _1)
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
		if (Weight != _1.Weight)
		{
			return false;
		}
		if (!HeroData_.Equals(_1.HeroData_))
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Weight);
		}
		HeroData_.WriteTo(_1, _repeated_HeroData_codec);
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleAssistId);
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
	public void MergeFrom(ConfigDataGuildBattlePveHeroInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Weight != 0)
		{
			Weight = _1.Weight;
		}
		if (HeroData_ == CommonFields.DefaultGuildBattleHeroDatas)
		{
			HeroData_ = CommonFields.TempGuildBattleHeroDatas;
			HeroData_.Add(_1.HeroData_);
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
			HeroData_.Add(_1.HeroData_);
		}
		if (_1.BattleAssistId != 0)
		{
			BattleAssistId = _1.BattleAssistId;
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
				Weight = _1.ReadInt32();
				break;
			case 34u:
				if (HeroData_ == CommonFields.DefaultGuildBattleHeroDatas)
				{
					HeroData_ = CommonFields.TempGuildBattleHeroDatas;
					HeroData_.AddEntriesFrom(_1, _repeated_HeroData_codec);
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
					HeroData_.AddEntriesFrom(_1, _repeated_HeroData_codec);
				}
				break;
			case 40u:
				BattleAssistId = _1.ReadInt32();
				break;
			}
		}
	}
}
