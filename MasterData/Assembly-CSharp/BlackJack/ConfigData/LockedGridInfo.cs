using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LockedGridInfo : IMessage<LockedGridInfo>, IMessage, IEquatable<LockedGridInfo>, IDeepCloneable<LockedGridInfo>
{
	private static readonly MessageParser<LockedGridInfo> _parser = new MessageParser<LockedGridInfo>(() => new LockedGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int GridTypeFieldNumber = 1;

	private int GridType_;

	public const int XFieldNumber = 2;

	private int X_;

	public const int YFieldNumber = 3;

	private int Y_;

	[DebuggerNonUserCode]
	public static MessageParser<LockedGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(143);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GridType
	{
		get
		{
			return GridType_;
		}
		set
		{
			GridType_ = value;
		}
	}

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

	[DebuggerNonUserCode]
	public LockedGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public LockedGridInfo(LockedGridInfo _1)
		: this()
	{
		GridType_ = _1.GridType_;
		X_ = _1.X_;
		Y_ = _1.Y_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LockedGridInfo Clone()
	{
		return new LockedGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LockedGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LockedGridInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GridType != _1.GridType)
		{
			return false;
		}
		if (X != _1.X)
		{
			return false;
		}
		if (Y != _1.Y)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GridType != 0)
		{
			num ^= GridType.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GridType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GridType);
		}
		if (X != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(X);
		}
		if (Y != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Y);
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
		if (GridType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridType);
		}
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
	public void MergeFrom(LockedGridInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GridType != 0)
			{
				GridType = _1.GridType;
			}
			if (_1.X != 0)
			{
				X = _1.X;
			}
			if (_1.Y != 0)
			{
				Y = _1.Y;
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
				GridType = _1.ReadInt32();
				break;
			case 16u:
				X = _1.ReadInt32();
				break;
			case 24u:
				Y = _1.ReadInt32();
				break;
			}
		}
	}
}
