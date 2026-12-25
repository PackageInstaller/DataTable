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
	public ConfigDataSelfBuildSectAchieveMoraleInfo(ConfigDataSelfBuildSectAchieveMoraleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Morale_ = p1.Morale_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectAchieveMoraleInfo Clone()
	{
		return new ConfigDataSelfBuildSectAchieveMoraleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectAchieveMoraleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectAchieveMoraleInfo p1)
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
		if (Morale != p1.Morale)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Morale != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Morale);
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
	public void MergeFrom(ConfigDataSelfBuildSectAchieveMoraleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Morale != 0)
			{
				Morale = p1.Morale;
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
				Morale = p1.ReadInt32();
				break;
			}
		}
	}
}
