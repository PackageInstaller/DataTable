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
	public AppointStartReq(AppointStartReq p1)
		: this()
	{
		AppointId_ = p1.AppointId_;
		Round_ = p1.Round_;
		CharIdList_ = p1.CharIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointStartReq Clone()
	{
		return new AppointStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AppointId != p1.AppointId)
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (!CharIdList_.Equals(p1.CharIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (AppointId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AppointId);
		}
		if (Round != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Round);
		}
		CharIdList_.WriteTo(p1, _repeated_CharIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(AppointStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.AppointId != 0)
			{
				AppointId = p1.AppointId;
			}
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			CharIdList_.Add(p1.CharIdList_);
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
				AppointId = p1.ReadInt32();
				break;
			case 16u:
				Round = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CharIdList_.AddEntriesFrom(p1, _repeated_CharIdList_codec);
				break;
			}
		}
	}
}
