using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaBattleSectionInfoEx : IMessage<ConfigDataUnrealSeaBattleSectionInfoEx>, IMessage, IEquatable<ConfigDataUnrealSeaBattleSectionInfoEx>, IDeepCloneable<ConfigDataUnrealSeaBattleSectionInfoEx>
{
	private static readonly MessageParser<ConfigDataUnrealSeaBattleSectionInfoEx> _parser = new MessageParser<ConfigDataUnrealSeaBattleSectionInfoEx>(() => new ConfigDataUnrealSeaBattleSectionInfoEx());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescFieldNumber = 3;

	private string Desc_ = "";

	public const int ShowFieldNumber = 4;

	private string Show_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaBattleSectionInfoEx> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaBattleSectionInfoExReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ConfigDataUnrealSeaBattleSectionInfoEx()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaBattleSectionInfoEx(ConfigDataUnrealSeaBattleSectionInfoEx _1)
		: this()
	{
		ID_ = _1.ID_;
		Desc_ = _1.Desc_;
		Show_ = _1.Show_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaBattleSectionInfoEx Clone()
	{
		return new ConfigDataUnrealSeaBattleSectionInfoEx(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaBattleSectionInfoEx);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaBattleSectionInfoEx _1)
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
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Desc);
		}
		if (Show.Length != 0)
		{
			_1.WriteRawTag(34);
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
	public void MergeFrom(ConfigDataUnrealSeaBattleSectionInfoEx _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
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
				Desc = string.Intern(_1.ReadString());
				break;
			case 34u:
				Show = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
