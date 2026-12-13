using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneActionGroup : IMessage<ConfigDataBattleSceneActionGroup>, IMessage, IEquatable<ConfigDataBattleSceneActionGroup>, IDeepCloneable<ConfigDataBattleSceneActionGroup>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public List<ConfigDataBattleSceneActionInfo> SceneActionList = new List<ConfigDataBattleSceneActionInfo>();

	private static readonly MessageParser<ConfigDataBattleSceneActionGroup> _parser = new MessageParser<ConfigDataBattleSceneActionGroup>(() => new ConfigDataBattleSceneActionGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActionIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ActionIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ActionIdList_ = CommonFields.DefaultInts;

	public const int ExcludeIDFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ExcludeID_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ExcludeID_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneActionGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneActionGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ActionIdList => ActionIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExcludeID => ExcludeID_;

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionGroup(ConfigDataBattleSceneActionGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		ActionIdList_ = _1.ActionIdList_.Clone();
		ExcludeID_ = _1.ExcludeID_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionGroup Clone()
	{
		return new ConfigDataBattleSceneActionGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleSceneActionGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneActionGroup _1)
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
		if (!ActionIdList_.Equals(_1.ActionIdList_))
		{
			return false;
		}
		if (!ExcludeID_.Equals(_1.ExcludeID_))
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
		num ^= ActionIdList_.GetHashCode();
		num ^= ExcludeID_.GetHashCode();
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
		ActionIdList_.WriteTo(_1, _repeated_ActionIdList_codec);
		ExcludeID_.WriteTo(_1, _repeated_ExcludeID_codec);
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
		num += ActionIdList_.CalculateSize(_repeated_ActionIdList_codec);
		num += ExcludeID_.CalculateSize(_repeated_ExcludeID_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneActionGroup _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ActionIdList_ == CommonFields.DefaultInts)
		{
			ActionIdList_ = CommonFields.TempInts;
			ActionIdList_.Add(_1.ActionIdList_);
			if (ActionIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActionIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActionIdList_.Add(_1.ActionIdList_);
		}
		if (ExcludeID_ == CommonFields.DefaultInts)
		{
			ExcludeID_ = CommonFields.TempInts;
			ExcludeID_.Add(_1.ExcludeID_);
			if (ExcludeID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExcludeID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExcludeID_.Add(_1.ExcludeID_);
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
			case 26u:
				if (ActionIdList_ == CommonFields.DefaultInts)
				{
					ActionIdList_ = CommonFields.TempInts;
					ActionIdList_.AddEntriesFrom(_1, _repeated_ActionIdList_codec);
					if (ActionIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActionIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActionIdList_.AddEntriesFrom(_1, _repeated_ActionIdList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ExcludeID_ == CommonFields.DefaultInts)
				{
					ExcludeID_ = CommonFields.TempInts;
					ExcludeID_.AddEntriesFrom(_1, _repeated_ExcludeID_codec);
					if (ExcludeID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExcludeID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExcludeID_.AddEntriesFrom(_1, _repeated_ExcludeID_codec);
				}
				break;
			}
		}
	}
}
