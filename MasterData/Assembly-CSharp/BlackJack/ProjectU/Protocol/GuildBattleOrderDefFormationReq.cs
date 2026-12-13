using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleOrderDefFormationReq : IMessage<GuildBattleOrderDefFormationReq>, IMessage, IEquatable<GuildBattleOrderDefFormationReq>, IDeepCloneable<GuildBattleOrderDefFormationReq>
{
	private static readonly MessageParser<GuildBattleOrderDefFormationReq> _parser = new MessageParser<GuildBattleOrderDefFormationReq>(() => new GuildBattleOrderDefFormationReq());

	private UnknownFieldSet _unknownFields;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleOrderDefFormationReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public GuildBattleOrderDefFormationReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleOrderDefFormationReq(GuildBattleOrderDefFormationReq _1)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleOrderDefFormationReq Clone()
	{
		return new GuildBattleOrderDefFormationReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleOrderDefFormationReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleOrderDefFormationReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleOrderDefFormationReq _1)
	{
		if (_1 != null)
		{
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		while (_1.ReadTag() != 0)
		{
			_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
		}
	}
}
