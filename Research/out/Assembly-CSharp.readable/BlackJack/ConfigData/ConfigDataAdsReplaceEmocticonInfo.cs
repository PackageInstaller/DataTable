using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAdsReplaceEmocticonInfo : IMessage<ConfigDataAdsReplaceEmocticonInfo>, IMessage, IEquatable<ConfigDataAdsReplaceEmocticonInfo>, IDeepCloneable<ConfigDataAdsReplaceEmocticonInfo>
{
	private static readonly MessageParser<ConfigDataAdsReplaceEmocticonInfo> _parser = new MessageParser<ConfigDataAdsReplaceEmocticonInfo>(() => new ConfigDataAdsReplaceEmocticonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SrcFieldNumber = 3;

	private string Src_ = "";

	public const int DestFieldNumber = 4;

	private string Dest_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAdsReplaceEmocticonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAdsReplaceEmocticonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Src
	{
		get
		{
			return Src_;
		}
		set
		{
			Src_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Dest
	{
		get
		{
			return Dest_;
		}
		set
		{
			Dest_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataAdsReplaceEmocticonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAdsReplaceEmocticonInfo(ConfigDataAdsReplaceEmocticonInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Src_ = p1.Src_;
		Dest_ = p1.Dest_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAdsReplaceEmocticonInfo Clone()
	{
		return new ConfigDataAdsReplaceEmocticonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAdsReplaceEmocticonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAdsReplaceEmocticonInfo p1)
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
		if (Src != p1.Src)
		{
			return false;
		}
		if (Dest != p1.Dest)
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
		if (Src.Length != 0)
		{
			num ^= Src.GetHashCode();
		}
		if (Dest.Length != 0)
		{
			num ^= Dest.GetHashCode();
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
		if (Src.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Src);
		}
		if (Dest.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Dest);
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
		if (Src.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Src);
		}
		if (Dest.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Dest);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAdsReplaceEmocticonInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Src.Length != 0)
			{
				Src = p1.Src;
			}
			if (p1.Dest.Length != 0)
			{
				Dest = p1.Dest;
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
				Src = string.Intern(p1.ReadString());
				break;
			case 34u:
				Dest = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
