using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewGlobalInfoUpdateNtf : IMessage<AbysslChallengeNewGlobalInfoUpdateNtf>, IMessage, IEquatable<AbysslChallengeNewGlobalInfoUpdateNtf>, IDeepCloneable<AbysslChallengeNewGlobalInfoUpdateNtf>
{
	private static readonly MessageParser<AbysslChallengeNewGlobalInfoUpdateNtf> _parser = new MessageParser<AbysslChallengeNewGlobalInfoUpdateNtf>(() => new AbysslChallengeNewGlobalInfoUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int CurRoundInfoFieldNumber = 1;

	private ProAbyssChallengeRoundGlobalInfo CurRoundInfo_;

	public const int Boss2RankP1FieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_Boss2RankP1_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> Boss2RankP1_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewGlobalInfoUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProAbyssChallengeRoundGlobalInfo CurRoundInfo
	{
		get
		{
			return CurRoundInfo_;
		}
		set
		{
			CurRoundInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> Boss2RankP1 => Boss2RankP1_;

	[DebuggerNonUserCode]
	public AbysslChallengeNewGlobalInfoUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewGlobalInfoUpdateNtf(AbysslChallengeNewGlobalInfoUpdateNtf p1)
		: this()
	{
		CurRoundInfo_ = ((p1.CurRoundInfo_ != null) ? p1.CurRoundInfo_.Clone() : null);
		Boss2RankP1_ = p1.Boss2RankP1_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewGlobalInfoUpdateNtf Clone()
	{
		return new AbysslChallengeNewGlobalInfoUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeNewGlobalInfoUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewGlobalInfoUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(CurRoundInfo, p1.CurRoundInfo))
		{
			return false;
		}
		if (!Boss2RankP1.Equals(p1.Boss2RankP1))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CurRoundInfo_ != null)
		{
			num ^= CurRoundInfo.GetHashCode();
		}
		num ^= Boss2RankP1.GetHashCode();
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
		if (CurRoundInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(CurRoundInfo);
		}
		Boss2RankP1_.WriteTo(p1, _map_Boss2RankP1_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CurRoundInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurRoundInfo);
		}
		num += Boss2RankP1_.CalculateSize(_map_Boss2RankP1_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeNewGlobalInfoUpdateNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CurRoundInfo_ != null)
		{
			if (CurRoundInfo_ == null)
			{
				CurRoundInfo_ = new ProAbyssChallengeRoundGlobalInfo();
			}
			CurRoundInfo.MergeFrom(p1.CurRoundInfo);
		}
		Boss2RankP1_.Add(p1.Boss2RankP1_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (CurRoundInfo_ == null)
				{
					CurRoundInfo_ = new ProAbyssChallengeRoundGlobalInfo();
				}
				p1.ReadMessage(CurRoundInfo_);
				break;
			case 18u:
				Boss2RankP1_.AddEntriesFrom(p1, _map_Boss2RankP1_codec);
				break;
			}
		}
	}
}
