using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GridPosition : IMessage<GridPosition>, IMessage, IEquatable<GridPosition>, IDeepCloneable<GridPosition>
{
	public static readonly GridPosition Zero = new GridPosition
	{
		X = 0,
		Y = 0
	};

	private static readonly MessageParser<GridPosition> _parser = new MessageParser<GridPosition>(() => new GridPosition());

	private UnknownFieldSet _unknownFields;

	public const int XFieldNumber = 1;

	private int X_;

	public const int YFieldNumber = 2;

	private int Y_;

	[DebuggerNonUserCode]
	public static MessageParser<GridPosition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(110);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int X
	{
		get
		{
			return X_;
		}
		set
		{
			X_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Y
	{
		get
		{
			return Y_;
		}
		set
		{
			Y_ = value;
		}
	}

	public string LogString()
	{
		return $"({X}, {Y})";
	}

	[DebuggerNonUserCode]
	public GridPosition()
	{
	}

	[DebuggerNonUserCode]
	public GridPosition(GridPosition p1)
		: this()
	{
		X_ = p1.X_;
		Y_ = p1.Y_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GridPosition Clone()
	{
		return new GridPosition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GridPosition);
	}

	[DebuggerNonUserCode]
	public bool Equals(GridPosition p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (X != p1.X)
		{
			return false;
		}
		if (Y != p1.Y)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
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
		if (X != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(X);
		}
		if (Y != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Y);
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
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GridPosition p1)
	{
		if (p1 != null)
		{
			if (p1.X != 0)
			{
				X = p1.X;
			}
			if (p1.Y != 0)
			{
				Y = p1.Y;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				X = p1.ReadInt32();
				break;
			case 16u:
				Y = p1.ReadInt32();
				break;
			}
		}
	}
}
