using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTreasureBoxMaterialInfo : IMessage<ConfigDataTreasureBoxMaterialInfo>, IMessage, IEquatable<ConfigDataTreasureBoxMaterialInfo>, IDeepCloneable<ConfigDataTreasureBoxMaterialInfo>
{
	private static List<int> s_materialIds = new List<int>();

	private static readonly MessageParser<ConfigDataTreasureBoxMaterialInfo> _parser = new MessageParser<ConfigDataTreasureBoxMaterialInfo>(() => new ConfigDataTreasureBoxMaterialInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTreasureBoxMaterialInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTreasureBoxMaterialInfoReflection.Descriptor.MessageTypes.get_Item(0);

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

	public static void RegistMaterialId(int _1)
	{
		if (!s_materialIds.Contains(_1))
		{
			s_materialIds.Add(_1);
		}
	}

	public static bool IsMaterial(int _1)
	{
		return s_materialIds.Contains(_1);
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxMaterialInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxMaterialInfo(ConfigDataTreasureBoxMaterialInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxMaterialInfo Clone()
	{
		return new ConfigDataTreasureBoxMaterialInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTreasureBoxMaterialInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTreasureBoxMaterialInfo _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTreasureBoxMaterialInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ID = _1.ReadInt32();
			}
		}
	}
}
