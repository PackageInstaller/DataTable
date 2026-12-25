using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectChallengeReportCityInfo : IMessage<ProSBSectChallengeReportCityInfo>, IMessage, IEquatable<ProSBSectChallengeReportCityInfo>, IDeepCloneable<ProSBSectChallengeReportCityInfo>
{
	private static readonly MessageParser<ProSBSectChallengeReportCityInfo> _parser = new MessageParser<ProSBSectChallengeReportCityInfo>(() => new ProSBSectChallengeReportCityInfo());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int IsWinFieldNumber = 2;

	private bool IsWin_;

	public const int BattleReportIdFieldNumber = 3;

	private ulong BattleReportId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectChallengeReportCityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(349);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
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
	public ulong BattleReportId
	{
		get
		{
			return BattleReportId_;
		}
		set
		{
			BattleReportId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportCityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportCityInfo(ProSBSectChallengeReportCityInfo p1)
		: this()
	{
		CityId_ = p1.CityId_;
		IsWin_ = p1.IsWin_;
		BattleReportId_ = p1.BattleReportId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportCityInfo Clone()
	{
		return new ProSBSectChallengeReportCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectChallengeReportCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectChallengeReportCityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CityId != p1.CityId)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (BattleReportId != p1.BattleReportId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (BattleReportId != 0L)
		{
			num ^= BattleReportId.GetHashCode();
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
		if (CityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CityId);
		}
		if (IsWin)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsWin);
		}
		if (BattleReportId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(BattleReportId);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (IsWin)
		{
			num += 2;
		}
		if (BattleReportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleReportId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectChallengeReportCityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CityId != 0)
			{
				CityId = p1.CityId;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			if (p1.BattleReportId != 0L)
			{
				BattleReportId = p1.BattleReportId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				CityId = p1.ReadInt32();
				break;
			case 16u:
				IsWin = p1.ReadBool();
				break;
			case 24u:
				BattleReportId = p1.ReadUInt64();
				break;
			}
		}
	}
}
