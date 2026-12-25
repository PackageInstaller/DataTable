using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectBattleInfo : IMessage<ConfigDataSelfBuildSectBattleInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectBattleInfo>, IDeepCloneable<ConfigDataSelfBuildSectBattleInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectBattleInfo> _parser = new MessageParser<ConfigDataSelfBuildSectBattleInfo>(() => new ConfigDataSelfBuildSectBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DefendCameraXFieldNumber = 3;

	private int DefendCameraX_;

	public const int DefendCameraYFieldNumber = 4;

	private int DefendCameraY_;

	public const int DefendCameraZoomValueFieldNumber = 5;

	private int DefendCameraZoomValue_;

	public const int DefendWinDescStrKeyFieldNumber = 6;

	private string DefendWinDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DefendCameraX
	{
		get
		{
			return DefendCameraX_;
		}
		set
		{
			DefendCameraX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendCameraY
	{
		get
		{
			return DefendCameraY_;
		}
		set
		{
			DefendCameraY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendCameraZoomValue
	{
		get
		{
			return DefendCameraZoomValue_;
		}
		set
		{
			DefendCameraZoomValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DefendWinDescStrKey
	{
		get
		{
			return DefendWinDescStrKey_;
		}
		set
		{
			DefendWinDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DefendWinDesc => ConfigDataUtils._0024Shb(DefendWinDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectBattleInfo(ConfigDataSelfBuildSectBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DefendCameraX_ = p1.DefendCameraX_;
		DefendCameraY_ = p1.DefendCameraY_;
		DefendCameraZoomValue_ = p1.DefendCameraZoomValue_;
		DefendWinDescStrKey_ = p1.DefendWinDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectBattleInfo Clone()
	{
		return new ConfigDataSelfBuildSectBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectBattleInfo p1)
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
		if (DefendCameraX != p1.DefendCameraX)
		{
			return false;
		}
		if (DefendCameraY != p1.DefendCameraY)
		{
			return false;
		}
		if (DefendCameraZoomValue != p1.DefendCameraZoomValue)
		{
			return false;
		}
		if (DefendWinDescStrKey != p1.DefendWinDescStrKey)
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
		if (DefendCameraX != 0)
		{
			num ^= DefendCameraX.GetHashCode();
		}
		if (DefendCameraY != 0)
		{
			num ^= DefendCameraY.GetHashCode();
		}
		if (DefendCameraZoomValue != 0)
		{
			num ^= DefendCameraZoomValue.GetHashCode();
		}
		if (DefendWinDescStrKey.Length != 0)
		{
			num ^= DefendWinDescStrKey.GetHashCode();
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
		if (DefendCameraX != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DefendCameraY);
		}
		if (DefendCameraZoomValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DefendCameraZoomValue);
		}
		if (DefendWinDescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DefendWinDescStrKey);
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
		if (DefendCameraX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraY);
		}
		if (DefendCameraZoomValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraZoomValue);
		}
		if (DefendWinDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefendWinDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.DefendCameraX != 0)
			{
				DefendCameraX = p1.DefendCameraX;
			}
			if (p1.DefendCameraY != 0)
			{
				DefendCameraY = p1.DefendCameraY;
			}
			if (p1.DefendCameraZoomValue != 0)
			{
				DefendCameraZoomValue = p1.DefendCameraZoomValue;
			}
			if (p1.DefendWinDescStrKey.Length != 0)
			{
				DefendWinDescStrKey = p1.DefendWinDescStrKey;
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
				DefendCameraX = p1.ReadInt32();
				break;
			case 32u:
				DefendCameraY = p1.ReadInt32();
				break;
			case 40u:
				DefendCameraZoomValue = p1.ReadInt32();
				break;
			case 50u:
				DefendWinDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
