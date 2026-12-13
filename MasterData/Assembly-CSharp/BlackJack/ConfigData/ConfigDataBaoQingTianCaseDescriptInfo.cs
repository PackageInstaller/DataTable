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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseDescriptInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseDescriptInfo(ConfigDataBaoQingTianCaseDescriptInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CaseId_ = _1.CaseId_;
		UnlockCond_ = _1.UnlockCond_.Clone();
		TitleImageState_ = _1.TitleImageState_;
		VideoId_ = _1.VideoId_;
		WayPointId_ = _1.WayPointId_;
		TitleStrKey_ = _1.TitleStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseDescriptInfo Clone()
	{
		return new ConfigDataBaoQingTianCaseDescriptInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBaoQingTianCaseDescriptInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianCaseDescriptInfo _1)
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
		if (CaseId != _1.CaseId)
		{
			return false;
		}
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (TitleImageState != _1.TitleImageState)
		{
			return false;
		}
		if (VideoId != _1.VideoId)
		{
			return false;
		}
		if (WayPointId != _1.WayPointId)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CaseId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CaseId);
		}
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (TitleImageState != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TitleImageState);
		}
		if (VideoId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(VideoId);
		}
		if (WayPointId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WayPointId);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(TitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataBaoQingTianCaseDescriptInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CaseId != 0)
		{
			CaseId = _1.CaseId;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(_1.UnlockCond_);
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
			UnlockCond_.Add(_1.UnlockCond_);
		}
		if (_1.TitleImageState != 0)
		{
			TitleImageState = _1.TitleImageState;
		}
		if (_1.VideoId != 0)
		{
			VideoId = _1.VideoId;
		}
		if (_1.WayPointId != 0)
		{
			WayPointId = _1.WayPointId;
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				CaseId = _1.ReadInt32();
				break;
			case 34u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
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
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			case 40u:
				TitleImageState = _1.ReadInt32();
				break;
			case 48u:
				VideoId = _1.ReadInt32();
				break;
			case 56u:
				WayPointId = _1.ReadInt32();
				break;
			case 66u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
