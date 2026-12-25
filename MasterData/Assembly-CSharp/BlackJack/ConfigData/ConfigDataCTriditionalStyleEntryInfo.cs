using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleEntryInfo : IMessage<ConfigDataCTriditionalStyleEntryInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleEntryInfo>, IDeepCloneable<ConfigDataCTriditionalStyleEntryInfo>
{
	private List<int> m_curCharData;

	private static Dictionary<int, ConfigDataCTriditionalStyleEntryInfo> s_activityId2EntryInfos = new Dictionary<int, ConfigDataCTriditionalStyleEntryInfo>();

	private static readonly MessageParser<ConfigDataCTriditionalStyleEntryInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleEntryInfo>(() => new ConfigDataCTriditionalStyleEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIDFieldNumber = 3;

	private int ActivityID_;

	public const int LevelIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LevelIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LevelIds_ = CommonFields.DefaultInts;

	public const int MissionIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MissionIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MissionIds_ = CommonFields.DefaultInts;

	public const int LevelUpBufCountFieldNumber = 6;

	private int LevelUpBufCount_;

	public const int ExpCharCountCoefFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ExpCharCountCoef_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ExpCharCountCoef_ = CommonFields.DefaultInts;

	public const int SubTitleNameStrKeyFieldNumber = 8;

	private string SubTitleNameStrKey_ = "";

	public ConfigDataCTriditionalStyleEntryExtInfo ExtInfo { get; set; }

	public List<int> CurCharData
	{
		get
		{
			if (m_curCharData.IsNullOrEmpty())
			{
				if (!IsExtMode())
				{
					return EnumerableEmptyRefs.EmptyListInts;
				}
				m_curCharData = new List<int>();
				foreach (KeyValuePair<int, ConfigDataCTriditionalStyleExtCharsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCTriditionalStyleExtCharsInfo())
				{
					if (item.Value.GroupId == ExtInfo.CharGroupId)
					{
						m_curCharData.Add(item.Value.CharId);
					}
				}
			}
			return m_curCharData;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIds => LevelIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionIds => MissionIds_;

	[DebuggerNonUserCode]
	public int LevelUpBufCount
	{
		get
		{
			return LevelUpBufCount_;
		}
		set
		{
			LevelUpBufCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ExpCharCountCoef => ExpCharCountCoef_;

	[DebuggerNonUserCode]
	public string SubTitleNameStrKey
	{
		get
		{
			return SubTitleNameStrKey_;
		}
		set
		{
			SubTitleNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SubTitleName => ConfigDataUtils._0024Shb(SubTitleNameStrKey);

	public bool IsExtMode()
	{
		return ExtInfo != null;
	}

	public static void RegistEntryInfo(ConfigDataCTriditionalStyleEntryInfo p1)
	{
		if (p1 != null)
		{
			s_activityId2EntryInfos.set_Item(p1.ActivityID, p1);
		}
	}

	public static ConfigDataCTriditionalStyleEntryInfo GetEntryConfigByActivityId(int p1)
	{
		if (s_activityId2EntryInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleEntryInfo(ConfigDataCTriditionalStyleEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityID_ = p1.ActivityID_;
		LevelIds_ = p1.LevelIds_.Clone();
		MissionIds_ = p1.MissionIds_.Clone();
		LevelUpBufCount_ = p1.LevelUpBufCount_;
		ExpCharCountCoef_ = p1.ExpCharCountCoef_.Clone();
		SubTitleNameStrKey_ = p1.SubTitleNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleEntryInfo Clone()
	{
		return new ConfigDataCTriditionalStyleEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleEntryInfo p1)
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
		if (ActivityID != p1.ActivityID)
		{
			return false;
		}
		if (!LevelIds_.Equals(p1.LevelIds_))
		{
			return false;
		}
		if (!MissionIds_.Equals(p1.MissionIds_))
		{
			return false;
		}
		if (LevelUpBufCount != p1.LevelUpBufCount)
		{
			return false;
		}
		if (!ExpCharCountCoef_.Equals(p1.ExpCharCountCoef_))
		{
			return false;
		}
		if (SubTitleNameStrKey != p1.SubTitleNameStrKey)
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
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		num ^= LevelIds_.GetHashCode();
		num ^= MissionIds_.GetHashCode();
		if (LevelUpBufCount != 0)
		{
			num ^= LevelUpBufCount.GetHashCode();
		}
		num ^= ExpCharCountCoef_.GetHashCode();
		if (SubTitleNameStrKey.Length != 0)
		{
			num ^= SubTitleNameStrKey.GetHashCode();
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
		if (ActivityID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityID);
		}
		LevelIds_.WriteTo(p1, _repeated_LevelIds_codec);
		MissionIds_.WriteTo(p1, _repeated_MissionIds_codec);
		if (LevelUpBufCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LevelUpBufCount);
		}
		ExpCharCountCoef_.WriteTo(p1, _repeated_ExpCharCountCoef_codec);
		if (SubTitleNameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(SubTitleNameStrKey);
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
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		num += LevelIds_.CalculateSize(_repeated_LevelIds_codec);
		num += MissionIds_.CalculateSize(_repeated_MissionIds_codec);
		if (LevelUpBufCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelUpBufCount);
		}
		num += ExpCharCountCoef_.CalculateSize(_repeated_ExpCharCountCoef_codec);
		if (SubTitleNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SubTitleNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityID != 0)
		{
			ActivityID = p1.ActivityID;
		}
		if (LevelIds_ == CommonFields.DefaultInts)
		{
			LevelIds_ = CommonFields.TempInts;
			LevelIds_.Add(p1.LevelIds_);
			if (LevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIds_.Add(p1.LevelIds_);
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(p1.MissionIds_);
			if (MissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionIds_.Add(p1.MissionIds_);
		}
		if (p1.LevelUpBufCount != 0)
		{
			LevelUpBufCount = p1.LevelUpBufCount;
		}
		if (ExpCharCountCoef_ == CommonFields.DefaultInts)
		{
			ExpCharCountCoef_ = CommonFields.TempInts;
			ExpCharCountCoef_.Add(p1.ExpCharCountCoef_);
			if (ExpCharCountCoef_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExpCharCountCoef_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExpCharCountCoef_.Add(p1.ExpCharCountCoef_);
		}
		if (p1.SubTitleNameStrKey.Length != 0)
		{
			SubTitleNameStrKey = p1.SubTitleNameStrKey;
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
				ActivityID = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (LevelIds_ == CommonFields.DefaultInts)
				{
					LevelIds_ = CommonFields.TempInts;
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
					if (LevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
				}
				break;
			case 40u:
			case 42u:
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
					if (MissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
				}
				break;
			case 48u:
				LevelUpBufCount = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ExpCharCountCoef_ == CommonFields.DefaultInts)
				{
					ExpCharCountCoef_ = CommonFields.TempInts;
					ExpCharCountCoef_.AddEntriesFrom(p1, _repeated_ExpCharCountCoef_codec);
					if (ExpCharCountCoef_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExpCharCountCoef_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExpCharCountCoef_.AddEntriesFrom(p1, _repeated_ExpCharCountCoef_codec);
				}
				break;
			case 66u:
				SubTitleNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
