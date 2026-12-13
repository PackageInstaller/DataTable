using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleLoadingUIInfo : IMessage<ConfigDataBattleLoadingUIInfo>, IMessage, IEquatable<ConfigDataBattleLoadingUIInfo>, IDeepCloneable<ConfigDataBattleLoadingUIInfo>
{
	private static readonly MessageParser<ConfigDataBattleLoadingUIInfo> _parser = new MessageParser<ConfigDataBattleLoadingUIInfo>(() => new ConfigDataBattleLoadingUIInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsShowLoadingMaskFieldNumber = 3;

	private bool IsShowLoadingMask_;

	public const int IsShowLoadingTextFieldNumber = 4;

	private bool IsShowLoadingText_;

	public const int CustomLoadingUIFieldNumber = 5;

	private string CustomLoadingUI_ = "";

	public const int TitleLoadingTextFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_TitleLoadingText_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> TitleLoadingText_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleLoadingUIInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleLoadingUIInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsShowLoadingMask
	{
		get
		{
			return IsShowLoadingMask_;
		}
		set
		{
			IsShowLoadingMask_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsShowLoadingText
	{
		get
		{
			return IsShowLoadingText_;
		}
		set
		{
			IsShowLoadingText_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CustomLoadingUI
	{
		get
		{
			return CustomLoadingUI_;
		}
		set
		{
			CustomLoadingUI_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TitleLoadingText => TitleLoadingText_;

	[DebuggerNonUserCode]
	public ConfigDataBattleLoadingUIInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLoadingUIInfo(ConfigDataBattleLoadingUIInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IsShowLoadingMask_ = _1.IsShowLoadingMask_;
		IsShowLoadingText_ = _1.IsShowLoadingText_;
		CustomLoadingUI_ = _1.CustomLoadingUI_;
		TitleLoadingText_ = _1.TitleLoadingText_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLoadingUIInfo Clone()
	{
		return new ConfigDataBattleLoadingUIInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleLoadingUIInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleLoadingUIInfo _1)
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
		if (IsShowLoadingMask != _1.IsShowLoadingMask)
		{
			return false;
		}
		if (IsShowLoadingText != _1.IsShowLoadingText)
		{
			return false;
		}
		if (CustomLoadingUI != _1.CustomLoadingUI)
		{
			return false;
		}
		if (!TitleLoadingText_.Equals(_1.TitleLoadingText_))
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
		if (IsShowLoadingMask)
		{
			num ^= IsShowLoadingMask.GetHashCode();
		}
		if (IsShowLoadingText)
		{
			num ^= IsShowLoadingText.GetHashCode();
		}
		if (CustomLoadingUI.Length != 0)
		{
			num ^= CustomLoadingUI.GetHashCode();
		}
		num ^= TitleLoadingText_.GetHashCode();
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
		if (IsShowLoadingMask)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsShowLoadingMask);
		}
		if (IsShowLoadingText)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsShowLoadingText);
		}
		if (CustomLoadingUI.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(CustomLoadingUI);
		}
		TitleLoadingText_.WriteTo(_1, _repeated_TitleLoadingText_codec);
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
		if (IsShowLoadingMask)
		{
			num += 2;
		}
		if (IsShowLoadingText)
		{
			num += 2;
		}
		if (CustomLoadingUI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CustomLoadingUI);
		}
		num += TitleLoadingText_.CalculateSize(_repeated_TitleLoadingText_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleLoadingUIInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.IsShowLoadingMask)
		{
			IsShowLoadingMask = _1.IsShowLoadingMask;
		}
		if (_1.IsShowLoadingText)
		{
			IsShowLoadingText = _1.IsShowLoadingText;
		}
		if (_1.CustomLoadingUI.Length != 0)
		{
			CustomLoadingUI = _1.CustomLoadingUI;
		}
		if (TitleLoadingText_ == CommonFields.DefaultInts)
		{
			TitleLoadingText_ = CommonFields.TempInts;
			TitleLoadingText_.Add(_1.TitleLoadingText_);
			if (TitleLoadingText_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TitleLoadingText_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TitleLoadingText_.Add(_1.TitleLoadingText_);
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
				IsShowLoadingMask = _1.ReadBool();
				break;
			case 32u:
				IsShowLoadingText = _1.ReadBool();
				break;
			case 42u:
				CustomLoadingUI = string.Intern(_1.ReadString());
				break;
			case 48u:
			case 50u:
				if (TitleLoadingText_ == CommonFields.DefaultInts)
				{
					TitleLoadingText_ = CommonFields.TempInts;
					TitleLoadingText_.AddEntriesFrom(_1, _repeated_TitleLoadingText_codec);
					if (TitleLoadingText_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TitleLoadingText_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TitleLoadingText_.AddEntriesFrom(_1, _repeated_TitleLoadingText_codec);
				}
				break;
			}
		}
	}
}
