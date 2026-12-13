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
	public GuildBattleViewDefFormationInfoReq(GuildBattleViewDefFormationInfoReq _1)
		: this()
	{
		TargetGuildId_ = _1.TargetGuildId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoReq Clone()
	{
		return new GuildBattleViewDefFormationInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleViewDefFormationInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleViewDefFormationInfoReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetGuildId != _1.TargetGuildId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TargetGuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(TargetGuildId);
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
	public void MergeFrom(GuildBattleViewDefFormationInfoReq _1)
	{
		if (_1 != null)
		{
			if (_1.TargetGuildId != 0L)
			{
				TargetGuildId = _1.TargetGuildId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				TargetGuildId = _1.ReadUInt64();
			}
		}
	}
}
