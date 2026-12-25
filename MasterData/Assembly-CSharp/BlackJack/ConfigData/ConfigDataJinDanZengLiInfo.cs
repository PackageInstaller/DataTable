using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJinDanZengLiInfo : IMessage<ConfigDataJinDanZengLiInfo>, IMessage, IEquatable<ConfigDataJinDanZengLiInfo>, IDeepCloneable<ConfigDataJinDanZengLiInfo>
{
	private static readonly MessageParser<ConfigDataJinDanZengLiInfo> _parser = new MessageParser<ConfigDataJinDanZengLiInfo>(() => new ConfigDataJinDanZengLiInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RelatedActivityIdFieldNumber = 3;

	private int RelatedActivityId_;

	public const int MissionIdFieldNumber = 4;

	private int MissionId_;

	public const int ActorSignFieldNumber = 5;

	private ActorSign ActorSign_;

	public const int HeadImageFieldNumber = 6;

	private string HeadImage_ = "";

	public const int ContentStrKeyFieldNumber = 7;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJinDanZengLiInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJinDanZengLiInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ActorSign ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeadImage
	{
		get
		{
			return HeadImage_;
		}
		set
		{
			HeadImage_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataJinDanZengLiInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJinDanZengLiInfo(ConfigDataJinDanZengLiInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RelatedActivityId_ = p1.RelatedActivityId_;
		MissionId_ = p1.MissionId_;
		ActorSign_ = p1.ActorSign_;
		HeadImage_ = p1.HeadImage_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJinDanZengLiInfo Clone()
	{
		return new ConfigDataJinDanZengLiInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJinDanZengLiInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJinDanZengLiInfo p1)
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
		if (RelatedActivityId != p1.RelatedActivityId)
		{
			return false;
		}
		if (MissionId != p1.MissionId)
		{
			return false;
		}
		if (ActorSign != p1.ActorSign)
		{
			return false;
		}
		if (HeadImage != p1.HeadImage)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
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
		if (RelatedActivityId != 0)
		{
			num ^= RelatedActivityId.GetHashCode();
		}
		if (MissionId != 0)
		{
			num ^= MissionId.GetHashCode();
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		if (HeadImage.Length != 0)
		{
			num ^= HeadImage.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (RelatedActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RelatedActivityId);
		}
		if (MissionId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MissionId);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)ActorSign);
		}
		if (HeadImage.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(HeadImage);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ContentStrKey);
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
		if (RelatedActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedActivityId);
		}
		if (MissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionId);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		if (HeadImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadImage);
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
	public void MergeFrom(ConfigDataJinDanZengLiInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RelatedActivityId != 0)
			{
				RelatedActivityId = p1.RelatedActivityId;
			}
			if (p1.MissionId != 0)
			{
				MissionId = p1.MissionId;
			}
			if (p1.ActorSign != ActorSign.ActorSign_Unknow)
			{
				ActorSign = p1.ActorSign;
			}
			if (p1.HeadImage.Length != 0)
			{
				HeadImage = p1.HeadImage;
			}
			if (p1.ContentStrKey.Length != 0)
			{
				ContentStrKey = p1.ContentStrKey;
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
				RelatedActivityId = p1.ReadInt32();
				break;
			case 32u:
				MissionId = p1.ReadInt32();
				break;
			case 40u:
				ActorSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 50u:
				HeadImage = string.Intern(p1.ReadString());
				break;
			case 58u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
