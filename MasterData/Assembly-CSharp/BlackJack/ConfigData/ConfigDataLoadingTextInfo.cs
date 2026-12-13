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

	public string LoadingTitleText => ConfigDataUtils._0024MGb(LoadingTitleTextStrKey);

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

	public string LoadingDescText => ConfigDataUtils._0024MGb(LoadingDescTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataLoadingTextInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataLoadingTextInfo(ConfigDataLoadingTextInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LoadingTitleTextStrKey_ = _1.LoadingTitleTextStrKey_;
		LoadingDescTextStrKey_ = _1.LoadingDescTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLoadingTextInfo Clone()
	{
		return new ConfigDataLoadingTextInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataLoadingTextInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLoadingTextInfo _1)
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
		if (LoadingTitleTextStrKey != _1.LoadingTitleTextStrKey)
		{
			return false;
		}
		if (LoadingDescTextStrKey != _1.LoadingDescTextStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LoadingTitleTextStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(LoadingTitleTextStrKey);
		}
		if (LoadingDescTextStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(LoadingDescTextStrKey);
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
	public void MergeFrom(ConfigDataLoadingTextInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.LoadingTitleTextStrKey.Length != 0)
			{
				LoadingTitleTextStrKey = _1.LoadingTitleTextStrKey;
			}
			if (_1.LoadingDescTextStrKey.Length != 0)
			{
				LoadingDescTextStrKey = _1.LoadingDescTextStrKey;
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
				LoadingTitleTextStrKey = string.Intern(_1.ReadString());
				break;
			case 34u:
				LoadingDescTextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
