using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueCharacter : IMessage<ConfigDataCliqueCharacter>, IMessage, IEquatable<ConfigDataCliqueCharacter>, IDeepCloneable<ConfigDataCliqueCharacter>
{
	public int ManualId;

	private static readonly MessageParser<ConfigDataCliqueCharacter> _parser = new MessageParser<ConfigDataCliqueCharacter>(() => new ConfigDataCliqueCharacter());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnLockConditionFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnLockCondition_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnLockCondition_ = CommonFields.DefaultConditionInfos;

	public const int DeadConditionFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_DeadCondition_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> DeadCondition_ = CommonFields.DefaultConditionInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueCharacter> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueCharacterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnLockCondition => UnLockCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> DeadCondition => DeadCondition_;

	[DebuggerNonUserCode]
	public ConfigDataCliqueCharacter()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueCharacter(ConfigDataCliqueCharacter _1)
		: this()
	{
		ID_ = _1.ID_;
		UnLockCondition_ = _1.UnLockCondition_.Clone();
		DeadCondition_ = _1.DeadCondition_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueCharacter Clone()
	{
		return new ConfigDataCliqueCharacter(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueCharacter);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueCharacter _1)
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
		if (!UnLockCondition_.Equals(_1.UnLockCondition_))
		{
			return false;
		}
		if (!DeadCondition_.Equals(_1.DeadCondition_))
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
		num ^= UnLockCondition_.GetHashCode();
		num ^= DeadCondition_.GetHashCode();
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
		UnLockCondition_.WriteTo(_1, _repeated_UnLockCondition_codec);
		DeadCondition_.WriteTo(_1, _repeated_DeadCondition_codec);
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
		num += UnLockCondition_.CalculateSize(_repeated_UnLockCondition_codec);
		num += DeadCondition_.CalculateSize(_repeated_DeadCondition_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueCharacter _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnLockCondition_ = CommonFields.TempConditionInfos;
			UnLockCondition_.Add(_1.UnLockCondition_);
			if (UnLockCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnLockCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnLockCondition_.Add(_1.UnLockCondition_);
		}
		if (DeadCondition_ == CommonFields.DefaultConditionInfos)
		{
			DeadCondition_ = CommonFields.TempConditionInfos;
			DeadCondition_.Add(_1.DeadCondition_);
			if (DeadCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				DeadCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			DeadCondition_.Add(_1.DeadCondition_);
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
			case 26u:
				if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnLockCondition_ = CommonFields.TempConditionInfos;
					UnLockCondition_.AddEntriesFrom(_1, _repeated_UnLockCondition_codec);
					if (UnLockCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnLockCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnLockCondition_.AddEntriesFrom(_1, _repeated_UnLockCondition_codec);
				}
				break;
			case 34u:
				if (DeadCondition_ == CommonFields.DefaultConditionInfos)
				{
					DeadCondition_ = CommonFields.TempConditionInfos;
					DeadCondition_.AddEntriesFrom(_1, _repeated_DeadCondition_codec);
					if (DeadCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						DeadCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					DeadCondition_.AddEntriesFrom(_1, _repeated_DeadCondition_codec);
				}
				break;
			}
		}
	}
}
