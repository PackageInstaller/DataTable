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
	public ConfigDataClimbTowerActivityInfo(ConfigDataClimbTowerActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		TowerID_ = _1.TowerID_.Clone();
		MissionList_ = _1.MissionList_.Clone();
		CutInVideoID_ = _1.CutInVideoID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerActivityInfo Clone()
	{
		return new ConfigDataClimbTowerActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerActivityInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (!TowerID_.Equals(_1.TowerID_))
		{
			return false;
		}
		if (!MissionList_.Equals(_1.MissionList_))
		{
			return false;
		}
		if (CutInVideoID != _1.CutInVideoID)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		TowerID_.WriteTo(_1, _repeated_TowerID_codec);
		MissionList_.WriteTo(_1, _repeated_MissionList_codec);
		if (CutInVideoID != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CutInVideoID);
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
	public void MergeFrom(ConfigDataClimbTowerActivityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (TowerID_ == CommonFields.DefaultInts)
		{
			TowerID_ = CommonFields.TempInts;
			TowerID_.Add(_1.TowerID_);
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
			TowerID_.Add(_1.TowerID_);
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(_1.MissionList_);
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
			MissionList_.Add(_1.MissionList_);
		}
		if (_1.CutInVideoID != 0)
		{
			CutInVideoID = _1.CutInVideoID;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (TowerID_ == CommonFields.DefaultInts)
				{
					TowerID_ = CommonFields.TempInts;
					TowerID_.AddEntriesFrom(_1, _repeated_TowerID_codec);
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
					TowerID_.AddEntriesFrom(_1, _repeated_TowerID_codec);
				}
				break;
			case 40u:
			case 42u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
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
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
				}
				break;
			case 48u:
				CutInVideoID = _1.ReadInt32();
				break;
			}
		}
	}
}
