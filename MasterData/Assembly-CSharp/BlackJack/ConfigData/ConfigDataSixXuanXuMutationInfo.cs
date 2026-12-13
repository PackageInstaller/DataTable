using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSixXuanXuMutationInfo : IMessage<ConfigDataSixXuanXuMutationInfo>, IMessage, IEquatable<ConfigDataSixXuanXuMutationInfo>, IDeepCloneable<ConfigDataSixXuanXuMutationInfo>
{
	private static readonly MessageParser<ConfigDataSixXuanXuMutationInfo> _parser = new MessageParser<ConfigDataSixXuanXuMutationInfo>(() => new ConfigDataSixXuanXuMutationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackBatteAssistIdFieldNumber = 3;

	private int AttackBatteAssistId_;

	public const int DefendBatteAssistIdFieldNumber = 4;

	private int DefendBatteAssistId_;

	public const int BattleEffectIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BattleEffectIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> BattleEffectIdList_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSixXuanXuMutationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSixXuanXuMutationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int AttackBatteAssistId
	{
		get
		{
			return AttackBatteAssistId_;
		}
		set
		{
			AttackBatteAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendBatteAssistId
	{
		get
		{
			return DefendBatteAssistId_;
		}
		set
		{
			DefendBatteAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleEffectIdList => BattleEffectIdList_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuMutationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuMutationInfo(ConfigDataSixXuanXuMutationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AttackBatteAssistId_ = _1.AttackBatteAssistId_;
		DefendBatteAssistId_ = _1.DefendBatteAssistId_;
		BattleEffectIdList_ = _1.BattleEffectIdList_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuMutationInfo Clone()
	{
		return new ConfigDataSixXuanXuMutationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSixXuanXuMutationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuMutationInfo _1)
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
		if (AttackBatteAssistId != _1.AttackBatteAssistId)
		{
			return false;
		}
		if (DefendBatteAssistId != _1.DefendBatteAssistId)
		{
			return false;
		}
		if (!BattleEffectIdList_.Equals(_1.BattleEffectIdList_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (AttackBatteAssistId != 0)
		{
			num ^= AttackBatteAssistId.GetHashCode();
		}
		if (DefendBatteAssistId != 0)
		{
			num ^= DefendBatteAssistId.GetHashCode();
		}
		num ^= BattleEffectIdList_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (AttackBatteAssistId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AttackBatteAssistId);
		}
		if (DefendBatteAssistId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DefendBatteAssistId);
		}
		BattleEffectIdList_.WriteTo(_1, _repeated_BattleEffectIdList_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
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
		if (AttackBatteAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackBatteAssistId);
		}
		if (DefendBatteAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendBatteAssistId);
		}
		num += BattleEffectIdList_.CalculateSize(_repeated_BattleEffectIdList_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSixXuanXuMutationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.AttackBatteAssistId != 0)
		{
			AttackBatteAssistId = _1.AttackBatteAssistId;
		}
		if (_1.DefendBatteAssistId != 0)
		{
			DefendBatteAssistId = _1.DefendBatteAssistId;
		}
		if (BattleEffectIdList_ == CommonFields.DefaultInts)
		{
			BattleEffectIdList_ = CommonFields.TempInts;
			BattleEffectIdList_.Add(_1.BattleEffectIdList_);
			if (BattleEffectIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleEffectIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleEffectIdList_.Add(_1.BattleEffectIdList_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				AttackBatteAssistId = _1.ReadInt32();
				break;
			case 32u:
				DefendBatteAssistId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (BattleEffectIdList_ == CommonFields.DefaultInts)
				{
					BattleEffectIdList_ = CommonFields.TempInts;
					BattleEffectIdList_.AddEntriesFrom(_1, _repeated_BattleEffectIdList_codec);
					if (BattleEffectIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleEffectIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleEffectIdList_.AddEntriesFrom(_1, _repeated_BattleEffectIdList_codec);
				}
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
