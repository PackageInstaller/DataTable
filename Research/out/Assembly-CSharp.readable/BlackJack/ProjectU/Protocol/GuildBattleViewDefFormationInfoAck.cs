using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleViewDefFormationInfoAck : IMessage<GuildBattleViewDefFormationInfoAck>, IMessage, IEquatable<GuildBattleViewDefFormationInfoAck>, IDeepCloneable<GuildBattleViewDefFormationInfoAck>
{
	private static readonly MessageParser<GuildBattleViewDefFormationInfoAck> _parser = new MessageParser<GuildBattleViewDefFormationInfoAck>(() => new GuildBattleViewDefFormationInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TargetGuildIdFieldNumber = 2;

	private ulong TargetGuildId_;

	public const int AttackIndexInfoFieldNumber = 3;

	private ProGuildBattleAttackIndexInfo AttackIndexInfo_;

	public const int InfoListFieldNumber = 4;

	private static readonly FieldCodec<ProGuildBattleDefFormationSimpleInfo> _repeated_InfoList_codec = FieldCodec.ForMessage(34u, ProGuildBattleDefFormationSimpleInfo.Parser);

	private readonly RepeatedField<ProGuildBattleDefFormationSimpleInfo> InfoList_ = new RepeatedField<ProGuildBattleDefFormationSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleViewDefFormationInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public ProGuildBattleAttackIndexInfo AttackIndexInfo
	{
		get
		{
			return AttackIndexInfo_;
		}
		set
		{
			AttackIndexInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildBattleDefFormationSimpleInfo> InfoList => InfoList_;

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoAck(GuildBattleViewDefFormationInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TargetGuildId_ = p1.TargetGuildId_;
		AttackIndexInfo_ = ((p1.AttackIndexInfo_ != null) ? p1.AttackIndexInfo_.Clone() : null);
		InfoList_ = p1.InfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoAck Clone()
	{
		return new GuildBattleViewDefFormationInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleViewDefFormationInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleViewDefFormationInfoAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (TargetGuildId != p1.TargetGuildId)
		{
			return false;
		}
		if (!object.Equals(AttackIndexInfo, p1.AttackIndexInfo))
		{
			return false;
		}
		if (!InfoList_.Equals(p1.InfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TargetGuildId != 0L)
		{
			num ^= TargetGuildId.GetHashCode();
		}
		if (AttackIndexInfo_ != null)
		{
			num ^= AttackIndexInfo.GetHashCode();
		}
		num ^= InfoList_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TargetGuildId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(TargetGuildId);
		}
		if (AttackIndexInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(AttackIndexInfo);
		}
		InfoList_.WriteTo(p1, _repeated_InfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TargetGuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TargetGuildId);
		}
		if (AttackIndexInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackIndexInfo);
		}
		num += InfoList_.CalculateSize(_repeated_InfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleViewDefFormationInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TargetGuildId != 0L)
		{
			TargetGuildId = p1.TargetGuildId;
		}
		if (p1.AttackIndexInfo_ != null)
		{
			if (AttackIndexInfo_ == null)
			{
				AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
			}
			AttackIndexInfo.MergeFrom(p1.AttackIndexInfo);
		}
		InfoList_.Add(p1.InfoList_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				TargetGuildId = p1.ReadUInt64();
				break;
			case 26u:
				if (AttackIndexInfo_ == null)
				{
					AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
				}
				p1.ReadMessage(AttackIndexInfo_);
				break;
			case 34u:
				InfoList_.AddEntriesFrom(p1, _repeated_InfoList_codec);
				break;
			}
		}
	}
}
