using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaOpponentAttackReq : IMessage<ArenaOpponentAttackReq>, IMessage, IEquatable<ArenaOpponentAttackReq>, IDeepCloneable<ArenaOpponentAttackReq>
{
	private static readonly MessageParser<ArenaOpponentAttackReq> _parser = new MessageParser<ArenaOpponentAttackReq>(() => new ArenaOpponentAttackReq());

	private UnknownFieldSet _unknownFields;

	public const int AutoBattleFieldNumber = 1;

	private bool AutoBattle_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaOpponentAttackReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool AutoBattle
	{
		get
		{
			return AutoBattle_;
		}
		set
		{
			AutoBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaOpponentAttackReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaOpponentAttackReq(ArenaOpponentAttackReq p1)
		: this()
	{
		AutoBattle_ = p1.AutoBattle_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentAttackReq Clone()
	{
		return new ArenaOpponentAttackReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaOpponentAttackReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentAttackReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AutoBattle != p1.AutoBattle)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AutoBattle)
		{
			num ^= AutoBattle.GetHashCode();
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
		if (AutoBattle)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(AutoBattle);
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
		if (AutoBattle)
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
	public void MergeFrom(ArenaOpponentAttackReq p1)
	{
		if (p1 != null)
		{
			if (p1.AutoBattle)
			{
				AutoBattle = p1.AutoBattle;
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
				AutoBattle = p1.ReadBool();
			}
		}
	}
}
