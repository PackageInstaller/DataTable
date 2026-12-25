using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectTuDiChangeReq : IMessage<SBSectTuDiChangeReq>, IMessage, IEquatable<SBSectTuDiChangeReq>, IDeepCloneable<SBSectTuDiChangeReq>
{
	private static readonly MessageParser<SBSectTuDiChangeReq> _parser = new MessageParser<SBSectTuDiChangeReq>(() => new SBSectTuDiChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectTuDiChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectTuDiChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectTuDiChangeReq(SBSectTuDiChangeReq p1)
		: this()
	{
		SlotId_ = p1.SlotId_;
		CharId_ = p1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectTuDiChangeReq Clone()
	{
		return new SBSectTuDiChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectTuDiChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectTuDiChangeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		if (SlotId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotId);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectTuDiChangeReq p1)
	{
		if (p1 != null)
		{
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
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
				SlotId = p1.ReadInt32();
				break;
			case 16u:
				CharId = p1.ReadInt32();
				break;
			}
		}
	}
}
