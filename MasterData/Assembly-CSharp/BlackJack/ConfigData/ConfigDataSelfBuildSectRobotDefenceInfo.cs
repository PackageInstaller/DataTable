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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRobotDefenceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRobotDefenceInfo(ConfigDataSelfBuildSectRobotDefenceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Force_ = p1.Force_;
		ChiefInfo_ = p1.ChiefInfo_;
		HomeStyleId_ = p1.HomeStyleId_;
		PlaqueStyleId_ = p1.PlaqueStyleId_;
		CityList_ = p1.CityList_.Clone();
		HeadInfo_ = p1.HeadInfo_;
		HeadFrameInfo_ = p1.HeadFrameInfo_;
		Nameplate_ = p1.Nameplate_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRobotDefenceInfo Clone()
	{
		return new ConfigDataSelfBuildSectRobotDefenceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectRobotDefenceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectRobotDefenceInfo p1)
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
		if (Force != p1.Force)
		{
			return false;
		}
		if (ChiefInfo != p1.ChiefInfo)
		{
			return false;
		}
		if (HomeStyleId != p1.HomeStyleId)
		{
			return false;
		}
		if (PlaqueStyleId != p1.PlaqueStyleId)
		{
			return false;
		}
		if (!CityList_.Equals(p1.CityList_))
		{
			return false;
		}
		if (HeadInfo != p1.HeadInfo)
		{
			return false;
		}
		if (HeadFrameInfo != p1.HeadFrameInfo)
		{
			return false;
		}
		if (Nameplate != p1.Nameplate)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Force != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Force);
		}
		if (ChiefInfo != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ChiefInfo);
		}
		if (HomeStyleId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(PlaqueStyleId);
		}
		CityList_.WriteTo(p1, _repeated_CityList_codec);
		if (HeadInfo != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(HeadInfo);
		}
		if (HeadFrameInfo != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(HeadFrameInfo);
		}
		if (Nameplate != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Nameplate);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataSelfBuildSectRobotDefenceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Force != 0)
		{
			Force = p1.Force;
		}
		if (p1.ChiefInfo != 0)
		{
			ChiefInfo = p1.ChiefInfo;
		}
		if (p1.HomeStyleId != 0)
		{
			HomeStyleId = p1.HomeStyleId;
		}
		if (p1.PlaqueStyleId != 0)
		{
			PlaqueStyleId = p1.PlaqueStyleId;
		}
		if (CityList_ == CommonFields.DefaultInts)
		{
			CityList_ = CommonFields.TempInts;
			CityList_.Add(p1.CityList_);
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
			CityList_.Add(p1.CityList_);
		}
		if (p1.HeadInfo != 0)
		{
			HeadInfo = p1.HeadInfo;
		}
		if (p1.HeadFrameInfo != 0)
		{
			HeadFrameInfo = p1.HeadFrameInfo;
		}
		if (p1.Nameplate != 0)
		{
			Nameplate = p1.Nameplate;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				Force = p1.ReadInt32();
				break;
			case 32u:
				ChiefInfo = p1.ReadInt32();
				break;
			case 40u:
				HomeStyleId = p1.ReadInt32();
				break;
			case 48u:
				PlaqueStyleId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (CityList_ == CommonFields.DefaultInts)
				{
					CityList_ = CommonFields.TempInts;
					CityList_.AddEntriesFrom(p1, _repeated_CityList_codec);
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
					CityList_.AddEntriesFrom(p1, _repeated_CityList_codec);
				}
				break;
			case 64u:
				HeadInfo = p1.ReadInt32();
				break;
			case 72u:
				HeadFrameInfo = p1.ReadInt32();
				break;
			case 80u:
				Nameplate = p1.ReadInt32();
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
