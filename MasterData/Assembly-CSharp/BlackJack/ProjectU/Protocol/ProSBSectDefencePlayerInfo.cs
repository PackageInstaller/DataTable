using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDefencePlayerInfo : IMessage<ProSBSectDefencePlayerInfo>, IMessage, IEquatable<ProSBSectDefencePlayerInfo>, IDeepCloneable<ProSBSectDefencePlayerInfo>
{
	private static readonly MessageParser<ProSBSectDefencePlayerInfo> _parser = new MessageParser<ProSBSectDefencePlayerInfo>(() => new ProSBSectDefencePlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int IsRobotFieldNumber = 2;

	private bool IsRobot_;

	public const int ChiefIdFieldNumber = 3;

	private int ChiefId_;

	public const int ChiefSkinIdFieldNumber = 4;

	private int ChiefSkinId_;

	public const int HomeStyleIdFieldNumber = 5;

	private int HomeStyleId_;

	public const int PlaqueStyleIdFieldNumber = 6;

	private int PlaqueStyleId_;

	public const int ForceFieldNumber = 7;

	private int Force_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDefencePlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(337);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int ChiefId
	{
		get
		{
			return ChiefId_;
		}
		set
		{
			ChiefId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChiefSkinId
	{
		get
		{
			return ChiefSkinId_;
		}
		set
		{
			ChiefSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HomeStyleId
	{
		get
		{
			return HomeStyleId_;
		}
		set
		{
			HomeStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlaqueStyleId
	{
		get
		{
			return PlaqueStyleId_;
		}
		set
		{
			PlaqueStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Force
	{
		get
		{
			return Force_;
		}
		set
		{
			Force_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerInfo(ProSBSectDefencePlayerInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		IsRobot_ = _1.IsRobot_;
		ChiefId_ = _1.ChiefId_;
		ChiefSkinId_ = _1.ChiefSkinId_;
		HomeStyleId_ = _1.HomeStyleId_;
		PlaqueStyleId_ = _1.PlaqueStyleId_;
		Force_ = _1.Force_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerInfo Clone()
	{
		return new ProSBSectDefencePlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectDefencePlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefencePlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (IsRobot != _1.IsRobot)
		{
			return false;
		}
		if (ChiefId != _1.ChiefId)
		{
			return false;
		}
		if (ChiefSkinId != _1.ChiefSkinId)
		{
			return false;
		}
		if (HomeStyleId != _1.HomeStyleId)
		{
			return false;
		}
		if (PlaqueStyleId != _1.PlaqueStyleId)
		{
			return false;
		}
		if (Force != _1.Force)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (IsRobot)
		{
			num ^= IsRobot.GetHashCode();
		}
		if (ChiefId != 0)
		{
			num ^= ChiefId.GetHashCode();
		}
		if (ChiefSkinId != 0)
		{
			num ^= ChiefSkinId.GetHashCode();
		}
		if (HomeStyleId != 0)
		{
			num ^= HomeStyleId.GetHashCode();
		}
		if (PlaqueStyleId != 0)
		{
			num ^= PlaqueStyleId.GetHashCode();
		}
		if (Force != 0)
		{
			num ^= Force.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (IsRobot)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsRobot);
		}
		if (ChiefId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ChiefId);
		}
		if (ChiefSkinId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChiefSkinId);
		}
		if (HomeStyleId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PlaqueStyleId);
		}
		if (Force != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Force);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (IsRobot)
		{
			num += 2;
		}
		if (ChiefId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefId);
		}
		if (ChiefSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefSkinId);
		}
		if (HomeStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaqueStyleId);
		}
		if (Force != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Force);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDefencePlayerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.IsRobot)
			{
				IsRobot = _1.IsRobot;
			}
			if (_1.ChiefId != 0)
			{
				ChiefId = _1.ChiefId;
			}
			if (_1.ChiefSkinId != 0)
			{
				ChiefSkinId = _1.ChiefSkinId;
			}
			if (_1.HomeStyleId != 0)
			{
				HomeStyleId = _1.HomeStyleId;
			}
			if (_1.PlaqueStyleId != 0)
			{
				PlaqueStyleId = _1.PlaqueStyleId;
			}
			if (_1.Force != 0)
			{
				Force = _1.Force;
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				IsRobot = _1.ReadBool();
				break;
			case 24u:
				ChiefId = _1.ReadInt32();
				break;
			case 32u:
				ChiefSkinId = _1.ReadInt32();
				break;
			case 40u:
				HomeStyleId = _1.ReadInt32();
				break;
			case 48u:
				PlaqueStyleId = _1.ReadInt32();
				break;
			case 56u:
				Force = _1.ReadInt32();
				break;
			}
		}
	}
}
