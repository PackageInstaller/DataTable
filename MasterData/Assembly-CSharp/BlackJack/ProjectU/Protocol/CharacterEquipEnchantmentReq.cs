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
	public CharacterEquipEnchantmentReq(CharacterEquipEnchantmentReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		ScrollInstanceId_ = _1.ScrollInstanceId_;
		IsRecycleOld_ = _1.IsRecycleOld_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnchantmentReq Clone()
	{
		return new CharacterEquipEnchantmentReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterEquipEnchantmentReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterEquipEnchantmentReq _1)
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
		if (ScrollInstanceId != _1.ScrollInstanceId)
		{
			return false;
		}
		if (IsRecycleOld != _1.IsRecycleOld)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (ScrollInstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(ScrollInstanceId);
		}
		if (IsRecycleOld)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsRecycleOld);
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
	public void MergeFrom(CharacterEquipEnchantmentReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.ScrollInstanceId != 0L)
			{
				ScrollInstanceId = _1.ScrollInstanceId;
			}
			if (_1.IsRecycleOld)
			{
				IsRecycleOld = _1.IsRecycleOld;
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
				ScrollInstanceId = _1.ReadInt64();
				break;
			case 24u:
				IsRecycleOld = _1.ReadBool();
				break;
			}
		}
	}
}
