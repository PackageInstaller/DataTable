using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfActorPose : IMessage<ConfActorPose>, IMessage, IEquatable<ConfActorPose>, IDeepCloneable<ConfActorPose>
{
	private static readonly MessageParser<ConfActorPose> _parser = new MessageParser<ConfActorPose>(() => new ConfActorPose());

	private UnknownFieldSet _unknownFields;

	public const int XFieldNumber = 1;

	private int X_;

	public const int YFieldNumber = 2;

	private int Y_;

	public const int DirXFieldNumber = 3;

	private int DirX_;

	public const int DirYFieldNumber = 4;

	private int DirY_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfActorPose> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(59);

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
	public int DirX
	{
		get
		{
			return DirX_;
		}
		set
		{
			DirX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DirY
	{
		get
		{
			return DirY_;
		}
		set
		{
			DirY_ = value;
		}
	}

	public int Convert2Int()
	{
		return X * 1000 + Y;
	}

	public ConfActorPose Copy()
	{
		return new ConfActorPose
		{
			X = X,
			Y = Y,
			DirX = DirX,
			DirY = DirY
		};
	}

	[DebuggerNonUserCode]
	public ConfActorPose()
	{
	}

	[DebuggerNonUserCode]
	public ConfActorPose(ConfActorPose _1)
		: this()
	{
		X_ = _1.X_;
		Y_ = _1.Y_;
		DirX_ = _1.DirX_;
		DirY_ = _1.DirY_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfActorPose Clone()
	{
		return new ConfActorPose(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfActorPose);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfActorPose _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (X != _1.X)
		{
			return false;
		}
		if (Y != _1.Y)
		{
			return false;
		}
		if (DirX != _1.DirX)
		{
			return false;
		}
		if (DirY != _1.DirY)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (DirX != 0)
		{
			num ^= DirX.GetHashCode();
		}
		if (DirY != 0)
		{
			num ^= DirY.GetHashCode();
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
		if (X != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(X);
		}
		if (Y != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Y);
		}
		if (DirX != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DirX);
		}
		if (DirY != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DirY);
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
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (DirX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirX);
		}
		if (DirY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirY);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfActorPose _1)
	{
		if (_1 != null)
		{
			if (_1.X != 0)
			{
				X = _1.X;
			}
			if (_1.Y != 0)
			{
				Y = _1.Y;
			}
			if (_1.DirX != 0)
			{
				DirX = _1.DirX;
			}
			if (_1.DirY != 0)
			{
				DirY = _1.DirY;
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
				X = _1.ReadInt32();
				break;
			case 16u:
				Y = _1.ReadInt32();
				break;
			case 24u:
				DirX = _1.ReadInt32();
				break;
			case 32u:
				DirY = _1.ReadInt32();
				break;
			}
		}
	}
}
