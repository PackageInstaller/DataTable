using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaAnniversaryActionFinishReq : IMessage<UnrealSeaAnniversaryActionFinishReq>, IMessage, IEquatable<UnrealSeaAnniversaryActionFinishReq>, IDeepCloneable<UnrealSeaAnniversaryActionFinishReq>
{
	private static readonly MessageParser<UnrealSeaAnniversaryActionFinishReq> _parser = new MessageParser<UnrealSeaAnniversaryActionFinishReq>(() => new UnrealSeaAnniversaryActionFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int ActionIdFieldNumber = 3;

	private int ActionId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaAnniversaryActionFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActionId
	{
		get
		{
			return ActionId_;
		}
		set
		{
			ActionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryActionFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryActionFinishReq(UnrealSeaAnniversaryActionFinishReq _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		ActionId_ = _1.ActionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryActionFinishReq Clone()
	{
		return new UnrealSeaAnniversaryActionFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaAnniversaryActionFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaAnniversaryActionFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (ActionId != _1.ActionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ActionId != 0)
		{
			num ^= ActionId.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		if (ActionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActionId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ActionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaAnniversaryActionFinishReq _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.ActionId != 0)
			{
				ActionId = _1.ActionId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				ActionId = _1.ReadInt32();
				break;
			}
		}
	}
}
