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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string Descript => ConfigDataUtils._0024Shb(ScenarioStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScene()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScene(ConfigDataTianDiZhanJiScene p1)
		: this()
	{
		ID_ = p1.ID_;
		Prefab_ = p1.Prefab_;
		EntryPointID_ = p1.EntryPointID_;
		EndPointID_ = p1.EndPointID_;
		NameStrKey_ = p1.NameStrKey_;
		ScenarioStrKey_ = p1.ScenarioStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScene Clone()
	{
		return new ConfigDataTianDiZhanJiScene(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiZhanJiScene);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiScene p1)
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
		if (Prefab != p1.Prefab)
		{
			return false;
		}
		if (EntryPointID != p1.EntryPointID)
		{
			return false;
		}
		if (EndPointID != p1.EndPointID)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ScenarioStrKey != p1.ScenarioStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Prefab.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Prefab);
		}
		if (EntryPointID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EntryPointID);
		}
		if (EndPointID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EndPointID);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ScenarioStrKey);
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
	public void MergeFrom(ConfigDataTianDiZhanJiScene p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Prefab.Length != 0)
			{
				Prefab = p1.Prefab;
			}
			if (p1.EntryPointID != 0)
			{
				EntryPointID = p1.EntryPointID;
			}
			if (p1.EndPointID != 0)
			{
				EndPointID = p1.EndPointID;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.ScenarioStrKey.Length != 0)
			{
				ScenarioStrKey = p1.ScenarioStrKey;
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
				Prefab = string.Intern(p1.ReadString());
				break;
			case 32u:
				EntryPointID = p1.ReadInt32();
				break;
			case 40u:
				EndPointID = p1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				ScenarioStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
