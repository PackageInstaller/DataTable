using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerChooseEffectInfo : IMessage<ConfigDataClimbTowerChooseEffectInfo>, IMessage, IEquatable<ConfigDataClimbTowerChooseEffectInfo>, IDeepCloneable<ConfigDataClimbTowerChooseEffectInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerChooseEffectInfo> _parser = new MessageParser<ConfigDataClimbTowerChooseEffectInfo>(() => new ConfigDataClimbTowerChooseEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreEventIdFieldNumber = 3;

	private int PreEventId_;

	public const int TypeFieldNumber = 4;

	private ClimbTowerChooseEffectType Type_;

	public const int P1FieldNumber = 5;

	private int P1_;

	public const int P2FieldNumber = 6;

	private int P2_;

	public const int P3FieldNumber = 7;

	private int P3_;

	public const int PostEventIdFieldNumber = 8;

	private int PostEventId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerChooseEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerChooseEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PreEventId
	{
		get
		{
			return PreEventId_;
		}
		set
		{
			PreEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerChooseEffectType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PostEventId
	{
		get
		{
			return PostEventId_;
		}
		set
		{
			PostEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerChooseEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerChooseEffectInfo(ConfigDataClimbTowerChooseEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PreEventId_ = _1.PreEventId_;
		Type_ = _1.Type_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		PostEventId_ = _1.PostEventId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerChooseEffectInfo Clone()
	{
		return new ConfigDataClimbTowerChooseEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerChooseEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerChooseEffectInfo _1)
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
		if (PreEventId != _1.PreEventId)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (P3 != _1.P3)
		{
			return false;
		}
		if (PostEventId != _1.PostEventId)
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
		if (PreEventId != 0)
		{
			num ^= PreEventId.GetHashCode();
		}
		if (Type != ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_Text)
		{
			num ^= Type.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
		}
		if (PostEventId != 0)
		{
			num ^= PostEventId.GetHashCode();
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
		if (PreEventId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PreEventId);
		}
		if (Type != ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_Text)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Type);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(P3);
		}
		if (PostEventId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(PostEventId);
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
		if (PreEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreEventId);
		}
		if (Type != ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_Text)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (PostEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PostEventId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerChooseEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PreEventId != 0)
			{
				PreEventId = _1.PreEventId;
			}
			if (_1.Type != ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_Text)
			{
				Type = _1.Type;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			if (_1.P3 != 0)
			{
				P3 = _1.P3;
			}
			if (_1.PostEventId != 0)
			{
				PostEventId = _1.PostEventId;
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
				PreEventId = _1.ReadInt32();
				break;
			case 32u:
				Type_ = (ClimbTowerChooseEffectType)_1.ReadEnum();
				break;
			case 40u:
				P1 = _1.ReadInt32();
				break;
			case 48u:
				P2 = _1.ReadInt32();
				break;
			case 56u:
				P3 = _1.ReadInt32();
				break;
			case 64u:
				PostEventId = _1.ReadInt32();
				break;
			}
		}
	}
}
