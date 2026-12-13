using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeExtSignFormationsInfo : IMessage<ProBossChallengeExtSignFormationsInfo>, IMessage, IEquatable<ProBossChallengeExtSignFormationsInfo>, IDeepCloneable<ProBossChallengeExtSignFormationsInfo>
{
	private static readonly MessageParser<ProBossChallengeExtSignFormationsInfo> _parser = new MessageParser<ProBossChallengeExtSignFormationsInfo>(() => new ProBossChallengeExtSignFormationsInfo());

	private UnknownFieldSet _unknownFields;

	public const int SignFieldNumber = 1;

	private int Sign_;

	public const int FormationInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBossChallengeExtFormationInfo> _repeated_FormationInfos_codec = FieldCodec.ForMessage(18u, ProBossChallengeExtFormationInfo.Parser);

	private readonly RepeatedField<ProBossChallengeExtFormationInfo> FormationInfos_ = new RepeatedField<ProBossChallengeExtFormationInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeExtSignFormationsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BossChallengeExReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBossChallengeExtFormationInfo> FormationInfos => FormationInfos_;

	[DebuggerNonUserCode]
	public ProBossChallengeExtSignFormationsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExtSignFormationsInfo(ProBossChallengeExtSignFormationsInfo _1)
		: this()
	{
		Sign_ = _1.Sign_;
		FormationInfos_ = _1.FormationInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExtSignFormationsInfo Clone()
	{
		return new ProBossChallengeExtSignFormationsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBossChallengeExtSignFormationsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExtSignFormationsInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		if (!FormationInfos_.Equals(_1.FormationInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Sign != 0)
		{
			num ^= Sign.GetHashCode();
		}
		num ^= FormationInfos_.GetHashCode();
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
		if (Sign != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Sign);
		}
		FormationInfos_.WriteTo(_1, _repeated_FormationInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Sign != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sign);
		}
		num += FormationInfos_.CalculateSize(_repeated_FormationInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeExtSignFormationsInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Sign != 0)
			{
				Sign = _1.Sign;
			}
			FormationInfos_.Add(_1.FormationInfos_);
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
				Sign = _1.ReadInt32();
				break;
			case 18u:
				FormationInfos_.AddEntriesFrom(_1, _repeated_FormationInfos_codec);
				break;
			}
		}
	}
}
