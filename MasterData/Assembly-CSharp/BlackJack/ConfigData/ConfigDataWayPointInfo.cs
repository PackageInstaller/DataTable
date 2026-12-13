using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWayPointInfo : IMessage<ConfigDataWayPointInfo>, IMessage, IEquatable<ConfigDataWayPointInfo>, IDeepCloneable<ConfigDataWayPointInfo>
{
	public List<ConfigDataWayPointEventInfo> Events = new List<ConfigDataWayPointEventInfo>();

	public List<int> AllLinkedPoints = new List<int>();

	private static readonly MessageParser<ConfigDataWayPointInfo> _parser = new MessageParser<ConfigDataWayPointInfo>(() => new ConfigDataWayPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WayPointResFieldNumber = 3;

	private string WayPointRes_ = "";

	public const int LinkedPointsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LinkedPoints_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LinkedPoints_ = CommonFields.DefaultInts;

	public const int ChapterFieldNumber = 5;

	private int Chapter_;

	public const int FogFieldNumber = 6;

	private string Fog_ = "";

	public const int StopPointFieldNumber = 7;

	private int StopPoint_;

	public const int WayPointTypeFieldNumber = 8;

	private WayPointType WayPointType_;

	public const int AppearConditionFieldNumber = 9;

	private static readonly FieldCodec<ConditionInfo> _repeated_AppearCondition_codec = FieldCodec.ForMessage(74u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> AppearCondition_ = CommonFields.DefaultConditionInfos;

	public const int CampIdFieldNumber = 10;

	private int CampId_;

	public const int StageIdFieldNumber = 11;

	private int StageId_;

	public const int HideShowStateIdFieldNumber = 12;

	private int HideShowStateId_;

	public const int IsTeleFieldNumber = 13;

	private bool IsTele_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWayPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWayPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string WayPointRes
	{
		get
		{
			return WayPointRes_;
		}
		set
		{
			WayPointRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LinkedPoints => LinkedPoints_;

	[DebuggerNonUserCode]
	public int Chapter
	{
		get
		{
			return Chapter_;
		}
		set
		{
			Chapter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Fog
	{
		get
		{
			return Fog_;
		}
		set
		{
			Fog_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int StopPoint
	{
		get
		{
			return StopPoint_;
		}
		set
		{
			StopPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WayPointType WayPointType
	{
		get
		{
			return WayPointType_;
		}
		set
		{
			WayPointType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> AppearCondition => AppearCondition_;

	[DebuggerNonUserCode]
	public int CampId
	{
		get
		{
			return CampId_;
		}
		set
		{
			CampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageId
	{
		get
		{
			return StageId_;
		}
		set
		{
			StageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HideShowStateId
	{
		get
		{
			return HideShowStateId_;
		}
		set
		{
			HideShowStateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTele
	{
		get
		{
			return IsTele_;
		}
		set
		{
			IsTele_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointInfo(ConfigDataWayPointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		WayPointRes_ = _1.WayPointRes_;
		LinkedPoints_ = _1.LinkedPoints_.Clone();
		Chapter_ = _1.Chapter_;
		Fog_ = _1.Fog_;
		StopPoint_ = _1.StopPoint_;
		WayPointType_ = _1.WayPointType_;
		AppearCondition_ = _1.AppearCondition_.Clone();
		CampId_ = _1.CampId_;
		StageId_ = _1.StageId_;
		HideShowStateId_ = _1.HideShowStateId_;
		IsTele_ = _1.IsTele_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointInfo Clone()
	{
		return new ConfigDataWayPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWayPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointInfo _1)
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
		if (WayPointRes != _1.WayPointRes)
		{
			return false;
		}
		if (!LinkedPoints_.Equals(_1.LinkedPoints_))
		{
			return false;
		}
		if (Chapter != _1.Chapter)
		{
			return false;
		}
		if (Fog != _1.Fog)
		{
			return false;
		}
		if (StopPoint != _1.StopPoint)
		{
			return false;
		}
		if (WayPointType != _1.WayPointType)
		{
			return false;
		}
		if (!AppearCondition_.Equals(_1.AppearCondition_))
		{
			return false;
		}
		if (CampId != _1.CampId)
		{
			return false;
		}
		if (StageId != _1.StageId)
		{
			return false;
		}
		if (HideShowStateId != _1.HideShowStateId)
		{
			return false;
		}
		if (IsTele != _1.IsTele)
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
		if (WayPointRes.Length != 0)
		{
			num ^= WayPointRes.GetHashCode();
		}
		num ^= LinkedPoints_.GetHashCode();
		if (Chapter != 0)
		{
			num ^= Chapter.GetHashCode();
		}
		if (Fog.Length != 0)
		{
			num ^= Fog.GetHashCode();
		}
		if (StopPoint != 0)
		{
			num ^= StopPoint.GetHashCode();
		}
		if (WayPointType != WayPointType.WayPointType_Unknow)
		{
			num ^= WayPointType.GetHashCode();
		}
		num ^= AppearCondition_.GetHashCode();
		if (CampId != 0)
		{
			num ^= CampId.GetHashCode();
		}
		if (StageId != 0)
		{
			num ^= StageId.GetHashCode();
		}
		if (HideShowStateId != 0)
		{
			num ^= HideShowStateId.GetHashCode();
		}
		if (IsTele)
		{
			num ^= IsTele.GetHashCode();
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
		if (WayPointRes.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(WayPointRes);
		}
		LinkedPoints_.WriteTo(_1, _repeated_LinkedPoints_codec);
		if (Chapter != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Chapter);
		}
		if (Fog.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Fog);
		}
		if (StopPoint != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(StopPoint);
		}
		if (WayPointType != WayPointType.WayPointType_Unknow)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)WayPointType);
		}
		AppearCondition_.WriteTo(_1, _repeated_AppearCondition_codec);
		if (CampId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CampId);
		}
		if (StageId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(StageId);
		}
		if (HideShowStateId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(HideShowStateId);
		}
		if (IsTele)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(IsTele);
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
		if (WayPointRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WayPointRes);
		}
		num += LinkedPoints_.CalculateSize(_repeated_LinkedPoints_codec);
		if (Chapter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Chapter);
		}
		if (Fog.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Fog);
		}
		if (StopPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StopPoint);
		}
		if (WayPointType != WayPointType.WayPointType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WayPointType);
		}
		num += AppearCondition_.CalculateSize(_repeated_AppearCondition_codec);
		if (CampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CampId);
		}
		if (StageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageId);
		}
		if (HideShowStateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HideShowStateId);
		}
		if (IsTele)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWayPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.WayPointRes.Length != 0)
		{
			WayPointRes = _1.WayPointRes;
		}
		if (LinkedPoints_ == CommonFields.DefaultInts)
		{
			LinkedPoints_ = CommonFields.TempInts;
			LinkedPoints_.Add(_1.LinkedPoints_);
			if (LinkedPoints_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LinkedPoints_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LinkedPoints_.Add(_1.LinkedPoints_);
		}
		if (_1.Chapter != 0)
		{
			Chapter = _1.Chapter;
		}
		if (_1.Fog.Length != 0)
		{
			Fog = _1.Fog;
		}
		if (_1.StopPoint != 0)
		{
			StopPoint = _1.StopPoint;
		}
		if (_1.WayPointType != WayPointType.WayPointType_Unknow)
		{
			WayPointType = _1.WayPointType;
		}
		if (AppearCondition_ == CommonFields.DefaultConditionInfos)
		{
			AppearCondition_ = CommonFields.TempConditionInfos;
			AppearCondition_.Add(_1.AppearCondition_);
			if (AppearCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				AppearCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			AppearCondition_.Add(_1.AppearCondition_);
		}
		if (_1.CampId != 0)
		{
			CampId = _1.CampId;
		}
		if (_1.StageId != 0)
		{
			StageId = _1.StageId;
		}
		if (_1.HideShowStateId != 0)
		{
			HideShowStateId = _1.HideShowStateId;
		}
		if (_1.IsTele)
		{
			IsTele = _1.IsTele;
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
			case 26u:
				WayPointRes = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (LinkedPoints_ == CommonFields.DefaultInts)
				{
					LinkedPoints_ = CommonFields.TempInts;
					LinkedPoints_.AddEntriesFrom(_1, _repeated_LinkedPoints_codec);
					if (LinkedPoints_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LinkedPoints_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LinkedPoints_.AddEntriesFrom(_1, _repeated_LinkedPoints_codec);
				}
				break;
			case 40u:
				Chapter = _1.ReadInt32();
				break;
			case 50u:
				Fog = string.Intern(_1.ReadString());
				break;
			case 56u:
				StopPoint = _1.ReadInt32();
				break;
			case 64u:
				WayPointType_ = (WayPointType)_1.ReadEnum();
				break;
			case 74u:
				if (AppearCondition_ == CommonFields.DefaultConditionInfos)
				{
					AppearCondition_ = CommonFields.TempConditionInfos;
					AppearCondition_.AddEntriesFrom(_1, _repeated_AppearCondition_codec);
					if (AppearCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						AppearCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					AppearCondition_.AddEntriesFrom(_1, _repeated_AppearCondition_codec);
				}
				break;
			case 80u:
				CampId = _1.ReadInt32();
				break;
			case 88u:
				StageId = _1.ReadInt32();
				break;
			case 96u:
				HideShowStateId = _1.ReadInt32();
				break;
			case 104u:
				IsTele = _1.ReadBool();
				break;
			}
		}
	}
}
