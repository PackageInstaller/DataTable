using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataULRBoxStoryInfo : IMessage<ConfigDataULRBoxStoryInfo>, IMessage, IEquatable<ConfigDataULRBoxStoryInfo>, IDeepCloneable<ConfigDataULRBoxStoryInfo>
{
	private static readonly MessageParser<ConfigDataULRBoxStoryInfo> _parser = new MessageParser<ConfigDataULRBoxStoryInfo>(() => new ConfigDataULRBoxStoryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharStoryIdFieldNumber = 3;

	private int CharStoryId_;

	public const int StartTimeFieldNumber = 4;

	private string StartTime_ = "";

	public const int AssetFieldNumber = 5;

	private string Asset_ = "";

	public const int CharIdFieldNumber = 6;

	private int CharId_;

	public DateTime BeginTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataULRBoxStoryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataULRBoxStoryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharStoryId
	{
		get
		{
			return CharStoryId_;
		}
		set
		{
			CharStoryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Asset
	{
		get
		{
			return Asset_;
		}
		set
		{
			Asset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxStoryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxStoryInfo(ConfigDataULRBoxStoryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharStoryId_ = _1.CharStoryId_;
		StartTime_ = _1.StartTime_;
		Asset_ = _1.Asset_;
		CharId_ = _1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxStoryInfo Clone()
	{
		return new ConfigDataULRBoxStoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataULRBoxStoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRBoxStoryInfo _1)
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
		if (CharStoryId != _1.CharStoryId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (Asset != _1.Asset)
		{
			return false;
		}
		if (CharId != _1.CharId)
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
		if (CharStoryId != 0)
		{
			num ^= CharStoryId.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (Asset.Length != 0)
		{
			num ^= Asset.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		if (CharStoryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharStoryId);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(StartTime);
		}
		if (Asset.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Asset);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharId);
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
		if (CharStoryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharStoryId);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (Asset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Asset);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataULRBoxStoryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharStoryId != 0)
			{
				CharStoryId = _1.CharStoryId;
			}
			if (_1.StartTime.Length != 0)
			{
				StartTime = _1.StartTime;
			}
			if (_1.Asset.Length != 0)
			{
				Asset = _1.Asset;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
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
				CharStoryId = _1.ReadInt32();
				break;
			case 34u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 42u:
				Asset = string.Intern(_1.ReadString());
				break;
			case 48u:
				CharId = _1.ReadInt32();
				break;
			}
		}
	}
}
