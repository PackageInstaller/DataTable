using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProRefreshRuleInfo : IMessage<ConfigDataJiuRuProRefreshRuleInfo>, IMessage, IEquatable<ConfigDataJiuRuProRefreshRuleInfo>, IDeepCloneable<ConfigDataJiuRuProRefreshRuleInfo>
{
	private static readonly MessageParser<ConfigDataJiuRuProRefreshRuleInfo> _parser = new MessageParser<ConfigDataJiuRuProRefreshRuleInfo>(() => new ConfigDataJiuRuProRefreshRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WaveFieldNumber = 3;

	private int Wave_;

	public const int AreaCountFieldNumber = 4;

	private int AreaCount_;

	public const int CharacterRefreshInfosFieldNumber = 5;

	private static readonly FieldCodec<RefreshInfo> _repeated_CharacterRefreshInfos_codec = FieldCodec.ForMessage(42u, RefreshInfo.Parser);

	private RepeatedField<RefreshInfo> CharacterRefreshInfos_ = CommonFields.DefaultRefreshInfos;

	public const int NewCharacterRefreshInfosFieldNumber = 6;

	private static readonly FieldCodec<JiuRuProCharacterGroupType> _repeated_NewCharacterRefreshInfos_codec = FieldCodec.ForEnum(50u, (JiuRuProCharacterGroupType result) => (int)result, (int result) => (JiuRuProCharacterGroupType)result);

	private RepeatedField<JiuRuProCharacterGroupType> NewCharacterRefreshInfos_ = CommonFields.DefaultJiuRuProCharacterGroupTypes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProRefreshRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProRefreshRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Wave
	{
		get
		{
			return Wave_;
		}
		set
		{
			Wave_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AreaCount
	{
		get
		{
			return AreaCount_;
		}
		set
		{
			AreaCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RefreshInfo> CharacterRefreshInfos => CharacterRefreshInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<JiuRuProCharacterGroupType> NewCharacterRefreshInfos => NewCharacterRefreshInfos_;

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProRefreshRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProRefreshRuleInfo(ConfigDataJiuRuProRefreshRuleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Wave_ = _1.Wave_;
		AreaCount_ = _1.AreaCount_;
		CharacterRefreshInfos_ = _1.CharacterRefreshInfos_.Clone();
		NewCharacterRefreshInfos_ = _1.NewCharacterRefreshInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProRefreshRuleInfo Clone()
	{
		return new ConfigDataJiuRuProRefreshRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuRuProRefreshRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProRefreshRuleInfo _1)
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
		if (Wave != _1.Wave)
		{
			return false;
		}
		if (AreaCount != _1.AreaCount)
		{
			return false;
		}
		if (!CharacterRefreshInfos_.Equals(_1.CharacterRefreshInfos_))
		{
			return false;
		}
		if (!NewCharacterRefreshInfos_.Equals(_1.NewCharacterRefreshInfos_))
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
		if (Wave != 0)
		{
			num ^= Wave.GetHashCode();
		}
		if (AreaCount != 0)
		{
			num ^= AreaCount.GetHashCode();
		}
		num ^= CharacterRefreshInfos_.GetHashCode();
		num ^= NewCharacterRefreshInfos_.GetHashCode();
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
		if (Wave != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Wave);
		}
		if (AreaCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AreaCount);
		}
		CharacterRefreshInfos_.WriteTo(_1, _repeated_CharacterRefreshInfos_codec);
		NewCharacterRefreshInfos_.WriteTo(_1, _repeated_NewCharacterRefreshInfos_codec);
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
		if (Wave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Wave);
		}
		if (AreaCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaCount);
		}
		num += CharacterRefreshInfos_.CalculateSize(_repeated_CharacterRefreshInfos_codec);
		num += NewCharacterRefreshInfos_.CalculateSize(_repeated_NewCharacterRefreshInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProRefreshRuleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Wave != 0)
		{
			Wave = _1.Wave;
		}
		if (_1.AreaCount != 0)
		{
			AreaCount = _1.AreaCount;
		}
		if (CharacterRefreshInfos_ == CommonFields.DefaultRefreshInfos)
		{
			CharacterRefreshInfos_ = CommonFields.TempRefreshInfos;
			CharacterRefreshInfos_.Add(_1.CharacterRefreshInfos_);
			if (CharacterRefreshInfos_.Count != 0)
			{
				CommonFields.TempRefreshInfos = new RepeatedField<RefreshInfo>();
			}
			else
			{
				CharacterRefreshInfos_ = CommonFields.DefaultRefreshInfos;
			}
		}
		else
		{
			CharacterRefreshInfos_.Add(_1.CharacterRefreshInfos_);
		}
		if (NewCharacterRefreshInfos_ == CommonFields.DefaultJiuRuProCharacterGroupTypes)
		{
			NewCharacterRefreshInfos_ = CommonFields.TempJiuRuProCharacterGroupTypes;
			NewCharacterRefreshInfos_.Add(_1.NewCharacterRefreshInfos_);
			if (NewCharacterRefreshInfos_.Count != 0)
			{
				CommonFields.TempJiuRuProCharacterGroupTypes = new RepeatedField<JiuRuProCharacterGroupType>();
			}
			else
			{
				NewCharacterRefreshInfos_ = CommonFields.DefaultJiuRuProCharacterGroupTypes;
			}
		}
		else
		{
			NewCharacterRefreshInfos_.Add(_1.NewCharacterRefreshInfos_);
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
				Wave = _1.ReadInt32();
				break;
			case 32u:
				AreaCount = _1.ReadInt32();
				break;
			case 42u:
				if (CharacterRefreshInfos_ == CommonFields.DefaultRefreshInfos)
				{
					CharacterRefreshInfos_ = CommonFields.TempRefreshInfos;
					CharacterRefreshInfos_.AddEntriesFrom(_1, _repeated_CharacterRefreshInfos_codec);
					if (CharacterRefreshInfos_.Count != 0)
					{
						CommonFields.TempRefreshInfos = new RepeatedField<RefreshInfo>();
					}
					else
					{
						CharacterRefreshInfos_ = CommonFields.DefaultRefreshInfos;
					}
				}
				else
				{
					CharacterRefreshInfos_.AddEntriesFrom(_1, _repeated_CharacterRefreshInfos_codec);
				}
				break;
			case 48u:
			case 50u:
				if (NewCharacterRefreshInfos_ == CommonFields.DefaultJiuRuProCharacterGroupTypes)
				{
					NewCharacterRefreshInfos_ = CommonFields.TempJiuRuProCharacterGroupTypes;
					NewCharacterRefreshInfos_.AddEntriesFrom(_1, _repeated_NewCharacterRefreshInfos_codec);
					if (NewCharacterRefreshInfos_.Count != 0)
					{
						CommonFields.TempJiuRuProCharacterGroupTypes = new RepeatedField<JiuRuProCharacterGroupType>();
					}
					else
					{
						NewCharacterRefreshInfos_ = CommonFields.DefaultJiuRuProCharacterGroupTypes;
					}
				}
				else
				{
					NewCharacterRefreshInfos_.AddEntriesFrom(_1, _repeated_NewCharacterRefreshInfos_codec);
				}
				break;
			}
		}
	}
}
