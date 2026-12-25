using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectMatchPunishInfo : IMessage<ConfigDataSBSectMatchPunishInfo>, IMessage, IEquatable<ConfigDataSBSectMatchPunishInfo>, IDeepCloneable<ConfigDataSBSectMatchPunishInfo>
{
	private static readonly MessageParser<ConfigDataSBSectMatchPunishInfo> _parser = new MessageParser<ConfigDataSBSectMatchPunishInfo>(() => new ConfigDataSBSectMatchPunishInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MatchCoolDownFieldNumber = 3;

	private int MatchCoolDown_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectMatchPunishInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectMatchPunishInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MatchCoolDown
	{
		get
		{
			return MatchCoolDown_;
		}
		set
		{
			MatchCoolDown_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectMatchPunishInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectMatchPunishInfo(ConfigDataSBSectMatchPunishInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MatchCoolDown_ = p1.MatchCoolDown_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectMatchPunishInfo Clone()
	{
		return new ConfigDataSBSectMatchPunishInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectMatchPunishInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectMatchPunishInfo p1)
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
		if (MatchCoolDown != p1.MatchCoolDown)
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
		if (MatchCoolDown != 0)
		{
			num ^= MatchCoolDown.GetHashCode();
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
		if (MatchCoolDown != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MatchCoolDown);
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
		if (MatchCoolDown != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchCoolDown);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectMatchPunishInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MatchCoolDown != 0)
			{
				MatchCoolDown = p1.MatchCoolDown;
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
				MatchCoolDown = p1.ReadInt32();
				break;
			}
		}
	}
}
