using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDialogChooseItem : IMessage<ConfigDataDialogChooseItem>, IMessage, IEquatable<ConfigDataDialogChooseItem>, IDeepCloneable<ConfigDataDialogChooseItem>
{
	public List<ConfigDataBattleSceneActionInfo> SceneActionInfos;

	private static readonly MessageParser<ConfigDataDialogChooseItem> _parser = new MessageParser<ConfigDataDialogChooseItem>(() => new ConfigDataDialogChooseItem());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsFireDialogFieldNumber = 3;

	private bool IsFireDialog_;

	public const int DialogIdFieldNumber = 4;

	private int DialogId_;

	public const int SceneActionIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_SceneActionIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> SceneActionIdList_ = CommonFields.DefaultInts;

	public const int WordsStrKeyFieldNumber = 6;

	private string WordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDialogChooseItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDialogChooseItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsFireDialog
	{
		get
		{
			return IsFireDialog_;
		}
		set
		{
			IsFireDialog_ = value;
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
	public RepeatedField<int> SceneActionIdList => SceneActionIdList_;

	[DebuggerNonUserCode]
	public string WordsStrKey
	{
		get
		{
			return WordsStrKey_;
		}
		set
		{
			WordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Words => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDialogChooseItem()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogChooseItem(ConfigDataDialogChooseItem p1)
		: this()
	{
		ID_ = p1.ID_;
		IsFireDialog_ = p1.IsFireDialog_;
		DialogId_ = p1.DialogId_;
		SceneActionIdList_ = p1.SceneActionIdList_.Clone();
		WordsStrKey_ = p1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogChooseItem Clone()
	{
		return new ConfigDataDialogChooseItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDialogChooseItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogChooseItem p1)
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
		if (IsFireDialog != p1.IsFireDialog)
		{
			return false;
		}
		if (DialogId != p1.DialogId)
		{
			return false;
		}
		if (!SceneActionIdList_.Equals(p1.SceneActionIdList_))
		{
			return false;
		}
		if (WordsStrKey != p1.WordsStrKey)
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
		if (IsFireDialog)
		{
			num ^= IsFireDialog.GetHashCode();
		}
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
		}
		num ^= SceneActionIdList_.GetHashCode();
		if (WordsStrKey.Length != 0)
		{
			num ^= WordsStrKey.GetHashCode();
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
		if (IsFireDialog)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsFireDialog);
		}
		if (DialogId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DialogId);
		}
		SceneActionIdList_.WriteTo(p1, _repeated_SceneActionIdList_codec);
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(WordsStrKey);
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
		if (IsFireDialog)
		{
			num += 2;
		}
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
		}
		num += SceneActionIdList_.CalculateSize(_repeated_SceneActionIdList_codec);
		if (WordsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDialogChooseItem p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.IsFireDialog)
		{
			IsFireDialog = p1.IsFireDialog;
		}
		if (p1.DialogId != 0)
		{
			DialogId = p1.DialogId;
		}
		if (SceneActionIdList_ == CommonFields.DefaultInts)
		{
			SceneActionIdList_ = CommonFields.TempInts;
			SceneActionIdList_.Add(p1.SceneActionIdList_);
			if (SceneActionIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SceneActionIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SceneActionIdList_.Add(p1.SceneActionIdList_);
		}
		if (p1.WordsStrKey.Length != 0)
		{
			WordsStrKey = p1.WordsStrKey;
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
				IsFireDialog = p1.ReadBool();
				break;
			case 32u:
				DialogId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (SceneActionIdList_ == CommonFields.DefaultInts)
				{
					SceneActionIdList_ = CommonFields.TempInts;
					SceneActionIdList_.AddEntriesFrom(p1, _repeated_SceneActionIdList_codec);
					if (SceneActionIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SceneActionIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SceneActionIdList_.AddEntriesFrom(p1, _repeated_SceneActionIdList_codec);
				}
				break;
			case 50u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
