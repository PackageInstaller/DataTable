using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFeiHuaLingInfo : IMessage<ConfigDataFeiHuaLingInfo>, IMessage, IEquatable<ConfigDataFeiHuaLingInfo>, IDeepCloneable<ConfigDataFeiHuaLingInfo>
{
	private static readonly MessageParser<ConfigDataFeiHuaLingInfo> _parser = new MessageParser<ConfigDataFeiHuaLingInfo>(() => new ConfigDataFeiHuaLingInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RelatedActivityIdFieldNumber = 3;

	private int RelatedActivityId_;

	public const int MissionIdFieldNumber = 4;

	private int MissionId_;

	public const int OpenDayFieldNumber = 5;

	private int OpenDay_;

	public const int ContentStrKeyFieldNumber = 6;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFeiHuaLingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFeiHuaLingInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RelatedActivityId
	{
		get
		{
			return RelatedActivityId_;
		}
		set
		{
			RelatedActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionId
	{
		get
		{
			return MissionId_;
		}
		set
		{
			MissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OpenDay
	{
		get
		{
			return OpenDay_;
		}
		set
		{
			OpenDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024MGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFeiHuaLingInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFeiHuaLingInfo(ConfigDataFeiHuaLingInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RelatedActivityId_ = _1.RelatedActivityId_;
		MissionId_ = _1.MissionId_;
		OpenDay_ = _1.OpenDay_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFeiHuaLingInfo Clone()
	{
		return new ConfigDataFeiHuaLingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFeiHuaLingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFeiHuaLingInfo _1)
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
		if (RelatedActivityId != _1.RelatedActivityId)
		{
			return false;
		}
		if (MissionId != _1.MissionId)
		{
			return false;
		}
		if (OpenDay != _1.OpenDay)
		{
			return false;
		}
		if (ContentStrKey != _1.ContentStrKey)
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
		if (RelatedActivityId != 0)
		{
			num ^= RelatedActivityId.GetHashCode();
		}
		if (MissionId != 0)
		{
			num ^= MissionId.GetHashCode();
		}
		if (OpenDay != 0)
		{
			num ^= OpenDay.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (RelatedActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RelatedActivityId);
		}
		if (MissionId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MissionId);
		}
		if (OpenDay != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(OpenDay);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ContentStrKey);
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
		if (RelatedActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedActivityId);
		}
		if (MissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionId);
		}
		if (OpenDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenDay);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFeiHuaLingInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.RelatedActivityId != 0)
			{
				RelatedActivityId = _1.RelatedActivityId;
			}
			if (_1.MissionId != 0)
			{
				MissionId = _1.MissionId;
			}
			if (_1.OpenDay != 0)
			{
				OpenDay = _1.OpenDay;
			}
			if (_1.ContentStrKey.Length != 0)
			{
				ContentStrKey = _1.ContentStrKey;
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
				RelatedActivityId = _1.ReadInt32();
				break;
			case 32u:
				MissionId = _1.ReadInt32();
				break;
			case 40u:
				OpenDay = _1.ReadInt32();
				break;
			case 50u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
