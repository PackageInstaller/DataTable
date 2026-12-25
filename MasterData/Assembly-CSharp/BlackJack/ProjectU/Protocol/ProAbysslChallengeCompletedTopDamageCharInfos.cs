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
	public ProAbysslChallengeCompletedTopDamageCharInfos(ProAbysslChallengeCompletedTopDamageCharInfos p1)
		: this()
	{
		RankIndex_ = p1.RankIndex_;
		CharInfos_ = p1.CharInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeCompletedTopDamageCharInfos Clone()
	{
		return new ProAbysslChallengeCompletedTopDamageCharInfos(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAbysslChallengeCompletedTopDamageCharInfos);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeCompletedTopDamageCharInfos p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RankIndex != p1.RankIndex)
		{
			return false;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RankIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RankIndex);
		}
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProAbysslChallengeCompletedTopDamageCharInfos p1)
	{
		if (p1 != null)
		{
			if (p1.RankIndex != 0)
			{
				RankIndex = p1.RankIndex;
			}
			CharInfos_.Add(p1.CharInfos_);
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
				RankIndex = p1.ReadInt32();
				break;
			case 18u:
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			}
		}
	}
}
