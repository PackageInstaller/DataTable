using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivitySmallBanner : IMessage<ConfigDataActivitySmallBanner>, IMessage, IEquatable<ConfigDataActivitySmallBanner>, IDeepCloneable<ConfigDataActivitySmallBanner>
{
	private static readonly MessageParser<ConfigDataActivitySmallBanner> _parser = new MessageParser<ConfigDataActivitySmallBanner>(() => new ConfigDataActivitySmallBanner());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ImageFieldNumber = 3;

	private string Image_ = "";

	public const int ActivityIdFieldNumber = 4;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivitySmallBanner> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivitySmallBannerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySmallBanner()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySmallBanner(ConfigDataActivitySmallBanner _1)
		: this()
	{
		ID_ = _1.ID_;
		Image_ = _1.Image_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySmallBanner Clone()
	{
		return new ConfigDataActivitySmallBanner(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivitySmallBanner);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivitySmallBanner _1)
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
		if (Image != _1.Image)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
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
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (Image.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Image);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ActivityId);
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
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivitySmallBanner _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Image.Length != 0)
			{
				Image = _1.Image;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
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
				Image = string.Intern(_1.ReadString());
				break;
			case 32u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
