using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterFastUpgradeReq : IMessage<CharacterFastUpgradeReq>, IMessage, IEquatable<CharacterFastUpgradeReq>, IDeepCloneable<CharacterFastUpgradeReq>
{
	private static readonly MessageParser<CharacterFastUpgradeReq> _parser = new MessageParser<CharacterFastUpgradeReq>(() => new CharacterFastUpgradeReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int CharLevelFieldNumber = 3;

	private int CharLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterFastUpgradeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(96);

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
	public int CharLevel
	{
		get
		{
			return CharLevel_;
		}
		set
		{
			CharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterFastUpgradeReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterFastUpgradeReq(CharacterFastUpgradeReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		CharLevel_ = p1.CharLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterFastUpgradeReq Clone()
	{
		return new CharacterFastUpgradeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterFastUpgradeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterFastUpgradeReq p1)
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
		if (CharLevel != p1.CharLevel)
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
		if (CharLevel != 0)
		{
			num ^= CharLevel.GetHashCode();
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
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
		}
		if (CharLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharLevel);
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
		if (CharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterFastUpgradeReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.CharLevel != 0)
			{
				CharLevel = p1.CharLevel;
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
			case 16u:
				CharId = p1.ReadInt32();
				break;
			case 24u:
				CharLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
