using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiZhanJiChallengeLevelDetailScoreInfo : IMessage<ProTianDiZhanJiChallengeLevelDetailScoreInfo>, IMessage, IEquatable<ProTianDiZhanJiChallengeLevelDetailScoreInfo>, IDeepCloneable<ProTianDiZhanJiChallengeLevelDetailScoreInfo>
{
	private static readonly MessageParser<ProTianDiZhanJiChallengeLevelDetailScoreInfo> _parser = new MessageParser<ProTianDiZhanJiChallengeLevelDetailScoreInfo>(() => new ProTianDiZhanJiChallengeLevelDetailScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharacterScoreInfosFieldNumber = 1;

	private static readonly FieldCodec<ProTianDiZhanJiChallengeLevelCharacterScoreInfo> _repeated_CharacterScoreInfos_codec = FieldCodec.ForMessage(10u, ProTianDiZhanJiChallengeLevelCharacterScoreInfo.Parser);

	private readonly RepeatedField<ProTianDiZhanJiChallengeLevelCharacterScoreInfo> CharacterScoreInfos_ = new RepeatedField<ProTianDiZhanJiChallengeLevelCharacterScoreInfo>();

	public const int KillMonsterScoreFieldNumber = 2;

	private int KillMonsterScore_;

	public const int PickUpItemScoreFieldNumber = 3;

	private int PickUpItemScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiZhanJiChallengeLevelDetailScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(325);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiZhanJiChallengeLevelCharacterScoreInfo> CharacterScoreInfos => CharacterScoreInfos_;

	[DebuggerNonUserCode]
	public int KillMonsterScore
	{
		get
		{
			return KillMonsterScore_;
		}
		set
		{
			KillMonsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PickUpItemScore
	{
		get
		{
			return PickUpItemScore_;
		}
		set
		{
			PickUpItemScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelDetailScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelDetailScoreInfo(ProTianDiZhanJiChallengeLevelDetailScoreInfo _1)
		: this()
	{
		CharacterScoreInfos_ = _1.CharacterScoreInfos_.Clone();
		KillMonsterScore_ = _1.KillMonsterScore_;
		PickUpItemScore_ = _1.PickUpItemScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelDetailScoreInfo Clone()
	{
		return new ProTianDiZhanJiChallengeLevelDetailScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiZhanJiChallengeLevelDetailScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiZhanJiChallengeLevelDetailScoreInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharacterScoreInfos_.Equals(_1.CharacterScoreInfos_))
		{
			return false;
		}
		if (KillMonsterScore != _1.KillMonsterScore)
		{
			return false;
		}
		if (PickUpItemScore != _1.PickUpItemScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharacterScoreInfos_.GetHashCode();
		if (KillMonsterScore != 0)
		{
			num ^= KillMonsterScore.GetHashCode();
		}
		if (PickUpItemScore != 0)
		{
			num ^= PickUpItemScore.GetHashCode();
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
		CharacterScoreInfos_.WriteTo(_1, _repeated_CharacterScoreInfos_codec);
		if (KillMonsterScore != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(KillMonsterScore);
		}
		if (PickUpItemScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PickUpItemScore);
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
		num += CharacterScoreInfos_.CalculateSize(_repeated_CharacterScoreInfos_codec);
		if (KillMonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillMonsterScore);
		}
		if (PickUpItemScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PickUpItemScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiZhanJiChallengeLevelDetailScoreInfo _1)
	{
		if (_1 != null)
		{
			CharacterScoreInfos_.Add(_1.CharacterScoreInfos_);
			if (_1.KillMonsterScore != 0)
			{
				KillMonsterScore = _1.KillMonsterScore;
			}
			if (_1.PickUpItemScore != 0)
			{
				PickUpItemScore = _1.PickUpItemScore;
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
				CharacterScoreInfos_.AddEntriesFrom(_1, _repeated_CharacterScoreInfos_codec);
				break;
			case 16u:
				KillMonsterScore = _1.ReadInt32();
				break;
			case 24u:
				PickUpItemScore = _1.ReadInt32();
				break;
			}
		}
	}
}
