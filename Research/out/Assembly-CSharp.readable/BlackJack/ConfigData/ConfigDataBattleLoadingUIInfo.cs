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
	public ConfigDataBattleLoadingUIInfo(ConfigDataBattleLoadingUIInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IsShowLoadingMask_ = p1.IsShowLoadingMask_;
		IsShowLoadingText_ = p1.IsShowLoadingText_;
		CustomLoadingUI_ = p1.CustomLoadingUI_;
		TitleLoadingText_ = p1.TitleLoadingText_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLoadingUIInfo Clone()
	{
		return new ConfigDataBattleLoadingUIInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleLoadingUIInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleLoadingUIInfo p1)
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
		if (IsShowLoadingMask != p1.IsShowLoadingMask)
		{
			return false;
		}
		if (IsShowLoadingText != p1.IsShowLoadingText)
		{
			return false;
		}
		if (CustomLoadingUI != p1.CustomLoadingUI)
		{
			return false;
		}
		if (!TitleLoadingText_.Equals(p1.TitleLoadingText_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (IsShowLoadingMask)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsShowLoadingMask);
		}
		if (IsShowLoadingText)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsShowLoadingText);
		}
		if (CustomLoadingUI.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(CustomLoadingUI);
		}
		TitleLoadingText_.WriteTo(p1, _repeated_TitleLoadingText_codec);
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
	public void MergeFrom(ConfigDataBattleLoadingUIInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.IsShowLoadingMask)
		{
			IsShowLoadingMask = p1.IsShowLoadingMask;
		}
		if (p1.IsShowLoadingText)
		{
			IsShowLoadingText = p1.IsShowLoadingText;
		}
		if (p1.CustomLoadingUI.Length != 0)
		{
			CustomLoadingUI = p1.CustomLoadingUI;
		}
		if (TitleLoadingText_ == CommonFields.DefaultInts)
		{
			TitleLoadingText_ = CommonFields.TempInts;
			TitleLoadingText_.Add(p1.TitleLoadingText_);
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
			TitleLoadingText_.Add(p1.TitleLoadingText_);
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
				IsShowLoadingMask = p1.ReadBool();
				break;
			case 32u:
				IsShowLoadingText = p1.ReadBool();
				break;
			case 42u:
				CustomLoadingUI = string.Intern(p1.ReadString());
				break;
			case 48u:
			case 50u:
				if (TitleLoadingText_ == CommonFields.DefaultInts)
				{
					TitleLoadingText_ = CommonFields.TempInts;
					TitleLoadingText_.AddEntriesFrom(p1, _repeated_TitleLoadingText_codec);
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
					TitleLoadingText_.AddEntriesFrom(p1, _repeated_TitleLoadingText_codec);
				}
				break;
			}
		}
	}
}
