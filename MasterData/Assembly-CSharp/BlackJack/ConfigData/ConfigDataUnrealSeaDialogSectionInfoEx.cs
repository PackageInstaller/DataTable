using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaDialogSectionInfoEx : IMessage<ConfigDataUnrealSeaDialogSectionInfoEx>, IMessage, IEquatable<ConfigDataUnrealSeaDialogSectionInfoEx>, IDeepCloneable<ConfigDataUnrealSeaDialogSectionInfoEx>
{
	private static readonly MessageParser<ConfigDataUnrealSeaDialogSectionInfoEx> _parser = new MessageParser<ConfigDataUnrealSeaDialogSectionInfoEx>(() => new ConfigDataUnrealSeaDialogSectionInfoEx());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int DescFieldNumber = 4;

	private string Desc_ = "";

	public const int ShowFieldNumber = 5;

	private string Show_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaDialogSectionInfoEx> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaDialogSectionInfoExReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Show
	{
		get
		{
			return Show_;
		}
		set
		{
			Show_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaDialogSectionInfoEx()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaDialogSectionInfoEx(ConfigDataUnrealSeaDialogSectionInfoEx _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Desc_ = _1.Desc_;
		Show_ = _1.Show_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaDialogSectionInfoEx Clone()
	{
		return new ConfigDataUnrealSeaDialogSectionInfoEx(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaDialogSectionInfoEx);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaDialogSectionInfoEx _1)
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
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (Show != _1.Show)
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
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (Show.Length != 0)
		{
			num ^= Show.GetHashCode();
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
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Desc);
		}
		if (Show.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Show);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (Show.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Show);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaDialogSectionInfoEx _1)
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
			if (_1.Desc.Length != 0)
			{
				Desc = _1.Desc;
			}
			if (_1.Show.Length != 0)
			{
				Show = _1.Show;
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
			case 34u:
				Desc = string.Intern(_1.ReadString());
				break;
			case 42u:
				Show = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
