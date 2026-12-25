using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DivineWeaponAchievementBattleFinishReq : IMessage<DivineWeaponAchievementBattleFinishReq>, IMessage, IEquatable<DivineWeaponAchievementBattleFinishReq>, IDeepCloneable<DivineWeaponAchievementBattleFinishReq>
{
	private static readonly MessageParser<DivineWeaponAchievementBattleFinishReq> _parser = new MessageParser<DivineWeaponAchievementBattleFinishReq>(() => new DivineWeaponAchievementBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int AchievementIdFieldNumber = 2;

	private int AchievementId_;

	public const int BattleReportFieldNumber = 3;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 4;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<DivineWeaponAchievementBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(62);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AchievementId
	{
		get
		{
			return AchievementId_;
		}
		set
		{
			AchievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecord BattleReport
	{
		get
		{
			return BattleReport_;
		}
		set
		{
			BattleReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DivineWeaponAchievementBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public DivineWeaponAchievementBattleFinishReq(DivineWeaponAchievementBattleFinishReq p1)
		: this()
	{
		CharacterId_ = p1.CharacterId_;
		AchievementId_ = p1.AchievementId_;
		BattleReport_ = ((p1.BattleReport_ != null) ? p1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((p1.StatisticsInfo_ != null) ? p1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponAchievementBattleFinishReq Clone()
	{
		return new DivineWeaponAchievementBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DivineWeaponAchievementBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponAchievementBattleFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (AchievementId != p1.AchievementId)
		{
			return false;
		}
		if (!object.Equals(BattleReport, p1.BattleReport))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, p1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (AchievementId != 0)
		{
			num ^= AchievementId.GetHashCode();
		}
		if (BattleReport_ != null)
		{
			num ^= BattleReport.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterId);
		}
		if (AchievementId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AchievementId);
		}
		if (BattleReport_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(StatisticsInfo);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (AchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementId);
		}
		if (BattleReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DivineWeaponAchievementBattleFinishReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharacterId != 0)
		{
			CharacterId = p1.CharacterId;
		}
		if (p1.AchievementId != 0)
		{
			AchievementId = p1.AchievementId;
		}
		if (p1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProBattleRecord();
			}
			BattleReport.MergeFrom(p1.BattleReport);
		}
		if (p1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(p1.StatisticsInfo);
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
				CharacterId = p1.ReadInt32();
				break;
			case 16u:
				AchievementId = p1.ReadInt32();
				break;
			case 26u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				p1.ReadMessage(BattleReport_);
				break;
			case 34u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				p1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}
