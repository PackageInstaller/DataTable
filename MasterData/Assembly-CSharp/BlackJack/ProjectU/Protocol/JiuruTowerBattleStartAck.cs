using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerBattleStartAck : IMessage<JiuruTowerBattleStartAck>, IMessage, IEquatable<JiuruTowerBattleStartAck>, IDeepCloneable<JiuruTowerBattleStartAck>
{
	private static readonly MessageParser<JiuruTowerBattleStartAck> _parser = new MessageParser<JiuruTowerBattleStartAck>(() => new JiuruTowerBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerTypeFieldNumber = 2;

	private int TowerType_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int SubLevelIdFieldNumber = 4;

	private int SubLevelId_;

	public const int BattleBeginInfoFieldNumber = 5;

	private ProBattleBeginInfo BattleBeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruTowerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TowerType
	{
		get
		{
			return TowerType_;
		}
		set
		{
			TowerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SubLevelId
	{
		get
		{
			return SubLevelId_;
		}
		set
		{
			SubLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BattleBeginInfo
	{
		get
		{
			return BattleBeginInfo_;
		}
		set
		{
			BattleBeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuruTowerBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerBattleStartAck(JiuruTowerBattleStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TowerType_ = p1.TowerType_;
		LevelId_ = p1.LevelId_;
		SubLevelId_ = p1.SubLevelId_;
		BattleBeginInfo_ = ((p1.BattleBeginInfo_ != null) ? p1.BattleBeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerBattleStartAck Clone()
	{
		return new JiuruTowerBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuruTowerBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerBattleStartAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (TowerType != p1.TowerType)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (SubLevelId != p1.SubLevelId)
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, p1.BattleBeginInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TowerType != 0)
		{
			num ^= TowerType.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (SubLevelId != 0)
		{
			num ^= SubLevelId.GetHashCode();
		}
		if (BattleBeginInfo_ != null)
		{
			num ^= BattleBeginInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TowerType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TowerType);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelId);
		}
		if (SubLevelId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SubLevelId);
		}
		if (BattleBeginInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(BattleBeginInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TowerType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerType);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (SubLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelId);
		}
		if (BattleBeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleBeginInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruTowerBattleStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TowerType != 0)
		{
			TowerType = p1.TowerType;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.SubLevelId != 0)
		{
			SubLevelId = p1.SubLevelId;
		}
		if (p1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(p1.BattleBeginInfo);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				TowerType = p1.ReadInt32();
				break;
			case 24u:
				LevelId = p1.ReadInt32();
				break;
			case 32u:
				SubLevelId = p1.ReadInt32();
				break;
			case 42u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BattleBeginInfo_);
				break;
			}
		}
	}
}
