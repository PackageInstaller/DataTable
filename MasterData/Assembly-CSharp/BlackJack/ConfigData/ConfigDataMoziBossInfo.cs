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
	public ConfigDataMoziBossInfo(ConfigDataMoziBossInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ContentId_ = _1.ContentId_;
		Core_ = _1.Core_;
		Unit1_ = _1.Unit1_;
		Unit2_ = _1.Unit2_;
		Unit3_ = _1.Unit3_;
		BattleSceneId_ = _1.BattleSceneId_;
		ScoreGroupID_ = _1.ScoreGroupID_;
		EnergySuccess_ = _1.EnergySuccess_;
		CharExp_ = _1.CharExp_;
		PlayerExp_ = _1.PlayerExp_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossInfo Clone()
	{
		return new ConfigDataMoziBossInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziBossInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBossInfo _1)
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
		if (ContentId != _1.ContentId)
		{
			return false;
		}
		if (Core != _1.Core)
		{
			return false;
		}
		if (Unit1 != _1.Unit1)
		{
			return false;
		}
		if (Unit2 != _1.Unit2)
		{
			return false;
		}
		if (Unit3 != _1.Unit3)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (ScoreGroupID != _1.ScoreGroupID)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (CharExp != _1.CharExp)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (DropId != _1.DropId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ContentId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ContentId);
		}
		if (Core != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Core);
		}
		if (Unit1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Unit1);
		}
		if (Unit2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Unit2);
		}
		if (Unit3 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Unit3);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleSceneId);
		}
		if (ScoreGroupID != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ScoreGroupID);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(EnergySuccess);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CharExp);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(PlayerExp);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(DropId);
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
	public void MergeFrom(ConfigDataMoziBossInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ContentId != 0)
			{
				ContentId = _1.ContentId;
			}
			if (_1.Core != 0)
			{
				Core = _1.Core;
			}
			if (_1.Unit1 != 0)
			{
				Unit1 = _1.Unit1;
			}
			if (_1.Unit2 != 0)
			{
				Unit2 = _1.Unit2;
			}
			if (_1.Unit3 != 0)
			{
				Unit3 = _1.Unit3;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.ScoreGroupID != 0)
			{
				ScoreGroupID = _1.ScoreGroupID;
			}
			if (_1.EnergySuccess != 0)
			{
				EnergySuccess = _1.EnergySuccess;
			}
			if (_1.CharExp != 0)
			{
				CharExp = _1.CharExp;
			}
			if (_1.PlayerExp != 0)
			{
				PlayerExp = _1.PlayerExp;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				ContentId = _1.ReadInt32();
				break;
			case 32u:
				Core = _1.ReadInt32();
				break;
			case 40u:
				Unit1 = _1.ReadInt32();
				break;
			case 48u:
				Unit2 = _1.ReadInt32();
				break;
			case 56u:
				Unit3 = _1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 72u:
				ScoreGroupID = _1.ReadInt32();
				break;
			case 80u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 88u:
				CharExp = _1.ReadInt32();
				break;
			case 96u:
				PlayerExp = _1.ReadInt32();
				break;
			case 104u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
