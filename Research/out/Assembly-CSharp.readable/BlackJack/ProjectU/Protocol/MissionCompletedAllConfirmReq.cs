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
	public MissionCompletedAllConfirmReq(MissionCompletedAllConfirmReq p1)
		: this()
	{
		MissionType_ = p1.MissionType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmReq Clone()
	{
		return new MissionCompletedAllConfirmReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MissionCompletedAllConfirmReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedAllConfirmReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MissionType != p1.MissionType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MissionType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MissionType);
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
	public void MergeFrom(MissionCompletedAllConfirmReq p1)
	{
		if (p1 != null)
		{
			if (p1.MissionType != 0)
			{
				MissionType = p1.MissionType;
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
				MissionType = p1.ReadInt32();
			}
		}
	}
}
