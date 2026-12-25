using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBaoQingTianCaseDescriptInfo : IMessage<ConfigDataBaoQingTianCaseDescriptInfo>, IMessage, IEquatable<ConfigDataBaoQingTianCaseDescriptInfo>, IDeepCloneable<ConfigDataBaoQingTianCaseDescriptInfo>
{
	private static readonly MessageParser<ConfigDataBaoQingTianCaseDescriptInfo> _parser = new MessageParser<ConfigDataBaoQingTianCaseDescriptInfo>(() => new ConfigDataBaoQingTianCaseDescriptInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CaseIdFieldNumber = 3;

	private int CaseId_;

	public const int UnlockCondFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int TitleImageStateFieldNumber = 5;

	private int TitleImageState_;

	public const int VideoIdFieldNumber = 6;

	private int VideoId_;

	public const int WayPointIdFieldNumber = 7;

	private int WayPointId_;

	public const int TitleStrKeyFieldNumber = 8;

	private string TitleStrKey_ = "";

	public const int DescStrKeyFieldNumber = 9;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBaoQingTianCaseDescriptInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBaoQingTianCaseDescriptInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CaseId
	{
		get
		{
			return CaseId_;
		}
		set
		{
			CaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public int TitleImageState
	{
		get
		{
			return TitleImageState_;
		}
		set
		{
			TitleImageState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VideoId
	{
		get
		{
			return VideoId_;
		}
		set
		{
			VideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WayPointId
	{
		get
		{
			return WayPointId_;
		}
		set
		{
			WayPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseDescriptInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseDescriptInfo(ConfigDataBaoQingTianCaseDescriptInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CaseId_ = p1.CaseId_;
		UnlockCond_ = p1.UnlockCond_.Clone();
		TitleImageState_ = p1.TitleImageState_;
		VideoId_ = p1.VideoId_;
		WayPointId_ = p1.WayPointId_;
		TitleStrKey_ = p1.TitleStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseDescriptInfo Clone()
	{
		return new ConfigDataBaoQingTianCaseDescriptInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBaoQingTianCaseDescriptInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianCaseDescriptInfo p1)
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
		if (CaseId != p1.CaseId)
		{
			return false;
		}
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (TitleImageState != p1.TitleImageState)
		{
			return false;
		}
		if (VideoId != p1.VideoId)
		{
			return false;
		}
		if (WayPointId != p1.WayPointId)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (CaseId != 0)
		{
			num ^= CaseId.GetHashCode();
		}
		num ^= UnlockCond_.GetHashCode();
		if (TitleImageState != 0)
		{
			num ^= TitleImageState.GetHashCode();
		}
		if (VideoId != 0)
		{
			num ^= VideoId.GetHashCode();
		}
		if (WayPointId != 0)
		{
			num ^= WayPointId.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (CaseId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CaseId);
		}
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		if (TitleImageState != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TitleImageState);
		}
		if (VideoId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(VideoId);
		}
		if (WayPointId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WayPointId);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(TitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(DescStrKey);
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
		if (CaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CaseId);
		}
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (TitleImageState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TitleImageState);
		}
		if (VideoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VideoId);
		}
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBaoQingTianCaseDescriptInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CaseId != 0)
		{
			CaseId = p1.CaseId;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(p1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(p1.UnlockCond_);
		}
		if (p1.TitleImageState != 0)
		{
			TitleImageState = p1.TitleImageState;
		}
		if (p1.VideoId != 0)
		{
			VideoId = p1.VideoId;
		}
		if (p1.WayPointId != 0)
		{
			WayPointId = p1.WayPointId;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				CaseId = p1.ReadInt32();
				break;
			case 34u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
				}
				break;
			case 40u:
				TitleImageState = p1.ReadInt32();
				break;
			case 48u:
				VideoId = p1.ReadInt32();
				break;
			case 56u:
				WayPointId = p1.ReadInt32();
				break;
			case 66u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
