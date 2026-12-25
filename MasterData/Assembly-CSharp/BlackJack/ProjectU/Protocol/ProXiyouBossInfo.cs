using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouBossInfo : IMessage<ProXiyouBossInfo>, IMessage, IEquatable<ProXiyouBossInfo>, IDeepCloneable<ProXiyouBossInfo>
{
	private static readonly MessageParser<ProXiyouBossInfo> _parser = new MessageParser<ProXiyouBossInfo>(() => new ProXiyouBossInfo());

	private UnknownFieldSet _unknownFields;

	public const int UnlockTimeFieldNumber = 1;

	private long UnlockTime_;

	public const int BossBattleInfosFieldNumber = 2;

	private static readonly FieldCodec<ProXiyouBossBattleInfo> _repeated_BossBattleInfos_codec = FieldCodec.ForMessage(18u, ProXiyouBossBattleInfo.Parser);

	private readonly RepeatedField<ProXiyouBossBattleInfo> BossBattleInfos_ = new RepeatedField<ProXiyouBossBattleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouBossInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long UnlockTime
	{
		get
		{
			return UnlockTime_;
		}
		set
		{
			UnlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouBossBattleInfo> BossBattleInfos => BossBattleInfos_;

	[DebuggerNonUserCode]
	public ProXiyouBossInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouBossInfo(ProXiyouBossInfo p1)
		: this()
	{
		UnlockTime_ = p1.UnlockTime_;
		BossBattleInfos_ = p1.BossBattleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouBossInfo Clone()
	{
		return new ProXiyouBossInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouBossInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouBossInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UnlockTime != p1.UnlockTime)
		{
			return false;
		}
		if (!BossBattleInfos_.Equals(p1.BossBattleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		num ^= BossBattleInfos_.GetHashCode();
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
		if (UnlockTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(UnlockTime);
		}
		BossBattleInfos_.WriteTo(p1, _repeated_BossBattleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		num += BossBattleInfos_.CalculateSize(_repeated_BossBattleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouBossInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UnlockTime != 0L)
			{
				UnlockTime = p1.UnlockTime;
			}
			BossBattleInfos_.Add(p1.BossBattleInfos_);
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
				UnlockTime = p1.ReadInt64();
				break;
			case 18u:
				BossBattleInfos_.AddEntriesFrom(p1, _repeated_BossBattleInfos_codec);
				break;
			}
		}
	}
}
