using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationDialogInfo : IMessage<ConfigDataGDTribulationDialogInfo>, IMessage, IEquatable<ConfigDataGDTribulationDialogInfo>, IDeepCloneable<ConfigDataGDTribulationDialogInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationDialogInfo> _parser = new MessageParser<ConfigDataGDTribulationDialogInfo>(() => new ConfigDataGDTribulationDialogInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DialogIdFieldNumber = 3;

	private int DialogId_;

	public const int FirstPassDropIdFieldNumber = 4;

	private int FirstPassDropId_;

	public const int ShowCondFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_ShowCond_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> ShowCond_ = CommonFields.DefaultConditionInfos;

	public const int HideCondFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_HideCond_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> HideCond_ = CommonFields.DefaultConditionInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationDialogInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationDialogInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DialogId
	{
		get
		{
			return DialogId_;
		}
		set
		{
			DialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPassDropId
	{
		get
		{
			return FirstPassDropId_;
		}
		set
		{
			FirstPassDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> ShowCond => ShowCond_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> HideCond => HideCond_;

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationDialogInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationDialogInfo(ConfigDataGDTribulationDialogInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DialogId_ = _1.DialogId_;
		FirstPassDropId_ = _1.FirstPassDropId_;
		ShowCond_ = _1.ShowCond_.Clone();
		HideCond_ = _1.HideCond_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationDialogInfo Clone()
	{
		return new ConfigDataGDTribulationDialogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationDialogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationDialogInfo _1)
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
		if (DialogId != _1.DialogId)
		{
			return false;
		}
		if (FirstPassDropId != _1.FirstPassDropId)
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
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
		}
		if (FirstPassDropId != 0)
		{
			num ^= FirstPassDropId.GetHashCode();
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
		if (DialogId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DialogId);
		}
		if (FirstPassDropId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FirstPassDropId);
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
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
		}
		if (FirstPassDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPassDropId);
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
	public void MergeFrom(ConfigDataGDTribulationDialogInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.DialogId != 0)
		{
			DialogId = _1.DialogId;
		}
		if (_1.FirstPassDropId != 0)
		{
			FirstPassDropId = _1.FirstPassDropId;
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
			case 24u:
				DialogId = _1.ReadInt32();
				break;
			case 32u:
				FirstPassDropId = _1.ReadInt32();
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
