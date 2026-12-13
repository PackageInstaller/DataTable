using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildConveneInfo : IMessage<ConfigDataGuildConveneInfo>, IMessage, IEquatable<ConfigDataGuildConveneInfo>, IDeepCloneable<ConfigDataGuildConveneInfo>
{
	public static Dictionary<int, int> MissionId2ActivityIdDic = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataGuildConveneInfo> _parser = new MessageParser<ConfigDataGuildConveneInfo>(() => new ConfigDataGuildConveneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OperationalIdFieldNumber = 3;

	private int OperationalId_;

	public const int MissionsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Missions_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Missions_ = CommonFields.DefaultInts;

	public const int ContributionRewardInfosFieldNumber = 5;

	private static readonly FieldCodec<GuildConveneContributionRewardInfo> _repeated_ContributionRewardInfos_codec = FieldCodec.ForMessage(42u, GuildConveneContributionRewardInfo.Parser);

	private RepeatedField<GuildConveneContributionRewardInfo> ContributionRewardInfos_ = CommonFields.DefaultGuildConveneContributionRewardInfos;

	public const int PlayerContributionLimitFieldNumber = 6;

	private int PlayerContributionLimit_;

	public const int GuildContributionLimitFieldNumber = 7;

	private int GuildContributionLimit_;

	public const int ContributionDayShowFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ContributionDayShow_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> ContributionDayShow_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildConveneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildConveneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OperationalId
	{
		get
		{
			return OperationalId_;
		}
		set
		{
			OperationalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Missions => Missions_;

	[DebuggerNonUserCode]
	public RepeatedField<GuildConveneContributionRewardInfo> ContributionRewardInfos => ContributionRewardInfos_;

	[DebuggerNonUserCode]
	public int PlayerContributionLimit
	{
		get
		{
			return PlayerContributionLimit_;
		}
		set
		{
			PlayerContributionLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuildContributionLimit
	{
		get
		{
			return GuildContributionLimit_;
		}
		set
		{
			GuildContributionLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ContributionDayShow => ContributionDayShow_;

	[DebuggerNonUserCode]
	public ConfigDataGuildConveneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildConveneInfo(ConfigDataGuildConveneInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		OperationalId_ = _1.OperationalId_;
		Missions_ = _1.Missions_.Clone();
		ContributionRewardInfos_ = _1.ContributionRewardInfos_.Clone();
		PlayerContributionLimit_ = _1.PlayerContributionLimit_;
		GuildContributionLimit_ = _1.GuildContributionLimit_;
		ContributionDayShow_ = _1.ContributionDayShow_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildConveneInfo Clone()
	{
		return new ConfigDataGuildConveneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildConveneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildConveneInfo _1)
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
		if (OperationalId != _1.OperationalId)
		{
			return false;
		}
		if (!Missions_.Equals(_1.Missions_))
		{
			return false;
		}
		if (!ContributionRewardInfos_.Equals(_1.ContributionRewardInfos_))
		{
			return false;
		}
		if (PlayerContributionLimit != _1.PlayerContributionLimit)
		{
			return false;
		}
		if (GuildContributionLimit != _1.GuildContributionLimit)
		{
			return false;
		}
		if (!ContributionDayShow_.Equals(_1.ContributionDayShow_))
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
		if (OperationalId != 0)
		{
			num ^= OperationalId.GetHashCode();
		}
		num ^= Missions_.GetHashCode();
		num ^= ContributionRewardInfos_.GetHashCode();
		if (PlayerContributionLimit != 0)
		{
			num ^= PlayerContributionLimit.GetHashCode();
		}
		if (GuildContributionLimit != 0)
		{
			num ^= GuildContributionLimit.GetHashCode();
		}
		num ^= ContributionDayShow_.GetHashCode();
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
		if (OperationalId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(OperationalId);
		}
		Missions_.WriteTo(_1, _repeated_Missions_codec);
		ContributionRewardInfos_.WriteTo(_1, _repeated_ContributionRewardInfos_codec);
		if (PlayerContributionLimit != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PlayerContributionLimit);
		}
		if (GuildContributionLimit != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(GuildContributionLimit);
		}
		ContributionDayShow_.WriteTo(_1, _repeated_ContributionDayShow_codec);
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
		if (OperationalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationalId);
		}
		num += Missions_.CalculateSize(_repeated_Missions_codec);
		num += ContributionRewardInfos_.CalculateSize(_repeated_ContributionRewardInfos_codec);
		if (PlayerContributionLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerContributionLimit);
		}
		if (GuildContributionLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildContributionLimit);
		}
		num += ContributionDayShow_.CalculateSize(_repeated_ContributionDayShow_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildConveneInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.OperationalId != 0)
		{
			OperationalId = _1.OperationalId;
		}
		if (Missions_ == CommonFields.DefaultInts)
		{
			Missions_ = CommonFields.TempInts;
			Missions_.Add(_1.Missions_);
			if (Missions_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Missions_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Missions_.Add(_1.Missions_);
		}
		if (ContributionRewardInfos_ == CommonFields.DefaultGuildConveneContributionRewardInfos)
		{
			ContributionRewardInfos_ = CommonFields.TempGuildConveneContributionRewardInfos;
			ContributionRewardInfos_.Add(_1.ContributionRewardInfos_);
			if (ContributionRewardInfos_.Count != 0)
			{
				CommonFields.TempGuildConveneContributionRewardInfos = new RepeatedField<GuildConveneContributionRewardInfo>();
			}
			else
			{
				ContributionRewardInfos_ = CommonFields.DefaultGuildConveneContributionRewardInfos;
			}
		}
		else
		{
			ContributionRewardInfos_.Add(_1.ContributionRewardInfos_);
		}
		if (_1.PlayerContributionLimit != 0)
		{
			PlayerContributionLimit = _1.PlayerContributionLimit;
		}
		if (_1.GuildContributionLimit != 0)
		{
			GuildContributionLimit = _1.GuildContributionLimit;
		}
		if (ContributionDayShow_ == CommonFields.DefaultInts)
		{
			ContributionDayShow_ = CommonFields.TempInts;
			ContributionDayShow_.Add(_1.ContributionDayShow_);
			if (ContributionDayShow_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ContributionDayShow_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ContributionDayShow_.Add(_1.ContributionDayShow_);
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
				OperationalId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (Missions_ == CommonFields.DefaultInts)
				{
					Missions_ = CommonFields.TempInts;
					Missions_.AddEntriesFrom(_1, _repeated_Missions_codec);
					if (Missions_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Missions_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Missions_.AddEntriesFrom(_1, _repeated_Missions_codec);
				}
				break;
			case 42u:
				if (ContributionRewardInfos_ == CommonFields.DefaultGuildConveneContributionRewardInfos)
				{
					ContributionRewardInfos_ = CommonFields.TempGuildConveneContributionRewardInfos;
					ContributionRewardInfos_.AddEntriesFrom(_1, _repeated_ContributionRewardInfos_codec);
					if (ContributionRewardInfos_.Count != 0)
					{
						CommonFields.TempGuildConveneContributionRewardInfos = new RepeatedField<GuildConveneContributionRewardInfo>();
					}
					else
					{
						ContributionRewardInfos_ = CommonFields.DefaultGuildConveneContributionRewardInfos;
					}
				}
				else
				{
					ContributionRewardInfos_.AddEntriesFrom(_1, _repeated_ContributionRewardInfos_codec);
				}
				break;
			case 48u:
				PlayerContributionLimit = _1.ReadInt32();
				break;
			case 56u:
				GuildContributionLimit = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (ContributionDayShow_ == CommonFields.DefaultInts)
				{
					ContributionDayShow_ = CommonFields.TempInts;
					ContributionDayShow_.AddEntriesFrom(_1, _repeated_ContributionDayShow_codec);
					if (ContributionDayShow_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ContributionDayShow_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ContributionDayShow_.AddEntriesFrom(_1, _repeated_ContributionDayShow_codec);
				}
				break;
			}
		}
	}
}
