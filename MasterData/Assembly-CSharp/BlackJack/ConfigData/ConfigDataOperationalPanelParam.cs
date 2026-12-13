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
	public ConfigDataOperationalPanelParam(ConfigDataOperationalPanelParam _1)
		: this()
	{
		ID_ = _1.ID_;
		RedMark_ = _1.RedMark_;
		RedMarkParam_ = _1.RedMarkParam_.Clone();
		PanelClose_ = _1.PanelClose_;
		TimeShow_ = _1.TimeShow_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalPanelParam Clone()
	{
		return new ConfigDataOperationalPanelParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataOperationalPanelParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationalPanelParam _1)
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
		if (RedMark != _1.RedMark)
		{
			return false;
		}
		if (!RedMarkParam_.Equals(_1.RedMarkParam_))
		{
			return false;
		}
		if (PanelClose != _1.PanelClose)
		{
			return false;
		}
		if (TimeShow != _1.TimeShow)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (RedMark != OperationalRedmarkType.OperationalRedmarkType_New)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)RedMark);
		}
		RedMarkParam_.WriteTo(_1, _repeated_RedMarkParam_codec);
		if (PanelClose != OperationalPanelCloseType.OperationalPanelCloseType_RewardEnd)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)PanelClose);
		}
		if (TimeShow != OperationalTimeShowType.OperationalTimeShowType_Show)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)TimeShow);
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
	public void MergeFrom(ConfigDataOperationalPanelParam _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.RedMark != OperationalRedmarkType.OperationalRedmarkType_New)
		{
			RedMark = _1.RedMark;
		}
		if (RedMarkParam_ == CommonFields.DefaultInts)
		{
			RedMarkParam_ = CommonFields.TempInts;
			RedMarkParam_.Add(_1.RedMarkParam_);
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
			RedMarkParam_.Add(_1.RedMarkParam_);
		}
		if (_1.PanelClose != OperationalPanelCloseType.OperationalPanelCloseType_RewardEnd)
		{
			PanelClose = _1.PanelClose;
		}
		if (_1.TimeShow != OperationalTimeShowType.OperationalTimeShowType_Show)
		{
			TimeShow = _1.TimeShow;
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
				RedMark_ = (OperationalRedmarkType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (RedMarkParam_ == CommonFields.DefaultInts)
				{
					RedMarkParam_ = CommonFields.TempInts;
					RedMarkParam_.AddEntriesFrom(_1, _repeated_RedMarkParam_codec);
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
					RedMarkParam_.AddEntriesFrom(_1, _repeated_RedMarkParam_codec);
				}
				break;
			case 40u:
				PanelClose_ = (OperationalPanelCloseType)_1.ReadEnum();
				break;
			case 48u:
				TimeShow_ = (OperationalTimeShowType)_1.ReadEnum();
				break;
			}
		}
	}
}
