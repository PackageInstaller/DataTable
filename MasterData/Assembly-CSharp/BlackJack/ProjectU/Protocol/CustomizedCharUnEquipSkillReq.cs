using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharUnEquipSkillReq : IMessage<CustomizedCharUnEquipSkillReq>, IMessage, IEquatable<CustomizedCharUnEquipSkillReq>, IDeepCloneable<CustomizedCharUnEquipSkillReq>
{
	private static readonly MessageParser<CustomizedCharUnEquipSkillReq> _parser = new MessageParser<CustomizedCharUnEquipSkillReq>(() => new CustomizedCharUnEquipSkillReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkillIdFieldNumber = 2;

	private int SkillId_;

	public const int ActiveFieldNumber = 3;

	private bool Active_;

	public const int FromBattleFieldNumber = 4;

	private bool FromBattle_;

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharUnEquipSkillReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Active
	{
		get
		{
			return Active_;
		}
		set
		{
			Active_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FromBattle
	{
		get
		{
			return FromBattle_;
		}
		set
		{
			FromBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipSkillReq()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipSkillReq(CustomizedCharUnEquipSkillReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SkillId_ = _1.SkillId_;
		Active_ = _1.Active_;
		FromBattle_ = _1.FromBattle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipSkillReq Clone()
	{
		return new CustomizedCharUnEquipSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CustomizedCharUnEquipSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharUnEquipSkillReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SkillId != _1.SkillId)
		{
			return false;
		}
		if (Active != _1.Active)
		{
			return false;
		}
		if (FromBattle != _1.FromBattle)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (Active)
		{
			num ^= Active.GetHashCode();
		}
		if (FromBattle)
		{
			num ^= FromBattle.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (SkillId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SkillId);
		}
		if (Active)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(Active);
		}
		if (FromBattle)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(FromBattle);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (Active)
		{
			num += 2;
		}
		if (FromBattle)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharUnEquipSkillReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SkillId != 0)
			{
				SkillId = _1.SkillId;
			}
			if (_1.Active)
			{
				Active = _1.Active;
			}
			if (_1.FromBattle)
			{
				FromBattle = _1.FromBattle;
			}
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				SkillId = _1.ReadInt32();
				break;
			case 24u:
				Active = _1.ReadBool();
				break;
			case 32u:
				FromBattle = _1.ReadBool();
				break;
			}
		}
	}
}
