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
	public ProArenaDefensiveInfo(ProArenaDefensiveInfo p1)
		: this()
	{
		ArenaBattleId_ = p1.ArenaBattleId_;
		BattleAssistId_ = p1.BattleAssistId_;
		DefenderCharacteres_ = p1.DefenderCharacteres_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaDefensiveInfo Clone()
	{
		return new ProArenaDefensiveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArenaDefensiveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaDefensiveInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ArenaBattleId != p1.ArenaBattleId)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!DefenderCharacteres_.Equals(p1.DefenderCharacteres_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ArenaBattleId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ArenaBattleId);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleAssistId);
		}
		DefenderCharacteres_.WriteTo(p1, _repeated_DefenderCharacteres_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProArenaDefensiveInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ArenaBattleId != 0)
			{
				ArenaBattleId = p1.ArenaBattleId;
			}
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			DefenderCharacteres_.Add(p1.DefenderCharacteres_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ArenaBattleId = p1.ReadInt32();
				break;
			case 16u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 26u:
				DefenderCharacteres_.AddEntriesFrom(p1, _repeated_DefenderCharacteres_codec);
				break;
			}
		}
	}
}
