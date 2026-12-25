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
	public ProSBSectChallengeReportInfo(ProSBSectChallengeReportInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		AttackPlayer_ = ((p1.AttackPlayer_ != null) ? p1.AttackPlayer_.Clone() : null);
		DefencePlayer_ = ((p1.DefencePlayer_ != null) ? p1.DefencePlayer_.Clone() : null);
		IsRobot_ = p1.IsRobot_;
		BeginTime_ = p1.BeginTime_;
		EndTime_ = p1.EndTime_;
		IsWin_ = p1.IsWin_;
		ChangeForce_ = p1.ChangeForce_;
		IsRevenged_ = p1.IsRevenged_;
		FromRevengeId_ = p1.FromRevengeId_;
		CityReports_ = p1.CityReports_.Clone();
		SeasonId_ = p1.SeasonId_;
		ChallengeId_ = p1.ChallengeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportInfo Clone()
	{
		return new ProSBSectChallengeReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectChallengeReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectChallengeReportInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(AttackPlayer, p1.AttackPlayer))
		{
			return false;
		}
		if (!object.Equals(DefencePlayer, p1.DefencePlayer))
		{
			return false;
		}
		if (IsRobot != p1.IsRobot)
		{
			return false;
		}
		if (BeginTime != p1.BeginTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (ChangeForce != p1.ChangeForce)
		{
			return false;
		}
		if (IsRevenged != p1.IsRevenged)
		{
			return false;
		}
		if (FromRevengeId != p1.FromRevengeId)
		{
			return false;
		}
		if (!CityReports_.Equals(p1.CityReports_))
		{
			return false;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (ChallengeId != p1.ChallengeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (AttackPlayer_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(AttackPlayer);
		}
		if (DefencePlayer_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(DefencePlayer);
		}
		if (IsRobot)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsRobot);
		}
		if (BeginTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(EndTime);
		}
		if (IsWin)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsWin);
		}
		if (ChangeForce != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ChangeForce);
		}
		if (IsRevenged)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsRevenged);
		}
		if (FromRevengeId != 0L)
		{
			p1.WriteRawTag(80);
			p1.WriteUInt64(FromRevengeId);
		}
		CityReports_.WriteTo(p1, _repeated_CityReports_codec);
		if (SeasonId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SeasonId);
		}
		if (ChallengeId != 0L)
		{
			p1.WriteRawTag(104);
			p1.WriteUInt64(ChallengeId);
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
	public void MergeFrom(ProSBSectChallengeReportInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.AttackPlayer_ != null)
		{
			if (AttackPlayer_ == null)
			{
				AttackPlayer_ = new ProSBSectPlayerSimpleInfo();
			}
			AttackPlayer.MergeFrom(p1.AttackPlayer);
		}
		if (p1.DefencePlayer_ != null)
		{
			if (DefencePlayer_ == null)
			{
				DefencePlayer_ = new ProSBSectPlayerSimpleInfo();
			}
			DefencePlayer.MergeFrom(p1.DefencePlayer);
		}
		if (p1.IsRobot)
		{
			IsRobot = p1.IsRobot;
		}
		if (p1.BeginTime != 0L)
		{
			BeginTime = p1.BeginTime;
		}
		if (p1.EndTime != 0L)
		{
			EndTime = p1.EndTime;
		}
		if (p1.IsWin)
		{
			IsWin = p1.IsWin;
		}
		if (p1.ChangeForce != 0)
		{
			ChangeForce = p1.ChangeForce;
		}
		if (p1.IsRevenged)
		{
			IsRevenged = p1.IsRevenged;
		}
		if (p1.FromRevengeId != 0L)
		{
			FromRevengeId = p1.FromRevengeId;
		}
		CityReports_.Add(p1.CityReports_);
		if (p1.SeasonId != 0)
		{
			SeasonId = p1.SeasonId;
		}
		if (p1.ChallengeId != 0L)
		{
			ChallengeId = p1.ChallengeId;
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
			case 8u:
				InstanceId = p1.ReadUInt64();
				break;
			case 18u:
				if (AttackPlayer_ == null)
				{
					AttackPlayer_ = new ProSBSectPlayerSimpleInfo();
				}
				p1.ReadMessage(AttackPlayer_);
				break;
			case 26u:
				if (DefencePlayer_ == null)
				{
					DefencePlayer_ = new ProSBSectPlayerSimpleInfo();
				}
				p1.ReadMessage(DefencePlayer_);
				break;
			case 32u:
				IsRobot = p1.ReadBool();
				break;
			case 40u:
				BeginTime = p1.ReadInt64();
				break;
			case 48u:
				EndTime = p1.ReadInt64();
				break;
			case 56u:
				IsWin = p1.ReadBool();
				break;
			case 64u:
				ChangeForce = p1.ReadInt32();
				break;
			case 72u:
				IsRevenged = p1.ReadBool();
				break;
			case 80u:
				FromRevengeId = p1.ReadUInt64();
				break;
			case 90u:
				CityReports_.AddEntriesFrom(p1, _repeated_CityReports_codec);
				break;
			case 96u:
				SeasonId = p1.ReadInt32();
				break;
			case 104u:
				ChallengeId = p1.ReadUInt64();
				break;
			}
		}
	}
}
