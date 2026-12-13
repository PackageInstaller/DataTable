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
	public ProXiyouBossInfo(ProXiyouBossInfo _1)
		: this()
	{
		UnlockTime_ = _1.UnlockTime_;
		BossBattleInfos_ = _1.BossBattleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouBossInfo Clone()
	{
		return new ProXiyouBossInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouBossInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouBossInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UnlockTime != _1.UnlockTime)
		{
			return false;
		}
		if (!BossBattleInfos_.Equals(_1.BossBattleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UnlockTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(UnlockTime);
		}
		BossBattleInfos_.WriteTo(_1, _repeated_BossBattleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProXiyouBossInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UnlockTime != 0L)
			{
				UnlockTime = _1.UnlockTime;
			}
			BossBattleInfos_.Add(_1.BossBattleInfos_);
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
				UnlockTime = _1.ReadInt64();
				break;
			case 18u:
				BossBattleInfos_.AddEntriesFrom(_1, _repeated_BossBattleInfos_codec);
				break;
			}
		}
	}
}
