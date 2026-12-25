using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterAchievementUseTicketReq : IMessage<CharacterAchievementUseTicketReq>, IMessage, IEquatable<CharacterAchievementUseTicketReq>, IDeepCloneable<CharacterAchievementUseTicketReq>
{
	private static readonly MessageParser<CharacterAchievementUseTicketReq> _parser = new MessageParser<CharacterAchievementUseTicketReq>(() => new CharacterAchievementUseTicketReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int AchievementIdFieldNumber = 3;

	private int AchievementId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterAchievementUseTicketReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(92);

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
	public int AchievementId
	{
		get
		{
			return AchievementId_;
		}
		set
		{
			AchievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterAchievementUseTicketReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterAchievementUseTicketReq(CharacterAchievementUseTicketReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		AchievementId_ = p1.AchievementId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterAchievementUseTicketReq Clone()
	{
		return new CharacterAchievementUseTicketReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterAchievementUseTicketReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterAchievementUseTicketReq p1)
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
		if (AchievementId != p1.AchievementId)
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
		if (AchievementId != 0)
		{
			num ^= AchievementId.GetHashCode();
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
		if (AchievementId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AchievementId);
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
		if (AchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterAchievementUseTicketReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.AchievementId != 0)
			{
				AchievementId = p1.AchievementId;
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
				AchievementId = p1.ReadInt32();
				break;
			}
		}
	}
}
