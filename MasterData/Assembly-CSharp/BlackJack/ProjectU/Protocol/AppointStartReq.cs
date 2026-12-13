using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointStartReq : IMessage<AppointStartReq>, IMessage, IEquatable<AppointStartReq>, IDeepCloneable<AppointStartReq>
{
	private static readonly MessageParser<AppointStartReq> _parser = new MessageParser<AppointStartReq>(() => new AppointStartReq());

	private UnknownFieldSet _unknownFields;

	public const int AppointIdFieldNumber = 1;

	private int AppointId_;

	public const int RoundFieldNumber = 2;

	private int Round_;

	public const int CharIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CharIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<AppointStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AppointId
	{
		get
		{
			return AppointId_;
		}
		set
		{
			AppointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIdList => CharIdList_;

	[DebuggerNonUserCode]
	public AppointStartReq()
	{
	}

	[DebuggerNonUserCode]
	public AppointStartReq(AppointStartReq _1)
		: this()
	{
		AppointId_ = _1.AppointId_;
		Round_ = _1.Round_;
		CharIdList_ = _1.CharIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointStartReq Clone()
	{
		return new AppointStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AppointStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AppointId != _1.AppointId)
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (!CharIdList_.Equals(_1.CharIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AppointId != 0)
		{
			num ^= AppointId.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		num ^= CharIdList_.GetHashCode();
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
		if (AppointId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AppointId);
		}
		if (Round != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Round);
		}
		CharIdList_.WriteTo(_1, _repeated_CharIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AppointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AppointId);
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		num += CharIdList_.CalculateSize(_repeated_CharIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.AppointId != 0)
			{
				AppointId = _1.AppointId;
			}
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			CharIdList_.Add(_1.CharIdList_);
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
				AppointId = _1.ReadInt32();
				break;
			case 16u:
				Round = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CharIdList_.AddEntriesFrom(_1, _repeated_CharIdList_codec);
				break;
			}
		}
	}
}
