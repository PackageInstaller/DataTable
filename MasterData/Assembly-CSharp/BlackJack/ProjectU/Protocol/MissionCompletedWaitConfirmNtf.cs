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
	public MissionCompletedWaitConfirmNtf(MissionCompletedWaitConfirmNtf _1)
		: this()
	{
		MissionConfigId_ = _1.MissionConfigId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedWaitConfirmNtf Clone()
	{
		return new MissionCompletedWaitConfirmNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MissionCompletedWaitConfirmNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedWaitConfirmNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MissionConfigId != _1.MissionConfigId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MissionConfigId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MissionConfigId);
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
	public void MergeFrom(MissionCompletedWaitConfirmNtf _1)
	{
		if (_1 != null)
		{
			if (_1.MissionConfigId != 0)
			{
				MissionConfigId = _1.MissionConfigId;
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
				MissionConfigId = _1.ReadInt32();
			}
		}
	}
}
