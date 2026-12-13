using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChangeWorldMapReq : IMessage<ChangeWorldMapReq>, IMessage, IEquatable<ChangeWorldMapReq>, IDeepCloneable<ChangeWorldMapReq>
{
	private static readonly MessageParser<ChangeWorldMapReq> _parser = new MessageParser<ChangeWorldMapReq>(() => new ChangeWorldMapReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetWorldIdFieldNumber = 2;

	private int TargetWorldId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChangeWorldMapReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TargetWorldId
	{
		get
		{
			return TargetWorldId_;
		}
		set
		{
			TargetWorldId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChangeWorldMapReq()
	{
	}

	[DebuggerNonUserCode]
	public ChangeWorldMapReq(ChangeWorldMapReq _1)
		: this()
	{
		TargetWorldId_ = _1.TargetWorldId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeWorldMapReq Clone()
	{
		return new ChangeWorldMapReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChangeWorldMapReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeWorldMapReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetWorldId != _1.TargetWorldId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetWorldId != 0)
		{
			num ^= TargetWorldId.GetHashCode();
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
		if (TargetWorldId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TargetWorldId);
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
		if (TargetWorldId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetWorldId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChangeWorldMapReq _1)
	{
		if (_1 != null)
		{
			if (_1.TargetWorldId != 0)
			{
				TargetWorldId = _1.TargetWorldId;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				TargetWorldId = _1.ReadInt32();
			}
		}
	}
}
