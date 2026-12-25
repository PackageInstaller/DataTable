using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleSetDefFormationInfo : IMessage<ProGuildBattleSetDefFormationInfo>, IMessage, IEquatable<ProGuildBattleSetDefFormationInfo>, IDeepCloneable<ProGuildBattleSetDefFormationInfo>
{
	private static readonly MessageParser<ProGuildBattleSetDefFormationInfo> _parser = new MessageParser<ProGuildBattleSetDefFormationInfo>(() => new ProGuildBattleSetDefFormationInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattleAssistIdFieldNumber = 1;

	private int BattleAssistId_;

	public const int ActorsFieldNumber = 2;

	private static readonly FieldCodec<ProGuildBattleSetDefFormationActorInfo> _repeated_Actors_codec = FieldCodec.ForMessage(18u, ProGuildBattleSetDefFormationActorInfo.Parser);

	private readonly RepeatedField<ProGuildBattleSetDefFormationActorInfo> Actors_ = new RepeatedField<ProGuildBattleSetDefFormationActorInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleSetDefFormationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(261);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<ProGuildBattleSetDefFormationActorInfo> Actors => Actors_;

	[DebuggerNonUserCode]
	public ProGuildBattleSetDefFormationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleSetDefFormationInfo(ProGuildBattleSetDefFormationInfo p1)
		: this()
	{
		BattleAssistId_ = p1.BattleAssistId_;
		Actors_ = p1.Actors_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleSetDefFormationInfo Clone()
	{
		return new ProGuildBattleSetDefFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleSetDefFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleSetDefFormationInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!Actors_.Equals(p1.Actors_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= Actors_.GetHashCode();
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
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleAssistId);
		}
		Actors_.WriteTo(p1, _repeated_Actors_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += Actors_.CalculateSize(_repeated_Actors_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleSetDefFormationInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			Actors_.Add(p1.Actors_);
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
				BattleAssistId = p1.ReadInt32();
				break;
			case 18u:
				Actors_.AddEntriesFrom(p1, _repeated_Actors_codec);
				break;
			}
		}
	}
}
