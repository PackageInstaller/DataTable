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
	public ProTianDiZhanJiChallengeLevelDetailScoreInfo(ProTianDiZhanJiChallengeLevelDetailScoreInfo p1)
		: this()
	{
		CharacterScoreInfos_ = p1.CharacterScoreInfos_.Clone();
		KillMonsterScore_ = p1.KillMonsterScore_;
		PickUpItemScore_ = p1.PickUpItemScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelDetailScoreInfo Clone()
	{
		return new ProTianDiZhanJiChallengeLevelDetailScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiZhanJiChallengeLevelDetailScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiZhanJiChallengeLevelDetailScoreInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharacterScoreInfos_.Equals(p1.CharacterScoreInfos_))
		{
			return false;
		}
		if (KillMonsterScore != p1.KillMonsterScore)
		{
			return false;
		}
		if (PickUpItemScore != p1.PickUpItemScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		CharacterScoreInfos_.WriteTo(p1, _repeated_CharacterScoreInfos_codec);
		if (KillMonsterScore != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(KillMonsterScore);
		}
		if (PickUpItemScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PickUpItemScore);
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
	public void MergeFrom(ProTianDiZhanJiChallengeLevelDetailScoreInfo p1)
	{
		if (p1 != null)
		{
			CharacterScoreInfos_.Add(p1.CharacterScoreInfos_);
			if (p1.KillMonsterScore != 0)
			{
				KillMonsterScore = p1.KillMonsterScore;
			}
			if (p1.PickUpItemScore != 0)
			{
				PickUpItemScore = p1.PickUpItemScore;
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
				CharacterScoreInfos_.AddEntriesFrom(p1, _repeated_CharacterScoreInfos_codec);
				break;
			case 16u:
				KillMonsterScore = p1.ReadInt32();
				break;
			case 24u:
				PickUpItemScore = p1.ReadInt32();
				break;
			}
		}
	}
}
