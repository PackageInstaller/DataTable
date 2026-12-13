using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaDialogSectionReq : IMessage<UnrealSeaDialogSectionReq>, IMessage, IEquatable<UnrealSeaDialogSectionReq>, IDeepCloneable<UnrealSeaDialogSectionReq>
{
	private static readonly MessageParser<UnrealSeaDialogSectionReq> _parser = new MessageParser<UnrealSeaDialogSectionReq>(() => new UnrealSeaDialogSectionReq());

	private UnknownFieldSet _unknownFields;

	public const int SectionIdFieldNumber = 1;

	private int SectionId_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaDialogSectionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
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
	public UnrealSeaDialogSectionReq()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaDialogSectionReq(UnrealSeaDialogSectionReq _1)
		: this()
	{
		SectionId_ = _1.SectionId_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaDialogSectionReq Clone()
	{
		return new UnrealSeaDialogSectionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaDialogSectionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaDialogSectionReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (SectionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SectionId);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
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
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaDialogSectionReq _1)
	{
		if (_1 != null)
		{
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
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
				SectionId = _1.ReadInt32();
				break;
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
