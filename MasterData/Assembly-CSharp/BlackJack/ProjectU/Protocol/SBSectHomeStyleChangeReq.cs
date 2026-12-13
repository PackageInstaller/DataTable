using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHomeStyleChangeReq : IMessage<SBSectHomeStyleChangeReq>, IMessage, IEquatable<SBSectHomeStyleChangeReq>, IDeepCloneable<SBSectHomeStyleChangeReq>
{
	private static readonly MessageParser<SBSectHomeStyleChangeReq> _parser = new MessageParser<SBSectHomeStyleChangeReq>(() => new SBSectHomeStyleChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int HomeStyleIdFieldNumber = 1;

	private int HomeStyleId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHomeStyleChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HomeStyleId
	{
		get
		{
			return HomeStyleId_;
		}
		set
		{
			HomeStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHomeStyleChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHomeStyleChangeReq(SBSectHomeStyleChangeReq _1)
		: this()
	{
		HomeStyleId_ = _1.HomeStyleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHomeStyleChangeReq Clone()
	{
		return new SBSectHomeStyleChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHomeStyleChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHomeStyleChangeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HomeStyleId != _1.HomeStyleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HomeStyleId != 0)
		{
			num ^= HomeStyleId.GetHashCode();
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
		if (HomeStyleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HomeStyleId);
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
		if (HomeStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HomeStyleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHomeStyleChangeReq _1)
	{
		if (_1 != null)
		{
			if (_1.HomeStyleId != 0)
			{
				HomeStyleId = _1.HomeStyleId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				HomeStyleId = _1.ReadInt32();
			}
		}
	}
}
