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
	public ConfigDataGDTribulationDialogInfo(ConfigDataGDTribulationDialogInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DialogId_ = p1.DialogId_;
		FirstPassDropId_ = p1.FirstPassDropId_;
		ShowCond_ = p1.ShowCond_.Clone();
		HideCond_ = p1.HideCond_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationDialogInfo Clone()
	{
		return new ConfigDataGDTribulationDialogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationDialogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationDialogInfo p1)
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
		if (DialogId != p1.DialogId)
		{
			return false;
		}
		if (FirstPassDropId != p1.FirstPassDropId)
		{
			return false;
		}
		if (!ShowCond_.Equals(p1.ShowCond_))
		{
			return false;
		}
		if (!HideCond_.Equals(p1.HideCond_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (DialogId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DialogId);
		}
		if (FirstPassDropId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FirstPassDropId);
		}
		ShowCond_.WriteTo(p1, _repeated_ShowCond_codec);
		HideCond_.WriteTo(p1, _repeated_HideCond_codec);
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
	public void MergeFrom(ConfigDataGDTribulationDialogInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.DialogId != 0)
		{
			DialogId = p1.DialogId;
		}
		if (p1.FirstPassDropId != 0)
		{
			FirstPassDropId = p1.FirstPassDropId;
		}
		if (ShowCond_ == CommonFields.DefaultConditionInfos)
		{
			ShowCond_ = CommonFields.TempConditionInfos;
			ShowCond_.Add(p1.ShowCond_);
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
			ShowCond_.Add(p1.ShowCond_);
		}
		if (HideCond_ == CommonFields.DefaultConditionInfos)
		{
			HideCond_ = CommonFields.TempConditionInfos;
			HideCond_.Add(p1.HideCond_);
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
			HideCond_.Add(p1.HideCond_);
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
				DialogId = p1.ReadInt32();
				break;
			case 32u:
				FirstPassDropId = p1.ReadInt32();
				break;
			case 42u:
				if (ShowCond_ == CommonFields.DefaultConditionInfos)
				{
					ShowCond_ = CommonFields.TempConditionInfos;
					ShowCond_.AddEntriesFrom(p1, _repeated_ShowCond_codec);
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
					ShowCond_.AddEntriesFrom(p1, _repeated_ShowCond_codec);
				}
				break;
			case 50u:
				if (HideCond_ == CommonFields.DefaultConditionInfos)
				{
					HideCond_ = CommonFields.TempConditionInfos;
					HideCond_.AddEntriesFrom(p1, _repeated_HideCond_codec);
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
					HideCond_.AddEntriesFrom(p1, _repeated_HideCond_codec);
				}
				break;
			}
		}
	}
}
