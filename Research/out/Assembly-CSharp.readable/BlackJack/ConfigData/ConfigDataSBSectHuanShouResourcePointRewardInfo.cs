using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouResourcePointRewardInfo : IMessage<ConfigDataSBSectHuanShouResourcePointRewardInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouResourcePointRewardInfo>, IDeepCloneable<ConfigDataSBSectHuanShouResourcePointRewardInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouResourcePointRewardInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouResourcePointRewardInfo>(() => new ConfigDataSBSectHuanShouResourcePointRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SectLevelFieldNumber = 3;

	private int SectLevel_;

	public const int OnceProductionFieldNumber = 4;

	private int OnceProduction_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouResourcePointRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouResourcePointRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SectLevel
	{
		get
		{
			return SectLevel_;
		}
		set
		{
			SectLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OnceProduction
	{
		get
		{
			return OnceProduction_;
		}
		set
		{
			OnceProduction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointRewardInfo(ConfigDataSBSectHuanShouResourcePointRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SectLevel_ = p1.SectLevel_;
		OnceProduction_ = p1.OnceProduction_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointRewardInfo Clone()
	{
		return new ConfigDataSBSectHuanShouResourcePointRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouResourcePointRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouResourcePointRewardInfo p1)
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
		if (SectLevel != p1.SectLevel)
		{
			return false;
		}
		if (OnceProduction != p1.OnceProduction)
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
		if (SectLevel != 0)
		{
			num ^= SectLevel.GetHashCode();
		}
		if (OnceProduction != 0)
		{
			num ^= OnceProduction.GetHashCode();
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
		if (SectLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SectLevel);
		}
		if (OnceProduction != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(OnceProduction);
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
		if (SectLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectLevel);
		}
		if (OnceProduction != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OnceProduction);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouResourcePointRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SectLevel != 0)
			{
				SectLevel = p1.SectLevel;
			}
			if (p1.OnceProduction != 0)
			{
				OnceProduction = p1.OnceProduction;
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
				SectLevel = p1.ReadInt32();
				break;
			case 32u:
				OnceProduction = p1.ReadInt32();
				break;
			}
		}
	}
}
