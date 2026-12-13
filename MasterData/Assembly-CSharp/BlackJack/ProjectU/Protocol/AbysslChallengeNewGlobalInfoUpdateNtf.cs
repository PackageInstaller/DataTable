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
	public AbysslChallengeNewGlobalInfoUpdateNtf(AbysslChallengeNewGlobalInfoUpdateNtf _1)
		: this()
	{
		CurRoundInfo_ = ((_1.CurRoundInfo_ != null) ? _1.CurRoundInfo_.Clone() : null);
		Boss2RankP1_ = _1.Boss2RankP1_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewGlobalInfoUpdateNtf Clone()
	{
		return new AbysslChallengeNewGlobalInfoUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeNewGlobalInfoUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewGlobalInfoUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(CurRoundInfo, _1.CurRoundInfo))
		{
			return false;
		}
		if (!Boss2RankP1.Equals(_1.Boss2RankP1))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CurRoundInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(CurRoundInfo);
		}
		Boss2RankP1_.WriteTo(_1, _map_Boss2RankP1_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(AbysslChallengeNewGlobalInfoUpdateNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CurRoundInfo_ != null)
		{
			if (CurRoundInfo_ == null)
			{
				CurRoundInfo_ = new ProAbyssChallengeRoundGlobalInfo();
			}
			CurRoundInfo.MergeFrom(_1.CurRoundInfo);
		}
		Boss2RankP1_.Add(_1.Boss2RankP1_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (CurRoundInfo_ == null)
				{
					CurRoundInfo_ = new ProAbyssChallengeRoundGlobalInfo();
				}
				_1.ReadMessage(CurRoundInfo_);
				break;
			case 18u:
				Boss2RankP1_.AddEntriesFrom(_1, _map_Boss2RankP1_codec);
				break;
			}
		}
	}
}
