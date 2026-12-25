using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataLoadingTextInfo : IMessage<ConfigDataLoadingTextInfo>, IMessage, IEquatable<ConfigDataLoadingTextInfo>, IDeepCloneable<ConfigDataLoadingTextInfo>
{
	private static readonly MessageParser<ConfigDataLoadingTextInfo> _parser = new MessageParser<ConfigDataLoadingTextInfo>(() => new ConfigDataLoadingTextInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LoadingTitleTextStrKeyFieldNumber = 3;

	private string LoadingTitleTextStrKey_ = "";

	public const int LoadingDescTextStrKeyFieldNumber = 4;

	private string LoadingDescTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataLoadingTextInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataLoadingTextInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LoadingTitleTextStrKey
	{
		get
		{
			return LoadingTitleTextStrKey_;
		}
		set
		{
			LoadingTitleTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LoadingTitleText => ConfigDataUtils._0024Shb(LoadingTitleTextStrKey);

	[DebuggerNonUserCode]
	public string LoadingDescTextStrKey
	{
		get
		{
			return LoadingDescTextStrKey_;
		}
		set
		{
			LoadingDescTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LoadingDescText => ConfigDataUtils._0024Shb(LoadingDescTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataLoadingTextInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataLoadingTextInfo(ConfigDataLoadingTextInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LoadingTitleTextStrKey_ = p1.LoadingTitleTextStrKey_;
		LoadingDescTextStrKey_ = p1.LoadingDescTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLoadingTextInfo Clone()
	{
		return new ConfigDataLoadingTextInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataLoadingTextInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLoadingTextInfo p1)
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
		if (LoadingTitleTextStrKey != p1.LoadingTitleTextStrKey)
		{
			return false;
		}
		if (LoadingDescTextStrKey != p1.LoadingDescTextStrKey)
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
		if (LoadingTitleTextStrKey.Length != 0)
		{
			num ^= LoadingTitleTextStrKey.GetHashCode();
		}
		if (LoadingDescTextStrKey.Length != 0)
		{
			num ^= LoadingDescTextStrKey.GetHashCode();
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
		if (LoadingTitleTextStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(LoadingTitleTextStrKey);
		}
		if (LoadingDescTextStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(LoadingDescTextStrKey);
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
		if (LoadingTitleTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoadingTitleTextStrKey);
		}
		if (LoadingDescTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoadingDescTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataLoadingTextInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.LoadingTitleTextStrKey.Length != 0)
			{
				LoadingTitleTextStrKey = p1.LoadingTitleTextStrKey;
			}
			if (p1.LoadingDescTextStrKey.Length != 0)
			{
				LoadingDescTextStrKey = p1.LoadingDescTextStrKey;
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
				LoadingTitleTextStrKey = string.Intern(p1.ReadString());
				break;
			case 34u:
				LoadingDescTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
