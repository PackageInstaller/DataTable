using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattlePVE4ArenaLocalParams : IMessage<ProBattlePVE4ArenaLocalParams>, IMessage, IEquatable<ProBattlePVE4ArenaLocalParams>, IDeepCloneable<ProBattlePVE4ArenaLocalParams>
{
	private static readonly MessageParser<ProBattlePVE4ArenaLocalParams> _parser = new MessageParser<ProBattlePVE4ArenaLocalParams>(() => new ProBattlePVE4ArenaLocalParams());

	private UnknownFieldSet _unknownFields;

	public const int IsAutoBattleFieldNumber = 2;

	private bool IsAutoBattle_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattlePVE4ArenaLocalParams> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(130);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsAutoBattle
	{
		get
		{
			return IsAutoBattle_;
		}
		set
		{
			IsAutoBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattlePVE4ArenaLocalParams()
	{
	}

	[DebuggerNonUserCode]
	public ProBattlePVE4ArenaLocalParams(ProBattlePVE4ArenaLocalParams _1)
		: this()
	{
		IsAutoBattle_ = _1.IsAutoBattle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattlePVE4ArenaLocalParams Clone()
	{
		return new ProBattlePVE4ArenaLocalParams(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattlePVE4ArenaLocalParams);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattlePVE4ArenaLocalParams _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsAutoBattle != _1.IsAutoBattle)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsAutoBattle)
		{
			num ^= IsAutoBattle.GetHashCode();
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
		if (IsAutoBattle)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsAutoBattle);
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
		if (IsAutoBattle)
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
	public void MergeFrom(ProBattlePVE4ArenaLocalParams _1)
	{
		if (_1 != null)
		{
			if (_1.IsAutoBattle)
			{
				IsAutoBattle = _1.IsAutoBattle;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				IsAutoBattle = _1.ReadBool();
			}
		}
	}
}
