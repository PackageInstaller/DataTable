using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldEnemyUnitInfo : IMessage<ConfigDataMajorBattleFieldEnemyUnitInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldEnemyUnitInfo>, IDeepCloneable<ConfigDataMajorBattleFieldEnemyUnitInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldEnemyUnitInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldEnemyUnitInfo>(() => new ConfigDataMajorBattleFieldEnemyUnitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int KindFieldNumber = 3;

	private MajorBattleFieldEnemyKind Kind_;

	public const int MembersFieldNumber = 4;

	private static readonly FieldCodec<MajorBattleFieldEnemyMemberItem> _repeated_Members_codec = FieldCodec.ForMessage(34u, MajorBattleFieldEnemyMemberItem.Parser);

	private RepeatedField<MajorBattleFieldEnemyMemberItem> Members_ = CommonFields.DefaultMajorBattleFieldEnemyMemberItems;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldEnemyUnitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldEnemyUnitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MajorBattleFieldEnemyKind Kind
	{
		get
		{
			return Kind_;
		}
		set
		{
			Kind_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MajorBattleFieldEnemyMemberItem> Members => Members_;

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEnemyUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEnemyUnitInfo(ConfigDataMajorBattleFieldEnemyUnitInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Kind_ = p1.Kind_;
		Members_ = p1.Members_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEnemyUnitInfo Clone()
	{
		return new ConfigDataMajorBattleFieldEnemyUnitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldEnemyUnitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldEnemyUnitInfo p1)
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
		if (Kind != p1.Kind)
		{
			return false;
		}
		if (!Members_.Equals(p1.Members_))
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
		if (Kind != MajorBattleFieldEnemyKind.MajorBattleFieldEnemyKind_Unknow)
		{
			num ^= Kind.GetHashCode();
		}
		num ^= Members_.GetHashCode();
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
		if (Kind != MajorBattleFieldEnemyKind.MajorBattleFieldEnemyKind_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Kind);
		}
		Members_.WriteTo(p1, _repeated_Members_codec);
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
		if (Kind != MajorBattleFieldEnemyKind.MajorBattleFieldEnemyKind_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Kind);
		}
		num += Members_.CalculateSize(_repeated_Members_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldEnemyUnitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Kind != MajorBattleFieldEnemyKind.MajorBattleFieldEnemyKind_Unknow)
		{
			Kind = p1.Kind;
		}
		if (Members_ == CommonFields.DefaultMajorBattleFieldEnemyMemberItems)
		{
			Members_ = CommonFields.TempMajorBattleFieldEnemyMemberItems;
			Members_.Add(p1.Members_);
			if (Members_.Count != 0)
			{
				CommonFields.TempMajorBattleFieldEnemyMemberItems = new RepeatedField<MajorBattleFieldEnemyMemberItem>();
			}
			else
			{
				Members_ = CommonFields.DefaultMajorBattleFieldEnemyMemberItems;
			}
		}
		else
		{
			Members_.Add(p1.Members_);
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
				Kind_ = (MajorBattleFieldEnemyKind)p1.ReadEnum();
				break;
			case 34u:
				if (Members_ == CommonFields.DefaultMajorBattleFieldEnemyMemberItems)
				{
					Members_ = CommonFields.TempMajorBattleFieldEnemyMemberItems;
					Members_.AddEntriesFrom(p1, _repeated_Members_codec);
					if (Members_.Count != 0)
					{
						CommonFields.TempMajorBattleFieldEnemyMemberItems = new RepeatedField<MajorBattleFieldEnemyMemberItem>();
					}
					else
					{
						Members_ = CommonFields.DefaultMajorBattleFieldEnemyMemberItems;
					}
				}
				else
				{
					Members_.AddEntriesFrom(p1, _repeated_Members_codec);
				}
				break;
			}
		}
	}
}
