using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectPlaqueStyleChangeReq : IMessage<SBSectPlaqueStyleChangeReq>, IMessage, IEquatable<SBSectPlaqueStyleChangeReq>, IDeepCloneable<SBSectPlaqueStyleChangeReq>
{
	private static readonly MessageParser<SBSectPlaqueStyleChangeReq> _parser = new MessageParser<SBSectPlaqueStyleChangeReq>(() => new SBSectPlaqueStyleChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int PlaqueStyleIdFieldNumber = 1;

	private int PlaqueStyleId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectPlaqueStyleChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SBSectPlaqueStyleChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectPlaqueStyleChangeReq(SBSectPlaqueStyleChangeReq p1)
		: this()
	{
		PlaqueStyleId_ = p1.PlaqueStyleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectPlaqueStyleChangeReq Clone()
	{
		return new SBSectPlaqueStyleChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectPlaqueStyleChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectPlaqueStyleChangeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (PlaqueStyleId != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(SBSectPlaqueStyleChangeReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PlaqueStyleId = p1.ReadInt32();
			}
		}
	}
}
