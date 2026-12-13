using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectChallengeReportInfo : IMessage<ProSBSectChallengeReportInfo>, IMessage, IEquatable<ProSBSectChallengeReportInfo>, IDeepCloneable<ProSBSectChallengeReportInfo>
{
	private static readonly MessageParser<ProSBSectChallengeReportInfo> _parser = new MessageParser<ProSBSectChallengeReportInfo>(() => new ProSBSectChallengeReportInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int AttackPlayerFieldNumber = 2;

	private ProSBSectPlayerSimpleInfo AttackPlayer_;

	public const int DefencePlayerFieldNumber = 3;

	private ProSBSectPlayerSimpleInfo DefencePlayer_;

	public const int IsRobotFieldNumber = 4;

	private bool IsRobot_;

	public const int BeginTimeFieldNumber = 5;

	private long BeginTime_;

	public const int EndTimeFieldNumber = 6;

	private long EndTime_;

	public const int IsWinFieldNumber = 7;

	private bool IsWin_;

	public const int ChangeForceFieldNumber = 8;

	private int ChangeForce_;

	public const int IsRevengedFieldNumber = 9;

	private bool IsRevenged_;

	public const int FromRevengeIdFieldNumber = 10;

	private ulong FromRevengeId_;

	public const int CityReportsFieldNumber = 11;

	private static readonly FieldCodec<ProSBSectChallengeReportCityInfo> _repeated_CityReports_codec = FieldCodec.ForMessage(90u, ProSBSectChallengeReportCityInfo.Parser);

	private readonly RepeatedField<ProSBSectChallengeReportCityInfo> CityReports_ = new RepeatedField<ProSBSectChallengeReportCityInfo>();

	public const int SeasonIdFieldNumber = 12;

	private int SeasonId_;

	public const int ChallengeIdFieldNumber = 13;

	private ulong ChallengeId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectChallengeReportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(348);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectPlayerSimpleInfo AttackPlayer
	{
		get
		{
			return AttackPlayer_;
		}
		set
		{
			AttackPlayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectPlayerSimpleInfo DefencePlayer
	{
		get
		{
			return DefencePlayer_;
		}
		set
		{
			DefencePlayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRobot
	{
		get
		{
			return IsRobot_;
		}
		set
		{
			IsRobot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BeginTime
	{
		get
		{
			return BeginTime_;
		}
		set
		{
			BeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChangeForce
	{
		get
		{
			return ChangeForce_;
		}
		set
		{
			ChangeForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRevenged
	{
		get
		{
			return IsRevenged_;
		}
		set
		{
			IsRevenged_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong FromRevengeId
	{
		get
		{
			return FromRevengeId_;
		}
		set
		{
			FromRevengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectChallengeReportCityInfo> CityReports => CityReports_;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong ChallengeId
	{
		get
		{
			return ChallengeId_;
		}
		set
		{
			ChallengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportInfo(ProSBSectChallengeReportInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		AttackPlayer_ = ((_1.AttackPlayer_ != null) ? _1.AttackPlayer_.Clone() : null);
		DefencePlayer_ = ((_1.DefencePlayer_ != null) ? _1.DefencePlayer_.Clone() : null);
		IsRobot_ = _1.IsRobot_;
		BeginTime_ = _1.BeginTime_;
		EndTime_ = _1.EndTime_;
		IsWin_ = _1.IsWin_;
		ChangeForce_ = _1.ChangeForce_;
		IsRevenged_ = _1.IsRevenged_;
		FromRevengeId_ = _1.FromRevengeId_;
		CityReports_ = _1.CityReports_.Clone();
		SeasonId_ = _1.SeasonId_;
		ChallengeId_ = _1.ChallengeId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportInfo Clone()
	{
		return new ProSBSectChallengeReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectChallengeReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectChallengeReportInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(AttackPlayer, _1.AttackPlayer))
		{
			return false;
		}
		if (!object.Equals(DefencePlayer, _1.DefencePlayer))
		{
			return false;
		}
		if (IsRobot != _1.IsRobot)
		{
			return false;
		}
		if (BeginTime != _1.BeginTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (ChangeForce != _1.ChangeForce)
		{
			return false;
		}
		if (IsRevenged != _1.IsRevenged)
		{
			return false;
		}
		if (FromRevengeId != _1.FromRevengeId)
		{
			return false;
		}
		if (!CityReports_.Equals(_1.CityReports_))
		{
			return false;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (ChallengeId != _1.ChallengeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (AttackPlayer_ != null)
		{
			num ^= AttackPlayer.GetHashCode();
		}
		if (DefencePlayer_ != null)
		{
			num ^= DefencePlayer.GetHashCode();
		}
		if (IsRobot)
		{
			num ^= IsRobot.GetHashCode();
		}
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (ChangeForce != 0)
		{
			num ^= ChangeForce.GetHashCode();
		}
		if (IsRevenged)
		{
			num ^= IsRevenged.GetHashCode();
		}
		if (FromRevengeId != 0L)
		{
			num ^= FromRevengeId.GetHashCode();
		}
		num ^= CityReports_.GetHashCode();
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (ChallengeId != 0L)
		{
			num ^= ChallengeId.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (AttackPlayer_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(AttackPlayer);
		}
		if (DefencePlayer_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(DefencePlayer);
		}
		if (IsRobot)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsRobot);
		}
		if (BeginTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(EndTime);
		}
		if (IsWin)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsWin);
		}
		if (ChangeForce != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ChangeForce);
		}
		if (IsRevenged)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsRevenged);
		}
		if (FromRevengeId != 0L)
		{
			_1.WriteRawTag(80);
			_1.WriteUInt64(FromRevengeId);
		}
		CityReports_.WriteTo(_1, _repeated_CityReports_codec);
		if (SeasonId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SeasonId);
		}
		if (ChallengeId != 0L)
		{
			_1.WriteRawTag(104);
			_1.WriteUInt64(ChallengeId);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (AttackPlayer_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackPlayer);
		}
		if (DefencePlayer_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefencePlayer);
		}
		if (IsRobot)
		{
			num += 2;
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (IsWin)
		{
			num += 2;
		}
		if (ChangeForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeForce);
		}
		if (IsRevenged)
		{
			num += 2;
		}
		if (FromRevengeId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FromRevengeId);
		}
		num += CityReports_.CalculateSize(_repeated_CityReports_codec);
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (ChallengeId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ChallengeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectChallengeReportInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.AttackPlayer_ != null)
		{
			if (AttackPlayer_ == null)
			{
				AttackPlayer_ = new ProSBSectPlayerSimpleInfo();
			}
			AttackPlayer.MergeFrom(_1.AttackPlayer);
		}
		if (_1.DefencePlayer_ != null)
		{
			if (DefencePlayer_ == null)
			{
				DefencePlayer_ = new ProSBSectPlayerSimpleInfo();
			}
			DefencePlayer.MergeFrom(_1.DefencePlayer);
		}
		if (_1.IsRobot)
		{
			IsRobot = _1.IsRobot;
		}
		if (_1.BeginTime != 0L)
		{
			BeginTime = _1.BeginTime;
		}
		if (_1.EndTime != 0L)
		{
			EndTime = _1.EndTime;
		}
		if (_1.IsWin)
		{
			IsWin = _1.IsWin;
		}
		if (_1.ChangeForce != 0)
		{
			ChangeForce = _1.ChangeForce;
		}
		if (_1.IsRevenged)
		{
			IsRevenged = _1.IsRevenged;
		}
		if (_1.FromRevengeId != 0L)
		{
			FromRevengeId = _1.FromRevengeId;
		}
		CityReports_.Add(_1.CityReports_);
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.ChallengeId != 0L)
		{
			ChallengeId = _1.ChallengeId;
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
			case 8u:
				InstanceId = _1.ReadUInt64();
				break;
			case 18u:
				if (AttackPlayer_ == null)
				{
					AttackPlayer_ = new ProSBSectPlayerSimpleInfo();
				}
				_1.ReadMessage(AttackPlayer_);
				break;
			case 26u:
				if (DefencePlayer_ == null)
				{
					DefencePlayer_ = new ProSBSectPlayerSimpleInfo();
				}
				_1.ReadMessage(DefencePlayer_);
				break;
			case 32u:
				IsRobot = _1.ReadBool();
				break;
			case 40u:
				BeginTime = _1.ReadInt64();
				break;
			case 48u:
				EndTime = _1.ReadInt64();
				break;
			case 56u:
				IsWin = _1.ReadBool();
				break;
			case 64u:
				ChangeForce = _1.ReadInt32();
				break;
			case 72u:
				IsRevenged = _1.ReadBool();
				break;
			case 80u:
				FromRevengeId = _1.ReadUInt64();
				break;
			case 90u:
				CityReports_.AddEntriesFrom(_1, _repeated_CityReports_codec);
				break;
			case 96u:
				SeasonId = _1.ReadInt32();
				break;
			case 104u:
				ChallengeId = _1.ReadUInt64();
				break;
			}
		}
	}
}
