using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleViewDefFormationInfoReq : IMessage<GuildBattleViewDefFormationInfoReq>, IMessage, IEquatable<GuildBattleViewDefFormationInfoReq>, IDeepCloneable<GuildBattleViewDefFormationInfoReq>
{
	private static readonly MessageParser<GuildBattleViewDefFormationInfoReq> _parser = new MessageParser<GuildBattleViewDefFormationInfoReq>(() => new GuildBattleViewDefFormationInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetGuildIdFieldNumber = 1;

	private ulong TargetGuildId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleViewDefFormationInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong TargetGuildId
	{
		get
		{
			return TargetGuildId_;
		}
		set
		{
			TargetGuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoReq(GuildBattleViewDefFormationInfoReq p1)
		: this()
	{
		TargetGuildId_ = p1.TargetGuildId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoReq Clone()
	{
		return new GuildBattleViewDefFormationInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleViewDefFormationInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleViewDefFormationInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TargetGuildId != p1.TargetGuildId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetGuildId != 0L)
		{
			num ^= TargetGuildId.GetHashCode();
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
		if (TargetGuildId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(TargetGuildId);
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
		if (TargetGuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TargetGuildId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleViewDefFormationInfoReq p1)
	{
		if (p1 != null)
		{
			if (p1.TargetGuildId != 0L)
			{
				TargetGuildId = p1.TargetGuildId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				TargetGuildId = p1.ReadUInt64();
			}
		}
	}
}
