using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationFaBaoResetReq : IMessage<GDTribulationFaBaoResetReq>, IMessage, IEquatable<GDTribulationFaBaoResetReq>, IDeepCloneable<GDTribulationFaBaoResetReq>
{
	private static readonly MessageParser<GDTribulationFaBaoResetReq> _parser = new MessageParser<GDTribulationFaBaoResetReq>(() => new GDTribulationFaBaoResetReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int ResetTypesFieldNumber = 3;

	private int ResetTypes_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationFaBaoResetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ResetTypes
	{
		get
		{
			return ResetTypes_;
		}
		set
		{
			ResetTypes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GDTribulationFaBaoResetReq()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationFaBaoResetReq(GDTribulationFaBaoResetReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		ResetTypes_ = _1.ResetTypes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationFaBaoResetReq Clone()
	{
		return new GDTribulationFaBaoResetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTribulationFaBaoResetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationFaBaoResetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (ResetTypes != _1.ResetTypes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ResetTypes != 0)
		{
			num ^= ResetTypes.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (ResetTypes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ResetTypes);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ResetTypes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ResetTypes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationFaBaoResetReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.ResetTypes != 0)
			{
				ResetTypes = _1.ResetTypes;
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
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				ResetTypes = _1.ReadInt32();
				break;
			}
		}
	}
}
