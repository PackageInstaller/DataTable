using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointAddEngeryFishReq : IMessage<AppointAddEngeryFishReq>, IMessage, IEquatable<AppointAddEngeryFishReq>, IDeepCloneable<AppointAddEngeryFishReq>
{
	private static readonly MessageParser<AppointAddEngeryFishReq> _parser = new MessageParser<AppointAddEngeryFishReq>(() => new AppointAddEngeryFishReq());

	private UnknownFieldSet _unknownFields;

	public const int CountFieldNumber = 1;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointAddEngeryFishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointAddEngeryFishReq()
	{
	}

	[DebuggerNonUserCode]
	public AppointAddEngeryFishReq(AppointAddEngeryFishReq p1)
		: this()
	{
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointAddEngeryFishReq Clone()
	{
		return new AppointAddEngeryFishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointAddEngeryFishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointAddEngeryFishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (Count != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Count);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointAddEngeryFishReq p1)
	{
		if (p1 != null)
		{
			if (p1.Count != 0)
			{
				Count = p1.Count;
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
				Count = p1.ReadInt32();
			}
		}
	}
}
