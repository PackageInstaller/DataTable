using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GuildBattleHeroData : IMessage<GuildBattleHeroData>, IMessage, IEquatable<GuildBattleHeroData>, IDeepCloneable<GuildBattleHeroData>
{
	private static readonly MessageParser<GuildBattleHeroData> _parser = new MessageParser<GuildBattleHeroData>(() => new GuildBattleHeroData());

	private UnknownFieldSet _unknownFields;

	public const int HeroIDFieldNumber = 1;

	private int HeroID_;

	public const int SkillID1FieldNumber = 2;

	private int SkillID1_;

	public const int SkillID2FieldNumber = 3;

	private int SkillID2_;

	public const int SkillID3FieldNumber = 4;

	private int SkillID3_;

	public const int PassiveSkillID1FieldNumber = 5;

	private int PassiveSkillID1_;

	public const int PassiveSkillID2FieldNumber = 6;

	private int PassiveSkillID2_;

	public const int PassiveSkillID3FieldNumber = 7;

	private int PassiveSkillID3_;

	public const int BaseSkillIDFieldNumber = 8;

	private int BaseSkillID_;

	public const int ActValueFieldNumber = 9;

	private int ActValue_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleHeroData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(112);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HeroID
	{
		get
		{
			return HeroID_;
		}
		set
		{
			HeroID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillID1
	{
		get
		{
			return SkillID1_;
		}
		set
		{
			SkillID1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillID2
	{
		get
		{
			return SkillID2_;
		}
		set
		{
			SkillID2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillID3
	{
		get
		{
			return SkillID3_;
		}
		set
		{
			SkillID3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PassiveSkillID1
	{
		get
		{
			return PassiveSkillID1_;
		}
		set
		{
			PassiveSkillID1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PassiveSkillID2
	{
		get
		{
			return PassiveSkillID2_;
		}
		set
		{
			PassiveSkillID2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PassiveSkillID3
	{
		get
		{
			return PassiveSkillID3_;
		}
		set
		{
			PassiveSkillID3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BaseSkillID
	{
		get
		{
			return BaseSkillID_;
		}
		set
		{
			BaseSkillID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActValue
	{
		get
		{
			return ActValue_;
		}
		set
		{
			ActValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleHeroData()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleHeroData(GuildBattleHeroData _1)
		: this()
	{
		HeroID_ = _1.HeroID_;
		SkillID1_ = _1.SkillID1_;
		SkillID2_ = _1.SkillID2_;
		SkillID3_ = _1.SkillID3_;
		PassiveSkillID1_ = _1.PassiveSkillID1_;
		PassiveSkillID2_ = _1.PassiveSkillID2_;
		PassiveSkillID3_ = _1.PassiveSkillID3_;
		BaseSkillID_ = _1.BaseSkillID_;
		ActValue_ = _1.ActValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleHeroData Clone()
	{
		return new GuildBattleHeroData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleHeroData);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleHeroData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HeroID != _1.HeroID)
		{
			return false;
		}
		if (SkillID1 != _1.SkillID1)
		{
			return false;
		}
		if (SkillID2 != _1.SkillID2)
		{
			return false;
		}
		if (SkillID3 != _1.SkillID3)
		{
			return false;
		}
		if (PassiveSkillID1 != _1.PassiveSkillID1)
		{
			return false;
		}
		if (PassiveSkillID2 != _1.PassiveSkillID2)
		{
			return false;
		}
		if (PassiveSkillID3 != _1.PassiveSkillID3)
		{
			return false;
		}
		if (BaseSkillID != _1.BaseSkillID)
		{
			return false;
		}
		if (ActValue != _1.ActValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HeroID != 0)
		{
			num ^= HeroID.GetHashCode();
		}
		if (SkillID1 != 0)
		{
			num ^= SkillID1.GetHashCode();
		}
		if (SkillID2 != 0)
		{
			num ^= SkillID2.GetHashCode();
		}
		if (SkillID3 != 0)
		{
			num ^= SkillID3.GetHashCode();
		}
		if (PassiveSkillID1 != 0)
		{
			num ^= PassiveSkillID1.GetHashCode();
		}
		if (PassiveSkillID2 != 0)
		{
			num ^= PassiveSkillID2.GetHashCode();
		}
		if (PassiveSkillID3 != 0)
		{
			num ^= PassiveSkillID3.GetHashCode();
		}
		if (BaseSkillID != 0)
		{
			num ^= BaseSkillID.GetHashCode();
		}
		if (ActValue != 0)
		{
			num ^= ActValue.GetHashCode();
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
		if (HeroID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HeroID);
		}
		if (SkillID1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SkillID1);
		}
		if (SkillID2 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkillID2);
		}
		if (SkillID3 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SkillID3);
		}
		if (PassiveSkillID1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PassiveSkillID1);
		}
		if (PassiveSkillID2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PassiveSkillID2);
		}
		if (PassiveSkillID3 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(PassiveSkillID3);
		}
		if (BaseSkillID != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BaseSkillID);
		}
		if (ActValue != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ActValue);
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
		if (HeroID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroID);
		}
		if (SkillID1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillID1);
		}
		if (SkillID2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillID2);
		}
		if (SkillID3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillID3);
		}
		if (PassiveSkillID1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassiveSkillID1);
		}
		if (PassiveSkillID2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassiveSkillID2);
		}
		if (PassiveSkillID3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassiveSkillID3);
		}
		if (BaseSkillID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseSkillID);
		}
		if (ActValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleHeroData _1)
	{
		if (_1 != null)
		{
			if (_1.HeroID != 0)
			{
				HeroID = _1.HeroID;
			}
			if (_1.SkillID1 != 0)
			{
				SkillID1 = _1.SkillID1;
			}
			if (_1.SkillID2 != 0)
			{
				SkillID2 = _1.SkillID2;
			}
			if (_1.SkillID3 != 0)
			{
				SkillID3 = _1.SkillID3;
			}
			if (_1.PassiveSkillID1 != 0)
			{
				PassiveSkillID1 = _1.PassiveSkillID1;
			}
			if (_1.PassiveSkillID2 != 0)
			{
				PassiveSkillID2 = _1.PassiveSkillID2;
			}
			if (_1.PassiveSkillID3 != 0)
			{
				PassiveSkillID3 = _1.PassiveSkillID3;
			}
			if (_1.BaseSkillID != 0)
			{
				BaseSkillID = _1.BaseSkillID;
			}
			if (_1.ActValue != 0)
			{
				ActValue = _1.ActValue;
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
				HeroID = _1.ReadInt32();
				break;
			case 16u:
				SkillID1 = _1.ReadInt32();
				break;
			case 24u:
				SkillID2 = _1.ReadInt32();
				break;
			case 32u:
				SkillID3 = _1.ReadInt32();
				break;
			case 40u:
				PassiveSkillID1 = _1.ReadInt32();
				break;
			case 48u:
				PassiveSkillID2 = _1.ReadInt32();
				break;
			case 56u:
				PassiveSkillID3 = _1.ReadInt32();
				break;
			case 64u:
				BaseSkillID = _1.ReadInt32();
				break;
			case 72u:
				ActValue = _1.ReadInt32();
				break;
			}
		}
	}
}
