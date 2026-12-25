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
	public ConfActorPose(ConfActorPose p1)
		: this()
	{
		X_ = p1.X_;
		Y_ = p1.Y_;
		DirX_ = p1.DirX_;
		DirY_ = p1.DirY_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfActorPose Clone()
	{
		return new ConfActorPose(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfActorPose);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfActorPose p1)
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
		if (DirX != p1.DirX)
		{
			return false;
		}
		if (DirY != p1.DirY)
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
		if (DirX != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DirX);
		}
		if (DirY != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DirY);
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
	public void MergeFrom(ConfActorPose p1)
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
			if (p1.DirX != 0)
			{
				DirX = p1.DirX;
			}
			if (p1.DirY != 0)
			{
				DirY = p1.DirY;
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
				DirX = p1.ReadInt32();
				break;
			case 32u:
				DirY = p1.ReadInt32();
				break;
			}
		}
	}
}
