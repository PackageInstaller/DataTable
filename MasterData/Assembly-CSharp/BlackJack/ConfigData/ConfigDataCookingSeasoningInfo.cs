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
	public ConfigDataCookingSeasoningInfo(ConfigDataCookingSeasoningInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SilhouetteImagePath_ = _1.SilhouetteImagePath_;
		SeasoningImagePath_ = _1.SeasoningImagePath_;
		InitialSpeed_ = _1.InitialSpeed_;
		SeasonSpinePath_ = _1.SeasonSpinePath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingSeasoningInfo Clone()
	{
		return new ConfigDataCookingSeasoningInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCookingSeasoningInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCookingSeasoningInfo _1)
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
		if (SilhouetteImagePath != _1.SilhouetteImagePath)
		{
			return false;
		}
		if (SeasoningImagePath != _1.SeasoningImagePath)
		{
			return false;
		}
		if (InitialSpeed != _1.InitialSpeed)
		{
			return false;
		}
		if (SeasonSpinePath != _1.SeasonSpinePath)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SilhouetteImagePath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(SilhouetteImagePath);
		}
		if (SeasoningImagePath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(SeasoningImagePath);
		}
		if (InitialSpeed != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(InitialSpeed);
		}
		if (SeasonSpinePath.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(SeasonSpinePath);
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
	public void MergeFrom(ConfigDataCookingSeasoningInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SilhouetteImagePath.Length != 0)
			{
				SilhouetteImagePath = _1.SilhouetteImagePath;
			}
			if (_1.SeasoningImagePath.Length != 0)
			{
				SeasoningImagePath = _1.SeasoningImagePath;
			}
			if (_1.InitialSpeed != 0)
			{
				InitialSpeed = _1.InitialSpeed;
			}
			if (_1.SeasonSpinePath.Length != 0)
			{
				SeasonSpinePath = _1.SeasonSpinePath;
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
			case 26u:
				SilhouetteImagePath = string.Intern(_1.ReadString());
				break;
			case 34u:
				SeasoningImagePath = string.Intern(_1.ReadString());
				break;
			case 40u:
				InitialSpeed = _1.ReadInt32();
				break;
			case 50u:
				SeasonSpinePath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
