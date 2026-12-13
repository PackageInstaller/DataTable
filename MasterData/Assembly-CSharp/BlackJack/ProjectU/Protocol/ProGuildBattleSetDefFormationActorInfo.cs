using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleSetDefFormationActorInfo : IMessage<ProGuildBattleSetDefFormationActorInfo>, IMessage, IEquatable<ProGuildBattleSetDefFormationActorInfo>, IDeepCloneable<ProGuildBattleSetDefFormationActorInfo>
{
	private static readonly MessageParser<ProGuildBattleSetDefFormationActorInfo> _parser = new MessageParser<ProGuildBattleSetDefFormationActorInfo>(() => new ProGuildBattleSetDefFormationActorInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int ActionPositionIndexFieldNumber = 2;

	private int ActionPositionIndex_;

	public const int ActionValueFieldNumber = 3;

	private int ActionValue_;

	public const int SelectActiveSkillsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SelectActiveSkills_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> SelectActiveSkills_ = new RepeatedField<int>();

	public const int SelectPassiveSkillsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_SelectPassiveSkills_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> SelectPassiveSkills_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleSetDefFormationActorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(260);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActionPositionIndex
	{
		get
		{
			return ActionPositionIndex_;
		}
		set
		{
			ActionPositionIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActionValue
	{
		get
		{
			return ActionValue_;
		}
		set
		{
			ActionValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectActiveSkills => SelectActiveSkills_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectPassiveSkills => SelectPassiveSkills_;

	[DebuggerNonUserCode]
	public ProGuildBattleSetDefFormationActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleSetDefFormationActorInfo(ProGuildBattleSetDefFormationActorInfo _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		ActionPositionIndex_ = _1.ActionPositionIndex_;
		ActionValue_ = _1.ActionValue_;
		SelectActiveSkills_ = _1.SelectActiveSkills_.Clone();
		SelectPassiveSkills_ = _1.SelectPassiveSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleSetDefFormationActorInfo Clone()
	{
		return new ProGuildBattleSetDefFormationActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleSetDefFormationActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleSetDefFormationActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (ActionPositionIndex != _1.ActionPositionIndex)
		{
			return false;
		}
		if (ActionValue != _1.ActionValue)
		{
			return false;
		}
		if (!SelectActiveSkills_.Equals(_1.SelectActiveSkills_))
		{
			return false;
		}
		if (!SelectPassiveSkills_.Equals(_1.SelectPassiveSkills_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (ActionPositionIndex != 0)
		{
			num ^= ActionPositionIndex.GetHashCode();
		}
		if (ActionValue != 0)
		{
			num ^= ActionValue.GetHashCode();
		}
		num ^= SelectActiveSkills_.GetHashCode();
		num ^= SelectPassiveSkills_.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		if (ActionPositionIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActionPositionIndex);
		}
		if (ActionValue != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActionValue);
		}
		SelectActiveSkills_.WriteTo(_1, _repeated_SelectActiveSkills_codec);
		SelectPassiveSkills_.WriteTo(_1, _repeated_SelectPassiveSkills_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (ActionPositionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionPositionIndex);
		}
		if (ActionValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionValue);
		}
		num += SelectActiveSkills_.CalculateSize(_repeated_SelectActiveSkills_codec);
		num += SelectPassiveSkills_.CalculateSize(_repeated_SelectPassiveSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleSetDefFormationActorInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.ActionPositionIndex != 0)
			{
				ActionPositionIndex = _1.ActionPositionIndex;
			}
			if (_1.ActionValue != 0)
			{
				ActionValue = _1.ActionValue;
			}
			SelectActiveSkills_.Add(_1.SelectActiveSkills_);
			SelectPassiveSkills_.Add(_1.SelectPassiveSkills_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				CharacterId = _1.ReadInt32();
				break;
			case 16u:
				ActionPositionIndex = _1.ReadInt32();
				break;
			case 24u:
				ActionValue = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				SelectActiveSkills_.AddEntriesFrom(_1, _repeated_SelectActiveSkills_codec);
				break;
			case 40u:
			case 42u:
				SelectPassiveSkills_.AddEntriesFrom(_1, _repeated_SelectPassiveSkills_codec);
				break;
			}
		}
	}
}
