using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTreasureBoxAutoDecomposeInfo : IMessage<ConfigDataTreasureBoxAutoDecomposeInfo>, IMessage, IEquatable<ConfigDataTreasureBoxAutoDecomposeInfo>, IDeepCloneable<ConfigDataTreasureBoxAutoDecomposeInfo>
{
	private static Dictionary<int, ConfigDataItemInfo> s_allBoxs = new Dictionary<int, ConfigDataItemInfo>();

	private static readonly MessageParser<ConfigDataTreasureBoxAutoDecomposeInfo> _parser = new MessageParser<ConfigDataTreasureBoxAutoDecomposeInfo>(() => new ConfigDataTreasureBoxAutoDecomposeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTreasureBoxAutoDecomposeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTreasureBoxAutoDecomposeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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

	public static void RegistAutoBox(ConfigDataItemInfo p1)
	{
		if (p1 != null && !s_allBoxs.ContainsKey(p1.ID))
		{
			s_allBoxs.set_Item(p1.ID, p1);
		}
	}

	public static IEnumerable<ConfigDataItemInfo> GetAllBoxs()
	{
		foreach (KeyValuePair<int, ConfigDataItemInfo> s_allBox in s_allBoxs)
		{
			yield return s_allBox.Value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxAutoDecomposeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxAutoDecomposeInfo(ConfigDataTreasureBoxAutoDecomposeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxAutoDecomposeInfo Clone()
	{
		return new ConfigDataTreasureBoxAutoDecomposeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTreasureBoxAutoDecomposeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTreasureBoxAutoDecomposeInfo p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTreasureBoxAutoDecomposeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ID = p1.ReadInt32();
			}
		}
	}
}
