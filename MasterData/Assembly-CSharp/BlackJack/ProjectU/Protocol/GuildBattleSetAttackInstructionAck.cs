using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSetAttackInstructionAck : IMessage<GuildBattleSetAttackInstructionAck>, IMessage, IEquatable<GuildBattleSetAttackInstructionAck>, IDeepCloneable<GuildBattleSetAttackInstructionAck>
{
	private static readonly MessageParser<GuildBattleSetAttackInstructionAck> _parser = new MessageParser<GuildBattleSetAttackInstructionAck>(() => new GuildBattleSetAttackInstructionAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GuildIdFieldNumber = 2;

	private ulong GuildId_;

	public const int InstructionIdFieldNumber = 3;

	private int InstructionId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSetAttackInstructionAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(41);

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
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InstructionId
	{
		get
		{
			return InstructionId_;
		}
		set
		{
			InstructionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAttackInstructionAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAttackInstructionAck(GuildBattleSetAttackInstructionAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GuildId_ = p1.GuildId_;
		InstructionId_ = p1.InstructionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAttackInstructionAck Clone()
	{
		return new GuildBattleSetAttackInstructionAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSetAttackInstructionAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetAttackInstructionAck p1)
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
		if (GuildId != p1.GuildId)
		{
			return false;
		}
		if (InstructionId != p1.InstructionId)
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
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (InstructionId != 0)
		{
			num ^= InstructionId.GetHashCode();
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
		if (GuildId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(GuildId);
		}
		if (InstructionId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InstructionId);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (InstructionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstructionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleSetAttackInstructionAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.GuildId != 0L)
			{
				GuildId = p1.GuildId;
			}
			if (p1.InstructionId != 0)
			{
				InstructionId = p1.InstructionId;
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
				GuildId = p1.ReadUInt64();
				break;
			case 24u:
				InstructionId = p1.ReadInt32();
				break;
			}
		}
	}
}
