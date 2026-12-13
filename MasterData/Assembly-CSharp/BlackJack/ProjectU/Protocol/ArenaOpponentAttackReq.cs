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
	public ArenaOpponentAttackReq(ArenaOpponentAttackReq _1)
		: this()
	{
		AutoBattle_ = _1.AutoBattle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentAttackReq Clone()
	{
		return new ArenaOpponentAttackReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaOpponentAttackReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentAttackReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AutoBattle != _1.AutoBattle)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AutoBattle)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(AutoBattle);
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
	public void MergeFrom(ArenaOpponentAttackReq _1)
	{
		if (_1 != null)
		{
			if (_1.AutoBattle)
			{
				AutoBattle = _1.AutoBattle;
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
				AutoBattle = _1.ReadBool();
			}
		}
	}
}
