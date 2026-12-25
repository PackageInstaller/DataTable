using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationSPCharSetupInfo : IMessage<ConfigDataGDTribulationSPCharSetupInfo>, IMessage, IEquatable<ConfigDataGDTribulationSPCharSetupInfo>, IDeepCloneable<ConfigDataGDTribulationSPCharSetupInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationSPCharSetupInfo> _parser = new MessageParser<ConfigDataGDTribulationSPCharSetupInfo>(() => new ConfigDataGDTribulationSPCharSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SPCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SPCharIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SPCharIds_ = CommonFields.DefaultInts;

	public const int SPNewCharIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SPNewCharIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> SPNewCharIds_ = CommonFields.DefaultInts;

	public const int SPEmptyCountFieldNumber = 5;

	private static readonly FieldCodec<SPEmptyVersionInfo> _repeated_SPEmptyCount_codec = FieldCodec.ForMessage(42u, SPEmptyVersionInfo.Parser);

	private RepeatedField<SPEmptyVersionInfo> SPEmptyCount_ = CommonFields.DefaultSPEmptyVersionInfos;

	public const int SkillPointMaxFieldNumber = 6;

	private int SkillPointMax_;

	public const int SkillPointUpConsumesFieldNumber = 7;

	private static readonly FieldCodec<SkillPointUpInfo> _repeated_SkillPointUpConsumes_codec = FieldCodec.ForMessage(58u, SkillPointUpInfo.Parser);

	private RepeatedField<SkillPointUpInfo> SkillPointUpConsumes_ = CommonFields.DefaultSkillPointUpInfos;

	public const int Study3CNeedSpFieldNumber = 8;

	private int Study3CNeedSp_;

	public const int SPBuffIdFieldNumber = 9;

	private int SPBuffId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationSPCharSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationSPCharSetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SPCharIds => SPCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SPNewCharIds => SPNewCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<SPEmptyVersionInfo> SPEmptyCount => SPEmptyCount_;

	[DebuggerNonUserCode]
	public int SkillPointMax
	{
		get
		{
			return SkillPointMax_;
		}
		set
		{
			SkillPointMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SkillPointUpInfo> SkillPointUpConsumes => SkillPointUpConsumes_;

	[DebuggerNonUserCode]
	public int Study3CNeedSp
	{
		get
		{
			return Study3CNeedSp_;
		}
		set
		{
			Study3CNeedSp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SPBuffId
	{
		get
		{
			return SPBuffId_;
		}
		set
		{
			SPBuffId_ = value;
		}
	}

	public int GetNeedSPPoints(int p1)
	{
		int sPNum = SkillPointUpConsumes.get_Item(SkillPointUpConsumes.Count - 1).SPNum;
		foreach (SkillPointUpInfo skillPointUpConsume in SkillPointUpConsumes)
		{
			if (skillPointUpConsume.Cost == p1)
			{
				sPNum = skillPointUpConsume.SPNum;
			}
		}
		return sPNum;
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationSPCharSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationSPCharSetupInfo(ConfigDataGDTribulationSPCharSetupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SPCharIds_ = p1.SPCharIds_.Clone();
		SPNewCharIds_ = p1.SPNewCharIds_.Clone();
		SPEmptyCount_ = p1.SPEmptyCount_.Clone();
		SkillPointMax_ = p1.SkillPointMax_;
		SkillPointUpConsumes_ = p1.SkillPointUpConsumes_.Clone();
		Study3CNeedSp_ = p1.Study3CNeedSp_;
		SPBuffId_ = p1.SPBuffId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationSPCharSetupInfo Clone()
	{
		return new ConfigDataGDTribulationSPCharSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationSPCharSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationSPCharSetupInfo p1)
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
		if (!SPCharIds_.Equals(p1.SPCharIds_))
		{
			return false;
		}
		if (!SPNewCharIds_.Equals(p1.SPNewCharIds_))
		{
			return false;
		}
		if (!SPEmptyCount_.Equals(p1.SPEmptyCount_))
		{
			return false;
		}
		if (SkillPointMax != p1.SkillPointMax)
		{
			return false;
		}
		if (!SkillPointUpConsumes_.Equals(p1.SkillPointUpConsumes_))
		{
			return false;
		}
		if (Study3CNeedSp != p1.Study3CNeedSp)
		{
			return false;
		}
		if (SPBuffId != p1.SPBuffId)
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
		num ^= SPCharIds_.GetHashCode();
		num ^= SPNewCharIds_.GetHashCode();
		num ^= SPEmptyCount_.GetHashCode();
		if (SkillPointMax != 0)
		{
			num ^= SkillPointMax.GetHashCode();
		}
		num ^= SkillPointUpConsumes_.GetHashCode();
		if (Study3CNeedSp != 0)
		{
			num ^= Study3CNeedSp.GetHashCode();
		}
		if (SPBuffId != 0)
		{
			num ^= SPBuffId.GetHashCode();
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
		SPCharIds_.WriteTo(p1, _repeated_SPCharIds_codec);
		SPNewCharIds_.WriteTo(p1, _repeated_SPNewCharIds_codec);
		SPEmptyCount_.WriteTo(p1, _repeated_SPEmptyCount_codec);
		if (SkillPointMax != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SkillPointMax);
		}
		SkillPointUpConsumes_.WriteTo(p1, _repeated_SkillPointUpConsumes_codec);
		if (Study3CNeedSp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Study3CNeedSp);
		}
		if (SPBuffId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SPBuffId);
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
		num += SPCharIds_.CalculateSize(_repeated_SPCharIds_codec);
		num += SPNewCharIds_.CalculateSize(_repeated_SPNewCharIds_codec);
		num += SPEmptyCount_.CalculateSize(_repeated_SPEmptyCount_codec);
		if (SkillPointMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillPointMax);
		}
		num += SkillPointUpConsumes_.CalculateSize(_repeated_SkillPointUpConsumes_codec);
		if (Study3CNeedSp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Study3CNeedSp);
		}
		if (SPBuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SPBuffId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationSPCharSetupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SPCharIds_ == CommonFields.DefaultInts)
		{
			SPCharIds_ = CommonFields.TempInts;
			SPCharIds_.Add(p1.SPCharIds_);
			if (SPCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SPCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SPCharIds_.Add(p1.SPCharIds_);
		}
		if (SPNewCharIds_ == CommonFields.DefaultInts)
		{
			SPNewCharIds_ = CommonFields.TempInts;
			SPNewCharIds_.Add(p1.SPNewCharIds_);
			if (SPNewCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SPNewCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SPNewCharIds_.Add(p1.SPNewCharIds_);
		}
		if (SPEmptyCount_ == CommonFields.DefaultSPEmptyVersionInfos)
		{
			SPEmptyCount_ = CommonFields.TempSPEmptyVersionInfos;
			SPEmptyCount_.Add(p1.SPEmptyCount_);
			if (SPEmptyCount_.Count != 0)
			{
				CommonFields.TempSPEmptyVersionInfos = new RepeatedField<SPEmptyVersionInfo>();
			}
			else
			{
				SPEmptyCount_ = CommonFields.DefaultSPEmptyVersionInfos;
			}
		}
		else
		{
			SPEmptyCount_.Add(p1.SPEmptyCount_);
		}
		if (p1.SkillPointMax != 0)
		{
			SkillPointMax = p1.SkillPointMax;
		}
		if (SkillPointUpConsumes_ == CommonFields.DefaultSkillPointUpInfos)
		{
			SkillPointUpConsumes_ = CommonFields.TempSkillPointUpInfos;
			SkillPointUpConsumes_.Add(p1.SkillPointUpConsumes_);
			if (SkillPointUpConsumes_.Count != 0)
			{
				CommonFields.TempSkillPointUpInfos = new RepeatedField<SkillPointUpInfo>();
			}
			else
			{
				SkillPointUpConsumes_ = CommonFields.DefaultSkillPointUpInfos;
			}
		}
		else
		{
			SkillPointUpConsumes_.Add(p1.SkillPointUpConsumes_);
		}
		if (p1.Study3CNeedSp != 0)
		{
			Study3CNeedSp = p1.Study3CNeedSp;
		}
		if (p1.SPBuffId != 0)
		{
			SPBuffId = p1.SPBuffId;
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
				if (SPCharIds_ == CommonFields.DefaultInts)
				{
					SPCharIds_ = CommonFields.TempInts;
					SPCharIds_.AddEntriesFrom(p1, _repeated_SPCharIds_codec);
					if (SPCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SPCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SPCharIds_.AddEntriesFrom(p1, _repeated_SPCharIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (SPNewCharIds_ == CommonFields.DefaultInts)
				{
					SPNewCharIds_ = CommonFields.TempInts;
					SPNewCharIds_.AddEntriesFrom(p1, _repeated_SPNewCharIds_codec);
					if (SPNewCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SPNewCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SPNewCharIds_.AddEntriesFrom(p1, _repeated_SPNewCharIds_codec);
				}
				break;
			case 42u:
				if (SPEmptyCount_ == CommonFields.DefaultSPEmptyVersionInfos)
				{
					SPEmptyCount_ = CommonFields.TempSPEmptyVersionInfos;
					SPEmptyCount_.AddEntriesFrom(p1, _repeated_SPEmptyCount_codec);
					if (SPEmptyCount_.Count != 0)
					{
						CommonFields.TempSPEmptyVersionInfos = new RepeatedField<SPEmptyVersionInfo>();
					}
					else
					{
						SPEmptyCount_ = CommonFields.DefaultSPEmptyVersionInfos;
					}
				}
				else
				{
					SPEmptyCount_.AddEntriesFrom(p1, _repeated_SPEmptyCount_codec);
				}
				break;
			case 48u:
				SkillPointMax = p1.ReadInt32();
				break;
			case 58u:
				if (SkillPointUpConsumes_ == CommonFields.DefaultSkillPointUpInfos)
				{
					SkillPointUpConsumes_ = CommonFields.TempSkillPointUpInfos;
					SkillPointUpConsumes_.AddEntriesFrom(p1, _repeated_SkillPointUpConsumes_codec);
					if (SkillPointUpConsumes_.Count != 0)
					{
						CommonFields.TempSkillPointUpInfos = new RepeatedField<SkillPointUpInfo>();
					}
					else
					{
						SkillPointUpConsumes_ = CommonFields.DefaultSkillPointUpInfos;
					}
				}
				else
				{
					SkillPointUpConsumes_.AddEntriesFrom(p1, _repeated_SkillPointUpConsumes_codec);
				}
				break;
			case 64u:
				Study3CNeedSp = p1.ReadInt32();
				break;
			case 72u:
				SPBuffId = p1.ReadInt32();
				break;
			}
		}
	}
}
