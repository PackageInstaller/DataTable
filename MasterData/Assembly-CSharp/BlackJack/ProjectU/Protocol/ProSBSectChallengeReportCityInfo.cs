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
	public ProSBSectChallengeReportCityInfo(ProSBSectChallengeReportCityInfo _1)
		: this()
	{
		CityId_ = _1.CityId_;
		IsWin_ = _1.IsWin_;
		BattleReportId_ = _1.BattleReportId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportCityInfo Clone()
	{
		return new ProSBSectChallengeReportCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectChallengeReportCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectChallengeReportCityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (BattleReportId != _1.BattleReportId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CityId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsWin);
		}
		if (BattleReportId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(BattleReportId);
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
	public void MergeFrom(ProSBSectChallengeReportCityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CityId != 0)
			{
				CityId = _1.CityId;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			if (_1.BattleReportId != 0L)
			{
				BattleReportId = _1.BattleReportId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				CityId = _1.ReadInt32();
				break;
			case 16u:
				IsWin = _1.ReadBool();
				break;
			case 24u:
				BattleReportId = _1.ReadUInt64();
				break;
			}
		}
	}
}
