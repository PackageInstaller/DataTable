using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAdsReplacePunctuationInfo : IMessage<ConfigDataAdsReplacePunctuationInfo>, IMessage, IEquatable<ConfigDataAdsReplacePunctuationInfo>, IDeepCloneable<ConfigDataAdsReplacePunctuationInfo>
{
	private static readonly MessageParser<ConfigDataAdsReplacePunctuationInfo> _parser = new MessageParser<ConfigDataAdsReplacePunctuationInfo>(() => new ConfigDataAdsReplacePunctuationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SrcFieldNumber = 3;

	private string Src_ = "";

	public const int DestFieldNumber = 4;

	private string Dest_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAdsReplacePunctuationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAdsReplacePunctuationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ConfigDataAdsReplacePunctuationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAdsReplacePunctuationInfo(ConfigDataAdsReplacePunctuationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Src_ = _1.Src_;
		Dest_ = _1.Dest_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAdsReplacePunctuationInfo Clone()
	{
		return new ConfigDataAdsReplacePunctuationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAdsReplacePunctuationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAdsReplacePunctuationInfo _1)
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
		if (Src != _1.Src)
		{
			return false;
		}
		if (Dest != _1.Dest)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Src.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Src);
		}
		if (Dest.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Dest);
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
	public void MergeFrom(ConfigDataAdsReplacePunctuationInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Src.Length != 0)
			{
				Src = _1.Src;
			}
			if (_1.Dest.Length != 0)
			{
				Dest = _1.Dest;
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
				Src = string.Intern(_1.ReadString());
				break;
			case 34u:
				Dest = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
