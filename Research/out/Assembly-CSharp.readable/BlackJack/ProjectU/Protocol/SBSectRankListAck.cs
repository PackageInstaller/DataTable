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
	public SBSectRankListAck(SBSectRankListAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CurRank_ = p1.CurRank_;
		Users_ = p1.Users_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectRankListAck Clone()
	{
		return new SBSectRankListAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectRankListAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectRankListAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CurRank != p1.CurRank)
		{
			return false;
		}
		if (!Users_.Equals(p1.Users_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CurRank != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurRank);
		}
		Users_.WriteTo(p1, _repeated_Users_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SBSectRankListAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CurRank != 0)
			{
				CurRank = p1.CurRank;
			}
			Users_.Add(p1.Users_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CurRank = p1.ReadInt32();
				break;
			case 26u:
				Users_.AddEntriesFrom(p1, _repeated_Users_codec);
				break;
			}
		}
	}
}
