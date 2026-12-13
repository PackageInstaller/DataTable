using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerBattleStartReq : IMessage<JiuruTowerBattleStartReq>, IMessage, IEquatable<JiuruTowerBattleStartReq>, IDeepCloneable<JiuruTowerBattleStartReq>
{
	private static readonly MessageParser<JiuruTowerBattleStartReq> _parser = new MessageParser<JiuruTowerBattleStartReq>(() => new JiuruTowerBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int TowerTypeFieldNumber = 1;

	private int TowerType_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int SubLevelIdFieldNumber = 3;

	private int SubLevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruTowerReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public JiuruTowerBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerBattleStartReq(JiuruTowerBattleStartReq _1)
		: this()
	{
		TowerType_ = _1.TowerType_;
		LevelId_ = _1.LevelId_;
		SubLevelId_ = _1.SubLevelId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerBattleStartReq Clone()
	{
		return new JiuruTowerBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JiuruTowerBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TowerType != _1.TowerType)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (SubLevelId != _1.SubLevelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (TowerType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TowerType);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (SubLevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SubLevelId);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruTowerBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.TowerType != 0)
			{
				TowerType = _1.TowerType;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.SubLevelId != 0)
			{
				SubLevelId = _1.SubLevelId;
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
				TowerType = _1.ReadInt32();
				break;
			case 16u:
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				SubLevelId = _1.ReadInt32();
				break;
			}
		}
	}
}
