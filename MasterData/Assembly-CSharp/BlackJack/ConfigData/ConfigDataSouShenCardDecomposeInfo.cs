using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCardDecomposeInfo : IMessage<ConfigDataSouShenCardDecomposeInfo>, IMessage, IEquatable<ConfigDataSouShenCardDecomposeInfo>, IDeepCloneable<ConfigDataSouShenCardDecomposeInfo>
{
	private static readonly MessageParser<ConfigDataSouShenCardDecomposeInfo> _parser = new MessageParser<ConfigDataSouShenCardDecomposeInfo>(() => new ConfigDataSouShenCardDecomposeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RarityFieldNumber = 3;

	private Rarity Rarity_;

	public const int YaoChenNumFieldNumber = 4;

	private int YaoChenNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCardDecomposeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCardDecomposeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int YaoChenNum
	{
		get
		{
			return YaoChenNum_;
		}
		set
		{
			YaoChenNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardDecomposeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardDecomposeInfo(ConfigDataSouShenCardDecomposeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Rarity_ = p1.Rarity_;
		YaoChenNum_ = p1.YaoChenNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardDecomposeInfo Clone()
	{
		return new ConfigDataSouShenCardDecomposeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenCardDecomposeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardDecomposeInfo p1)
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
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (YaoChenNum != p1.YaoChenNum)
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
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (YaoChenNum != 0)
		{
			num ^= YaoChenNum.GetHashCode();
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
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Rarity);
		}
		if (YaoChenNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(YaoChenNum);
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
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (YaoChenNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YaoChenNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenCardDecomposeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Rarity != Rarity.Rarity_None)
			{
				Rarity = p1.Rarity;
			}
			if (p1.YaoChenNum != 0)
			{
				YaoChenNum = p1.YaoChenNum;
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
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 32u:
				YaoChenNum = p1.ReadInt32();
				break;
			}
		}
	}
}
