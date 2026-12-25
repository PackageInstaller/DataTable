using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStorySoundInfo : IMessage<ConfigDataCelebrifyStorySoundInfo>, IMessage, IEquatable<ConfigDataCelebrifyStorySoundInfo>, IDeepCloneable<ConfigDataCelebrifyStorySoundInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStorySoundInfo> _parser = new MessageParser<ConfigDataCelebrifyStorySoundInfo>(() => new ConfigDataCelebrifyStorySoundInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SoundPathFieldNumber = 3;

	private string SoundPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStorySoundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStorySoundInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SoundPath
	{
		get
		{
			return SoundPath_;
		}
		set
		{
			SoundPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySoundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySoundInfo(ConfigDataCelebrifyStorySoundInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SoundPath_ = p1.SoundPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySoundInfo Clone()
	{
		return new ConfigDataCelebrifyStorySoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCelebrifyStorySoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStorySoundInfo p1)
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
		if (SoundPath != p1.SoundPath)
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
		if (SoundPath.Length != 0)
		{
			num ^= SoundPath.GetHashCode();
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
		if (SoundPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SoundPath);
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
		if (SoundPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SoundPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStorySoundInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SoundPath.Length != 0)
			{
				SoundPath = p1.SoundPath;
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
				SoundPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
