using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOperationalPanelParam : IMessage<ConfigDataOperationalPanelParam>, IMessage, IEquatable<ConfigDataOperationalPanelParam>, IDeepCloneable<ConfigDataOperationalPanelParam>
{
	private static readonly MessageParser<ConfigDataOperationalPanelParam> _parser = new MessageParser<ConfigDataOperationalPanelParam>(() => new ConfigDataOperationalPanelParam());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RedMarkFieldNumber = 3;

	private OperationalRedmarkType RedMark_;

	public const int RedMarkParamFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RedMarkParam_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RedMarkParam_ = CommonFields.DefaultInts;

	public const int PanelCloseFieldNumber = 5;

	private OperationalPanelCloseType PanelClose_;

	public const int TimeShowFieldNumber = 6;

	private OperationalTimeShowType TimeShow_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOperationalPanelParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOperationalPanelParamReflection.Descriptor.MessageTypes.get_Item(0);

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
	public OperationalRedmarkType RedMark
	{
		get
		{
			return RedMark_;
		}
		set
		{
			RedMark_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RedMarkParam => RedMarkParam_;

	[DebuggerNonUserCode]
	public OperationalPanelCloseType PanelClose
	{
		get
		{
			return PanelClose_;
		}
		set
		{
			PanelClose_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OperationalTimeShowType TimeShow
	{
		get
		{
			return TimeShow_;
		}
		set
		{
			TimeShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalPanelParam()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalPanelParam(ConfigDataOperationalPanelParam p1)
		: this()
	{
		ID_ = p1.ID_;
		RedMark_ = p1.RedMark_;
		RedMarkParam_ = p1.RedMarkParam_.Clone();
		PanelClose_ = p1.PanelClose_;
		TimeShow_ = p1.TimeShow_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalPanelParam Clone()
	{
		return new ConfigDataOperationalPanelParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOperationalPanelParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationalPanelParam p1)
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
		if (RedMark != p1.RedMark)
		{
			return false;
		}
		if (!RedMarkParam_.Equals(p1.RedMarkParam_))
		{
			return false;
		}
		if (PanelClose != p1.PanelClose)
		{
			return false;
		}
		if (TimeShow != p1.TimeShow)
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
		if (RedMark != OperationalRedmarkType.OperationalRedmarkType_New)
		{
			num ^= RedMark.GetHashCode();
		}
		num ^= RedMarkParam_.GetHashCode();
		if (PanelClose != OperationalPanelCloseType.OperationalPanelCloseType_RewardEnd)
		{
			num ^= PanelClose.GetHashCode();
		}
		if (TimeShow != OperationalTimeShowType.OperationalTimeShowType_Show)
		{
			num ^= TimeShow.GetHashCode();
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
		if (RedMark != OperationalRedmarkType.OperationalRedmarkType_New)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)RedMark);
		}
		RedMarkParam_.WriteTo(p1, _repeated_RedMarkParam_codec);
		if (PanelClose != OperationalPanelCloseType.OperationalPanelCloseType_RewardEnd)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)PanelClose);
		}
		if (TimeShow != OperationalTimeShowType.OperationalTimeShowType_Show)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)TimeShow);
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
		if (RedMark != OperationalRedmarkType.OperationalRedmarkType_New)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RedMark);
		}
		num += RedMarkParam_.CalculateSize(_repeated_RedMarkParam_codec);
		if (PanelClose != OperationalPanelCloseType.OperationalPanelCloseType_RewardEnd)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PanelClose);
		}
		if (TimeShow != OperationalTimeShowType.OperationalTimeShowType_Show)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TimeShow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOperationalPanelParam p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.RedMark != OperationalRedmarkType.OperationalRedmarkType_New)
		{
			RedMark = p1.RedMark;
		}
		if (RedMarkParam_ == CommonFields.DefaultInts)
		{
			RedMarkParam_ = CommonFields.TempInts;
			RedMarkParam_.Add(p1.RedMarkParam_);
			if (RedMarkParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RedMarkParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RedMarkParam_.Add(p1.RedMarkParam_);
		}
		if (p1.PanelClose != OperationalPanelCloseType.OperationalPanelCloseType_RewardEnd)
		{
			PanelClose = p1.PanelClose;
		}
		if (p1.TimeShow != OperationalTimeShowType.OperationalTimeShowType_Show)
		{
			TimeShow = p1.TimeShow;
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
				RedMark_ = (OperationalRedmarkType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (RedMarkParam_ == CommonFields.DefaultInts)
				{
					RedMarkParam_ = CommonFields.TempInts;
					RedMarkParam_.AddEntriesFrom(p1, _repeated_RedMarkParam_codec);
					if (RedMarkParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RedMarkParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RedMarkParam_.AddEntriesFrom(p1, _repeated_RedMarkParam_codec);
				}
				break;
			case 40u:
				PanelClose_ = (OperationalPanelCloseType)p1.ReadEnum();
				break;
			case 48u:
				TimeShow_ = (OperationalTimeShowType)p1.ReadEnum();
				break;
			}
		}
	}
}
