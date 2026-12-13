using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaSelectDefendBattleMapReq : IMessage<ArenaSelectDefendBattleMapReq>, IMessage, IEquatable<ArenaSelectDefendBattleMapReq>, IDeepCloneable<ArenaSelectDefendBattleMapReq>
{
	private static readonly MessageParser<ArenaSelectDefendBattleMapReq> _parser = new MessageParser<ArenaSelectDefendBattleMapReq>(() => new ArenaSelectDefendBattleMapReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleMapIdFieldNumber = 1;

	private int BattleMapId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaSelectDefendBattleMapReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleMapId
	{
		get
		{
			return BattleMapId_;
		}
		set
		{
			BattleMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaSelectDefendBattleMapReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaSelectDefendBattleMapReq(ArenaSelectDefendBattleMapReq _1)
		: this()
	{
		BattleMapId_ = _1.BattleMapId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaSelectDefendBattleMapReq Clone()
	{
		return new ArenaSelectDefendBattleMapReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaSelectDefendBattleMapReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaSelectDefendBattleMapReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleMapId != _1.BattleMapId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleMapId != 0)
		{
			num ^= BattleMapId.GetHashCode();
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
		if (BattleMapId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BattleMapId);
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
		if (BattleMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleMapId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaSelectDefendBattleMapReq _1)
	{
		if (_1 != null)
		{
			if (_1.BattleMapId != 0)
			{
				BattleMapId = _1.BattleMapId;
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
				BattleMapId = _1.ReadInt32();
			}
		}
	}
}
