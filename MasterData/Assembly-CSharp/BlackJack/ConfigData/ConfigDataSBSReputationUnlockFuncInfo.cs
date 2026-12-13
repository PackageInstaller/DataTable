using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSReputationUnlockFuncInfo : IMessage<ConfigDataSBSReputationUnlockFuncInfo>, IMessage, IEquatable<ConfigDataSBSReputationUnlockFuncInfo>, IDeepCloneable<ConfigDataSBSReputationUnlockFuncInfo>
{
	private static readonly MessageParser<ConfigDataSBSReputationUnlockFuncInfo> _parser = new MessageParser<ConfigDataSBSReputationUnlockFuncInfo>(() => new ConfigDataSBSReputationUnlockFuncInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockDescStrKeyFieldNumber = 3;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSReputationUnlockFuncInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSReputationUnlockFuncInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024kGb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSBSReputationUnlockFuncInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSReputationUnlockFuncInfo(ConfigDataSBSReputationUnlockFuncInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSReputationUnlockFuncInfo Clone()
	{
		return new ConfigDataSBSReputationUnlockFuncInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSReputationUnlockFuncInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSReputationUnlockFuncInfo _1)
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
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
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
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(UnlockDescStrKey);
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
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSReputationUnlockFuncInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = _1.UnlockDescStrKey;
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
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
