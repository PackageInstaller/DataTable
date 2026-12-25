using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterEquipEnchantmentAck : IMessage<CharacterEquipEnchantmentAck>, IMessage, IEquatable<CharacterEquipEnchantmentAck>, IDeepCloneable<CharacterEquipEnchantmentAck>
{
	private static readonly MessageParser<CharacterEquipEnchantmentAck> _parser = new MessageParser<CharacterEquipEnchantmentAck>(() => new CharacterEquipEnchantmentAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int ScrollInstanceIdFieldNumber = 3;

	private long ScrollInstanceId_;

	public const int IsRecycleOldFieldNumber = 4;

	private bool IsRecycleOld_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterEquipEnchantmentAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public CharacterEquipEnchantmentAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnchantmentAck(CharacterEquipEnchantmentAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharId_ = p1.CharId_;
		ScrollInstanceId_ = p1.ScrollInstanceId_;
		IsRecycleOld_ = p1.IsRecycleOld_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnchantmentAck Clone()
	{
		return new CharacterEquipEnchantmentAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterEquipEnchantmentAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterEquipEnchantmentAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
		}
		if (ScrollInstanceId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(ScrollInstanceId);
		}
		if (IsRecycleOld)
		{
			p1.WriteRawTag(32);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(CharacterEquipEnchantmentAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CharId = p1.ReadInt32();
				break;
			case 24u:
				ScrollInstanceId = p1.ReadInt64();
				break;
			case 32u:
				IsRecycleOld = p1.ReadBool();
				break;
			}
		}
	}
}
