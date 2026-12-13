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

	private static readonly FieldCodec<CliqueChallengeCliqueType> _repeated_ChallengeIds_codec = FieldCodec.ForEnum(34u, (CliqueChallengeCliqueType result) => (int)result, (int result) => (CliqueChallengeCliqueType)result);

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

	public static ConfigDataCliqueChallengeCollectLimitOpenInfo GetOpenLimitOfPlayerLevel(int _1)
	{
		ConfigDataCliqueChallengeCollectLimitOpenInfo value = null;
		if (!s_openLevels.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public static void RegistLimitOpenInfo(ConfigDataCliqueChallengeCollectLimitOpenInfo _1)
	{
		s_openLevels.set_Item(_1.PlayerLevel, _1);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectLimitOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectLimitOpenInfo(ConfigDataCliqueChallengeCollectLimitOpenInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PlayerLevel_ = _1.PlayerLevel_;
		ChallengeIds_ = _1.ChallengeIds_.Clone();
		OpenHours_ = _1.OpenHours_;
		ShowCollectNum_ = _1.ShowCollectNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectLimitOpenInfo Clone()
	{
		return new ConfigDataCliqueChallengeCollectLimitOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueChallengeCollectLimitOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeCollectLimitOpenInfo _1)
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
		if (PlayerLevel != _1.PlayerLevel)
		{
			return false;
		}
		if (!ChallengeIds_.Equals(_1.ChallengeIds_))
		{
			return false;
		}
		if (OpenHours != _1.OpenHours)
		{
			return false;
		}
		if (ShowCollectNum != _1.ShowCollectNum)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PlayerLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayerLevel);
		}
		ChallengeIds_.WriteTo(_1, _repeated_ChallengeIds_codec);
		if (OpenHours != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(OpenHours);
		}
		if (ShowCollectNum != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ShowCollectNum);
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
	public void MergeFrom(ConfigDataCliqueChallengeCollectLimitOpenInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PlayerLevel != 0)
		{
			PlayerLevel = _1.PlayerLevel;
		}
		if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
		{
			ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
			ChallengeIds_.Add(_1.ChallengeIds_);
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
			ChallengeIds_.Add(_1.ChallengeIds_);
		}
		if (_1.OpenHours != 0)
		{
			OpenHours = _1.OpenHours;
		}
		if (_1.ShowCollectNum != 0)
		{
			ShowCollectNum = _1.ShowCollectNum;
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
				PlayerLevel = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
				{
					ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
					ChallengeIds_.AddEntriesFrom(_1, _repeated_ChallengeIds_codec);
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
					ChallengeIds_.AddEntriesFrom(_1, _repeated_ChallengeIds_codec);
				}
				break;
			case 40u:
				OpenHours = _1.ReadInt32();
				break;
			case 48u:
				ShowCollectNum = _1.ReadInt32();
				break;
			}
		}
	}
}
