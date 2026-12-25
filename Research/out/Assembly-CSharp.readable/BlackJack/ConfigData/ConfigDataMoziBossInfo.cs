using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziBossInfo : IMessage<ConfigDataMoziBossInfo>, IMessage, IEquatable<ConfigDataMoziBossInfo>, IDeepCloneable<ConfigDataMoziBossInfo>
{
	public List<int> UnitIds = new List<int>();

	private static readonly MessageParser<ConfigDataMoziBossInfo> _parser = new MessageParser<ConfigDataMoziBossInfo>(() => new ConfigDataMoziBossInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ContentIdFieldNumber = 3;

	private int ContentId_;

	public const int CoreFieldNumber = 4;

	private int Core_;

	public const int Unit1FieldNumber = 5;

	private int Unit1_;

	public const int Unit2FieldNumber = 6;

	private int Unit2_;

	public const int Unit3FieldNumber = 7;

	private int Unit3_;

	public const int BattleSceneIdFieldNumber = 8;

	private int BattleSceneId_;

	public const int ScoreGroupIDFieldNumber = 9;

	private int ScoreGroupID_;

	public const int EnergySuccessFieldNumber = 10;

	private int EnergySuccess_;

	public const int CharExpFieldNumber = 11;

	private int CharExp_;

	public const int PlayerExpFieldNumber = 12;

	private int PlayerExp_;

	public const int DropIdFieldNumber = 13;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziBossInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziBossInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ContentId
	{
		get
		{
			return ContentId_;
		}
		set
		{
			ContentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Core
	{
		get
		{
			return Core_;
		}
		set
		{
			Core_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Unit1
	{
		get
		{
			return Unit1_;
		}
		set
		{
			Unit1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Unit2
	{
		get
		{
			return Unit2_;
		}
		set
		{
			Unit2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Unit3
	{
		get
		{
			return Unit3_;
		}
		set
		{
			Unit3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreGroupID
	{
		get
		{
			return ScoreGroupID_;
		}
		set
		{
			ScoreGroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergySuccess
	{
		get
		{
			return EnergySuccess_;
		}
		set
		{
			EnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossInfo(ConfigDataMoziBossInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ContentId_ = p1.ContentId_;
		Core_ = p1.Core_;
		Unit1_ = p1.Unit1_;
		Unit2_ = p1.Unit2_;
		Unit3_ = p1.Unit3_;
		BattleSceneId_ = p1.BattleSceneId_;
		ScoreGroupID_ = p1.ScoreGroupID_;
		EnergySuccess_ = p1.EnergySuccess_;
		CharExp_ = p1.CharExp_;
		PlayerExp_ = p1.PlayerExp_;
		DropId_ = p1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossInfo Clone()
	{
		return new ConfigDataMoziBossInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziBossInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBossInfo p1)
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
		if (ContentId != p1.ContentId)
		{
			return false;
		}
		if (Core != p1.Core)
		{
			return false;
		}
		if (Unit1 != p1.Unit1)
		{
			return false;
		}
		if (Unit2 != p1.Unit2)
		{
			return false;
		}
		if (Unit3 != p1.Unit3)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (ScoreGroupID != p1.ScoreGroupID)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (DropId != p1.DropId)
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
		if (ContentId != 0)
		{
			num ^= ContentId.GetHashCode();
		}
		if (Core != 0)
		{
			num ^= Core.GetHashCode();
		}
		if (Unit1 != 0)
		{
			num ^= Unit1.GetHashCode();
		}
		if (Unit2 != 0)
		{
			num ^= Unit2.GetHashCode();
		}
		if (Unit3 != 0)
		{
			num ^= Unit3.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (ScoreGroupID != 0)
		{
			num ^= ScoreGroupID.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (ContentId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ContentId);
		}
		if (Core != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Core);
		}
		if (Unit1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Unit1);
		}
		if (Unit2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Unit2);
		}
		if (Unit3 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Unit3);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleSceneId);
		}
		if (ScoreGroupID != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ScoreGroupID);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(EnergySuccess);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CharExp);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(PlayerExp);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(DropId);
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
		if (ContentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContentId);
		}
		if (Core != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Core);
		}
		if (Unit1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Unit1);
		}
		if (Unit2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Unit2);
		}
		if (Unit3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Unit3);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (ScoreGroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreGroupID);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziBossInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ContentId != 0)
			{
				ContentId = p1.ContentId;
			}
			if (p1.Core != 0)
			{
				Core = p1.Core;
			}
			if (p1.Unit1 != 0)
			{
				Unit1 = p1.Unit1;
			}
			if (p1.Unit2 != 0)
			{
				Unit2 = p1.Unit2;
			}
			if (p1.Unit3 != 0)
			{
				Unit3 = p1.Unit3;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.ScoreGroupID != 0)
			{
				ScoreGroupID = p1.ScoreGroupID;
			}
			if (p1.EnergySuccess != 0)
			{
				EnergySuccess = p1.EnergySuccess;
			}
			if (p1.CharExp != 0)
			{
				CharExp = p1.CharExp;
			}
			if (p1.PlayerExp != 0)
			{
				PlayerExp = p1.PlayerExp;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				ContentId = p1.ReadInt32();
				break;
			case 32u:
				Core = p1.ReadInt32();
				break;
			case 40u:
				Unit1 = p1.ReadInt32();
				break;
			case 48u:
				Unit2 = p1.ReadInt32();
				break;
			case 56u:
				Unit3 = p1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 72u:
				ScoreGroupID = p1.ReadInt32();
				break;
			case 80u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 88u:
				CharExp = p1.ReadInt32();
				break;
			case 96u:
				PlayerExp = p1.ReadInt32();
				break;
			case 104u:
				DropId = p1.ReadInt32();
				break;
			}
		}
	}
}
