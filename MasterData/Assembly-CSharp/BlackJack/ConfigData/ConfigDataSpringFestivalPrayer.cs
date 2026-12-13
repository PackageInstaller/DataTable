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

	public static void Init(ConfigDataSpringFestivalPrayer _1)
	{
		if (m_festiveId2Infos == null)
		{
			m_festiveId2Infos = new Dictionary<int, Dictionary<int, ConfigDataSpringFestivalPrayer>>();
		}
		if (!m_festiveId2Infos.TryGetValue(_1.SpringFestivalId, out var value))
		{
			value = new Dictionary<int, ConfigDataSpringFestivalPrayer>();
			m_festiveId2Infos.Add(_1.SpringFestivalId, value);
		}
		if (!value.ContainsKey(_1.Day))
		{
			value.Add(_1.Day, _1);
		}
	}

	public static Dictionary<int, ConfigDataSpringFestivalPrayer> GetAllConfig(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalPrayer();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		m_festiveId2Infos.TryGetValue(_1, out var value);
		return value;
	}

	public static ConfigDataSpringFestivalPrayer GetConfig(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalPrayer();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		if (!m_festiveId2Infos.TryGetValue(_1, out var value))
		{
			return null;
		}
		value.TryGetValue(_1, out var value2);
		return value2;
	}

	public static int GetMaxCount(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalPrayer();
		if (m_festiveId2Infos == null)
		{
			return 0;
		}
		if (!m_festiveId2Infos.TryGetValue(_1, out var value))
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
	public ConfigDataSpringFestivalPrayer(ConfigDataSpringFestivalPrayer _1)
		: this()
	{
		ID_ = _1.ID_;
		Day_ = _1.Day_;
		SpringFestivalId_ = _1.SpringFestivalId_;
		MissionIdPool_ = _1.MissionIdPool_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalPrayer Clone()
	{
		return new ConfigDataSpringFestivalPrayer(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSpringFestivalPrayer);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpringFestivalPrayer _1)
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
		if (Day != _1.Day)
		{
			return false;
		}
		if (SpringFestivalId != _1.SpringFestivalId)
		{
			return false;
		}
		if (!MissionIdPool_.Equals(_1.MissionIdPool_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Day != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Day);
		}
		if (SpringFestivalId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SpringFestivalId);
		}
		MissionIdPool_.WriteTo(_1, _repeated_MissionIdPool_codec);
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
	public void MergeFrom(ConfigDataSpringFestivalPrayer _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Day != 0)
		{
			Day = _1.Day;
		}
		if (_1.SpringFestivalId != 0)
		{
			SpringFestivalId = _1.SpringFestivalId;
		}
		if (MissionIdPool_ == CommonFields.DefaultInts)
		{
			MissionIdPool_ = CommonFields.TempInts;
			MissionIdPool_.Add(_1.MissionIdPool_);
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
			MissionIdPool_.Add(_1.MissionIdPool_);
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
				Day = _1.ReadInt32();
				break;
			case 32u:
				SpringFestivalId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (MissionIdPool_ == CommonFields.DefaultInts)
				{
					MissionIdPool_ = CommonFields.TempInts;
					MissionIdPool_.AddEntriesFrom(_1, _repeated_MissionIdPool_codec);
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
					MissionIdPool_.AddEntriesFrom(_1, _repeated_MissionIdPool_codec);
				}
				break;
			}
		}
	}
}
