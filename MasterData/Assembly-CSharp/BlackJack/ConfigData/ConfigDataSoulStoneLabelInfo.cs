using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulStoneLabelInfo : IMessage<ConfigDataSoulStoneLabelInfo>, IMessage, IEquatable<ConfigDataSoulStoneLabelInfo>, IDeepCloneable<ConfigDataSoulStoneLabelInfo>
{
	private static readonly MessageParser<ConfigDataSoulStoneLabelInfo> _parser = new MessageParser<ConfigDataSoulStoneLabelInfo>(() => new ConfigDataSoulStoneLabelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalImgFieldNumber = 3;

	private string NormalImg_ = "";

	public const int GrayImgFieldNumber = 4;

	private string GrayImg_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulStoneLabelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulStoneLabelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NormalImg
	{
		get
		{
			return NormalImg_;
		}
		set
		{
			NormalImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GrayImg
	{
		get
		{
			return GrayImg_;
		}
		set
		{
			GrayImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneLabelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneLabelInfo(ConfigDataSoulStoneLabelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NormalImg_ = _1.NormalImg_;
		GrayImg_ = _1.GrayImg_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneLabelInfo Clone()
	{
		return new ConfigDataSoulStoneLabelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulStoneLabelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulStoneLabelInfo _1)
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
		if (NormalImg != _1.NormalImg)
		{
			return false;
		}
		if (GrayImg != _1.GrayImg)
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
		if (NormalImg.Length != 0)
		{
			num ^= NormalImg.GetHashCode();
		}
		if (GrayImg.Length != 0)
		{
			num ^= GrayImg.GetHashCode();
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
		if (NormalImg.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(NormalImg);
		}
		if (GrayImg.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(GrayImg);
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
		if (NormalImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NormalImg);
		}
		if (GrayImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GrayImg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulStoneLabelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NormalImg.Length != 0)
			{
				NormalImg = _1.NormalImg;
			}
			if (_1.GrayImg.Length != 0)
			{
				GrayImg = _1.GrayImg;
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
				NormalImg = string.Intern(_1.ReadString());
				break;
			case 34u:
				GrayImg = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
