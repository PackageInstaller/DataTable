using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaOpponentRevengeReq : IMessage<ArenaOpponentRevengeReq>, IMessage, IEquatable<ArenaOpponentRevengeReq>, IDeepCloneable<ArenaOpponentRevengeReq>
{
	private static readonly MessageParser<ArenaOpponentRevengeReq> _parser = new MessageParser<ArenaOpponentRevengeReq>(() => new ArenaOpponentRevengeReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleReportInstanceIdFieldNumber = 1;

	private ulong BattleReportInstanceId_;

	public const int AutoBattleFieldNumber = 2;

	private bool AutoBattle_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaOpponentRevengeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong BattleReportInstanceId
	{
		get
		{
			return BattleReportInstanceId_;
		}
		set
		{
			BattleReportInstanceId_ = value;
		}
	}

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
	public ArenaOpponentRevengeReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeReq(ArenaOpponentRevengeReq _1)
		: this()
	{
		BattleReportInstanceId_ = _1.BattleReportInstanceId_;
		AutoBattle_ = _1.AutoBattle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeReq Clone()
	{
		return new ArenaOpponentRevengeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaOpponentRevengeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentRevengeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleReportInstanceId != _1.BattleReportInstanceId)
		{
			return false;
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
		if (BattleReportInstanceId != 0L)
		{
			num ^= BattleReportInstanceId.GetHashCode();
		}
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
		if (BattleReportInstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(BattleReportInstanceId);
		}
		if (AutoBattle)
		{
			_1.WriteRawTag(16);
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
		if (BattleReportInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleReportInstanceId);
		}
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
	public void MergeFrom(ArenaOpponentRevengeReq _1)
	{
		if (_1 != null)
		{
			if (_1.BattleReportInstanceId != 0L)
			{
				BattleReportInstanceId = _1.BattleReportInstanceId;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				BattleReportInstanceId = _1.ReadUInt64();
				break;
			case 16u:
				AutoBattle = _1.ReadBool();
				break;
			}
		}
	}
}
