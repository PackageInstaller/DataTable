using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationMapFxInfo : IMessage<ConfigDataGDTribulationMapFxInfo>, IMessage, IEquatable<ConfigDataGDTribulationMapFxInfo>, IDeepCloneable<ConfigDataGDTribulationMapFxInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationMapFxInfo> _parser = new MessageParser<ConfigDataGDTribulationMapFxInfo>(() => new ConfigDataGDTribulationMapFxInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RootNameFieldNumber = 3;

	private string RootName_ = "";

	public const int GroupIdFieldNumber = 4;

	private int GroupId_;

	public const int ShowCondFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_ShowCond_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> ShowCond_ = CommonFields.DefaultConditionInfos;

	public const int HideCondFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_HideCond_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> HideCond_ = CommonFields.DefaultConditionInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationMapFxInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationMapFxInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string RootName
	{
		get
		{
			return RootName_;
		}
		set
		{
			RootName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> ShowCond => ShowCond_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> HideCond => HideCond_;

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationMapFxInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationMapFxInfo(ConfigDataGDTribulationMapFxInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RootName_ = _1.RootName_;
		GroupId_ = _1.GroupId_;
		ShowCond_ = _1.ShowCond_.Clone();
		HideCond_ = _1.HideCond_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationMapFxInfo Clone()
	{
		return new ConfigDataGDTribulationMapFxInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationMapFxInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationMapFxInfo _1)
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
		if (RootName != _1.RootName)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (!ShowCond_.Equals(_1.ShowCond_))
		{
			return false;
		}
		if (!HideCond_.Equals(_1.HideCond_))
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
		if (RootName.Length != 0)
		{
			num ^= RootName.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= ShowCond_.GetHashCode();
		num ^= HideCond_.GetHashCode();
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
		if (RootName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(RootName);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GroupId);
		}
		ShowCond_.WriteTo(_1, _repeated_ShowCond_codec);
		HideCond_.WriteTo(_1, _repeated_HideCond_codec);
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
		if (RootName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RootName);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += ShowCond_.CalculateSize(_repeated_ShowCond_codec);
		num += HideCond_.CalculateSize(_repeated_HideCond_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationMapFxInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.RootName.Length != 0)
		{
			RootName = _1.RootName;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (ShowCond_ == CommonFields.DefaultConditionInfos)
		{
			ShowCond_ = CommonFields.TempConditionInfos;
			ShowCond_.Add(_1.ShowCond_);
			if (ShowCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				ShowCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			ShowCond_.Add(_1.ShowCond_);
		}
		if (HideCond_ == CommonFields.DefaultConditionInfos)
		{
			HideCond_ = CommonFields.TempConditionInfos;
			HideCond_.Add(_1.HideCond_);
			if (HideCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				HideCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			HideCond_.Add(_1.HideCond_);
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
				RootName = string.Intern(_1.ReadString());
				break;
			case 32u:
				GroupId = _1.ReadInt32();
				break;
			case 42u:
				if (ShowCond_ == CommonFields.DefaultConditionInfos)
				{
					ShowCond_ = CommonFields.TempConditionInfos;
					ShowCond_.AddEntriesFrom(_1, _repeated_ShowCond_codec);
					if (ShowCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						ShowCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					ShowCond_.AddEntriesFrom(_1, _repeated_ShowCond_codec);
				}
				break;
			case 50u:
				if (HideCond_ == CommonFields.DefaultConditionInfos)
				{
					HideCond_ = CommonFields.TempConditionInfos;
					HideCond_.AddEntriesFrom(_1, _repeated_HideCond_codec);
					if (HideCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						HideCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					HideCond_.AddEntriesFrom(_1, _repeated_HideCond_codec);
				}
				break;
			}
		}
	}
}
