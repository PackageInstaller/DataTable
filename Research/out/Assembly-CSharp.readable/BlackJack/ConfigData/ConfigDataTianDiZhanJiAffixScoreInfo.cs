using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiAffixScoreInfo : IMessage<ConfigDataTianDiZhanJiAffixScoreInfo>, IMessage, IEquatable<ConfigDataTianDiZhanJiAffixScoreInfo>, IDeepCloneable<ConfigDataTianDiZhanJiAffixScoreInfo>
{
	private static readonly MessageParser<ConfigDataTianDiZhanJiAffixScoreInfo> _parser = new MessageParser<ConfigDataTianDiZhanJiAffixScoreInfo>(() => new ConfigDataTianDiZhanJiAffixScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ScoreMultiFieldNumber = 3;

	private int ScoreMulti_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiAffixScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiAffixScoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ScoreMulti
	{
		get
		{
			return ScoreMulti_;
		}
		set
		{
			ScoreMulti_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiAffixScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiAffixScoreInfo(ConfigDataTianDiZhanJiAffixScoreInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ScoreMulti_ = p1.ScoreMulti_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiAffixScoreInfo Clone()
	{
		return new ConfigDataTianDiZhanJiAffixScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiZhanJiAffixScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiAffixScoreInfo p1)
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
		if (ScoreMulti != p1.ScoreMulti)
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
		if (ScoreMulti != 0)
		{
			num ^= ScoreMulti.GetHashCode();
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
		if (ScoreMulti != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ScoreMulti);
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
		if (ScoreMulti != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreMulti);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiZhanJiAffixScoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ScoreMulti != 0)
			{
				ScoreMulti = p1.ScoreMulti;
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
				ScoreMulti = p1.ReadInt32();
				break;
			}
		}
	}
}
