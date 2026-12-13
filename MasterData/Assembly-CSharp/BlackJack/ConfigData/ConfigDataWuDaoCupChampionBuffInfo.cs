using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWuDaoCupChampionBuffInfo : IMessage<ConfigDataWuDaoCupChampionBuffInfo>, IMessage, IEquatable<ConfigDataWuDaoCupChampionBuffInfo>, IDeepCloneable<ConfigDataWuDaoCupChampionBuffInfo>
{
	private static readonly MessageParser<ConfigDataWuDaoCupChampionBuffInfo> _parser = new MessageParser<ConfigDataWuDaoCupChampionBuffInfo>(() => new ConfigDataWuDaoCupChampionBuffInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CareerFieldNumber = 3;

	private CareerType Career_;

	public const int ParticularBufIdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ParticularBufId_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ParticularBufId_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWuDaoCupChampionBuffInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWuDaoCupChampionBuffInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CareerType Career
	{
		get
		{
			return Career_;
		}
		set
		{
			Career_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ParticularBufId => ParticularBufId_;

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupChampionBuffInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupChampionBuffInfo(ConfigDataWuDaoCupChampionBuffInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Career_ = _1.Career_;
		ParticularBufId_ = _1.ParticularBufId_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupChampionBuffInfo Clone()
	{
		return new ConfigDataWuDaoCupChampionBuffInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWuDaoCupChampionBuffInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWuDaoCupChampionBuffInfo _1)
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
		if (Career != _1.Career)
		{
			return false;
		}
		if (!ParticularBufId_.Equals(_1.ParticularBufId_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (Career != CareerType.CareerType_Swordsman)
		{
			num ^= Career.GetHashCode();
		}
		num ^= ParticularBufId_.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Career);
		}
		ParticularBufId_.WriteTo(_1, _repeated_ParticularBufId_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescStrKey);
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
		if (Career != CareerType.CareerType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Career);
		}
		num += ParticularBufId_.CalculateSize(_repeated_ParticularBufId_codec);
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
	public void MergeFrom(ConfigDataWuDaoCupChampionBuffInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Career != CareerType.CareerType_Swordsman)
		{
			Career = _1.Career;
		}
		if (ParticularBufId_ == CommonFields.DefaultInts)
		{
			ParticularBufId_ = CommonFields.TempInts;
			ParticularBufId_.Add(_1.ParticularBufId_);
			if (ParticularBufId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ParticularBufId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ParticularBufId_.Add(_1.ParticularBufId_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				Career_ = (CareerType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ParticularBufId_ == CommonFields.DefaultInts)
				{
					ParticularBufId_ = CommonFields.TempInts;
					ParticularBufId_.AddEntriesFrom(_1, _repeated_ParticularBufId_codec);
					if (ParticularBufId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ParticularBufId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ParticularBufId_.AddEntriesFrom(_1, _repeated_ParticularBufId_codec);
				}
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
