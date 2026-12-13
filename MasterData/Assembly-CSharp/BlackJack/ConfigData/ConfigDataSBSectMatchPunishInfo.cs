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
	public ConfigDataSBSectMatchPunishInfo(ConfigDataSBSectMatchPunishInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MatchCoolDown_ = _1.MatchCoolDown_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectMatchPunishInfo Clone()
	{
		return new ConfigDataSBSectMatchPunishInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectMatchPunishInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectMatchPunishInfo _1)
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
		if (MatchCoolDown != _1.MatchCoolDown)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MatchCoolDown != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MatchCoolDown);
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
	public void MergeFrom(ConfigDataSBSectMatchPunishInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MatchCoolDown != 0)
			{
				MatchCoolDown = _1.MatchCoolDown;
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
				MatchCoolDown = _1.ReadInt32();
				break;
			}
		}
	}
}
