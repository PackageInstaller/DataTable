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
	public ConfigDataULRBoxStoryInfo(ConfigDataULRBoxStoryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharStoryId_ = p1.CharStoryId_;
		StartTime_ = p1.StartTime_;
		Asset_ = p1.Asset_;
		CharId_ = p1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxStoryInfo Clone()
	{
		return new ConfigDataULRBoxStoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataULRBoxStoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRBoxStoryInfo p1)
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
		if (CharStoryId != p1.CharStoryId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (Asset != p1.Asset)
		{
			return false;
		}
		if (CharId != p1.CharId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CharStoryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharStoryId);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(StartTime);
		}
		if (Asset.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Asset);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CharId);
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
	public void MergeFrom(ConfigDataULRBoxStoryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharStoryId != 0)
			{
				CharStoryId = p1.CharStoryId;
			}
			if (p1.StartTime.Length != 0)
			{
				StartTime = p1.StartTime;
			}
			if (p1.Asset.Length != 0)
			{
				Asset = p1.Asset;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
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
				CharStoryId = p1.ReadInt32();
				break;
			case 34u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 42u:
				Asset = string.Intern(p1.ReadString());
				break;
			case 48u:
				CharId = p1.ReadInt32();
				break;
			}
		}
	}
}
