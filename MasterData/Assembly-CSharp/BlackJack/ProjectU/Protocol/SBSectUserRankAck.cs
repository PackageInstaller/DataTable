using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectUserRankAck : IMessage<SBSectUserRankAck>, IMessage, IEquatable<SBSectUserRankAck>, IDeepCloneable<SBSectUserRankAck>
{
	private static readonly MessageParser<SBSectUserRankAck> _parser = new MessageParser<SBSectUserRankAck>(() => new SBSectUserRankAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int CurRankFieldNumber = 3;

	private int CurRank_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectUserRankAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(46);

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
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public SBSectUserRankAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectUserRankAck(SBSectUserRankAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_;
		CurRank_ = _1.CurRank_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectUserRankAck Clone()
	{
		return new SBSectUserRankAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectUserRankAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectUserRankAck _1)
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
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (CurRank != _1.CurRank)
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (CurRank != 0)
		{
			num ^= CurRank.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (CurRank != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CurRank);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (CurRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectUserRankAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.CurRank != 0)
			{
				CurRank = _1.CurRank;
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 24u:
				CurRank = _1.ReadInt32();
				break;
			}
		}
	}
}
