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
	public ConfigDataPrefabStateInfo(ConfigDataPrefabStateInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Prefab_ = _1.Prefab_;
		State_ = _1.State_;
		IsLoop_ = _1.IsLoop_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrefabStateInfo Clone()
	{
		return new ConfigDataPrefabStateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPrefabStateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrefabStateInfo _1)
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
		if (State != _1.State)
		{
			return false;
		}
		if (IsLoop != _1.IsLoop)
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
		if (State.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(State);
		}
		if (IsLoop)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsLoop);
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
	public void MergeFrom(ConfigDataPrefabStateInfo _1)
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
			if (_1.State.Length != 0)
			{
				State = _1.State;
			}
			if (_1.IsLoop)
			{
				IsLoop = _1.IsLoop;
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
			case 34u:
				State = string.Intern(_1.ReadString());
				break;
			case 40u:
				IsLoop = _1.ReadBool();
				break;
			}
		}
	}
}
