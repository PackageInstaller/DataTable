using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStorySpineInfo : IMessage<ConfigDataCelebrifyStorySpineInfo>, IMessage, IEquatable<ConfigDataCelebrifyStorySpineInfo>, IDeepCloneable<ConfigDataCelebrifyStorySpineInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStorySpineInfo> _parser = new MessageParser<ConfigDataCelebrifyStorySpineInfo>(() => new ConfigDataCelebrifyStorySpineInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SpinePathFieldNumber = 3;

	private string SpinePath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStorySpineInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStorySpineInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SpinePath
	{
		get
		{
			return SpinePath_;
		}
		set
		{
			SpinePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySpineInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySpineInfo(ConfigDataCelebrifyStorySpineInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SpinePath_ = p1.SpinePath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySpineInfo Clone()
	{
		return new ConfigDataCelebrifyStorySpineInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCelebrifyStorySpineInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStorySpineInfo p1)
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
		if (SpinePath != p1.SpinePath)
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
		if (SpinePath.Length != 0)
		{
			num ^= SpinePath.GetHashCode();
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
		if (SpinePath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SpinePath);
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
		if (SpinePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SpinePath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStorySpineInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SpinePath.Length != 0)
			{
				SpinePath = p1.SpinePath;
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
				SpinePath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
