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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(223);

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
	public TransformInfo(TransformInfo _1)
		: this()
	{
		X_ = _1.X_;
		Y_ = _1.Y_;
		Z_ = _1.Z_;
		Scale_ = _1.Scale_;
		Rotation_ = _1.Rotation_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TransformInfo Clone()
	{
		return new TransformInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TransformInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TransformInfo _1)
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
		if (Z != _1.Z)
		{
			return false;
		}
		if (Scale != _1.Scale)
		{
			return false;
		}
		if (Rotation != _1.Rotation)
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
		if (Z != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Z);
		}
		if (Scale != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Scale);
		}
		if (Rotation != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Rotation);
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
	public void MergeFrom(TransformInfo _1)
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
			if (_1.Z != 0)
			{
				Z = _1.Z;
			}
			if (_1.Scale != 0)
			{
				Scale = _1.Scale;
			}
			if (_1.Rotation != 0)
			{
				Rotation = _1.Rotation;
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
				Z = _1.ReadInt32();
				break;
			case 32u:
				Scale = _1.ReadInt32();
				break;
			case 40u:
				Rotation = _1.ReadInt32();
				break;
			}
		}
	}
}
