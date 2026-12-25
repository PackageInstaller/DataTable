using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExplainDescription : IMessage<ConfigDataExplainDescription>, IMessage, IEquatable<ConfigDataExplainDescription>, IDeepCloneable<ConfigDataExplainDescription>
{
	private static readonly MessageParser<ConfigDataExplainDescription> _parser = new MessageParser<ConfigDataExplainDescription>(() => new ConfigDataExplainDescription());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GameFunctionTypeFieldNumber = 3;

	private GameFunctionType GameFunctionType_;

	public const int GuideGraphicIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_GuideGraphicIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> GuideGraphicIdList_ = CommonFields.DefaultInts;

	public const int Name1StrKeyFieldNumber = 5;

	private string Name1StrKey_ = "";

	public const int Desc1StrKeyFieldNumber = 6;

	private string Desc1StrKey_ = "";

	public const int Name2StrKeyFieldNumber = 7;

	private string Name2StrKey_ = "";

	public const int Desc2StrKeyFieldNumber = 8;

	private string Desc2StrKey_ = "";

	public const int Name3StrKeyFieldNumber = 9;

	private string Name3StrKey_ = "";

	public const int Desc3StrKeyFieldNumber = 10;

	private string Desc3StrKey_ = "";

	public const int Name4StrKeyFieldNumber = 11;

	private string Name4StrKey_ = "";

	public const int Desc4StrKeyFieldNumber = 12;

	private string Desc4StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExplainDescription> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExplainDescriptionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> GuideGraphicIdList => GuideGraphicIdList_;

	[DebuggerNonUserCode]
	public string Name1StrKey
	{
		get
		{
			return Name1StrKey_;
		}
		set
		{
			Name1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name1 => ConfigDataUtils._0024Shb(Name1StrKey);

	[DebuggerNonUserCode]
	public string Desc1StrKey
	{
		get
		{
			return Desc1StrKey_;
		}
		set
		{
			Desc1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc1 => ConfigDataUtils._0024Shb(Desc1StrKey);

	[DebuggerNonUserCode]
	public string Name2StrKey
	{
		get
		{
			return Name2StrKey_;
		}
		set
		{
			Name2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name2 => ConfigDataUtils._0024Shb(Name2StrKey);

	[DebuggerNonUserCode]
	public string Desc2StrKey
	{
		get
		{
			return Desc2StrKey_;
		}
		set
		{
			Desc2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc2 => ConfigDataUtils._0024Shb(Desc2StrKey);

	[DebuggerNonUserCode]
	public string Name3StrKey
	{
		get
		{
			return Name3StrKey_;
		}
		set
		{
			Name3StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name3 => ConfigDataUtils._0024Shb(Name3StrKey);

	[DebuggerNonUserCode]
	public string Desc3StrKey
	{
		get
		{
			return Desc3StrKey_;
		}
		set
		{
			Desc3StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc3 => ConfigDataUtils._0024Shb(Desc3StrKey);

	[DebuggerNonUserCode]
	public string Name4StrKey
	{
		get
		{
			return Name4StrKey_;
		}
		set
		{
			Name4StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name4 => ConfigDataUtils._0024Shb(Name4StrKey);

	[DebuggerNonUserCode]
	public string Desc4StrKey
	{
		get
		{
			return Desc4StrKey_;
		}
		set
		{
			Desc4StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc4 => ConfigDataUtils._0024Shb(Desc4StrKey);

	[DebuggerNonUserCode]
	public ConfigDataExplainDescription()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExplainDescription(ConfigDataExplainDescription p1)
		: this()
	{
		ID_ = p1.ID_;
		GameFunctionType_ = p1.GameFunctionType_;
		GuideGraphicIdList_ = p1.GuideGraphicIdList_.Clone();
		Name1StrKey_ = p1.Name1StrKey_;
		Desc1StrKey_ = p1.Desc1StrKey_;
		Name2StrKey_ = p1.Name2StrKey_;
		Desc2StrKey_ = p1.Desc2StrKey_;
		Name3StrKey_ = p1.Name3StrKey_;
		Desc3StrKey_ = p1.Desc3StrKey_;
		Name4StrKey_ = p1.Name4StrKey_;
		Desc4StrKey_ = p1.Desc4StrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExplainDescription Clone()
	{
		return new ConfigDataExplainDescription(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataExplainDescription);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExplainDescription p1)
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
		if (!GuideGraphicIdList_.Equals(p1.GuideGraphicIdList_))
		{
			return false;
		}
		if (Name1StrKey != p1.Name1StrKey)
		{
			return false;
		}
		if (Desc1StrKey != p1.Desc1StrKey)
		{
			return false;
		}
		if (Name2StrKey != p1.Name2StrKey)
		{
			return false;
		}
		if (Desc2StrKey != p1.Desc2StrKey)
		{
			return false;
		}
		if (Name3StrKey != p1.Name3StrKey)
		{
			return false;
		}
		if (Desc3StrKey != p1.Desc3StrKey)
		{
			return false;
		}
		if (Name4StrKey != p1.Name4StrKey)
		{
			return false;
		}
		if (Desc4StrKey != p1.Desc4StrKey)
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
		num ^= GuideGraphicIdList_.GetHashCode();
		if (Name1StrKey.Length != 0)
		{
			num ^= Name1StrKey.GetHashCode();
		}
		if (Desc1StrKey.Length != 0)
		{
			num ^= Desc1StrKey.GetHashCode();
		}
		if (Name2StrKey.Length != 0)
		{
			num ^= Name2StrKey.GetHashCode();
		}
		if (Desc2StrKey.Length != 0)
		{
			num ^= Desc2StrKey.GetHashCode();
		}
		if (Name3StrKey.Length != 0)
		{
			num ^= Name3StrKey.GetHashCode();
		}
		if (Desc3StrKey.Length != 0)
		{
			num ^= Desc3StrKey.GetHashCode();
		}
		if (Name4StrKey.Length != 0)
		{
			num ^= Name4StrKey.GetHashCode();
		}
		if (Desc4StrKey.Length != 0)
		{
			num ^= Desc4StrKey.GetHashCode();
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
		GuideGraphicIdList_.WriteTo(p1, _repeated_GuideGraphicIdList_codec);
		if (Name1StrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Name1StrKey);
		}
		if (Desc1StrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Desc1StrKey);
		}
		if (Name2StrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Name2StrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Desc2StrKey);
		}
		if (Name3StrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Name3StrKey);
		}
		if (Desc3StrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Desc3StrKey);
		}
		if (Name4StrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(Name4StrKey);
		}
		if (Desc4StrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(Desc4StrKey);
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
		num += GuideGraphicIdList_.CalculateSize(_repeated_GuideGraphicIdList_codec);
		if (Name1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name1StrKey);
		}
		if (Desc1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc1StrKey);
		}
		if (Name2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name2StrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc2StrKey);
		}
		if (Name3StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name3StrKey);
		}
		if (Desc3StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc3StrKey);
		}
		if (Name4StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name4StrKey);
		}
		if (Desc4StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc4StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExplainDescription p1)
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
		if (GuideGraphicIdList_ == CommonFields.DefaultInts)
		{
			GuideGraphicIdList_ = CommonFields.TempInts;
			GuideGraphicIdList_.Add(p1.GuideGraphicIdList_);
			if (GuideGraphicIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GuideGraphicIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GuideGraphicIdList_.Add(p1.GuideGraphicIdList_);
		}
		if (p1.Name1StrKey.Length != 0)
		{
			Name1StrKey = p1.Name1StrKey;
		}
		if (p1.Desc1StrKey.Length != 0)
		{
			Desc1StrKey = p1.Desc1StrKey;
		}
		if (p1.Name2StrKey.Length != 0)
		{
			Name2StrKey = p1.Name2StrKey;
		}
		if (p1.Desc2StrKey.Length != 0)
		{
			Desc2StrKey = p1.Desc2StrKey;
		}
		if (p1.Name3StrKey.Length != 0)
		{
			Name3StrKey = p1.Name3StrKey;
		}
		if (p1.Desc3StrKey.Length != 0)
		{
			Desc3StrKey = p1.Desc3StrKey;
		}
		if (p1.Name4StrKey.Length != 0)
		{
			Name4StrKey = p1.Name4StrKey;
		}
		if (p1.Desc4StrKey.Length != 0)
		{
			Desc4StrKey = p1.Desc4StrKey;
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
			case 32u:
			case 34u:
				if (GuideGraphicIdList_ == CommonFields.DefaultInts)
				{
					GuideGraphicIdList_ = CommonFields.TempInts;
					GuideGraphicIdList_.AddEntriesFrom(p1, _repeated_GuideGraphicIdList_codec);
					if (GuideGraphicIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GuideGraphicIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GuideGraphicIdList_.AddEntriesFrom(p1, _repeated_GuideGraphicIdList_codec);
				}
				break;
			case 42u:
				Name1StrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				Desc1StrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				Name2StrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				Desc2StrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				Name3StrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				Desc3StrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				Name4StrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				Desc4StrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
