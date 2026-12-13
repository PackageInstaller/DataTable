using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectRobotDefenceInfo : IMessage<ConfigDataSelfBuildSectRobotDefenceInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectRobotDefenceInfo>, IDeepCloneable<ConfigDataSelfBuildSectRobotDefenceInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectRobotDefenceInfo> _parser = new MessageParser<ConfigDataSelfBuildSectRobotDefenceInfo>(() => new ConfigDataSelfBuildSectRobotDefenceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ForceFieldNumber = 3;

	private int Force_;

	public const int ChiefInfoFieldNumber = 4;

	private int ChiefInfo_;

	public const int HomeStyleIdFieldNumber = 5;

	private int HomeStyleId_;

	public const int PlaqueStyleIdFieldNumber = 6;

	private int PlaqueStyleId_;

	public const int CityListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_CityList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> CityList_ = CommonFields.DefaultInts;

	public const int HeadInfoFieldNumber = 8;

	private int HeadInfo_;

	public const int HeadFrameInfoFieldNumber = 9;

	private int HeadFrameInfo_;

	public const int NameplateFieldNumber = 10;

	private int Nameplate_;

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectRobotDefenceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectRobotDefenceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Force
	{
		get
		{
			return Force_;
		}
		set
		{
			Force_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChiefInfo
	{
		get
		{
			return ChiefInfo_;
		}
		set
		{
			ChiefInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HomeStyleId
	{
		get
		{
			return HomeStyleId_;
		}
		set
		{
			HomeStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlaqueStyleId
	{
		get
		{
			return PlaqueStyleId_;
		}
		set
		{
			PlaqueStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CityList => CityList_;

	[DebuggerNonUserCode]
	public int HeadInfo
	{
		get
		{
			return HeadInfo_;
		}
		set
		{
			HeadInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeadFrameInfo
	{
		get
		{
			return HeadFrameInfo_;
		}
		set
		{
			HeadFrameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Nameplate
	{
		get
		{
			return Nameplate_;
		}
		set
		{
			Nameplate_ = value;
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
	public ConfigDataSelfBuildSectRobotDefenceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRobotDefenceInfo(ConfigDataSelfBuildSectRobotDefenceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Force_ = _1.Force_;
		ChiefInfo_ = _1.ChiefInfo_;
		HomeStyleId_ = _1.HomeStyleId_;
		PlaqueStyleId_ = _1.PlaqueStyleId_;
		CityList_ = _1.CityList_.Clone();
		HeadInfo_ = _1.HeadInfo_;
		HeadFrameInfo_ = _1.HeadFrameInfo_;
		Nameplate_ = _1.Nameplate_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRobotDefenceInfo Clone()
	{
		return new ConfigDataSelfBuildSectRobotDefenceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectRobotDefenceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectRobotDefenceInfo _1)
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
		if (Force != _1.Force)
		{
			return false;
		}
		if (ChiefInfo != _1.ChiefInfo)
		{
			return false;
		}
		if (HomeStyleId != _1.HomeStyleId)
		{
			return false;
		}
		if (PlaqueStyleId != _1.PlaqueStyleId)
		{
			return false;
		}
		if (!CityList_.Equals(_1.CityList_))
		{
			return false;
		}
		if (HeadInfo != _1.HeadInfo)
		{
			return false;
		}
		if (HeadFrameInfo != _1.HeadFrameInfo)
		{
			return false;
		}
		if (Nameplate != _1.Nameplate)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (Force != 0)
		{
			num ^= Force.GetHashCode();
		}
		if (ChiefInfo != 0)
		{
			num ^= ChiefInfo.GetHashCode();
		}
		if (HomeStyleId != 0)
		{
			num ^= HomeStyleId.GetHashCode();
		}
		if (PlaqueStyleId != 0)
		{
			num ^= PlaqueStyleId.GetHashCode();
		}
		num ^= CityList_.GetHashCode();
		if (HeadInfo != 0)
		{
			num ^= HeadInfo.GetHashCode();
		}
		if (HeadFrameInfo != 0)
		{
			num ^= HeadFrameInfo.GetHashCode();
		}
		if (Nameplate != 0)
		{
			num ^= Nameplate.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (Force != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Force);
		}
		if (ChiefInfo != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChiefInfo);
		}
		if (HomeStyleId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PlaqueStyleId);
		}
		CityList_.WriteTo(_1, _repeated_CityList_codec);
		if (HeadInfo != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(HeadInfo);
		}
		if (HeadFrameInfo != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(HeadFrameInfo);
		}
		if (Nameplate != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Nameplate);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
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
		if (Force != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Force);
		}
		if (ChiefInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefInfo);
		}
		if (HomeStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaqueStyleId);
		}
		num += CityList_.CalculateSize(_repeated_CityList_codec);
		if (HeadInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadInfo);
		}
		if (HeadFrameInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadFrameInfo);
		}
		if (Nameplate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Nameplate);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectRobotDefenceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Force != 0)
		{
			Force = _1.Force;
		}
		if (_1.ChiefInfo != 0)
		{
			ChiefInfo = _1.ChiefInfo;
		}
		if (_1.HomeStyleId != 0)
		{
			HomeStyleId = _1.HomeStyleId;
		}
		if (_1.PlaqueStyleId != 0)
		{
			PlaqueStyleId = _1.PlaqueStyleId;
		}
		if (CityList_ == CommonFields.DefaultInts)
		{
			CityList_ = CommonFields.TempInts;
			CityList_.Add(_1.CityList_);
			if (CityList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CityList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CityList_.Add(_1.CityList_);
		}
		if (_1.HeadInfo != 0)
		{
			HeadInfo = _1.HeadInfo;
		}
		if (_1.HeadFrameInfo != 0)
		{
			HeadFrameInfo = _1.HeadFrameInfo;
		}
		if (_1.Nameplate != 0)
		{
			Nameplate = _1.Nameplate;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				Force = _1.ReadInt32();
				break;
			case 32u:
				ChiefInfo = _1.ReadInt32();
				break;
			case 40u:
				HomeStyleId = _1.ReadInt32();
				break;
			case 48u:
				PlaqueStyleId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (CityList_ == CommonFields.DefaultInts)
				{
					CityList_ = CommonFields.TempInts;
					CityList_.AddEntriesFrom(_1, _repeated_CityList_codec);
					if (CityList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CityList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CityList_.AddEntriesFrom(_1, _repeated_CityList_codec);
				}
				break;
			case 64u:
				HeadInfo = _1.ReadInt32();
				break;
			case 72u:
				HeadFrameInfo = _1.ReadInt32();
				break;
			case 80u:
				Nameplate = _1.ReadInt32();
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
