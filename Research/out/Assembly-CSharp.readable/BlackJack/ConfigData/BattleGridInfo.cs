using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleGridInfo : IMessage<BattleGridInfo>, IMessage, IEquatable<BattleGridInfo>, IDeepCloneable<BattleGridInfo>
{
	private static readonly MessageParser<BattleGridInfo> _parser = new MessageParser<BattleGridInfo>(() => new BattleGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int XFieldNumber = 1;

	private int X_;

	public const int YFieldNumber = 2;

	private int Y_;

	public const int GridTypeFieldNumber = 3;

	private GridType GridType_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(22);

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

	[DebuggerNonUserCode]
	public GridType GridType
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
	public BattleGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleGridInfo(BattleGridInfo p1)
		: this()
	{
		X_ = p1.X_;
		Y_ = p1.Y_;
		GridType_ = p1.GridType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleGridInfo Clone()
	{
		return new BattleGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleGridInfo p1)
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
		if (GridType != p1.GridType)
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
		if (GridType != GridType.GridType_Invalid)
		{
			num ^= GridType.GetHashCode();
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
		if (GridType != GridType.GridType_Invalid)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)GridType);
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
		if (GridType != GridType.GridType_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GridType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleGridInfo p1)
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
			if (p1.GridType != GridType.GridType_Invalid)
			{
				GridType = p1.GridType;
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
			case 24u:
				GridType_ = (GridType)p1.ReadEnum();
				break;
			}
		}
	}
}
