using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TransformInfo : IMessage<TransformInfo>, IMessage, IEquatable<TransformInfo>, IDeepCloneable<TransformInfo>
{
	private static readonly MessageParser<TransformInfo> _parser = new MessageParser<TransformInfo>(() => new TransformInfo());

	private UnknownFieldSet _unknownFields;

	public const int XFieldNumber = 1;

	private int X_;

	public const int YFieldNumber = 2;

	private int Y_;

	public const int ZFieldNumber = 3;

	private int Z_;

	public const int ScaleFieldNumber = 4;

	private int Scale_;

	public const int RotationFieldNumber = 5;

	private int Rotation_;

	[DebuggerNonUserCode]
	public static MessageParser<TransformInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(228);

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
	public int Z
	{
		get
		{
			return Z_;
		}
		set
		{
			Z_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Scale
	{
		get
		{
			return Scale_;
		}
		set
		{
			Scale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rotation
	{
		get
		{
			return Rotation_;
		}
		set
		{
			Rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TransformInfo()
	{
	}

	[DebuggerNonUserCode]
	public TransformInfo(TransformInfo p1)
		: this()
	{
		X_ = p1.X_;
		Y_ = p1.Y_;
		Z_ = p1.Z_;
		Scale_ = p1.Scale_;
		Rotation_ = p1.Rotation_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TransformInfo Clone()
	{
		return new TransformInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TransformInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TransformInfo p1)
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
		if (Z != p1.Z)
		{
			return false;
		}
		if (Scale != p1.Scale)
		{
			return false;
		}
		if (Rotation != p1.Rotation)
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
		if (Z != 0)
		{
			num ^= Z.GetHashCode();
		}
		if (Scale != 0)
		{
			num ^= Scale.GetHashCode();
		}
		if (Rotation != 0)
		{
			num ^= Rotation.GetHashCode();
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
		if (Z != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Z);
		}
		if (Scale != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Scale);
		}
		if (Rotation != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Rotation);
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
		if (Z != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Z);
		}
		if (Scale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Scale);
		}
		if (Rotation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rotation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TransformInfo p1)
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
			if (p1.Z != 0)
			{
				Z = p1.Z;
			}
			if (p1.Scale != 0)
			{
				Scale = p1.Scale;
			}
			if (p1.Rotation != 0)
			{
				Rotation = p1.Rotation;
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
				Z = p1.ReadInt32();
				break;
			case 32u:
				Scale = p1.ReadInt32();
				break;
			case 40u:
				Rotation = p1.ReadInt32();
				break;
			}
		}
	}
}
