using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpiritLightInfo : IMessage<ConfigDataSpiritLightInfo>, IMessage, IEquatable<ConfigDataSpiritLightInfo>, IDeepCloneable<ConfigDataSpiritLightInfo>
{
	private static readonly MessageParser<ConfigDataSpiritLightInfo> _parser = new MessageParser<ConfigDataSpiritLightInfo>(() => new ConfigDataSpiritLightInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int StartTimeListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_StartTimeList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> StartTimeList_ = CommonFields.DefaultInts;

	public const int SignFieldNumber = 5;

	private ActorSign Sign_;

	public const int FxFieldNumber = 6;

	private string Fx_ = "";

	public const int SweepEnergyFieldNumber = 7;

	private int SweepEnergy_;

	public const int PlayerExpFieldNumber = 8;

	private int PlayerExp_;

	public const int SweepDropIdFieldNumber = 9;

	private int SweepDropId_;

	public const int SweepIdFieldNumber = 10;

	private int SweepId_;

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 12;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpiritLightInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpiritLightInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StartTimeList => StartTimeList_;

	[DebuggerNonUserCode]
	public ActorSign Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Fx
	{
		get
		{
			return Fx_;
		}
		set
		{
			Fx_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SweepEnergy
	{
		get
		{
			return SweepEnergy_;
		}
		set
		{
			SweepEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepDropId
	{
		get
		{
			return SweepDropId_;
		}
		set
		{
			SweepDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepId
	{
		get
		{
			return SweepId_;
		}
		set
		{
			SweepId_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSpiritLightInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpiritLightInfo(ConfigDataSpiritLightInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelList_ = _1.LevelList_.Clone();
		StartTimeList_ = _1.StartTimeList_.Clone();
		Sign_ = _1.Sign_;
		Fx_ = _1.Fx_;
		SweepEnergy_ = _1.SweepEnergy_;
		PlayerExp_ = _1.PlayerExp_;
		SweepDropId_ = _1.SweepDropId_;
		SweepId_ = _1.SweepId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpiritLightInfo Clone()
	{
		return new ConfigDataSpiritLightInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSpiritLightInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpiritLightInfo _1)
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
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (!StartTimeList_.Equals(_1.StartTimeList_))
		{
			return false;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		if (Fx != _1.Fx)
		{
			return false;
		}
		if (SweepEnergy != _1.SweepEnergy)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (SweepDropId != _1.SweepDropId)
		{
			return false;
		}
		if (SweepId != _1.SweepId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		num ^= LevelList_.GetHashCode();
		num ^= StartTimeList_.GetHashCode();
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num ^= Sign.GetHashCode();
		}
		if (Fx.Length != 0)
		{
			num ^= Fx.GetHashCode();
		}
		if (SweepEnergy != 0)
		{
			num ^= SweepEnergy.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (SweepDropId != 0)
		{
			num ^= SweepDropId.GetHashCode();
		}
		if (SweepId != 0)
		{
			num ^= SweepId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		StartTimeList_.WriteTo(_1, _repeated_StartTimeList_codec);
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Sign);
		}
		if (Fx.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Fx);
		}
		if (SweepEnergy != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SweepEnergy);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(PlayerExp);
		}
		if (SweepDropId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SweepDropId);
		}
		if (SweepId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SweepId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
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
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		num += StartTimeList_.CalculateSize(_repeated_StartTimeList_codec);
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Sign);
		}
		if (Fx.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Fx);
		}
		if (SweepEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepEnergy);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (SweepDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepDropId);
		}
		if (SweepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepId);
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
	public void MergeFrom(ConfigDataSpiritLightInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(_1.LevelList_);
		}
		if (StartTimeList_ == CommonFields.DefaultInts)
		{
			StartTimeList_ = CommonFields.TempInts;
			StartTimeList_.Add(_1.StartTimeList_);
			if (StartTimeList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StartTimeList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StartTimeList_.Add(_1.StartTimeList_);
		}
		if (_1.Sign != ActorSign.ActorSign_Unknow)
		{
			Sign = _1.Sign;
		}
		if (_1.Fx.Length != 0)
		{
			Fx = _1.Fx;
		}
		if (_1.SweepEnergy != 0)
		{
			SweepEnergy = _1.SweepEnergy;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.SweepDropId != 0)
		{
			SweepDropId = _1.SweepDropId;
		}
		if (_1.SweepId != 0)
		{
			SweepId = _1.SweepId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (StartTimeList_ == CommonFields.DefaultInts)
				{
					StartTimeList_ = CommonFields.TempInts;
					StartTimeList_.AddEntriesFrom(_1, _repeated_StartTimeList_codec);
					if (StartTimeList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StartTimeList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StartTimeList_.AddEntriesFrom(_1, _repeated_StartTimeList_codec);
				}
				break;
			case 40u:
				Sign_ = (ActorSign)_1.ReadEnum();
				break;
			case 50u:
				Fx = string.Intern(_1.ReadString());
				break;
			case 56u:
				SweepEnergy = _1.ReadInt32();
				break;
			case 64u:
				PlayerExp = _1.ReadInt32();
				break;
			case 72u:
				SweepDropId = _1.ReadInt32();
				break;
			case 80u:
				SweepId = _1.ReadInt32();
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
