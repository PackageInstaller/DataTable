using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPrefabStateInfo : IMessage<ConfigDataPrefabStateInfo>, IMessage, IEquatable<ConfigDataPrefabStateInfo>, IDeepCloneable<ConfigDataPrefabStateInfo>
{
	private static readonly MessageParser<ConfigDataPrefabStateInfo> _parser = new MessageParser<ConfigDataPrefabStateInfo>(() => new ConfigDataPrefabStateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PrefabFieldNumber = 3;

	private string Prefab_ = "";

	public const int StateFieldNumber = 4;

	private string State_ = "";

	public const int IsLoopFieldNumber = 5;

	private bool IsLoop_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPrefabStateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPrefabStateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string State
	{
		get
		{
			return State_;
		}
		set
		{
			State_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsLoop
	{
		get
		{
			return IsLoop_;
		}
		set
		{
			IsLoop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPrefabStateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPrefabStateInfo(ConfigDataPrefabStateInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Prefab_ = p1.Prefab_;
		State_ = p1.State_;
		IsLoop_ = p1.IsLoop_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrefabStateInfo Clone()
	{
		return new ConfigDataPrefabStateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPrefabStateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrefabStateInfo p1)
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
		if (State != p1.State)
		{
			return false;
		}
		if (IsLoop != p1.IsLoop)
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
		if (State.Length != 0)
		{
			num ^= State.GetHashCode();
		}
		if (IsLoop)
		{
			num ^= IsLoop.GetHashCode();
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
		if (State.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(State);
		}
		if (IsLoop)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsLoop);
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
		if (State.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(State);
		}
		if (IsLoop)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPrefabStateInfo p1)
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
			if (p1.State.Length != 0)
			{
				State = p1.State;
			}
			if (p1.IsLoop)
			{
				IsLoop = p1.IsLoop;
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
			case 34u:
				State = string.Intern(p1.ReadString());
				break;
			case 40u:
				IsLoop = p1.ReadBool();
				break;
			}
		}
	}
}
