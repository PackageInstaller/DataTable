using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGameFunctionOpenInfo : IMessage<ConfigDataGameFunctionOpenInfo>, IMessage, IEquatable<ConfigDataGameFunctionOpenInfo>, IDeepCloneable<ConfigDataGameFunctionOpenInfo>
{
	private static readonly MessageParser<ConfigDataGameFunctionOpenInfo> _parser = new MessageParser<ConfigDataGameFunctionOpenInfo>(() => new ConfigDataGameFunctionOpenInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GameFunctionTypeFieldNumber = 3;

	private GameFunctionType GameFunctionType_;

	public const int OpenConditionFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_OpenCondition_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> OpenCondition_ = CommonFields.DefaultConditionInfos;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int MessageStrKeyFieldNumber = 6;

	private string MessageStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGameFunctionOpenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGameFunctionOpenInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GameFunctionType GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> OpenCondition => OpenCondition_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string MessageStrKey
	{
		get
		{
			return MessageStrKey_;
		}
		set
		{
			MessageStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Message => ConfigDataUtils._0024MGb(MessageStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGameFunctionOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGameFunctionOpenInfo(ConfigDataGameFunctionOpenInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GameFunctionType_ = _1.GameFunctionType_;
		OpenCondition_ = _1.OpenCondition_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		MessageStrKey_ = _1.MessageStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGameFunctionOpenInfo Clone()
	{
		return new ConfigDataGameFunctionOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGameFunctionOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGameFunctionOpenInfo _1)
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
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (!OpenCondition_.Equals(_1.OpenCondition_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (MessageStrKey != _1.MessageStrKey)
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
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		num ^= OpenCondition_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (MessageStrKey.Length != 0)
		{
			num ^= MessageStrKey.GetHashCode();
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
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)GameFunctionType);
		}
		OpenCondition_.WriteTo(_1, _repeated_OpenCondition_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
		}
		if (MessageStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(MessageStrKey);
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
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunctionType);
		}
		num += OpenCondition_.CalculateSize(_repeated_OpenCondition_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (MessageStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MessageStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGameFunctionOpenInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			GameFunctionType = _1.GameFunctionType;
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(_1.OpenCondition_);
			if (OpenCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				OpenCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			OpenCondition_.Add(_1.OpenCondition_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.MessageStrKey.Length != 0)
		{
			MessageStrKey = _1.MessageStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 24u:
				GameFunctionType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 34u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
					if (OpenCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						OpenCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				MessageStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
