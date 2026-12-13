using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftUnrealSeaInfo : IMessage<ConfigDataRiftUnrealSeaInfo>, IMessage, IEquatable<ConfigDataRiftUnrealSeaInfo>, IDeepCloneable<ConfigDataRiftUnrealSeaInfo>
{
	private static Dictionary<int, ConfigDataRiftUnrealSeaInfo> s_activityId2EntryInfos = new Dictionary<int, ConfigDataRiftUnrealSeaInfo>();

	private static readonly MessageParser<ConfigDataRiftUnrealSeaInfo> _parser = new MessageParser<ConfigDataRiftUnrealSeaInfo>(() => new ConfigDataRiftUnrealSeaInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIDFieldNumber = 3;

	private int ActivityID_;

	public const int ChaptersFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Chapters_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Chapters_ = CommonFields.DefaultInts;

	public const int HardChaptersFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_HardChapters_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> HardChapters_ = CommonFields.DefaultInts;

	public const int RealChaptersFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RealChapters_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RealChapters_ = CommonFields.DefaultInts;

	public const int PrefabPathFieldNumber = 7;

	private string PrefabPath_ = "";

	public const int EquipSeparatorTypeFieldNumber = 8;

	private EquipSeparatorType EquipSeparatorType_;

	public const int RiftReviewBookIdFieldNumber = 9;

	private int RiftReviewBookId_;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftUnrealSeaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftUnrealSeaInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Chapters => Chapters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HardChapters => HardChapters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RealChapters => RealChapters_;

	[DebuggerNonUserCode]
	public string PrefabPath
	{
		get
		{
			return PrefabPath_;
		}
		set
		{
			PrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorType EquipSeparatorType
	{
		get
		{
			return EquipSeparatorType_;
		}
		set
		{
			EquipSeparatorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RiftReviewBookId
	{
		get
		{
			return RiftReviewBookId_;
		}
		set
		{
			RiftReviewBookId_ = value;
		}
	}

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	public static void RegistEntryInfo(ConfigDataRiftUnrealSeaInfo _1)
	{
		if (_1 != null)
		{
			s_activityId2EntryInfos.set_Item(_1.ActivityID, _1);
		}
	}

	public static ConfigDataRiftUnrealSeaInfo GetEntryConfigByActivityId(int _1)
	{
		if (s_activityId2EntryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftUnrealSeaInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftUnrealSeaInfo(ConfigDataRiftUnrealSeaInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityID_ = _1.ActivityID_;
		Chapters_ = _1.Chapters_.Clone();
		HardChapters_ = _1.HardChapters_.Clone();
		RealChapters_ = _1.RealChapters_.Clone();
		PrefabPath_ = _1.PrefabPath_;
		EquipSeparatorType_ = _1.EquipSeparatorType_;
		RiftReviewBookId_ = _1.RiftReviewBookId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftUnrealSeaInfo Clone()
	{
		return new ConfigDataRiftUnrealSeaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRiftUnrealSeaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftUnrealSeaInfo _1)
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
		if (ActivityID != _1.ActivityID)
		{
			return false;
		}
		if (!Chapters_.Equals(_1.Chapters_))
		{
			return false;
		}
		if (!HardChapters_.Equals(_1.HardChapters_))
		{
			return false;
		}
		if (!RealChapters_.Equals(_1.RealChapters_))
		{
			return false;
		}
		if (PrefabPath != _1.PrefabPath)
		{
			return false;
		}
		if (EquipSeparatorType != _1.EquipSeparatorType)
		{
			return false;
		}
		if (RiftReviewBookId != _1.RiftReviewBookId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		num ^= Chapters_.GetHashCode();
		num ^= HardChapters_.GetHashCode();
		num ^= RealChapters_.GetHashCode();
		if (PrefabPath.Length != 0)
		{
			num ^= PrefabPath.GetHashCode();
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= EquipSeparatorType.GetHashCode();
		}
		if (RiftReviewBookId != 0)
		{
			num ^= RiftReviewBookId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ActivityID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityID);
		}
		Chapters_.WriteTo(_1, _repeated_Chapters_codec);
		HardChapters_.WriteTo(_1, _repeated_HardChapters_codec);
		RealChapters_.WriteTo(_1, _repeated_RealChapters_codec);
		if (PrefabPath.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(PrefabPath);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)EquipSeparatorType);
		}
		if (RiftReviewBookId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(RiftReviewBookId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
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
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		num += Chapters_.CalculateSize(_repeated_Chapters_codec);
		num += HardChapters_.CalculateSize(_repeated_HardChapters_codec);
		num += RealChapters_.CalculateSize(_repeated_RealChapters_codec);
		if (PrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PrefabPath);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EquipSeparatorType);
		}
		if (RiftReviewBookId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftReviewBookId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftUnrealSeaInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityID != 0)
		{
			ActivityID = _1.ActivityID;
		}
		if (Chapters_ == CommonFields.DefaultInts)
		{
			Chapters_ = CommonFields.TempInts;
			Chapters_.Add(_1.Chapters_);
			if (Chapters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Chapters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Chapters_.Add(_1.Chapters_);
		}
		if (HardChapters_ == CommonFields.DefaultInts)
		{
			HardChapters_ = CommonFields.TempInts;
			HardChapters_.Add(_1.HardChapters_);
			if (HardChapters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HardChapters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HardChapters_.Add(_1.HardChapters_);
		}
		if (RealChapters_ == CommonFields.DefaultInts)
		{
			RealChapters_ = CommonFields.TempInts;
			RealChapters_.Add(_1.RealChapters_);
			if (RealChapters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RealChapters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RealChapters_.Add(_1.RealChapters_);
		}
		if (_1.PrefabPath.Length != 0)
		{
			PrefabPath = _1.PrefabPath;
		}
		if (_1.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorType = _1.EquipSeparatorType;
		}
		if (_1.RiftReviewBookId != 0)
		{
			RiftReviewBookId = _1.RiftReviewBookId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				ActivityID = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (Chapters_ == CommonFields.DefaultInts)
				{
					Chapters_ = CommonFields.TempInts;
					Chapters_.AddEntriesFrom(_1, _repeated_Chapters_codec);
					if (Chapters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Chapters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Chapters_.AddEntriesFrom(_1, _repeated_Chapters_codec);
				}
				break;
			case 40u:
			case 42u:
				if (HardChapters_ == CommonFields.DefaultInts)
				{
					HardChapters_ = CommonFields.TempInts;
					HardChapters_.AddEntriesFrom(_1, _repeated_HardChapters_codec);
					if (HardChapters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HardChapters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HardChapters_.AddEntriesFrom(_1, _repeated_HardChapters_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RealChapters_ == CommonFields.DefaultInts)
				{
					RealChapters_ = CommonFields.TempInts;
					RealChapters_.AddEntriesFrom(_1, _repeated_RealChapters_codec);
					if (RealChapters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RealChapters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RealChapters_.AddEntriesFrom(_1, _repeated_RealChapters_codec);
				}
				break;
			case 58u:
				PrefabPath = string.Intern(_1.ReadString());
				break;
			case 64u:
				EquipSeparatorType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 72u:
				RiftReviewBookId = _1.ReadInt32();
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
