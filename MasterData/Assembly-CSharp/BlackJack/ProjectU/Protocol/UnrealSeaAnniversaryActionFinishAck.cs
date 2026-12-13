using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaAnniversaryActionFinishAck : IMessage<UnrealSeaAnniversaryActionFinishAck>, IMessage, IEquatable<UnrealSeaAnniversaryActionFinishAck>, IDeepCloneable<UnrealSeaAnniversaryActionFinishAck>
{
	private static readonly MessageParser<UnrealSeaAnniversaryActionFinishAck> _parser = new MessageParser<UnrealSeaAnniversaryActionFinishAck>(() => new UnrealSeaAnniversaryActionFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int ActionIdFieldNumber = 3;

	private int ActionId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaAnniversaryActionFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(17);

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
	public UnrealSeaAnniversaryActionFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryActionFinishAck(UnrealSeaAnniversaryActionFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ActivityId_ = _1.ActivityId_;
		ActionId_ = _1.ActionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryActionFinishAck Clone()
	{
		return new UnrealSeaAnniversaryActionFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaAnniversaryActionFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaAnniversaryActionFinishAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(UnrealSeaAnniversaryActionFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			case 8u:
				Result = _1.ReadInt32();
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
