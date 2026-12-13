using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOperationalActivityDescription : IMessage<ConfigDataOperationalActivityDescription>, IMessage, IEquatable<ConfigDataOperationalActivityDescription>, IDeepCloneable<ConfigDataOperationalActivityDescription>
{
	private static readonly MessageParser<ConfigDataOperationalActivityDescription> _parser = new MessageParser<ConfigDataOperationalActivityDescription>(() => new ConfigDataOperationalActivityDescription());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GuideGraphicIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_GuideGraphicIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> GuideGraphicIdList_ = CommonFields.DefaultInts;

	public const int Name1StrKeyFieldNumber = 4;

	private string Name1StrKey_ = "";

	public const int Desc1StrKeyFieldNumber = 5;

	private string Desc1StrKey_ = "";

	public const int Name2StrKeyFieldNumber = 6;

	private string Name2StrKey_ = "";

	public const int Desc2StrKeyFieldNumber = 7;

	private string Desc2StrKey_ = "";

	public const int Name3StrKeyFieldNumber = 8;

	private string Name3StrKey_ = "";

	public const int Desc3StrKeyFieldNumber = 9;

	private string Desc3StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOperationalActivityDescription> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOperationalActivityDescriptionReflection.Descriptor.MessageTypes.get_Item(0);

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

	public string Name1 => ConfigDataUtils._0024kGb(Name1StrKey);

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

	public string Desc1 => ConfigDataUtils._0024kGb(Desc1StrKey);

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

	public string Name2 => ConfigDataUtils._0024kGb(Name2StrKey);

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

	public string Desc2 => ConfigDataUtils._0024kGb(Desc2StrKey);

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

	public string Name3 => ConfigDataUtils._0024kGb(Name3StrKey);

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

	public string Desc3 => ConfigDataUtils._0024kGb(Desc3StrKey);

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityDescription()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityDescription(ConfigDataOperationalActivityDescription _1)
		: this()
	{
		ID_ = _1.ID_;
		GuideGraphicIdList_ = _1.GuideGraphicIdList_.Clone();
		Name1StrKey_ = _1.Name1StrKey_;
		Desc1StrKey_ = _1.Desc1StrKey_;
		Name2StrKey_ = _1.Name2StrKey_;
		Desc2StrKey_ = _1.Desc2StrKey_;
		Name3StrKey_ = _1.Name3StrKey_;
		Desc3StrKey_ = _1.Desc3StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityDescription Clone()
	{
		return new ConfigDataOperationalActivityDescription(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataOperationalActivityDescription);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationalActivityDescription _1)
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
		if (!GuideGraphicIdList_.Equals(_1.GuideGraphicIdList_))
		{
			return false;
		}
		if (Name1StrKey != _1.Name1StrKey)
		{
			return false;
		}
		if (Desc1StrKey != _1.Desc1StrKey)
		{
			return false;
		}
		if (Name2StrKey != _1.Name2StrKey)
		{
			return false;
		}
		if (Desc2StrKey != _1.Desc2StrKey)
		{
			return false;
		}
		if (Name3StrKey != _1.Name3StrKey)
		{
			return false;
		}
		if (Desc3StrKey != _1.Desc3StrKey)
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
		GuideGraphicIdList_.WriteTo(_1, _repeated_GuideGraphicIdList_codec);
		if (Name1StrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Name1StrKey);
		}
		if (Desc1StrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Desc1StrKey);
		}
		if (Name2StrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Name2StrKey);
		}
		if (Desc2StrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Desc2StrKey);
		}
		if (Name3StrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Name3StrKey);
		}
		if (Desc3StrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Desc3StrKey);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOperationalActivityDescription _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (GuideGraphicIdList_ == CommonFields.DefaultInts)
		{
			GuideGraphicIdList_ = CommonFields.TempInts;
			GuideGraphicIdList_.Add(_1.GuideGraphicIdList_);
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
			GuideGraphicIdList_.Add(_1.GuideGraphicIdList_);
		}
		if (_1.Name1StrKey.Length != 0)
		{
			Name1StrKey = _1.Name1StrKey;
		}
		if (_1.Desc1StrKey.Length != 0)
		{
			Desc1StrKey = _1.Desc1StrKey;
		}
		if (_1.Name2StrKey.Length != 0)
		{
			Name2StrKey = _1.Name2StrKey;
		}
		if (_1.Desc2StrKey.Length != 0)
		{
			Desc2StrKey = _1.Desc2StrKey;
		}
		if (_1.Name3StrKey.Length != 0)
		{
			Name3StrKey = _1.Name3StrKey;
		}
		if (_1.Desc3StrKey.Length != 0)
		{
			Desc3StrKey = _1.Desc3StrKey;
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
			case 26u:
				if (GuideGraphicIdList_ == CommonFields.DefaultInts)
				{
					GuideGraphicIdList_ = CommonFields.TempInts;
					GuideGraphicIdList_.AddEntriesFrom(_1, _repeated_GuideGraphicIdList_codec);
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
					GuideGraphicIdList_.AddEntriesFrom(_1, _repeated_GuideGraphicIdList_codec);
				}
				break;
			case 34u:
				Name1StrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				Desc1StrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				Name2StrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				Desc2StrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				Name3StrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				Desc3StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
