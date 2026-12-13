using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHomeStyleChangeAck : IMessage<SBSectHomeStyleChangeAck>, IMessage, IEquatable<SBSectHomeStyleChangeAck>, IDeepCloneable<SBSectHomeStyleChangeAck>
{
	private static readonly MessageParser<SBSectHomeStyleChangeAck> _parser = new MessageParser<SBSectHomeStyleChangeAck>(() => new SBSectHomeStyleChangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int HomeStyleIdFieldNumber = 2;

	private int HomeStyleId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHomeStyleChangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(17);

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
	public SBSectHomeStyleChangeAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHomeStyleChangeAck(SBSectHomeStyleChangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		HomeStyleId_ = _1.HomeStyleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHomeStyleChangeAck Clone()
	{
		return new SBSectHomeStyleChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHomeStyleChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHomeStyleChangeAck _1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (HomeStyleId != 0)
		{
			_1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SBSectHomeStyleChangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				HomeStyleId = _1.ReadInt32();
				break;
			}
		}
	}
}
