using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeCollectLimitOpenInfo : IMessage<ConfigDataCliqueChallengeCollectLimitOpenInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeCollectLimitOpenInfo>, IDeepCloneable<ConfigDataCliqueChallengeCollectLimitOpenInfo>
{
	private static Dictionary<int, ConfigDataCliqueChallengeCollectLimitOpenInfo> s_openLevels = new Dictionary<int, ConfigDataCliqueChallengeCollectLimitOpenInfo>();

	private static readonly MessageParser<ConfigDataCliqueChallengeCollectLimitOpenInfo> _parser = new MessageParser<ConfigDataCliqueChallengeCollectLimitOpenInfo>(() => new ConfigDataCliqueChallengeCollectLimitOpenInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PlayerLevelFieldNumber = 3;

	private int PlayerLevel_;

	public const int ChallengeIdsFieldNumber = 4;

	private static readonly FieldCodec<CliqueChallengeCliqueType> _repeated_ChallengeIds_codec = FieldCodec.ForEnum(34u, (CliqueChallengeCliqueType p1) => (int)p1, (int p1) => (CliqueChallengeCliqueType)p1);

	private RepeatedField<CliqueChallengeCliqueType> ChallengeIds_ = CommonFields.DefaultCliqueChallengeCliqueTypes;

	public const int OpenHoursFieldNumber = 5;

	private int OpenHours_;

	public const int ShowCollectNumFieldNumber = 6;

	private int ShowCollectNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeCollectLimitOpenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeCollectLimitOpenInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PlayerLevel
	{
		get
		{
			return PlayerLevel_;
		}
		set
		{
			PlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CliqueChallengeCliqueType> ChallengeIds => ChallengeIds_;

	[DebuggerNonUserCode]
	public int OpenHours
	{
		get
		{
			return OpenHours_;
		}
		set
		{
			OpenHours_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowCollectNum
	{
		get
		{
			return ShowCollectNum_;
		}
		set
		{
			ShowCollectNum_ = value;
		}
	}

	public static ConfigDataCliqueChallengeCollectLimitOpenInfo GetOpenLimitOfPlayerLevel(int p1)
	{
		ConfigDataCliqueChallengeCollectLimitOpenInfo value = null;
		if (!s_openLevels.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public static void RegistLimitOpenInfo(ConfigDataCliqueChallengeCollectLimitOpenInfo p1)
	{
		s_openLevels.set_Item(p1.PlayerLevel, p1);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectLimitOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectLimitOpenInfo(ConfigDataCliqueChallengeCollectLimitOpenInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PlayerLevel_ = p1.PlayerLevel_;
		ChallengeIds_ = p1.ChallengeIds_.Clone();
		OpenHours_ = p1.OpenHours_;
		ShowCollectNum_ = p1.ShowCollectNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectLimitOpenInfo Clone()
	{
		return new ConfigDataCliqueChallengeCollectLimitOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueChallengeCollectLimitOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeCollectLimitOpenInfo p1)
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
		if (PlayerLevel != p1.PlayerLevel)
		{
			return false;
		}
		if (!ChallengeIds_.Equals(p1.ChallengeIds_))
		{
			return false;
		}
		if (OpenHours != p1.OpenHours)
		{
			return false;
		}
		if (ShowCollectNum != p1.ShowCollectNum)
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
		if (PlayerLevel != 0)
		{
			num ^= PlayerLevel.GetHashCode();
		}
		num ^= ChallengeIds_.GetHashCode();
		if (OpenHours != 0)
		{
			num ^= OpenHours.GetHashCode();
		}
		if (ShowCollectNum != 0)
		{
			num ^= ShowCollectNum.GetHashCode();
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
		if (PlayerLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PlayerLevel);
		}
		ChallengeIds_.WriteTo(p1, _repeated_ChallengeIds_codec);
		if (OpenHours != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OpenHours);
		}
		if (ShowCollectNum != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ShowCollectNum);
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
		if (PlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerLevel);
		}
		num += ChallengeIds_.CalculateSize(_repeated_ChallengeIds_codec);
		if (OpenHours != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenHours);
		}
		if (ShowCollectNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowCollectNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeCollectLimitOpenInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PlayerLevel != 0)
		{
			PlayerLevel = p1.PlayerLevel;
		}
		if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
		{
			ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
			ChallengeIds_.Add(p1.ChallengeIds_);
			if (ChallengeIds_.Count != 0)
			{
				CommonFields.TempCliqueChallengeCliqueTypes = new RepeatedField<CliqueChallengeCliqueType>();
			}
			else
			{
				ChallengeIds_ = CommonFields.DefaultCliqueChallengeCliqueTypes;
			}
		}
		else
		{
			ChallengeIds_.Add(p1.ChallengeIds_);
		}
		if (p1.OpenHours != 0)
		{
			OpenHours = p1.OpenHours;
		}
		if (p1.ShowCollectNum != 0)
		{
			ShowCollectNum = p1.ShowCollectNum;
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
				PlayerLevel = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
				{
					ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
					ChallengeIds_.AddEntriesFrom(p1, _repeated_ChallengeIds_codec);
					if (ChallengeIds_.Count != 0)
					{
						CommonFields.TempCliqueChallengeCliqueTypes = new RepeatedField<CliqueChallengeCliqueType>();
					}
					else
					{
						ChallengeIds_ = CommonFields.DefaultCliqueChallengeCliqueTypes;
					}
				}
				else
				{
					ChallengeIds_.AddEntriesFrom(p1, _repeated_ChallengeIds_codec);
				}
				break;
			case 40u:
				OpenHours = p1.ReadInt32();
				break;
			case 48u:
				ShowCollectNum = p1.ReadInt32();
				break;
			}
		}
	}
}
