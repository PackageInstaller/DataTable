using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerActivityInfo : IMessage<ConfigDataClimbTowerActivityInfo>, IMessage, IEquatable<ConfigDataClimbTowerActivityInfo>, IDeepCloneable<ConfigDataClimbTowerActivityInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerActivityInfo> _parser = new MessageParser<ConfigDataClimbTowerActivityInfo>(() => new ConfigDataClimbTowerActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int TowerIDFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TowerID_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> TowerID_ = CommonFields.DefaultInts;

	public const int MissionListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MissionList_ = CommonFields.DefaultInts;

	public const int CutInVideoIDFieldNumber = 6;

	private int CutInVideoID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TowerID => TowerID_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerActivityInfo(ConfigDataClimbTowerActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		TowerID_ = p1.TowerID_.Clone();
		MissionList_ = p1.MissionList_.Clone();
		CutInVideoID_ = p1.CutInVideoID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerActivityInfo Clone()
	{
		return new ConfigDataClimbTowerActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerActivityInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (!TowerID_.Equals(p1.TowerID_))
		{
			return false;
		}
		if (!MissionList_.Equals(p1.MissionList_))
		{
			return false;
		}
		if (CutInVideoID != p1.CutInVideoID)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= TowerID_.GetHashCode();
		num ^= MissionList_.GetHashCode();
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		TowerID_.WriteTo(p1, _repeated_TowerID_codec);
		MissionList_.WriteTo(p1, _repeated_MissionList_codec);
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CutInVideoID);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += TowerID_.CalculateSize(_repeated_TowerID_codec);
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (TowerID_ == CommonFields.DefaultInts)
		{
			TowerID_ = CommonFields.TempInts;
			TowerID_.Add(p1.TowerID_);
			if (TowerID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TowerID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TowerID_.Add(p1.TowerID_);
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(p1.MissionList_);
			if (MissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionList_.Add(p1.MissionList_);
		}
		if (p1.CutInVideoID != 0)
		{
			CutInVideoID = p1.CutInVideoID;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (TowerID_ == CommonFields.DefaultInts)
				{
					TowerID_ = CommonFields.TempInts;
					TowerID_.AddEntriesFrom(p1, _repeated_TowerID_codec);
					if (TowerID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TowerID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TowerID_.AddEntriesFrom(p1, _repeated_TowerID_codec);
				}
				break;
			case 40u:
			case 42u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
					if (MissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
				}
				break;
			case 48u:
				CutInVideoID = p1.ReadInt32();
				break;
			}
		}
	}
}
