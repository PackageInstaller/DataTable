using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionCompletedWaitConfirmNtf : IMessage<MissionCompletedWaitConfirmNtf>, IMessage, IEquatable<MissionCompletedWaitConfirmNtf>, IDeepCloneable<MissionCompletedWaitConfirmNtf>
{
	private static readonly MessageParser<MissionCompletedWaitConfirmNtf> _parser = new MessageParser<MissionCompletedWaitConfirmNtf>(() => new MissionCompletedWaitConfirmNtf());

	private UnknownFieldSet _unknownFields;

	public const int MissionConfigIdFieldNumber = 1;

	private int MissionConfigId_;

	[DebuggerNonUserCode]
	public static MessageParser<MissionCompletedWaitConfirmNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(5);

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
	public MissionCompletedWaitConfirmNtf()
	{
	}

	[DebuggerNonUserCode]
	public MissionCompletedWaitConfirmNtf(MissionCompletedWaitConfirmNtf p1)
		: this()
	{
		MissionConfigId_ = p1.MissionConfigId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedWaitConfirmNtf Clone()
	{
		return new MissionCompletedWaitConfirmNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MissionCompletedWaitConfirmNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedWaitConfirmNtf p1)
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
	public void MergeFrom(MissionCompletedWaitConfirmNtf p1)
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
