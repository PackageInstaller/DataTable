using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectUserRankReq : IMessage<SBSectUserRankReq>, IMessage, IEquatable<SBSectUserRankReq>, IDeepCloneable<SBSectUserRankReq>
{
	private static readonly MessageParser<SBSectUserRankReq> _parser = new MessageParser<SBSectUserRankReq>(() => new SBSectUserRankReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SBSectUserRankReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SBSectUserRankReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectUserRankReq(SBSectUserRankReq _1)
		: this()
	{
		UserId_ = _1.UserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectUserRankReq Clone()
	{
		return new SBSectUserRankReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectUserRankReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectUserRankReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectUserRankReq _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				UserId = _1.ReadString();
			}
		}
	}
}
