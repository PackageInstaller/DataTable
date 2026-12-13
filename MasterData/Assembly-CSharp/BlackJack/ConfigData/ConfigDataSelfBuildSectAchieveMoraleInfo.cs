using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectAchieveMoraleInfo : IMessage<ConfigDataSelfBuildSectAchieveMoraleInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectAchieveMoraleInfo>, IDeepCloneable<ConfigDataSelfBuildSectAchieveMoraleInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectAchieveMoraleInfo> _parser = new MessageParser<ConfigDataSelfBuildSectAchieveMoraleInfo>(() => new ConfigDataSelfBuildSectAchieveMoraleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MoraleFieldNumber = 3;

	private int Morale_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectAchieveMoraleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectAchieveMoraleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Morale
	{
		get
		{
			return Morale_;
		}
		set
		{
			Morale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectAchieveMoraleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectAchieveMoraleInfo(ConfigDataSelfBuildSectAchieveMoraleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Morale_ = _1.Morale_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectAchieveMoraleInfo Clone()
	{
		return new ConfigDataSelfBuildSectAchieveMoraleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectAchieveMoraleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectAchieveMoraleInfo _1)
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
		if (Morale != _1.Morale)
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
		if (Morale != 0)
		{
			num ^= Morale.GetHashCode();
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
		if (Morale != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Morale);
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
		if (Morale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Morale);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectAchieveMoraleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Morale != 0)
			{
				Morale = _1.Morale;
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
				Morale = _1.ReadInt32();
				break;
			}
		}
	}
}
