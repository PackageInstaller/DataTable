using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectRankListAck : IMessage<SBSectRankListAck>, IMessage, IEquatable<SBSectRankListAck>, IDeepCloneable<SBSectRankListAck>
{
	private static readonly MessageParser<SBSectRankListAck> _parser = new MessageParser<SBSectRankListAck>(() => new SBSectRankListAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CurRankFieldNumber = 2;

	private int CurRank_;

	public const int UsersFieldNumber = 3;

	private static readonly FieldCodec<ProSBSectRankListUserSummary> _repeated_Users_codec = FieldCodec.ForMessage(26u, ProSBSectRankListUserSummary.Parser);

	private readonly RepeatedField<ProSBSectRankListUserSummary> Users_ = new RepeatedField<ProSBSectRankListUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectRankListAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurRank
	{
		get
		{
			return CurRank_;
		}
		set
		{
			CurRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectRankListUserSummary> Users => Users_;

	[DebuggerNonUserCode]
	public SBSectRankListAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectRankListAck(SBSectRankListAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CurRank_ = _1.CurRank_;
		Users_ = _1.Users_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectRankListAck Clone()
	{
		return new SBSectRankListAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectRankListAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectRankListAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (CurRank != _1.CurRank)
		{
			return false;
		}
		if (!Users_.Equals(_1.Users_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CurRank != 0)
		{
			num ^= CurRank.GetHashCode();
		}
		num ^= Users_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CurRank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurRank);
		}
		Users_.WriteTo(_1, _repeated_Users_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CurRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRank);
		}
		num += Users_.CalculateSize(_repeated_Users_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectRankListAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CurRank != 0)
			{
				CurRank = _1.CurRank;
			}
			Users_.Add(_1.Users_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				CurRank = _1.ReadInt32();
				break;
			case 26u:
				Users_.AddEntriesFrom(_1, _repeated_Users_codec);
				break;
			}
		}
	}
}
