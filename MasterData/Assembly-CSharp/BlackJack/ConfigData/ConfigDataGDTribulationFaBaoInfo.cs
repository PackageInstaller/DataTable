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

	public string ModuleName => ConfigDataUtils._0024Shb(ModuleNameStrKey);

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

	public string ModuleDesc => ConfigDataUtils._0024Shb(ModuleDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoInfo(ConfigDataGDTribulationFaBaoInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PreFaBaoID_ = p1.PreFaBaoID_;
		StudyNeedPoints_ = p1.StudyNeedPoints_;
		BufIds_ = p1.BufIds_.Clone();
		Icon_ = p1.Icon_;
		ModuleNameStrKey_ = p1.ModuleNameStrKey_;
		ModuleDescStrKey_ = p1.ModuleDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoInfo Clone()
	{
		return new ConfigDataGDTribulationFaBaoInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationFaBaoInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationFaBaoInfo p1)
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
		if (PreFaBaoID != p1.PreFaBaoID)
		{
			return false;
		}
		if (StudyNeedPoints != p1.StudyNeedPoints)
		{
			return false;
		}
		if (!BufIds_.Equals(p1.BufIds_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (ModuleNameStrKey != p1.ModuleNameStrKey)
		{
			return false;
		}
		if (ModuleDescStrKey != p1.ModuleDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PreFaBaoID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PreFaBaoID);
		}
		if (StudyNeedPoints != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StudyNeedPoints);
		}
		BufIds_.WriteTo(p1, _repeated_BufIds_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (ModuleNameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ModuleNameStrKey);
		}
		if (ModuleDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ModuleDescStrKey);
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
	public void MergeFrom(ConfigDataGDTribulationFaBaoInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PreFaBaoID != 0)
		{
			PreFaBaoID = p1.PreFaBaoID;
		}
		if (p1.StudyNeedPoints != 0)
		{
			StudyNeedPoints = p1.StudyNeedPoints;
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(p1.BufIds_);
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
			BufIds_.Add(p1.BufIds_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.ModuleNameStrKey.Length != 0)
		{
			ModuleNameStrKey = p1.ModuleNameStrKey;
		}
		if (p1.ModuleDescStrKey.Length != 0)
		{
			ModuleDescStrKey = p1.ModuleDescStrKey;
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
				PreFaBaoID = p1.ReadInt32();
				break;
			case 32u:
				StudyNeedPoints = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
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
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
				}
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 58u:
				ModuleNameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				ModuleDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
