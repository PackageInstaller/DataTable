using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionCompletedAllConfirmReq : IMessage<MissionCompletedAllConfirmReq>, IMessage, IEquatable<MissionCompletedAllConfirmReq>, IDeepCloneable<MissionCompletedAllConfirmReq>
{
	private static readonly MessageParser<MissionCompletedAllConfirmReq> _parser = new MessageParser<MissionCompletedAllConfirmReq>(() => new MissionCompletedAllConfirmReq());

	private UnknownFieldSet _unknownFields;

	public const int MissionTypeFieldNumber = 1;

	private int MissionType_;

	[DebuggerNonUserCode]
	public static MessageParser<MissionCompletedAllConfirmReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MissionType
	{
		get
		{
			return MissionType_;
		}
		set
		{
			MissionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmReq()
	{
	}

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmReq(MissionCompletedAllConfirmReq _1)
		: this()
	{
		MissionType_ = _1.MissionType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmReq Clone()
	{
		return new MissionCompletedAllConfirmReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MissionCompletedAllConfirmReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedAllConfirmReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MissionType != _1.MissionType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MissionType != 0)
		{
			num ^= MissionType.GetHashCode();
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
		if (MissionType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MissionType);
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
		if (MissionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionCompletedAllConfirmReq _1)
	{
		if (_1 != null)
		{
			if (_1.MissionType != 0)
			{
				MissionType = _1.MissionType;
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
				MissionType = _1.ReadInt32();
			}
		}
	}
}
