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
	public ConfigDataWayPointInfo(ConfigDataWayPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		WayPointRes_ = p1.WayPointRes_;
		LinkedPoints_ = p1.LinkedPoints_.Clone();
		Chapter_ = p1.Chapter_;
		Fog_ = p1.Fog_;
		StopPoint_ = p1.StopPoint_;
		WayPointType_ = p1.WayPointType_;
		AppearCondition_ = p1.AppearCondition_.Clone();
		CampId_ = p1.CampId_;
		StageId_ = p1.StageId_;
		HideShowStateId_ = p1.HideShowStateId_;
		IsTele_ = p1.IsTele_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointInfo Clone()
	{
		return new ConfigDataWayPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWayPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointInfo p1)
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
		if (WayPointRes != p1.WayPointRes)
		{
			return false;
		}
		if (!LinkedPoints_.Equals(p1.LinkedPoints_))
		{
			return false;
		}
		if (Chapter != p1.Chapter)
		{
			return false;
		}
		if (Fog != p1.Fog)
		{
			return false;
		}
		if (StopPoint != p1.StopPoint)
		{
			return false;
		}
		if (WayPointType != p1.WayPointType)
		{
			return false;
		}
		if (!AppearCondition_.Equals(p1.AppearCondition_))
		{
			return false;
		}
		if (CampId != p1.CampId)
		{
			return false;
		}
		if (StageId != p1.StageId)
		{
			return false;
		}
		if (HideShowStateId != p1.HideShowStateId)
		{
			return false;
		}
		if (IsTele != p1.IsTele)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (WayPointRes.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(WayPointRes);
		}
		LinkedPoints_.WriteTo(p1, _repeated_LinkedPoints_codec);
		if (Chapter != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Chapter);
		}
		if (Fog.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Fog);
		}
		if (StopPoint != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(StopPoint);
		}
		if (WayPointType != WayPointType.WayPointType_Unknow)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)WayPointType);
		}
		AppearCondition_.WriteTo(p1, _repeated_AppearCondition_codec);
		if (CampId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CampId);
		}
		if (StageId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(StageId);
		}
		if (HideShowStateId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(HideShowStateId);
		}
		if (IsTele)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IsTele);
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
	public void MergeFrom(ConfigDataWayPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.WayPointRes.Length != 0)
		{
			WayPointRes = p1.WayPointRes;
		}
		if (LinkedPoints_ == CommonFields.DefaultInts)
		{
			LinkedPoints_ = CommonFields.TempInts;
			LinkedPoints_.Add(p1.LinkedPoints_);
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
			LinkedPoints_.Add(p1.LinkedPoints_);
		}
		if (p1.Chapter != 0)
		{
			Chapter = p1.Chapter;
		}
		if (p1.Fog.Length != 0)
		{
			Fog = p1.Fog;
		}
		if (p1.StopPoint != 0)
		{
			StopPoint = p1.StopPoint;
		}
		if (p1.WayPointType != WayPointType.WayPointType_Unknow)
		{
			WayPointType = p1.WayPointType;
		}
		if (AppearCondition_ == CommonFields.DefaultConditionInfos)
		{
			AppearCondition_ = CommonFields.TempConditionInfos;
			AppearCondition_.Add(p1.AppearCondition_);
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
			AppearCondition_.Add(p1.AppearCondition_);
		}
		if (p1.CampId != 0)
		{
			CampId = p1.CampId;
		}
		if (p1.StageId != 0)
		{
			StageId = p1.StageId;
		}
		if (p1.HideShowStateId != 0)
		{
			HideShowStateId = p1.HideShowStateId;
		}
		if (p1.IsTele)
		{
			IsTele = p1.IsTele;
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
			case 26u:
				WayPointRes = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (LinkedPoints_ == CommonFields.DefaultInts)
				{
					LinkedPoints_ = CommonFields.TempInts;
					LinkedPoints_.AddEntriesFrom(p1, _repeated_LinkedPoints_codec);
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
					LinkedPoints_.AddEntriesFrom(p1, _repeated_LinkedPoints_codec);
				}
				break;
			case 40u:
				Chapter = p1.ReadInt32();
				break;
			case 50u:
				Fog = string.Intern(p1.ReadString());
				break;
			case 56u:
				StopPoint = p1.ReadInt32();
				break;
			case 64u:
				WayPointType_ = (WayPointType)p1.ReadEnum();
				break;
			case 74u:
				if (AppearCondition_ == CommonFields.DefaultConditionInfos)
				{
					AppearCondition_ = CommonFields.TempConditionInfos;
					AppearCondition_.AddEntriesFrom(p1, _repeated_AppearCondition_codec);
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
					AppearCondition_.AddEntriesFrom(p1, _repeated_AppearCondition_codec);
				}
				break;
			case 80u:
				CampId = p1.ReadInt32();
				break;
			case 88u:
				StageId = p1.ReadInt32();
				break;
			case 96u:
				HideShowStateId = p1.ReadInt32();
				break;
			case 104u:
				IsTele = p1.ReadBool();
				break;
			}
		}
	}
}
