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
	public ProSBSectDefencePlayerInfo(ProSBSectDefencePlayerInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		IsRobot_ = p1.IsRobot_;
		ChiefId_ = p1.ChiefId_;
		ChiefSkinId_ = p1.ChiefSkinId_;
		HomeStyleId_ = p1.HomeStyleId_;
		PlaqueStyleId_ = p1.PlaqueStyleId_;
		Force_ = p1.Force_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerInfo Clone()
	{
		return new ProSBSectDefencePlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectDefencePlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefencePlayerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (IsRobot != p1.IsRobot)
		{
			return false;
		}
		if (ChiefId != p1.ChiefId)
		{
			return false;
		}
		if (ChiefSkinId != p1.ChiefSkinId)
		{
			return false;
		}
		if (HomeStyleId != p1.HomeStyleId)
		{
			return false;
		}
		if (PlaqueStyleId != p1.PlaqueStyleId)
		{
			return false;
		}
		if (Force != p1.Force)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (IsRobot)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsRobot);
		}
		if (ChiefId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChiefId);
		}
		if (ChiefSkinId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ChiefSkinId);
		}
		if (HomeStyleId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(PlaqueStyleId);
		}
		if (Force != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Force);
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
	public void MergeFrom(ProSBSectDefencePlayerInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.IsRobot)
			{
				IsRobot = p1.IsRobot;
			}
			if (p1.ChiefId != 0)
			{
				ChiefId = p1.ChiefId;
			}
			if (p1.ChiefSkinId != 0)
			{
				ChiefSkinId = p1.ChiefSkinId;
			}
			if (p1.HomeStyleId != 0)
			{
				HomeStyleId = p1.HomeStyleId;
			}
			if (p1.PlaqueStyleId != 0)
			{
				PlaqueStyleId = p1.PlaqueStyleId;
			}
			if (p1.Force != 0)
			{
				Force = p1.Force;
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				IsRobot = p1.ReadBool();
				break;
			case 24u:
				ChiefId = p1.ReadInt32();
				break;
			case 32u:
				ChiefSkinId = p1.ReadInt32();
				break;
			case 40u:
				HomeStyleId = p1.ReadInt32();
				break;
			case 48u:
				PlaqueStyleId = p1.ReadInt32();
				break;
			case 56u:
				Force = p1.ReadInt32();
				break;
			}
		}
	}
}
