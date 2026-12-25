using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildExpeditionActivityInfo : IMessage<ProGuildExpeditionActivityInfo>, IMessage, IEquatable<ProGuildExpeditionActivityInfo>, IDeepCloneable<ProGuildExpeditionActivityInfo>
{
	private static readonly MessageParser<ProGuildExpeditionActivityInfo> _parser = new MessageParser<ProGuildExpeditionActivityInfo>(() => new ProGuildExpeditionActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ExpedtionInfosFieldNumber = 1;

	private static readonly FieldCodec<ProExpeditionInfo> _repeated_ExpedtionInfos_codec = FieldCodec.ForMessage(10u, ProExpeditionInfo.Parser);

	private readonly RepeatedField<ProExpeditionInfo> ExpedtionInfos_ = new RepeatedField<ProExpeditionInfo>();

	public const int BossGroupIdFieldNumber = 2;

	private int BossGroupId_;

	public const int BossLevelIdFieldNumber = 3;

	private int BossLevelId_;

	public const int LastFailedBossFightFieldNumber = 4;

	private int LastFailedBossFight_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildExpeditionActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProExpeditionInfo> ExpedtionInfos => ExpedtionInfos_;

	[DebuggerNonUserCode]
	public int BossGroupId
	{
		get
		{
			return BossGroupId_;
		}
		set
		{
			BossGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossLevelId
	{
		get
		{
			return BossLevelId_;
		}
		set
		{
			BossLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastFailedBossFight
	{
		get
		{
			return LastFailedBossFight_;
		}
		set
		{
			LastFailedBossFight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionActivityInfo(ProGuildExpeditionActivityInfo p1)
		: this()
	{
		ExpedtionInfos_ = p1.ExpedtionInfos_.Clone();
		BossGroupId_ = p1.BossGroupId_;
		BossLevelId_ = p1.BossLevelId_;
		LastFailedBossFight_ = p1.LastFailedBossFight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionActivityInfo Clone()
	{
		return new ProGuildExpeditionActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildExpeditionActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildExpeditionActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ExpedtionInfos_.Equals(p1.ExpedtionInfos_))
		{
			return false;
		}
		if (BossGroupId != p1.BossGroupId)
		{
			return false;
		}
		if (BossLevelId != p1.BossLevelId)
		{
			return false;
		}
		if (LastFailedBossFight != p1.LastFailedBossFight)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ExpedtionInfos_.GetHashCode();
		if (BossGroupId != 0)
		{
			num ^= BossGroupId.GetHashCode();
		}
		if (BossLevelId != 0)
		{
			num ^= BossLevelId.GetHashCode();
		}
		if (LastFailedBossFight != 0)
		{
			num ^= LastFailedBossFight.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		ExpedtionInfos_.WriteTo(p1, _repeated_ExpedtionInfos_codec);
		if (BossGroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BossGroupId);
		}
		if (BossLevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BossLevelId);
		}
		if (LastFailedBossFight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LastFailedBossFight);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ExpedtionInfos_.CalculateSize(_repeated_ExpedtionInfos_codec);
		if (BossGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossGroupId);
		}
		if (BossLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossLevelId);
		}
		if (LastFailedBossFight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastFailedBossFight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildExpeditionActivityInfo p1)
	{
		if (p1 != null)
		{
			ExpedtionInfos_.Add(p1.ExpedtionInfos_);
			if (p1.BossGroupId != 0)
			{
				BossGroupId = p1.BossGroupId;
			}
			if (p1.BossLevelId != 0)
			{
				BossLevelId = p1.BossLevelId;
			}
			if (p1.LastFailedBossFight != 0)
			{
				LastFailedBossFight = p1.LastFailedBossFight;
			}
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
			case 10u:
				ExpedtionInfos_.AddEntriesFrom(p1, _repeated_ExpedtionInfos_codec);
				break;
			case 16u:
				BossGroupId = p1.ReadInt32();
				break;
			case 24u:
				BossLevelId = p1.ReadInt32();
				break;
			case 32u:
				LastFailedBossFight = p1.ReadInt32();
				break;
			}
		}
	}
}
