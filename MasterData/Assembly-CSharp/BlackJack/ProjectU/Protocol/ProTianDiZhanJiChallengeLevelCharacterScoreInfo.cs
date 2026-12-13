using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiZhanJiChallengeLevelCharacterScoreInfo : IMessage<ProTianDiZhanJiChallengeLevelCharacterScoreInfo>, IMessage, IEquatable<ProTianDiZhanJiChallengeLevelCharacterScoreInfo>, IDeepCloneable<ProTianDiZhanJiChallengeLevelCharacterScoreInfo>
{
	private static readonly MessageParser<ProTianDiZhanJiChallengeLevelCharacterScoreInfo> _parser = new MessageParser<ProTianDiZhanJiChallengeLevelCharacterScoreInfo>(() => new ProTianDiZhanJiChallengeLevelCharacterScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int TurnFieldNumber = 2;

	private int Turn_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiZhanJiChallengeLevelCharacterScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(324);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Turn
	{
		get
		{
			return Turn_;
		}
		set
		{
			Turn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelCharacterScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelCharacterScoreInfo(ProTianDiZhanJiChallengeLevelCharacterScoreInfo _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		Turn_ = _1.Turn_;
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelCharacterScoreInfo Clone()
	{
		return new ProTianDiZhanJiChallengeLevelCharacterScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiZhanJiChallengeLevelCharacterScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiZhanJiChallengeLevelCharacterScoreInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (Turn != _1.Turn)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (Turn != 0)
		{
			num ^= Turn.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		if (Turn != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Turn);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Score);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (Turn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Turn);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiZhanJiChallengeLevelCharacterScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.Turn != 0)
			{
				Turn = _1.Turn;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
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
			case 8u:
				CharacterId = _1.ReadInt32();
				break;
			case 16u:
				Turn = _1.ReadInt32();
				break;
			case 24u:
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
