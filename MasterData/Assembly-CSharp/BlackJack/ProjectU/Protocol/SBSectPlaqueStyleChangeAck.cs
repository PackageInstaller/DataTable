using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectPlaqueStyleChangeAck : IMessage<SBSectPlaqueStyleChangeAck>, IMessage, IEquatable<SBSectPlaqueStyleChangeAck>, IDeepCloneable<SBSectPlaqueStyleChangeAck>
{
	private static readonly MessageParser<SBSectPlaqueStyleChangeAck> _parser = new MessageParser<SBSectPlaqueStyleChangeAck>(() => new SBSectPlaqueStyleChangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PlaqueStyleIdFieldNumber = 2;

	private int PlaqueStyleId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectPlaqueStyleChangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(19);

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
	public int PlaqueStyleId
	{
		get
		{
			return PlaqueStyleId_;
		}
		set
		{
			PlaqueStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectPlaqueStyleChangeAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectPlaqueStyleChangeAck(SBSectPlaqueStyleChangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PlaqueStyleId_ = p1.PlaqueStyleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectPlaqueStyleChangeAck Clone()
	{
		return new SBSectPlaqueStyleChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectPlaqueStyleChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectPlaqueStyleChangeAck p1)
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
		if (PlaqueStyleId != p1.PlaqueStyleId)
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
		if (PlaqueStyleId != 0)
		{
			num ^= PlaqueStyleId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (PlaqueStyleId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PlaqueStyleId);
		}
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
		if (PlaqueStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaqueStyleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectPlaqueStyleChangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.PlaqueStyleId != 0)
			{
				PlaqueStyleId = p1.PlaqueStyleId;
			}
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
				PlaqueStyleId = p1.ReadInt32();
				break;
			}
		}
	}
}
