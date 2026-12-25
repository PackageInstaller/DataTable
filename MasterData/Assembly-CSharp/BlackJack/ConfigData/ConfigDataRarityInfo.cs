using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRarityInfo : IMessage<ConfigDataRarityInfo>, IMessage, IEquatable<ConfigDataRarityInfo>, IDeepCloneable<ConfigDataRarityInfo>
{
	private static readonly MessageParser<ConfigDataRarityInfo> _parser = new MessageParser<ConfigDataRarityInfo>(() => new ConfigDataRarityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CirclePathFieldNumber = 3;

	private string CirclePath_ = "";

	public const int HeroCircleBgFieldNumber = 4;

	private string HeroCircleBg_ = "";

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRarityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRarityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CirclePath
	{
		get
		{
			return CirclePath_;
		}
		set
		{
			CirclePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HeroCircleBg
	{
		get
		{
			return HeroCircleBg_;
		}
		set
		{
			HeroCircleBg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRarityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRarityInfo(ConfigDataRarityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CirclePath_ = p1.CirclePath_;
		HeroCircleBg_ = p1.HeroCircleBg_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRarityInfo Clone()
	{
		return new ConfigDataRarityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRarityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRarityInfo p1)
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
		if (CirclePath != p1.CirclePath)
		{
			return false;
		}
		if (HeroCircleBg != p1.HeroCircleBg)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (CirclePath.Length != 0)
		{
			num ^= CirclePath.GetHashCode();
		}
		if (HeroCircleBg.Length != 0)
		{
			num ^= HeroCircleBg.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (CirclePath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(CirclePath);
		}
		if (HeroCircleBg.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(HeroCircleBg);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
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
		if (CirclePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CirclePath);
		}
		if (HeroCircleBg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeroCircleBg);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRarityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CirclePath.Length != 0)
			{
				CirclePath = p1.CirclePath;
			}
			if (p1.HeroCircleBg.Length != 0)
			{
				HeroCircleBg = p1.HeroCircleBg;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				CirclePath = string.Intern(p1.ReadString());
				break;
			case 34u:
				HeroCircleBg = string.Intern(p1.ReadString());
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
