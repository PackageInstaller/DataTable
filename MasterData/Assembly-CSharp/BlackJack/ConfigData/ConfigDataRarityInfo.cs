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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRarityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRarityInfo(ConfigDataRarityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CirclePath_ = _1.CirclePath_;
		HeroCircleBg_ = _1.HeroCircleBg_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRarityInfo Clone()
	{
		return new ConfigDataRarityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRarityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRarityInfo _1)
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
		if (CirclePath != _1.CirclePath)
		{
			return false;
		}
		if (HeroCircleBg != _1.HeroCircleBg)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CirclePath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(CirclePath);
		}
		if (HeroCircleBg.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(HeroCircleBg);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataRarityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CirclePath.Length != 0)
			{
				CirclePath = _1.CirclePath;
			}
			if (_1.HeroCircleBg.Length != 0)
			{
				HeroCircleBg = _1.HeroCircleBg;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				CirclePath = string.Intern(_1.ReadString());
				break;
			case 34u:
				HeroCircleBg = string.Intern(_1.ReadString());
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
