using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GachaBoxDraw : IMessage<CS_GachaBoxDraw>, IMessage, IEquatable<CS_GachaBoxDraw>, IDeepCloneable<CS_GachaBoxDraw>
{
	private static readonly MessageParser<CS_GachaBoxDraw> _parser = new MessageParser<CS_GachaBoxDraw>(() => new CS_GachaBoxDraw());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int IsSingleFieldNumber = 2;

	private bool isSingle_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GachaBoxDraw> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GachaBoxReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSingle
	{
		get
		{
			return isSingle_;
		}
		set
		{
			isSingle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_GachaBoxDraw()
	{
	}

	[DebuggerNonUserCode]
	public CS_GachaBoxDraw(CS_GachaBoxDraw other)
		: this()
	{
		id_ = other.id_;
		isSingle_ = other.isSingle_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GachaBoxDraw Clone()
	{
		return new CS_GachaBoxDraw(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GachaBoxDraw);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GachaBoxDraw other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (IsSingle != other.IsSingle)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsSingle)
		{
			num ^= IsSingle.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		if (IsSingle)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsSingle);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsSingle)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GachaBoxDraw other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.IsSingle)
			{
				IsSingle = other.IsSingle;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				IsSingle = input.ReadBool();
				break;
			}
		}
	}
}
