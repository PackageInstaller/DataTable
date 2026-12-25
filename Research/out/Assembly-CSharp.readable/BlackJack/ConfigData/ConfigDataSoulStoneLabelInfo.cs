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
	public ConfigDataSoulStoneLabelInfo(ConfigDataSoulStoneLabelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NormalImg_ = p1.NormalImg_;
		GrayImg_ = p1.GrayImg_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneLabelInfo Clone()
	{
		return new ConfigDataSoulStoneLabelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulStoneLabelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulStoneLabelInfo p1)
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
		if (NormalImg != p1.NormalImg)
		{
			return false;
		}
		if (GrayImg != p1.GrayImg)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (NormalImg.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(NormalImg);
		}
		if (GrayImg.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(GrayImg);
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
	public void MergeFrom(ConfigDataSoulStoneLabelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NormalImg.Length != 0)
			{
				NormalImg = p1.NormalImg;
			}
			if (p1.GrayImg.Length != 0)
			{
				GrayImg = p1.GrayImg;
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
				NormalImg = string.Intern(p1.ReadString());
				break;
			case 34u:
				GrayImg = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
