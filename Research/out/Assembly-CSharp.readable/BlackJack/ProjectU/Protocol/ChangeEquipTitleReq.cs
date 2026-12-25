using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChangeEquipTitleReq : IMessage<ChangeEquipTitleReq>, IMessage, IEquatable<ChangeEquipTitleReq>, IDeepCloneable<ChangeEquipTitleReq>
{
	private static readonly MessageParser<ChangeEquipTitleReq> _parser = new MessageParser<ChangeEquipTitleReq>(() => new ChangeEquipTitleReq());

	private UnknownFieldSet _unknownFields;

	public const int TitleIdFieldNumber = 1;

	private int TitleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChangeEquipTitleReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TitleId
	{
		get
		{
			return TitleId_;
		}
		set
		{
			TitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChangeEquipTitleReq()
	{
	}

	[DebuggerNonUserCode]
	public ChangeEquipTitleReq(ChangeEquipTitleReq p1)
		: this()
	{
		TitleId_ = p1.TitleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeEquipTitleReq Clone()
	{
		return new ChangeEquipTitleReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChangeEquipTitleReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeEquipTitleReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TitleId != p1.TitleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TitleId != 0)
		{
			num ^= TitleId.GetHashCode();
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
		if (TitleId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TitleId);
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
		if (TitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TitleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChangeEquipTitleReq p1)
	{
		if (p1 != null)
		{
			if (p1.TitleId != 0)
			{
				TitleId = p1.TitleId;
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
				TitleId = p1.ReadInt32();
			}
		}
	}
}
