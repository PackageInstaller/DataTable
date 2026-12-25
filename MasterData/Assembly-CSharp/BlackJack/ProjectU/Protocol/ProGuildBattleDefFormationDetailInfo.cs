using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleDefFormationDetailInfo : IMessage<ProGuildBattleDefFormationDetailInfo>, IMessage, IEquatable<ProGuildBattleDefFormationDetailInfo>, IDeepCloneable<ProGuildBattleDefFormationDetailInfo>
{
	private static readonly MessageParser<ProGuildBattleDefFormationDetailInfo> _parser = new MessageParser<ProGuildBattleDefFormationDetailInfo>(() => new ProGuildBattleDefFormationDetailInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpleInfoFieldNumber = 1;

	private ProGuildBattleDefFormationSimpleInfo SimpleInfo_;

	public const int BattleAssistIdFieldNumber = 2;

	private int BattleAssistId_;

	public const int ActorDetailInfosFieldNumber = 3;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationMember> _repeated_ActorDetailInfos_codec = FieldCodec.ForMessage(26u, ProPlayerTeamBattleFormationMember.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationMember> ActorDetailInfos_ = new RepeatedField<ProPlayerTeamBattleFormationMember>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleDefFormationDetailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(263);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationSimpleInfo SimpleInfo
	{
		get
		{
			return SimpleInfo_;
		}
		set
		{
			SimpleInfo_ = value;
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
	public RepeatedField<ProPlayerTeamBattleFormationMember> ActorDetailInfos => ActorDetailInfos_;

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationDetailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationDetailInfo(ProGuildBattleDefFormationDetailInfo p1)
		: this()
	{
		SimpleInfo_ = ((p1.SimpleInfo_ != null) ? p1.SimpleInfo_.Clone() : null);
		BattleAssistId_ = p1.BattleAssistId_;
		ActorDetailInfos_ = p1.ActorDetailInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationDetailInfo Clone()
	{
		return new ProGuildBattleDefFormationDetailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleDefFormationDetailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleDefFormationDetailInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpleInfo, p1.SimpleInfo))
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!ActorDetailInfos_.Equals(p1.ActorDetailInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SimpleInfo_ != null)
		{
			num ^= SimpleInfo.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= ActorDetailInfos_.GetHashCode();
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
		if (SimpleInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SimpleInfo);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleAssistId);
		}
		ActorDetailInfos_.WriteTo(p1, _repeated_ActorDetailInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SimpleInfo);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += ActorDetailInfos_.CalculateSize(_repeated_ActorDetailInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleDefFormationDetailInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProGuildBattleDefFormationSimpleInfo();
			}
			SimpleInfo.MergeFrom(p1.SimpleInfo);
		}
		if (p1.BattleAssistId != 0)
		{
			BattleAssistId = p1.BattleAssistId;
		}
		ActorDetailInfos_.Add(p1.ActorDetailInfos_);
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
			case 10u:
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProGuildBattleDefFormationSimpleInfo();
				}
				p1.ReadMessage(SimpleInfo_);
				break;
			case 16u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 26u:
				ActorDetailInfos_.AddEntriesFrom(p1, _repeated_ActorDetailInfos_codec);
				break;
			}
		}
	}
}
