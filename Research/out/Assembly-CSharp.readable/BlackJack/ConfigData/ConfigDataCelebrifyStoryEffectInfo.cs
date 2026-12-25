using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryEffectInfo : IMessage<ConfigDataCelebrifyStoryEffectInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryEffectInfo>, IDeepCloneable<ConfigDataCelebrifyStoryEffectInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStoryEffectInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryEffectInfo>(() => new ConfigDataCelebrifyStoryEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConditonsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Conditons_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Conditons_ = CommonFields.DefaultInts;

	public const int DescFieldNumber = 4;

	private string Desc_ = "";

	public const int EffectInfosFieldNumber = 5;

	private static readonly FieldCodec<CStoryEffectInfo> _repeated_EffectInfos_codec = FieldCodec.ForMessage(42u, CStoryEffectInfo.Parser);

	private RepeatedField<CStoryEffectInfo> EffectInfos_ = CommonFields.DefaultCStoryEffectInfos;

	public const int TriggeEndFieldNumber = 6;

	private int TriggeEnd_;

	public const int RateFieldNumber = 7;

	private int Rate_;

	public const int ExtRateInfoFieldNumber = 8;

	private static readonly FieldCodec<CSEffectExtRateInfo> _repeated_ExtRateInfo_codec = FieldCodec.ForMessage(66u, CSEffectExtRateInfo.Parser);

	private RepeatedField<CSEffectExtRateInfo> ExtRateInfo_ = CommonFields.DefaultCSEffectExtRateInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Conditons => Conditons_;

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CStoryEffectInfo> EffectInfos => EffectInfos_;

	[DebuggerNonUserCode]
	public int TriggeEnd
	{
		get
		{
			return TriggeEnd_;
		}
		set
		{
			TriggeEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rate
	{
		get
		{
			return Rate_;
		}
		set
		{
			Rate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CSEffectExtRateInfo> ExtRateInfo => ExtRateInfo_;

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEffectInfo(ConfigDataCelebrifyStoryEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Conditons_ = p1.Conditons_.Clone();
		Desc_ = p1.Desc_;
		EffectInfos_ = p1.EffectInfos_.Clone();
		TriggeEnd_ = p1.TriggeEnd_;
		Rate_ = p1.Rate_;
		ExtRateInfo_ = p1.ExtRateInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEffectInfo Clone()
	{
		return new ConfigDataCelebrifyStoryEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCelebrifyStoryEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryEffectInfo p1)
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
		if (!Conditons_.Equals(p1.Conditons_))
		{
			return false;
		}
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (!EffectInfos_.Equals(p1.EffectInfos_))
		{
			return false;
		}
		if (TriggeEnd != p1.TriggeEnd)
		{
			return false;
		}
		if (Rate != p1.Rate)
		{
			return false;
		}
		if (!ExtRateInfo_.Equals(p1.ExtRateInfo_))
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
		num ^= Conditons_.GetHashCode();
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		num ^= EffectInfos_.GetHashCode();
		if (TriggeEnd != 0)
		{
			num ^= TriggeEnd.GetHashCode();
		}
		if (Rate != 0)
		{
			num ^= Rate.GetHashCode();
		}
		num ^= ExtRateInfo_.GetHashCode();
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
		Conditons_.WriteTo(p1, _repeated_Conditons_codec);
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Desc);
		}
		EffectInfos_.WriteTo(p1, _repeated_EffectInfos_codec);
		if (TriggeEnd != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TriggeEnd);
		}
		if (Rate != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Rate);
		}
		ExtRateInfo_.WriteTo(p1, _repeated_ExtRateInfo_codec);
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
		num += Conditons_.CalculateSize(_repeated_Conditons_codec);
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		num += EffectInfos_.CalculateSize(_repeated_EffectInfos_codec);
		if (TriggeEnd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggeEnd);
		}
		if (Rate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rate);
		}
		num += ExtRateInfo_.CalculateSize(_repeated_ExtRateInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Conditons_ == CommonFields.DefaultInts)
		{
			Conditons_ = CommonFields.TempInts;
			Conditons_.Add(p1.Conditons_);
			if (Conditons_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Conditons_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Conditons_.Add(p1.Conditons_);
		}
		if (p1.Desc.Length != 0)
		{
			Desc = p1.Desc;
		}
		if (EffectInfos_ == CommonFields.DefaultCStoryEffectInfos)
		{
			EffectInfos_ = CommonFields.TempCStoryEffectInfos;
			EffectInfos_.Add(p1.EffectInfos_);
			if (EffectInfos_.Count != 0)
			{
				CommonFields.TempCStoryEffectInfos = new RepeatedField<CStoryEffectInfo>();
			}
			else
			{
				EffectInfos_ = CommonFields.DefaultCStoryEffectInfos;
			}
		}
		else
		{
			EffectInfos_.Add(p1.EffectInfos_);
		}
		if (p1.TriggeEnd != 0)
		{
			TriggeEnd = p1.TriggeEnd;
		}
		if (p1.Rate != 0)
		{
			Rate = p1.Rate;
		}
		if (ExtRateInfo_ == CommonFields.DefaultCSEffectExtRateInfos)
		{
			ExtRateInfo_ = CommonFields.TempCSEffectExtRateInfos;
			ExtRateInfo_.Add(p1.ExtRateInfo_);
			if (ExtRateInfo_.Count != 0)
			{
				CommonFields.TempCSEffectExtRateInfos = new RepeatedField<CSEffectExtRateInfo>();
			}
			else
			{
				ExtRateInfo_ = CommonFields.DefaultCSEffectExtRateInfos;
			}
		}
		else
		{
			ExtRateInfo_.Add(p1.ExtRateInfo_);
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
				if (Conditons_ == CommonFields.DefaultInts)
				{
					Conditons_ = CommonFields.TempInts;
					Conditons_.AddEntriesFrom(p1, _repeated_Conditons_codec);
					if (Conditons_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Conditons_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Conditons_.AddEntriesFrom(p1, _repeated_Conditons_codec);
				}
				break;
			case 34u:
				Desc = string.Intern(p1.ReadString());
				break;
			case 42u:
				if (EffectInfos_ == CommonFields.DefaultCStoryEffectInfos)
				{
					EffectInfos_ = CommonFields.TempCStoryEffectInfos;
					EffectInfos_.AddEntriesFrom(p1, _repeated_EffectInfos_codec);
					if (EffectInfos_.Count != 0)
					{
						CommonFields.TempCStoryEffectInfos = new RepeatedField<CStoryEffectInfo>();
					}
					else
					{
						EffectInfos_ = CommonFields.DefaultCStoryEffectInfos;
					}
				}
				else
				{
					EffectInfos_.AddEntriesFrom(p1, _repeated_EffectInfos_codec);
				}
				break;
			case 48u:
				TriggeEnd = p1.ReadInt32();
				break;
			case 56u:
				Rate = p1.ReadInt32();
				break;
			case 66u:
				if (ExtRateInfo_ == CommonFields.DefaultCSEffectExtRateInfos)
				{
					ExtRateInfo_ = CommonFields.TempCSEffectExtRateInfos;
					ExtRateInfo_.AddEntriesFrom(p1, _repeated_ExtRateInfo_codec);
					if (ExtRateInfo_.Count != 0)
					{
						CommonFields.TempCSEffectExtRateInfos = new RepeatedField<CSEffectExtRateInfo>();
					}
					else
					{
						ExtRateInfo_ = CommonFields.DefaultCSEffectExtRateInfos;
					}
				}
				else
				{
					ExtRateInfo_.AddEntriesFrom(p1, _repeated_ExtRateInfo_codec);
				}
				break;
			}
		}
	}
}
