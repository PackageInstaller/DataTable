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
	public ConfigDataBattleSceneActionGroup(ConfigDataBattleSceneActionGroup p1)
		: this()
	{
		ID_ = p1.ID_;
		ActionIdList_ = p1.ActionIdList_.Clone();
		ExcludeID_ = p1.ExcludeID_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneActionGroup Clone()
	{
		return new ConfigDataBattleSceneActionGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleSceneActionGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneActionGroup p1)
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
		if (!ActionIdList_.Equals(p1.ActionIdList_))
		{
			return false;
		}
		if (!ExcludeID_.Equals(p1.ExcludeID_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		ActionIdList_.WriteTo(p1, _repeated_ActionIdList_codec);
		ExcludeID_.WriteTo(p1, _repeated_ExcludeID_codec);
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
		num += ActionIdList_.CalculateSize(_repeated_ActionIdList_codec);
		num += ExcludeID_.CalculateSize(_repeated_ExcludeID_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneActionGroup p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ActionIdList_ == CommonFields.DefaultInts)
		{
			ActionIdList_ = CommonFields.TempInts;
			ActionIdList_.Add(p1.ActionIdList_);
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
			ActionIdList_.Add(p1.ActionIdList_);
		}
		if (ExcludeID_ == CommonFields.DefaultInts)
		{
			ExcludeID_ = CommonFields.TempInts;
			ExcludeID_.Add(p1.ExcludeID_);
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
			ExcludeID_.Add(p1.ExcludeID_);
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
			case 26u:
				if (ActionIdList_ == CommonFields.DefaultInts)
				{
					ActionIdList_ = CommonFields.TempInts;
					ActionIdList_.AddEntriesFrom(p1, _repeated_ActionIdList_codec);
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
					ActionIdList_.AddEntriesFrom(p1, _repeated_ActionIdList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ExcludeID_ == CommonFields.DefaultInts)
				{
					ExcludeID_ = CommonFields.TempInts;
					ExcludeID_.AddEntriesFrom(p1, _repeated_ExcludeID_codec);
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
					ExcludeID_.AddEntriesFrom(p1, _repeated_ExcludeID_codec);
				}
				break;
			}
		}
	}
}
