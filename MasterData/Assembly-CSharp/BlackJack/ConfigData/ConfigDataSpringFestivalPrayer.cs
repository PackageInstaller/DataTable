using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpringFestivalPrayer : IMessage<ConfigDataSpringFestivalPrayer>, IMessage, IEquatable<ConfigDataSpringFestivalPrayer>, IDeepCloneable<ConfigDataSpringFestivalPrayer>
{
	private static Dictionary<int, Dictionary<int, ConfigDataSpringFestivalPrayer>> m_festiveId2Infos;

	private static readonly MessageParser<ConfigDataSpringFestivalPrayer> _parser = new MessageParser<ConfigDataSpringFestivalPrayer>(() => new ConfigDataSpringFestivalPrayer());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DayFieldNumber = 3;

	private int Day_;

	public const int SpringFestivalIdFieldNumber = 4;

	private int SpringFestivalId_;

	public const int MissionIdPoolFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MissionIdPool_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MissionIdPool_ = CommonFields.DefaultInts;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpringFestivalPrayer> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpringFestivalPrayerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Day
	{
		get
		{
			return Day_;
		}
		set
		{
			Day_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpringFestivalId
	{
		get
		{
			return SpringFestivalId_;
		}
		set
		{
			SpringFestivalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionIdPool => MissionIdPool_;

	public static void Init(ConfigDataSpringFestivalPrayer p1)
	{
		if (m_festiveId2Infos == null)
		{
			m_festiveId2Infos = new Dictionary<int, Dictionary<int, ConfigDataSpringFestivalPrayer>>();
		}
		if (!m_festiveId2Infos.TryGetValue(p1.SpringFestivalId, out var value))
		{
			value = new Dictionary<int, ConfigDataSpringFestivalPrayer>();
			m_festiveId2Infos.Add(p1.SpringFestivalId, value);
		}
		if (!value.ContainsKey(p1.Day))
		{
			value.Add(p1.Day, p1);
		}
	}

	public static Dictionary<int, ConfigDataSpringFestivalPrayer> GetAllConfig(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalPrayer();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		m_festiveId2Infos.TryGetValue(p1, out var value);
		return value;
	}

	public static ConfigDataSpringFestivalPrayer GetConfig(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalPrayer();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		if (!m_festiveId2Infos.TryGetValue(p1, out var value))
		{
			return null;
		}
		value.TryGetValue(p2, out var value2);
		return value2;
	}

	public static int GetMaxCount(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalPrayer();
		if (m_festiveId2Infos == null)
		{
			return 0;
		}
		if (!m_festiveId2Infos.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value.Count;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_festiveId2Infos = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalPrayer()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalPrayer(ConfigDataSpringFestivalPrayer p1)
		: this()
	{
		ID_ = p1.ID_;
		Day_ = p1.Day_;
		SpringFestivalId_ = p1.SpringFestivalId_;
		MissionIdPool_ = p1.MissionIdPool_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalPrayer Clone()
	{
		return new ConfigDataSpringFestivalPrayer(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSpringFestivalPrayer);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpringFestivalPrayer p1)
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
		if (Day != p1.Day)
		{
			return false;
		}
		if (SpringFestivalId != p1.SpringFestivalId)
		{
			return false;
		}
		if (!MissionIdPool_.Equals(p1.MissionIdPool_))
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
		if (Day != 0)
		{
			num ^= Day.GetHashCode();
		}
		if (SpringFestivalId != 0)
		{
			num ^= SpringFestivalId.GetHashCode();
		}
		num ^= MissionIdPool_.GetHashCode();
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
		if (Day != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Day);
		}
		if (SpringFestivalId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SpringFestivalId);
		}
		MissionIdPool_.WriteTo(p1, _repeated_MissionIdPool_codec);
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
		if (Day != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Day);
		}
		if (SpringFestivalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpringFestivalId);
		}
		num += MissionIdPool_.CalculateSize(_repeated_MissionIdPool_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSpringFestivalPrayer p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Day != 0)
		{
			Day = p1.Day;
		}
		if (p1.SpringFestivalId != 0)
		{
			SpringFestivalId = p1.SpringFestivalId;
		}
		if (MissionIdPool_ == CommonFields.DefaultInts)
		{
			MissionIdPool_ = CommonFields.TempInts;
			MissionIdPool_.Add(p1.MissionIdPool_);
			if (MissionIdPool_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionIdPool_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionIdPool_.Add(p1.MissionIdPool_);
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
				Day = p1.ReadInt32();
				break;
			case 32u:
				SpringFestivalId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (MissionIdPool_ == CommonFields.DefaultInts)
				{
					MissionIdPool_ = CommonFields.TempInts;
					MissionIdPool_.AddEntriesFrom(p1, _repeated_MissionIdPool_codec);
					if (MissionIdPool_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionIdPool_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionIdPool_.AddEntriesFrom(p1, _repeated_MissionIdPool_codec);
				}
				break;
			}
		}
	}
}
