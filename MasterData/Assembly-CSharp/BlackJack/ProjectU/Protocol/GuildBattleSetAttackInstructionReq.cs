using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSetAttackInstructionReq : IMessage<GuildBattleSetAttackInstructionReq>, IMessage, IEquatable<GuildBattleSetAttackInstructionReq>, IDeepCloneable<GuildBattleSetAttackInstructionReq>
{
	private static readonly MessageParser<GuildBattleSetAttackInstructionReq> _parser = new MessageParser<GuildBattleSetAttackInstructionReq>(() => new GuildBattleSetAttackInstructionReq());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	public const int InstructionIdFieldNumber = 2;

	private int InstructionId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSetAttackInstructionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GuildBattleSetAttackInstructionReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAttackInstructionReq(GuildBattleSetAttackInstructionReq _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		InstructionId_ = _1.InstructionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAttackInstructionReq Clone()
	{
		return new GuildBattleSetAttackInstructionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleSetAttackInstructionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetAttackInstructionReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (InstructionId != _1.InstructionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GuildId);
		}
		if (InstructionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(InstructionId);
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
	public void MergeFrom(GuildBattleSetAttackInstructionReq _1)
	{
		if (_1 != null)
		{
			if (_1.GuildId != 0L)
			{
				GuildId = _1.GuildId;
			}
			if (_1.InstructionId != 0)
			{
				InstructionId = _1.InstructionId;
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
				GuildId = _1.ReadUInt64();
				break;
			case 16u:
				InstructionId = _1.ReadInt32();
				break;
			}
		}
	}
}
