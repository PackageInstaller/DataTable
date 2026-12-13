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

	public string Words => ConfigDataUtils._0024kGb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDialogChooseItem()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogChooseItem(ConfigDataDialogChooseItem _1)
		: this()
	{
		ID_ = _1.ID_;
		IsFireDialog_ = _1.IsFireDialog_;
		DialogId_ = _1.DialogId_;
		SceneActionIdList_ = _1.SceneActionIdList_.Clone();
		WordsStrKey_ = _1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogChooseItem Clone()
	{
		return new ConfigDataDialogChooseItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDialogChooseItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogChooseItem _1)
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
		if (IsFireDialog != _1.IsFireDialog)
		{
			return false;
		}
		if (DialogId != _1.DialogId)
		{
			return false;
		}
		if (!SceneActionIdList_.Equals(_1.SceneActionIdList_))
		{
			return false;
		}
		if (WordsStrKey != _1.WordsStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (IsFireDialog)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsFireDialog);
		}
		if (DialogId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DialogId);
		}
		SceneActionIdList_.WriteTo(_1, _repeated_SceneActionIdList_codec);
		if (WordsStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(WordsStrKey);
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
	public void MergeFrom(ConfigDataDialogChooseItem _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.IsFireDialog)
		{
			IsFireDialog = _1.IsFireDialog;
		}
		if (_1.DialogId != 0)
		{
			DialogId = _1.DialogId;
		}
		if (SceneActionIdList_ == CommonFields.DefaultInts)
		{
			SceneActionIdList_ = CommonFields.TempInts;
			SceneActionIdList_.Add(_1.SceneActionIdList_);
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
			SceneActionIdList_.Add(_1.SceneActionIdList_);
		}
		if (_1.WordsStrKey.Length != 0)
		{
			WordsStrKey = _1.WordsStrKey;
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
				IsFireDialog = _1.ReadBool();
				break;
			case 32u:
				DialogId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (SceneActionIdList_ == CommonFields.DefaultInts)
				{
					SceneActionIdList_ = CommonFields.TempInts;
					SceneActionIdList_.AddEntriesFrom(_1, _repeated_SceneActionIdList_codec);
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
					SceneActionIdList_.AddEntriesFrom(_1, _repeated_SceneActionIdList_codec);
				}
				break;
			case 50u:
				WordsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
