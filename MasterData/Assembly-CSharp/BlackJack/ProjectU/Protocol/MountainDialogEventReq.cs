using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainDialogEventReq : IMessage<MountainDialogEventReq>, IMessage, IEquatable<MountainDialogEventReq>, IDeepCloneable<MountainDialogEventReq>
{
	private static readonly MessageParser<MountainDialogEventReq> _parser = new MessageParser<MountainDialogEventReq>(() => new MountainDialogEventReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectIndexFieldNumber = 1;

	private int SelectIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainDialogEventReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainDialogEventReq()
	{
	}

	[DebuggerNonUserCode]
	public MountainDialogEventReq(MountainDialogEventReq _1)
		: this()
	{
		SelectIndex_ = _1.SelectIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainDialogEventReq Clone()
	{
		return new MountainDialogEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainDialogEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainDialogEventReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SelectIndex != _1.SelectIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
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
		if (SelectIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SelectIndex);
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
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainDialogEventReq _1)
	{
		if (_1 != null)
		{
			if (_1.SelectIndex != 0)
			{
				SelectIndex = _1.SelectIndex;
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
				SelectIndex = _1.ReadInt32();
			}
		}
	}
}
