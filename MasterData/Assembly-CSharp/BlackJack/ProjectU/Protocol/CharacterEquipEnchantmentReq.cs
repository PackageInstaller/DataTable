using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterEquipEnchantmentReq : IMessage<CharacterEquipEnchantmentReq>, IMessage, IEquatable<CharacterEquipEnchantmentReq>, IDeepCloneable<CharacterEquipEnchantmentReq>
{
	private static readonly MessageParser<CharacterEquipEnchantmentReq> _parser = new MessageParser<CharacterEquipEnchantmentReq>(() => new CharacterEquipEnchantmentReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int ScrollInstanceIdFieldNumber = 2;

	private long ScrollInstanceId_;

	public const int IsRecycleOldFieldNumber = 3;

	private bool IsRecycleOld_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterEquipEnchantmentReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(18);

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
	public long ScrollInstanceId
	{
		get
		{
			return ScrollInstanceId_;
		}
		set
		{
			ScrollInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRecycleOld
	{
		get
		{
			return IsRecycleOld_;
		}
		set
		{
			IsRecycleOld_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnchantmentReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnchantmentReq(CharacterEquipEnchantmentReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		ScrollInstanceId_ = p1.ScrollInstanceId_;
		IsRecycleOld_ = p1.IsRecycleOld_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnchantmentReq Clone()
	{
		return new CharacterEquipEnchantmentReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterEquipEnchantmentReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterEquipEnchantmentReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (ScrollInstanceId != p1.ScrollInstanceId)
		{
			return false;
		}
		if (IsRecycleOld != p1.IsRecycleOld)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (ScrollInstanceId != 0L)
		{
			num ^= ScrollInstanceId.GetHashCode();
		}
		if (IsRecycleOld)
		{
			num ^= IsRecycleOld.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (ScrollInstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(ScrollInstanceId);
		}
		if (IsRecycleOld)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsRecycleOld);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (ScrollInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ScrollInstanceId);
		}
		if (IsRecycleOld)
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
	public void MergeFrom(CharacterEquipEnchantmentReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.ScrollInstanceId != 0L)
			{
				ScrollInstanceId = p1.ScrollInstanceId;
			}
			if (p1.IsRecycleOld)
			{
				IsRecycleOld = p1.IsRecycleOld;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				ScrollInstanceId = p1.ReadInt64();
				break;
			case 24u:
				IsRecycleOld = p1.ReadBool();
				break;
			}
		}
	}
}
