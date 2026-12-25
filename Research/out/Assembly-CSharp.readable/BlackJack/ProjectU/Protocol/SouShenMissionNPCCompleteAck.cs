using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenMissionNPCCompleteAck : IMessage<SouShenMissionNPCCompleteAck>, IMessage, IEquatable<SouShenMissionNPCCompleteAck>, IDeepCloneable<SouShenMissionNPCCompleteAck>
{
	private static readonly MessageParser<SouShenMissionNPCCompleteAck> _parser = new MessageParser<SouShenMissionNPCCompleteAck>(() => new SouShenMissionNPCCompleteAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int NpcIdFieldNumber = 2;

	private int NpcId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenMissionNPCCompleteAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(35);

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
	public int NpcId
	{
		get
		{
			return NpcId_;
		}
		set
		{
			NpcId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenMissionNPCCompleteAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenMissionNPCCompleteAck(SouShenMissionNPCCompleteAck p1)
		: this()
	{
		Result_ = p1.Result_;
		NpcId_ = p1.NpcId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenMissionNPCCompleteAck Clone()
	{
		return new SouShenMissionNPCCompleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenMissionNPCCompleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenMissionNPCCompleteAck p1)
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
		if (NpcId != p1.NpcId)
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
		if (NpcId != 0)
		{
			num ^= NpcId.GetHashCode();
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
		if (NpcId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(NpcId);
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
		if (NpcId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenMissionNPCCompleteAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.NpcId != 0)
			{
				NpcId = p1.NpcId;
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
				NpcId = p1.ReadInt32();
				break;
			}
		}
	}
}
