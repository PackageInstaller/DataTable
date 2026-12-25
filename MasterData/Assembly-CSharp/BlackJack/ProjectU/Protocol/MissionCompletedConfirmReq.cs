using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionCompletedConfirmReq : IMessage<MissionCompletedConfirmReq>, IMessage, IEquatable<MissionCompletedConfirmReq>, IDeepCloneable<MissionCompletedConfirmReq>
{
	private static readonly MessageParser<MissionCompletedConfirmReq> _parser = new MessageParser<MissionCompletedConfirmReq>(() => new MissionCompletedConfirmReq());

	private UnknownFieldSet _unknownFields;

	public const int MissionConfigIdFieldNumber = 1;

	private int MissionConfigId_;

	[DebuggerNonUserCode]
	public static MessageParser<MissionCompletedConfirmReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MissionConfigId
	{
		get
		{
			return MissionConfigId_;
		}
		set
		{
			MissionConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MissionCompletedConfirmReq()
	{
	}

	[DebuggerNonUserCode]
	public MissionCompletedConfirmReq(MissionCompletedConfirmReq p1)
		: this()
	{
		MissionConfigId_ = p1.MissionConfigId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedConfirmReq Clone()
	{
		return new MissionCompletedConfirmReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MissionCompletedConfirmReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedConfirmReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MissionConfigId != p1.MissionConfigId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MissionConfigId != 0)
		{
			num ^= MissionConfigId.GetHashCode();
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
		if (MissionConfigId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MissionConfigId);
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
		if (MissionConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionCompletedConfirmReq p1)
	{
		if (p1 != null)
		{
			if (p1.MissionConfigId != 0)
			{
				MissionConfigId = p1.MissionConfigId;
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
				MissionConfigId = p1.ReadInt32();
			}
		}
	}
}
