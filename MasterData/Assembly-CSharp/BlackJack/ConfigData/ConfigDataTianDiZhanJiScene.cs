using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiScene : IMessage<ConfigDataTianDiZhanJiScene>, IMessage, IEquatable<ConfigDataTianDiZhanJiScene>, IDeepCloneable<ConfigDataTianDiZhanJiScene>
{
	private static readonly MessageParser<ConfigDataTianDiZhanJiScene> _parser = new MessageParser<ConfigDataTianDiZhanJiScene>(() => new ConfigDataTianDiZhanJiScene());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PrefabFieldNumber = 3;

	private string Prefab_ = "";

	public const int EntryPointIDFieldNumber = 4;

	private int EntryPointID_;

	public const int EndPointIDFieldNumber = 5;

	private int EndPointID_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int ScenarioStrKeyFieldNumber = 7;

	private string ScenarioStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiScene> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiSceneReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Prefab
	{
		get
		{
			return Prefab_;
		}
		set
		{
			Prefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EntryPointID
	{
		get
		{
			return EntryPointID_;
		}
		set
		{
			EntryPointID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndPointID
	{
		get
		{
			return EndPointID_;
		}
		set
		{
			EndPointID_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string ScenarioStrKey
	{
		get
		{
			return ScenarioStrKey_;
		}
		set
		{
			ScenarioStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Descript => ConfigDataUtils._0024kGb(ScenarioStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScene()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScene(ConfigDataTianDiZhanJiScene _1)
		: this()
	{
		ID_ = _1.ID_;
		Prefab_ = _1.Prefab_;
		EntryPointID_ = _1.EntryPointID_;
		EndPointID_ = _1.EndPointID_;
		NameStrKey_ = _1.NameStrKey_;
		ScenarioStrKey_ = _1.ScenarioStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScene Clone()
	{
		return new ConfigDataTianDiZhanJiScene(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiZhanJiScene);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiScene _1)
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
		if (Prefab != _1.Prefab)
		{
			return false;
		}
		if (EntryPointID != _1.EntryPointID)
		{
			return false;
		}
		if (EndPointID != _1.EndPointID)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (ScenarioStrKey != _1.ScenarioStrKey)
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
		if (Prefab.Length != 0)
		{
			num ^= Prefab.GetHashCode();
		}
		if (EntryPointID != 0)
		{
			num ^= EntryPointID.GetHashCode();
		}
		if (EndPointID != 0)
		{
			num ^= EndPointID.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ScenarioStrKey.Length != 0)
		{
			num ^= ScenarioStrKey.GetHashCode();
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
		if (Prefab.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Prefab);
		}
		if (EntryPointID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EntryPointID);
		}
		if (EndPointID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EndPointID);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ScenarioStrKey);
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
		if (Prefab.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Prefab);
		}
		if (EntryPointID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryPointID);
		}
		if (EndPointID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndPointID);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScenarioStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiZhanJiScene _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Prefab.Length != 0)
			{
				Prefab = _1.Prefab;
			}
			if (_1.EntryPointID != 0)
			{
				EntryPointID = _1.EntryPointID;
			}
			if (_1.EndPointID != 0)
			{
				EndPointID = _1.EndPointID;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.ScenarioStrKey.Length != 0)
			{
				ScenarioStrKey = _1.ScenarioStrKey;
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
				Prefab = string.Intern(_1.ReadString());
				break;
			case 32u:
				EntryPointID = _1.ReadInt32();
				break;
			case 40u:
				EndPointID = _1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				ScenarioStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
