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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string Message => ConfigDataUtils._0024Shb(MessageStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGameFunctionOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGameFunctionOpenInfo(ConfigDataGameFunctionOpenInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GameFunctionType_ = p1.GameFunctionType_;
		OpenCondition_ = p1.OpenCondition_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		MessageStrKey_ = p1.MessageStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGameFunctionOpenInfo Clone()
	{
		return new ConfigDataGameFunctionOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGameFunctionOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGameFunctionOpenInfo p1)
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
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		if (!OpenCondition_.Equals(p1.OpenCondition_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (MessageStrKey != p1.MessageStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)GameFunctionType);
		}
		OpenCondition_.WriteTo(p1, _repeated_OpenCondition_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
		}
		if (MessageStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(MessageStrKey);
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
	public void MergeFrom(ConfigDataGameFunctionOpenInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			GameFunctionType = p1.GameFunctionType;
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(p1.OpenCondition_);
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
			OpenCondition_.Add(p1.OpenCondition_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.MessageStrKey.Length != 0)
		{
			MessageStrKey = p1.MessageStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 24u:
				GameFunctionType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 34u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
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
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				MessageStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
