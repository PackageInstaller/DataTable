using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCookingSeasoningInfo : IMessage<ConfigDataCookingSeasoningInfo>, IMessage, IEquatable<ConfigDataCookingSeasoningInfo>, IDeepCloneable<ConfigDataCookingSeasoningInfo>
{
	private static readonly MessageParser<ConfigDataCookingSeasoningInfo> _parser = new MessageParser<ConfigDataCookingSeasoningInfo>(() => new ConfigDataCookingSeasoningInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SilhouetteImagePathFieldNumber = 3;

	private string SilhouetteImagePath_ = "";

	public const int SeasoningImagePathFieldNumber = 4;

	private string SeasoningImagePath_ = "";

	public const int InitialSpeedFieldNumber = 5;

	private int InitialSpeed_;

	public const int SeasonSpinePathFieldNumber = 6;

	private string SeasonSpinePath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCookingSeasoningInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCookingSeasoningInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SilhouetteImagePath
	{
		get
		{
			return SilhouetteImagePath_;
		}
		set
		{
			SilhouetteImagePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeasoningImagePath
	{
		get
		{
			return SeasoningImagePath_;
		}
		set
		{
			SeasoningImagePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int InitialSpeed
	{
		get
		{
			return InitialSpeed_;
		}
		set
		{
			InitialSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SeasonSpinePath
	{
		get
		{
			return SeasonSpinePath_;
		}
		set
		{
			SeasonSpinePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingSeasoningInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingSeasoningInfo(ConfigDataCookingSeasoningInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SilhouetteImagePath_ = p1.SilhouetteImagePath_;
		SeasoningImagePath_ = p1.SeasoningImagePath_;
		InitialSpeed_ = p1.InitialSpeed_;
		SeasonSpinePath_ = p1.SeasonSpinePath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingSeasoningInfo Clone()
	{
		return new ConfigDataCookingSeasoningInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCookingSeasoningInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCookingSeasoningInfo p1)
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
		if (SilhouetteImagePath != p1.SilhouetteImagePath)
		{
			return false;
		}
		if (SeasoningImagePath != p1.SeasoningImagePath)
		{
			return false;
		}
		if (InitialSpeed != p1.InitialSpeed)
		{
			return false;
		}
		if (SeasonSpinePath != p1.SeasonSpinePath)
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
		if (SilhouetteImagePath.Length != 0)
		{
			num ^= SilhouetteImagePath.GetHashCode();
		}
		if (SeasoningImagePath.Length != 0)
		{
			num ^= SeasoningImagePath.GetHashCode();
		}
		if (InitialSpeed != 0)
		{
			num ^= InitialSpeed.GetHashCode();
		}
		if (SeasonSpinePath.Length != 0)
		{
			num ^= SeasonSpinePath.GetHashCode();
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
		if (SilhouetteImagePath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SilhouetteImagePath);
		}
		if (SeasoningImagePath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SeasoningImagePath);
		}
		if (InitialSpeed != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InitialSpeed);
		}
		if (SeasonSpinePath.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SeasonSpinePath);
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
		if (SilhouetteImagePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SilhouetteImagePath);
		}
		if (SeasoningImagePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasoningImagePath);
		}
		if (InitialSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitialSpeed);
		}
		if (SeasonSpinePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasonSpinePath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCookingSeasoningInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SilhouetteImagePath.Length != 0)
			{
				SilhouetteImagePath = p1.SilhouetteImagePath;
			}
			if (p1.SeasoningImagePath.Length != 0)
			{
				SeasoningImagePath = p1.SeasoningImagePath;
			}
			if (p1.InitialSpeed != 0)
			{
				InitialSpeed = p1.InitialSpeed;
			}
			if (p1.SeasonSpinePath.Length != 0)
			{
				SeasonSpinePath = p1.SeasonSpinePath;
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
			case 26u:
				SilhouetteImagePath = string.Intern(p1.ReadString());
				break;
			case 34u:
				SeasoningImagePath = string.Intern(p1.ReadString());
				break;
			case 40u:
				InitialSpeed = p1.ReadInt32();
				break;
			case 50u:
				SeasonSpinePath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
