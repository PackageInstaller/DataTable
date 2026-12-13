using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNoviceLevelMissionInfo : IMessage<ConfigDataNoviceLevelMissionInfo>, IMessage, IEquatable<ConfigDataNoviceLevelMissionInfo>, IDeepCloneable<ConfigDataNoviceLevelMissionInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	private static int m_minLevelRequire = int.MaxValue;

	private static Dictionary<int, int> m_mission2Level = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataNoviceLevelMissionInfo> _parser = new MessageParser<ConfigDataNoviceLevelMissionInfo>(() => new ConfigDataNoviceLevelMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AcceptQuestFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AcceptQuest_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AcceptQuest_ = CommonFields.DefaultInts;

	public const int FreeGiftFieldNumber = 4;

	private int FreeGift_;

	public const int RecommendedGiftFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RecommendedGift_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> RecommendedGift_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNoviceLevelMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNoviceLevelMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AcceptQuest => AcceptQuest_;

	[DebuggerNonUserCode]
	public int FreeGift
	{
		get
		{
			return FreeGift_;
		}
		set
		{
			FreeGift_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RecommendedGift => RecommendedGift_;

	public static void SetMinLevelRequire(int _1)
	{
		m_minLevelRequire = _1;
	}

	public static int GetMinLevelRequire()
	{
		ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo();
		return m_minLevelRequire;
	}

	public static void AddMission2Level(int _1, int _1)
	{
		if (!m_mission2Level.ContainsKey(_1))
		{
			m_mission2Level.Add(_1, _1);
		}
	}

	public static int GetLevelByMissionId(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo();
		if (!m_mission2Level.TryGetValue(_1, out var value))
		{
			return int.MaxValue;
		}
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceLevelMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceLevelMissionInfo(ConfigDataNoviceLevelMissionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AcceptQuest_ = _1.AcceptQuest_.Clone();
		FreeGift_ = _1.FreeGift_;
		RecommendedGift_ = _1.RecommendedGift_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceLevelMissionInfo Clone()
	{
		return new ConfigDataNoviceLevelMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataNoviceLevelMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNoviceLevelMissionInfo _1)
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
		if (!AcceptQuest_.Equals(_1.AcceptQuest_))
		{
			return false;
		}
		if (FreeGift != _1.FreeGift)
		{
			return false;
		}
		if (!RecommendedGift_.Equals(_1.RecommendedGift_))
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
		num ^= AcceptQuest_.GetHashCode();
		if (FreeGift != 0)
		{
			num ^= FreeGift.GetHashCode();
		}
		num ^= RecommendedGift_.GetHashCode();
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
		AcceptQuest_.WriteTo(_1, _repeated_AcceptQuest_codec);
		if (FreeGift != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FreeGift);
		}
		RecommendedGift_.WriteTo(_1, _repeated_RecommendedGift_codec);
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
		num += AcceptQuest_.CalculateSize(_repeated_AcceptQuest_codec);
		if (FreeGift != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeGift);
		}
		num += RecommendedGift_.CalculateSize(_repeated_RecommendedGift_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNoviceLevelMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (AcceptQuest_ == CommonFields.DefaultInts)
		{
			AcceptQuest_ = CommonFields.TempInts;
			AcceptQuest_.Add(_1.AcceptQuest_);
			if (AcceptQuest_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AcceptQuest_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AcceptQuest_.Add(_1.AcceptQuest_);
		}
		if (_1.FreeGift != 0)
		{
			FreeGift = _1.FreeGift;
		}
		if (RecommendedGift_ == CommonFields.DefaultInts)
		{
			RecommendedGift_ = CommonFields.TempInts;
			RecommendedGift_.Add(_1.RecommendedGift_);
			if (RecommendedGift_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecommendedGift_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecommendedGift_.Add(_1.RecommendedGift_);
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
				if (AcceptQuest_ == CommonFields.DefaultInts)
				{
					AcceptQuest_ = CommonFields.TempInts;
					AcceptQuest_.AddEntriesFrom(_1, _repeated_AcceptQuest_codec);
					if (AcceptQuest_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AcceptQuest_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AcceptQuest_.AddEntriesFrom(_1, _repeated_AcceptQuest_codec);
				}
				break;
			case 32u:
				FreeGift = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (RecommendedGift_ == CommonFields.DefaultInts)
				{
					RecommendedGift_ = CommonFields.TempInts;
					RecommendedGift_.AddEntriesFrom(_1, _repeated_RecommendedGift_codec);
					if (RecommendedGift_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecommendedGift_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecommendedGift_.AddEntriesFrom(_1, _repeated_RecommendedGift_codec);
				}
				break;
			}
		}
	}
}
