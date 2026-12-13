using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenMissionNPCCompleteReq : IMessage<SouShenMissionNPCCompleteReq>, IMessage, IEquatable<SouShenMissionNPCCompleteReq>, IDeepCloneable<SouShenMissionNPCCompleteReq>
{
	private static readonly MessageParser<SouShenMissionNPCCompleteReq> _parser = new MessageParser<SouShenMissionNPCCompleteReq>(() => new SouShenMissionNPCCompleteReq());

	private UnknownFieldSet _unknownFields;

	public const int NpcIdFieldNumber = 1;

	private int NpcId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenMissionNPCCompleteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SouShenMissionNPCCompleteReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenMissionNPCCompleteReq(SouShenMissionNPCCompleteReq _1)
		: this()
	{
		NpcId_ = _1.NpcId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenMissionNPCCompleteReq Clone()
	{
		return new SouShenMissionNPCCompleteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenMissionNPCCompleteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenMissionNPCCompleteReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (NpcId != _1.NpcId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (NpcId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(NpcId);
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
	public void MergeFrom(SouShenMissionNPCCompleteReq _1)
	{
		if (_1 != null)
		{
			if (_1.NpcId != 0)
			{
				NpcId = _1.NpcId;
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
				NpcId = _1.ReadInt32();
			}
		}
	}
}
