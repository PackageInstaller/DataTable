using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbysslChallengeCompletedTopDamageCharInfos : IMessage<ProAbysslChallengeCompletedTopDamageCharInfos>, IMessage, IEquatable<ProAbysslChallengeCompletedTopDamageCharInfos>, IDeepCloneable<ProAbysslChallengeCompletedTopDamageCharInfos>
{
	private static readonly MessageParser<ProAbysslChallengeCompletedTopDamageCharInfos> _parser = new MessageParser<ProAbysslChallengeCompletedTopDamageCharInfos>(() => new ProAbysslChallengeCompletedTopDamageCharInfos());

	private UnknownFieldSet _unknownFields;

	public const int RankIndexFieldNumber = 1;

	private int RankIndex_;

	public const int CharInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(18u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProAbysslChallengeCompletedTopDamageCharInfos> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(307);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RankIndex
	{
		get
		{
			return RankIndex_;
		}
		set
		{
			RankIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public ProAbysslChallengeCompletedTopDamageCharInfos()
	{
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeCompletedTopDamageCharInfos(ProAbysslChallengeCompletedTopDamageCharInfos _1)
		: this()
	{
		RankIndex_ = _1.RankIndex_;
		CharInfos_ = _1.CharInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeCompletedTopDamageCharInfos Clone()
	{
		return new ProAbysslChallengeCompletedTopDamageCharInfos(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbysslChallengeCompletedTopDamageCharInfos);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeCompletedTopDamageCharInfos _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RankIndex != _1.RankIndex)
		{
			return false;
		}
		if (!CharInfos_.Equals(_1.CharInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RankIndex != 0)
		{
			num ^= RankIndex.GetHashCode();
		}
		num ^= CharInfos_.GetHashCode();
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
		if (RankIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RankIndex);
		}
		CharInfos_.WriteTo(_1, _repeated_CharInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RankIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankIndex);
		}
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbysslChallengeCompletedTopDamageCharInfos _1)
	{
		if (_1 != null)
		{
			if (_1.RankIndex != 0)
			{
				RankIndex = _1.RankIndex;
			}
			CharInfos_.Add(_1.CharInfos_);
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
				RankIndex = _1.ReadInt32();
				break;
			case 18u:
				CharInfos_.AddEntriesFrom(_1, _repeated_CharInfos_codec);
				break;
			}
		}
	}
}
