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
	public ConfigDataSBSectHuanShouResourcePointRewardInfo(ConfigDataSBSectHuanShouResourcePointRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SectLevel_ = _1.SectLevel_;
		OnceProduction_ = _1.OnceProduction_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointRewardInfo Clone()
	{
		return new ConfigDataSBSectHuanShouResourcePointRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouResourcePointRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouResourcePointRewardInfo _1)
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
		if (SectLevel != _1.SectLevel)
		{
			return false;
		}
		if (OnceProduction != _1.OnceProduction)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SectLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SectLevel);
		}
		if (OnceProduction != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(OnceProduction);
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
	public void MergeFrom(ConfigDataSBSectHuanShouResourcePointRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SectLevel != 0)
			{
				SectLevel = _1.SectLevel;
			}
			if (_1.OnceProduction != 0)
			{
				OnceProduction = _1.OnceProduction;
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
				SectLevel = _1.ReadInt32();
				break;
			case 32u:
				OnceProduction = _1.ReadInt32();
				break;
			}
		}
	}
}
