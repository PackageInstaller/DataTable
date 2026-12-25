using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftUnrealSeaChapterInfo : IMessage<ConfigDataRiftUnrealSeaChapterInfo>, IMessage, IEquatable<ConfigDataRiftUnrealSeaChapterInfo>, IDeepCloneable<ConfigDataRiftUnrealSeaChapterInfo>
{
	private static readonly MessageParser<ConfigDataRiftUnrealSeaChapterInfo> _parser = new MessageParser<ConfigDataRiftUnrealSeaChapterInfo>(() => new ConfigDataRiftUnrealSeaChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int ImageFieldNumber = 4;

	private string Image_ = "";

	public const int ImageBeforeFieldNumber = 5;

	private string ImageBefore_ = "";

	public const int DaysSinceFuncOpenFieldNumber = 6;

	private int DaysSinceFuncOpen_;

	public const int CompletedCondFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_CompletedCond_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> CompletedCond_ = CommonFields.DefaultConditionInfos;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int ScenarioStrKeyFieldNumber = 9;

	private string ScenarioStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftUnrealSeaChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftUnrealSeaChapterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ImageBefore
	{
		get
		{
			return ImageBefore_;
		}
		set
		{
			ImageBefore_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DaysSinceFuncOpen
	{
		get
		{
			return DaysSinceFuncOpen_;
		}
		set
		{
			DaysSinceFuncOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> CompletedCond => CompletedCond_;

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
	public string ScenarioStrKey
	{
		get
		{
			return ScenarioStrKey_;
		}
		set
		{
			ScenarioStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Scenario => ConfigDataUtils._0024Shb(ScenarioStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRiftUnrealSeaChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftUnrealSeaChapterInfo(ConfigDataRiftUnrealSeaChapterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		Image_ = p1.Image_;
		ImageBefore_ = p1.ImageBefore_;
		DaysSinceFuncOpen_ = p1.DaysSinceFuncOpen_;
		CompletedCond_ = p1.CompletedCond_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		ScenarioStrKey_ = p1.ScenarioStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftUnrealSeaChapterInfo Clone()
	{
		return new ConfigDataRiftUnrealSeaChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftUnrealSeaChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftUnrealSeaChapterInfo p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (ImageBefore != p1.ImageBefore)
		{
			return false;
		}
		if (DaysSinceFuncOpen != p1.DaysSinceFuncOpen)
		{
			return false;
		}
		if (!CompletedCond_.Equals(p1.CompletedCond_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ScenarioStrKey != p1.ScenarioStrKey)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (ImageBefore.Length != 0)
		{
			num ^= ImageBefore.GetHashCode();
		}
		if (DaysSinceFuncOpen != 0)
		{
			num ^= DaysSinceFuncOpen.GetHashCode();
		}
		num ^= CompletedCond_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ScenarioStrKey.Length != 0)
		{
			num ^= ScenarioStrKey.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Image);
		}
		if (ImageBefore.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ImageBefore);
		}
		if (DaysSinceFuncOpen != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DaysSinceFuncOpen);
		}
		CompletedCond_.WriteTo(p1, _repeated_CompletedCond_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(ScenarioStrKey);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (ImageBefore.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ImageBefore);
		}
		if (DaysSinceFuncOpen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DaysSinceFuncOpen);
		}
		num += CompletedCond_.CalculateSize(_repeated_CompletedCond_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScenarioStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftUnrealSeaChapterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.ImageBefore.Length != 0)
		{
			ImageBefore = p1.ImageBefore;
		}
		if (p1.DaysSinceFuncOpen != 0)
		{
			DaysSinceFuncOpen = p1.DaysSinceFuncOpen;
		}
		if (CompletedCond_ == CommonFields.DefaultConditionInfos)
		{
			CompletedCond_ = CommonFields.TempConditionInfos;
			CompletedCond_.Add(p1.CompletedCond_);
			if (CompletedCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				CompletedCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			CompletedCond_.Add(p1.CompletedCond_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.ScenarioStrKey.Length != 0)
		{
			ScenarioStrKey = p1.ScenarioStrKey;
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
				EntryId = p1.ReadInt32();
				break;
			case 34u:
				Image = string.Intern(p1.ReadString());
				break;
			case 42u:
				ImageBefore = string.Intern(p1.ReadString());
				break;
			case 48u:
				DaysSinceFuncOpen = p1.ReadInt32();
				break;
			case 58u:
				if (CompletedCond_ == CommonFields.DefaultConditionInfos)
				{
					CompletedCond_ = CommonFields.TempConditionInfos;
					CompletedCond_.AddEntriesFrom(p1, _repeated_CompletedCond_codec);
					if (CompletedCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						CompletedCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					CompletedCond_.AddEntriesFrom(p1, _repeated_CompletedCond_codec);
				}
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				ScenarioStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
