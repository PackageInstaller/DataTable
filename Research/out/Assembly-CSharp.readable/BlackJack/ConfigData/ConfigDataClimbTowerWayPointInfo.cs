using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerWayPointInfo : IMessage<ConfigDataClimbTowerWayPointInfo>, IMessage, IEquatable<ConfigDataClimbTowerWayPointInfo>, IDeepCloneable<ConfigDataClimbTowerWayPointInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerWayPointInfo> _parser = new MessageParser<ConfigDataClimbTowerWayPointInfo>(() => new ConfigDataClimbTowerWayPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescFieldNumber = 3;

	private string Desc_ = "";

	public const int LinkedPointsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LinkedPoints_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LinkedPoints_ = CommonFields.DefaultInts;

	public const int EventListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EventList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EventList_ = CommonFields.DefaultInts;

	public const int EventRatioListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_EventRatioList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> EventRatioList_ = CommonFields.DefaultInts;

	public const int EnergyFieldNumber = 7;

	private int Energy_;

	public const int AreaFieldNumber = 8;

	private int Area_;

	public const int LevelFieldNumber = 9;

	private int Level_;

	public const int PliesFieldNumber = 10;

	private int Plies_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerWayPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerWayPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LinkedPoints => LinkedPoints_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EventList => EventList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EventRatioList => EventRatioList_;

	[DebuggerNonUserCode]
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Area
	{
		get
		{
			return Area_;
		}
		set
		{
			Area_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Plies
	{
		get
		{
			return Plies_;
		}
		set
		{
			Plies_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerWayPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerWayPointInfo(ConfigDataClimbTowerWayPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Desc_ = p1.Desc_;
		LinkedPoints_ = p1.LinkedPoints_.Clone();
		EventList_ = p1.EventList_.Clone();
		EventRatioList_ = p1.EventRatioList_.Clone();
		Energy_ = p1.Energy_;
		Area_ = p1.Area_;
		Level_ = p1.Level_;
		Plies_ = p1.Plies_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerWayPointInfo Clone()
	{
		return new ConfigDataClimbTowerWayPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerWayPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerWayPointInfo p1)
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
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (!LinkedPoints_.Equals(p1.LinkedPoints_))
		{
			return false;
		}
		if (!EventList_.Equals(p1.EventList_))
		{
			return false;
		}
		if (!EventRatioList_.Equals(p1.EventRatioList_))
		{
			return false;
		}
		if (Energy != p1.Energy)
		{
			return false;
		}
		if (Area != p1.Area)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Plies != p1.Plies)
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
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		num ^= LinkedPoints_.GetHashCode();
		num ^= EventList_.GetHashCode();
		num ^= EventRatioList_.GetHashCode();
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		if (Area != 0)
		{
			num ^= Area.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Plies != 0)
		{
			num ^= Plies.GetHashCode();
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
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Desc);
		}
		LinkedPoints_.WriteTo(p1, _repeated_LinkedPoints_codec);
		EventList_.WriteTo(p1, _repeated_EventList_codec);
		EventRatioList_.WriteTo(p1, _repeated_EventRatioList_codec);
		if (Energy != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Energy);
		}
		if (Area != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Area);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Level);
		}
		if (Plies != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Plies);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		num += LinkedPoints_.CalculateSize(_repeated_LinkedPoints_codec);
		num += EventList_.CalculateSize(_repeated_EventList_codec);
		num += EventRatioList_.CalculateSize(_repeated_EventRatioList_codec);
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (Area != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Area);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Plies != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Plies);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerWayPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Desc.Length != 0)
		{
			Desc = p1.Desc;
		}
		if (LinkedPoints_ == CommonFields.DefaultInts)
		{
			LinkedPoints_ = CommonFields.TempInts;
			LinkedPoints_.Add(p1.LinkedPoints_);
			if (LinkedPoints_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LinkedPoints_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LinkedPoints_.Add(p1.LinkedPoints_);
		}
		if (EventList_ == CommonFields.DefaultInts)
		{
			EventList_ = CommonFields.TempInts;
			EventList_.Add(p1.EventList_);
			if (EventList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventList_.Add(p1.EventList_);
		}
		if (EventRatioList_ == CommonFields.DefaultInts)
		{
			EventRatioList_ = CommonFields.TempInts;
			EventRatioList_.Add(p1.EventRatioList_);
			if (EventRatioList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventRatioList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventRatioList_.Add(p1.EventRatioList_);
		}
		if (p1.Energy != 0)
		{
			Energy = p1.Energy;
		}
		if (p1.Area != 0)
		{
			Area = p1.Area;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Plies != 0)
		{
			Plies = p1.Plies;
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
				Desc = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (LinkedPoints_ == CommonFields.DefaultInts)
				{
					LinkedPoints_ = CommonFields.TempInts;
					LinkedPoints_.AddEntriesFrom(p1, _repeated_LinkedPoints_codec);
					if (LinkedPoints_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LinkedPoints_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LinkedPoints_.AddEntriesFrom(p1, _repeated_LinkedPoints_codec);
				}
				break;
			case 40u:
			case 42u:
				if (EventList_ == CommonFields.DefaultInts)
				{
					EventList_ = CommonFields.TempInts;
					EventList_.AddEntriesFrom(p1, _repeated_EventList_codec);
					if (EventList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventList_.AddEntriesFrom(p1, _repeated_EventList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (EventRatioList_ == CommonFields.DefaultInts)
				{
					EventRatioList_ = CommonFields.TempInts;
					EventRatioList_.AddEntriesFrom(p1, _repeated_EventRatioList_codec);
					if (EventRatioList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventRatioList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventRatioList_.AddEntriesFrom(p1, _repeated_EventRatioList_codec);
				}
				break;
			case 56u:
				Energy = p1.ReadInt32();
				break;
			case 64u:
				Area = p1.ReadInt32();
				break;
			case 72u:
				Level = p1.ReadInt32();
				break;
			case 80u:
				Plies = p1.ReadInt32();
				break;
			}
		}
	}
}
