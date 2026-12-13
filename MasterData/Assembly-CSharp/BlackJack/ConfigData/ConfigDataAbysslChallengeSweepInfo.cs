using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeSweepInfo : IMessage<ConfigDataAbysslChallengeSweepInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeSweepInfo>, IDeepCloneable<ConfigDataAbysslChallengeSweepInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeSweepInfo> _parser = new MessageParser<ConfigDataAbysslChallengeSweepInfo>(() => new ConfigDataAbysslChallengeSweepInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int StageDamageFieldNumber = 4;

	private int StageDamage_;

	public const int SweepExpFieldNumber = 5;

	private int SweepExp_;

	public const int SweepEnergyFieldNumber = 6;

	private int SweepEnergy_;

	public const int WeekDropInfosFieldNumber = 7;

	private static readonly FieldCodec<WeekDropInfo> _repeated_WeekDropInfos_codec = FieldCodec.ForMessage(58u, WeekDropInfo.Parser);

	private RepeatedField<WeekDropInfo> WeekDropInfos_ = CommonFields.DefaultWeekDropInfos;

	public const int MCardWeekExtDropInfoFieldNumber = 8;

	private static readonly FieldCodec<MCardWeekExtDropInfo> _repeated_MCardWeekExtDropInfo_codec = FieldCodec.ForMessage(66u, BlackJack.ConfigData.MCardWeekExtDropInfo.Parser);

	private RepeatedField<MCardWeekExtDropInfo> MCardWeekExtDropInfo_ = CommonFields.DefaultMCardWeekExtDropInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeSweepInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeSweepInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageDamage
	{
		get
		{
			return StageDamage_;
		}
		set
		{
			StageDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepExp
	{
		get
		{
			return SweepExp_;
		}
		set
		{
			SweepExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepEnergy
	{
		get
		{
			return SweepEnergy_;
		}
		set
		{
			SweepEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeekDropInfo> WeekDropInfos => WeekDropInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<MCardWeekExtDropInfo> MCardWeekExtDropInfo => MCardWeekExtDropInfo_;

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeSweepInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeSweepInfo(ConfigDataAbysslChallengeSweepInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		StageDamage_ = _1.StageDamage_;
		SweepExp_ = _1.SweepExp_;
		SweepEnergy_ = _1.SweepEnergy_;
		WeekDropInfos_ = _1.WeekDropInfos_.Clone();
		MCardWeekExtDropInfo_ = _1.MCardWeekExtDropInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeSweepInfo Clone()
	{
		return new ConfigDataAbysslChallengeSweepInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeSweepInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeSweepInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (StageDamage != _1.StageDamage)
		{
			return false;
		}
		if (SweepExp != _1.SweepExp)
		{
			return false;
		}
		if (SweepEnergy != _1.SweepEnergy)
		{
			return false;
		}
		if (!WeekDropInfos_.Equals(_1.WeekDropInfos_))
		{
			return false;
		}
		if (!MCardWeekExtDropInfo_.Equals(_1.MCardWeekExtDropInfo_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (StageDamage != 0)
		{
			num ^= StageDamage.GetHashCode();
		}
		if (SweepExp != 0)
		{
			num ^= SweepExp.GetHashCode();
		}
		if (SweepEnergy != 0)
		{
			num ^= SweepEnergy.GetHashCode();
		}
		num ^= WeekDropInfos_.GetHashCode();
		num ^= MCardWeekExtDropInfo_.GetHashCode();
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
		if (GroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupId);
		}
		if (StageDamage != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StageDamage);
		}
		if (SweepExp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SweepExp);
		}
		if (SweepEnergy != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SweepEnergy);
		}
		WeekDropInfos_.WriteTo(_1, _repeated_WeekDropInfos_codec);
		MCardWeekExtDropInfo_.WriteTo(_1, _repeated_MCardWeekExtDropInfo_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (StageDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageDamage);
		}
		if (SweepExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepExp);
		}
		if (SweepEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepEnergy);
		}
		num += WeekDropInfos_.CalculateSize(_repeated_WeekDropInfos_codec);
		num += MCardWeekExtDropInfo_.CalculateSize(_repeated_MCardWeekExtDropInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeSweepInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.StageDamage != 0)
		{
			StageDamage = _1.StageDamage;
		}
		if (_1.SweepExp != 0)
		{
			SweepExp = _1.SweepExp;
		}
		if (_1.SweepEnergy != 0)
		{
			SweepEnergy = _1.SweepEnergy;
		}
		if (WeekDropInfos_ == CommonFields.DefaultWeekDropInfos)
		{
			WeekDropInfos_ = CommonFields.TempWeekDropInfos;
			WeekDropInfos_.Add(_1.WeekDropInfos_);
			if (WeekDropInfos_.Count != 0)
			{
				CommonFields.TempWeekDropInfos = new RepeatedField<WeekDropInfo>();
			}
			else
			{
				WeekDropInfos_ = CommonFields.DefaultWeekDropInfos;
			}
		}
		else
		{
			WeekDropInfos_.Add(_1.WeekDropInfos_);
		}
		if (MCardWeekExtDropInfo_ == CommonFields.DefaultMCardWeekExtDropInfos)
		{
			MCardWeekExtDropInfo_ = CommonFields.TempMCardWeekExtDropInfos;
			MCardWeekExtDropInfo_.Add(_1.MCardWeekExtDropInfo_);
			if (MCardWeekExtDropInfo_.Count != 0)
			{
				CommonFields.TempMCardWeekExtDropInfos = new RepeatedField<MCardWeekExtDropInfo>();
			}
			else
			{
				MCardWeekExtDropInfo_ = CommonFields.DefaultMCardWeekExtDropInfos;
			}
		}
		else
		{
			MCardWeekExtDropInfo_.Add(_1.MCardWeekExtDropInfo_);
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
				GroupId = _1.ReadInt32();
				break;
			case 32u:
				StageDamage = _1.ReadInt32();
				break;
			case 40u:
				SweepExp = _1.ReadInt32();
				break;
			case 48u:
				SweepEnergy = _1.ReadInt32();
				break;
			case 58u:
				if (WeekDropInfos_ == CommonFields.DefaultWeekDropInfos)
				{
					WeekDropInfos_ = CommonFields.TempWeekDropInfos;
					WeekDropInfos_.AddEntriesFrom(_1, _repeated_WeekDropInfos_codec);
					if (WeekDropInfos_.Count != 0)
					{
						CommonFields.TempWeekDropInfos = new RepeatedField<WeekDropInfo>();
					}
					else
					{
						WeekDropInfos_ = CommonFields.DefaultWeekDropInfos;
					}
				}
				else
				{
					WeekDropInfos_.AddEntriesFrom(_1, _repeated_WeekDropInfos_codec);
				}
				break;
			case 66u:
				if (MCardWeekExtDropInfo_ == CommonFields.DefaultMCardWeekExtDropInfos)
				{
					MCardWeekExtDropInfo_ = CommonFields.TempMCardWeekExtDropInfos;
					MCardWeekExtDropInfo_.AddEntriesFrom(_1, _repeated_MCardWeekExtDropInfo_codec);
					if (MCardWeekExtDropInfo_.Count != 0)
					{
						CommonFields.TempMCardWeekExtDropInfos = new RepeatedField<MCardWeekExtDropInfo>();
					}
					else
					{
						MCardWeekExtDropInfo_ = CommonFields.DefaultMCardWeekExtDropInfos;
					}
				}
				else
				{
					MCardWeekExtDropInfo_.AddEntriesFrom(_1, _repeated_MCardWeekExtDropInfo_codec);
				}
				break;
			}
		}
	}
}
