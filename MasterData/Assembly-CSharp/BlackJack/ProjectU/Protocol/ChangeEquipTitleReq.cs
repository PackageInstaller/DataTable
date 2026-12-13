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
	public ChangeEquipTitleReq(ChangeEquipTitleReq _1)
		: this()
	{
		TitleId_ = _1.TitleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeEquipTitleReq Clone()
	{
		return new ChangeEquipTitleReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChangeEquipTitleReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeEquipTitleReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TitleId != _1.TitleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TitleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TitleId);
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
	public void MergeFrom(ChangeEquipTitleReq _1)
	{
		if (_1 != null)
		{
			if (_1.TitleId != 0)
			{
				TitleId = _1.TitleId;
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
				TitleId = _1.ReadInt32();
			}
		}
	}
}
