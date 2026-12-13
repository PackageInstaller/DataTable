using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArenaDefensiveInfo : IMessage<ProArenaDefensiveInfo>, IMessage, IEquatable<ProArenaDefensiveInfo>, IDeepCloneable<ProArenaDefensiveInfo>
{
	private static readonly MessageParser<ProArenaDefensiveInfo> _parser = new MessageParser<ProArenaDefensiveInfo>(() => new ProArenaDefensiveInfo());

	private UnknownFieldSet _unknownFields;

	public const int ArenaBattleIdFieldNumber = 1;

	private int ArenaBattleId_;

	public const int BattleAssistIdFieldNumber = 2;

	private int BattleAssistId_;

	public const int DefenderCharacteresFieldNumber = 3;

	private static readonly FieldCodec<ProArenaCharActionInfo> _repeated_DefenderCharacteres_codec = FieldCodec.ForMessage(26u, ProArenaCharActionInfo.Parser);

	private readonly RepeatedField<ProArenaCharActionInfo> DefenderCharacteres_ = new RepeatedField<ProArenaCharActionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProArenaDefensiveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ArenaBattleId
	{
		get
		{
			return ArenaBattleId_;
		}
		set
		{
			ArenaBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProArenaCharActionInfo> DefenderCharacteres => DefenderCharacteres_;

	[DebuggerNonUserCode]
	public ProArenaDefensiveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProArenaDefensiveInfo(ProArenaDefensiveInfo _1)
		: this()
	{
		ArenaBattleId_ = _1.ArenaBattleId_;
		BattleAssistId_ = _1.BattleAssistId_;
		DefenderCharacteres_ = _1.DefenderCharacteres_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaDefensiveInfo Clone()
	{
		return new ProArenaDefensiveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProArenaDefensiveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaDefensiveInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ArenaBattleId != _1.ArenaBattleId)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (!DefenderCharacteres_.Equals(_1.DefenderCharacteres_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ArenaBattleId != 0)
		{
			num ^= ArenaBattleId.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= DefenderCharacteres_.GetHashCode();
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
		if (ArenaBattleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ArenaBattleId);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleAssistId);
		}
		DefenderCharacteres_.WriteTo(_1, _repeated_DefenderCharacteres_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ArenaBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaBattleId);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += DefenderCharacteres_.CalculateSize(_repeated_DefenderCharacteres_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArenaDefensiveInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ArenaBattleId != 0)
			{
				ArenaBattleId = _1.ArenaBattleId;
			}
			if (_1.BattleAssistId != 0)
			{
				BattleAssistId = _1.BattleAssistId;
			}
			DefenderCharacteres_.Add(_1.DefenderCharacteres_);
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
				ArenaBattleId = _1.ReadInt32();
				break;
			case 16u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 26u:
				DefenderCharacteres_.AddEntriesFrom(_1, _repeated_DefenderCharacteres_codec);
				break;
			}
		}
	}
}
