using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampSkinInfo : IMessage<ConfigDataCampSkinInfo>, IMessage, IEquatable<ConfigDataCampSkinInfo>, IDeepCloneable<ConfigDataCampSkinInfo>
{
	private static readonly MessageParser<ConfigDataCampSkinInfo> _parser = new MessageParser<ConfigDataCampSkinInfo>(() => new ConfigDataCampSkinInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int ReplaceIDFieldNumber = 4;

	private int ReplaceID_;

	public const int SceneFieldNumber = 5;

	private string Scene_ = "";

	public const int BgmFieldNumber = 6;

	private string Bgm_ = "";

	public const int PriorityFieldNumber = 7;

	private int Priority_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampSkinInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampSkinInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ReplaceID
	{
		get
		{
			return ReplaceID_;
		}
		set
		{
			ReplaceID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Scene
	{
		get
		{
			return Scene_;
		}
		set
		{
			Scene_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Bgm
	{
		get
		{
			return Bgm_;
		}
		set
		{
			Bgm_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCampSkinInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampSkinInfo(ConfigDataCampSkinInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		ReplaceID_ = _1.ReplaceID_;
		Scene_ = _1.Scene_;
		Bgm_ = _1.Bgm_;
		Priority_ = _1.Priority_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampSkinInfo Clone()
	{
		return new ConfigDataCampSkinInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCampSkinInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampSkinInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (ReplaceID != _1.ReplaceID)
		{
			return false;
		}
		if (Scene != _1.Scene)
		{
			return false;
		}
		if (Bgm != _1.Bgm)
		{
			return false;
		}
		if (Priority != _1.Priority)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (ReplaceID != 0)
		{
			num ^= ReplaceID.GetHashCode();
		}
		if (Scene.Length != 0)
		{
			num ^= Scene.GetHashCode();
		}
		if (Bgm.Length != 0)
		{
			num ^= Bgm.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (ReplaceID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ReplaceID);
		}
		if (Scene.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Scene);
		}
		if (Bgm.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Bgm);
		}
		if (Priority != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Priority);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (ReplaceID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceID);
		}
		if (Scene.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Scene);
		}
		if (Bgm.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Bgm);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampSkinInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.ReplaceID != 0)
			{
				ReplaceID = _1.ReplaceID;
			}
			if (_1.Scene.Length != 0)
			{
				Scene = _1.Scene;
			}
			if (_1.Bgm.Length != 0)
			{
				Bgm = _1.Bgm;
			}
			if (_1.Priority != 0)
			{
				Priority = _1.Priority;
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
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				ReplaceID = _1.ReadInt32();
				break;
			case 42u:
				Scene = string.Intern(_1.ReadString());
				break;
			case 50u:
				Bgm = string.Intern(_1.ReadString());
				break;
			case 56u:
				Priority = _1.ReadInt32();
				break;
			}
		}
	}
}
