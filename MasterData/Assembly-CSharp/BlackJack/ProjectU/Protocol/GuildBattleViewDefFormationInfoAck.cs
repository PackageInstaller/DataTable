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
	public GuildBattleViewDefFormationInfoAck(GuildBattleViewDefFormationInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TargetGuildId_ = _1.TargetGuildId_;
		AttackIndexInfo_ = ((_1.AttackIndexInfo_ != null) ? _1.AttackIndexInfo_.Clone() : null);
		InfoList_ = _1.InfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleViewDefFormationInfoAck Clone()
	{
		return new GuildBattleViewDefFormationInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleViewDefFormationInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleViewDefFormationInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (TargetGuildId != _1.TargetGuildId)
		{
			return false;
		}
		if (!object.Equals(AttackIndexInfo, _1.AttackIndexInfo))
		{
			return false;
		}
		if (!InfoList_.Equals(_1.InfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TargetGuildId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(TargetGuildId);
		}
		if (AttackIndexInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(AttackIndexInfo);
		}
		InfoList_.WriteTo(_1, _repeated_InfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GuildBattleViewDefFormationInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TargetGuildId != 0L)
		{
			TargetGuildId = _1.TargetGuildId;
		}
		if (_1.AttackIndexInfo_ != null)
		{
			if (AttackIndexInfo_ == null)
			{
				AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
			}
			AttackIndexInfo.MergeFrom(_1.AttackIndexInfo);
		}
		InfoList_.Add(_1.InfoList_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				TargetGuildId = _1.ReadUInt64();
				break;
			case 26u:
				if (AttackIndexInfo_ == null)
				{
					AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
				}
				_1.ReadMessage(AttackIndexInfo_);
				break;
			case 34u:
				InfoList_.AddEntriesFrom(_1, _repeated_InfoList_codec);
				break;
			}
		}
	}
}
