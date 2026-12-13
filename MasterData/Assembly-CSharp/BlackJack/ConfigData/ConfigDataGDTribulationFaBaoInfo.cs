using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationFaBaoInfo : IMessage<ConfigDataGDTribulationFaBaoInfo>, IMessage, IEquatable<ConfigDataGDTribulationFaBaoInfo>, IDeepCloneable<ConfigDataGDTribulationFaBaoInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationFaBaoInfo> _parser = new MessageParser<ConfigDataGDTribulationFaBaoInfo>(() => new ConfigDataGDTribulationFaBaoInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreFaBaoIDFieldNumber = 3;

	private int PreFaBaoID_;

	public const int StudyNeedPointsFieldNumber = 4;

	private int StudyNeedPoints_;

	public const int BufIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> BufIds_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int ModuleNameStrKeyFieldNumber = 7;

	private string ModuleNameStrKey_ = "";

	public const int ModuleDescStrKeyFieldNumber = 8;

	private string ModuleDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationFaBaoInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationFaBaoInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PreFaBaoID
	{
		get
		{
			return PreFaBaoID_;
		}
		set
		{
			PreFaBaoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StudyNeedPoints
	{
		get
		{
			return StudyNeedPoints_;
		}
		set
		{
			StudyNeedPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ModuleNameStrKey
	{
		get
		{
			return ModuleNameStrKey_;
		}
		set
		{
			ModuleNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ModuleName => ConfigDataUtils._0024MGb(ModuleNameStrKey);

	[DebuggerNonUserCode]
	public string ModuleDescStrKey
	{
		get
		{
			return ModuleDescStrKey_;
		}
		set
		{
			ModuleDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ModuleDesc => ConfigDataUtils._0024MGb(ModuleDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoInfo(ConfigDataGDTribulationFaBaoInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PreFaBaoID_ = _1.PreFaBaoID_;
		StudyNeedPoints_ = _1.StudyNeedPoints_;
		BufIds_ = _1.BufIds_.Clone();
		Icon_ = _1.Icon_;
		ModuleNameStrKey_ = _1.ModuleNameStrKey_;
		ModuleDescStrKey_ = _1.ModuleDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoInfo Clone()
	{
		return new ConfigDataGDTribulationFaBaoInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationFaBaoInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationFaBaoInfo _1)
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
		if (PreFaBaoID != _1.PreFaBaoID)
		{
			return false;
		}
		if (StudyNeedPoints != _1.StudyNeedPoints)
		{
			return false;
		}
		if (!BufIds_.Equals(_1.BufIds_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (ModuleNameStrKey != _1.ModuleNameStrKey)
		{
			return false;
		}
		if (ModuleDescStrKey != _1.ModuleDescStrKey)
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
		if (PreFaBaoID != 0)
		{
			num ^= PreFaBaoID.GetHashCode();
		}
		if (StudyNeedPoints != 0)
		{
			num ^= StudyNeedPoints.GetHashCode();
		}
		num ^= BufIds_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (ModuleNameStrKey.Length != 0)
		{
			num ^= ModuleNameStrKey.GetHashCode();
		}
		if (ModuleDescStrKey.Length != 0)
		{
			num ^= ModuleDescStrKey.GetHashCode();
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
		if (PreFaBaoID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PreFaBaoID);
		}
		if (StudyNeedPoints != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StudyNeedPoints);
		}
		BufIds_.WriteTo(_1, _repeated_BufIds_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (ModuleNameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ModuleNameStrKey);
		}
		if (ModuleDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ModuleDescStrKey);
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
		if (PreFaBaoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreFaBaoID);
		}
		if (StudyNeedPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StudyNeedPoints);
		}
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (ModuleNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModuleNameStrKey);
		}
		if (ModuleDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModuleDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationFaBaoInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PreFaBaoID != 0)
		{
			PreFaBaoID = _1.PreFaBaoID;
		}
		if (_1.StudyNeedPoints != 0)
		{
			StudyNeedPoints = _1.StudyNeedPoints;
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(_1.BufIds_);
			if (BufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds_.Add(_1.BufIds_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.ModuleNameStrKey.Length != 0)
		{
			ModuleNameStrKey = _1.ModuleNameStrKey;
		}
		if (_1.ModuleDescStrKey.Length != 0)
		{
			ModuleDescStrKey = _1.ModuleDescStrKey;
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
				PreFaBaoID = _1.ReadInt32();
				break;
			case 32u:
				StudyNeedPoints = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
					if (BufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
				}
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				ModuleNameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				ModuleDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
