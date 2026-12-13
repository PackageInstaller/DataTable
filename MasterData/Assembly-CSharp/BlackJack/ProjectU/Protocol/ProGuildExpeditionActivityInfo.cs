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
	public ProGuildExpeditionActivityInfo(ProGuildExpeditionActivityInfo _1)
		: this()
	{
		ExpedtionInfos_ = _1.ExpedtionInfos_.Clone();
		BossGroupId_ = _1.BossGroupId_;
		BossLevelId_ = _1.BossLevelId_;
		LastFailedBossFight_ = _1.LastFailedBossFight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionActivityInfo Clone()
	{
		return new ProGuildExpeditionActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildExpeditionActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildExpeditionActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ExpedtionInfos_.Equals(_1.ExpedtionInfos_))
		{
			return false;
		}
		if (BossGroupId != _1.BossGroupId)
		{
			return false;
		}
		if (BossLevelId != _1.BossLevelId)
		{
			return false;
		}
		if (LastFailedBossFight != _1.LastFailedBossFight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		ExpedtionInfos_.WriteTo(_1, _repeated_ExpedtionInfos_codec);
		if (BossGroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BossGroupId);
		}
		if (BossLevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BossLevelId);
		}
		if (LastFailedBossFight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LastFailedBossFight);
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
	public void MergeFrom(ProGuildExpeditionActivityInfo _1)
	{
		if (_1 != null)
		{
			ExpedtionInfos_.Add(_1.ExpedtionInfos_);
			if (_1.BossGroupId != 0)
			{
				BossGroupId = _1.BossGroupId;
			}
			if (_1.BossLevelId != 0)
			{
				BossLevelId = _1.BossLevelId;
			}
			if (_1.LastFailedBossFight != 0)
			{
				LastFailedBossFight = _1.LastFailedBossFight;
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
			case 10u:
				ExpedtionInfos_.AddEntriesFrom(_1, _repeated_ExpedtionInfos_codec);
				break;
			case 16u:
				BossGroupId = _1.ReadInt32();
				break;
			case 24u:
				BossLevelId = _1.ReadInt32();
				break;
			case 32u:
				LastFailedBossFight = _1.ReadInt32();
				break;
			}
		}
	}
}
