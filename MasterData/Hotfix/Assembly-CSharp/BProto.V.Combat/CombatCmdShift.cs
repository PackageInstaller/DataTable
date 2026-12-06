using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class CombatCmdShift : IMessage<CombatCmdShift>, IMessage, IEquatable<CombatCmdShift>, IDeepCloneable<CombatCmdShift>
{
	private static readonly MessageParser<CombatCmdShift> _parser = new MessageParser<CombatCmdShift>(() => new CombatCmdShift());

	private UnknownFieldSet _unknownFields;

	public const int DestFieldNumber = 1;

	private static readonly FieldCodec<Vector3> _repeated_dest_codec = FieldCodec.ForMessage(10u, Vector3.Parser);

	private readonly RepeatedField<Vector3> dest_ = new RepeatedField<Vector3>();

	public const int SpeedFieldNumber = 2;

	private float speed_;

	public const int SmoothFieldNumber = 3;

	private int smooth_;

	public const int BindStateNumFieldNumber = 4;

	private int bindStateNum_;

	[DebuggerNonUserCode]
	public static MessageParser<CombatCmdShift> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Vector3> Dest => dest_;

	[DebuggerNonUserCode]
	public float Speed
	{
		get
		{
			return speed_;
		}
		set
		{
			speed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Smooth
	{
		get
		{
			return smooth_;
		}
		set
		{
			smooth_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BindStateNum
	{
		get
		{
			return bindStateNum_;
		}
		set
		{
			bindStateNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdShift()
	{
	}

	[DebuggerNonUserCode]
	public CombatCmdShift(CombatCmdShift other)
		: this()
	{
		dest_ = other.dest_.Clone();
		speed_ = other.speed_;
		smooth_ = other.smooth_;
		bindStateNum_ = other.bindStateNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CombatCmdShift Clone()
	{
		return new CombatCmdShift(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CombatCmdShift);
	}

	[DebuggerNonUserCode]
	public bool Equals(CombatCmdShift other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!dest_.Equals(other.dest_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Speed, other.Speed))
		{
			return false;
		}
		if (Smooth != other.Smooth)
		{
			return false;
		}
		if (BindStateNum != other.BindStateNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= dest_.GetHashCode();
		if (Speed != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Speed);
		}
		if (Smooth != 0)
		{
			num ^= Smooth.GetHashCode();
		}
		if (BindStateNum != 0)
		{
			num ^= BindStateNum.GetHashCode();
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
		dest_.WriteTo(output, _repeated_dest_codec);
		if (Speed != 0f)
		{
			output.WriteRawTag(21);
			output.WriteFloat(Speed);
		}
		if (Smooth != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Smooth);
		}
		if (BindStateNum != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(BindStateNum);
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
		num += dest_.CalculateSize(_repeated_dest_codec);
		if (Speed != 0f)
		{
			num += 5;
		}
		if (Smooth != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Smooth);
		}
		if (BindStateNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BindStateNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CombatCmdShift other)
	{
		if (other != null)
		{
			dest_.Add(other.dest_);
			if (other.Speed != 0f)
			{
				Speed = other.Speed;
			}
			if (other.Smooth != 0)
			{
				Smooth = other.Smooth;
			}
			if (other.BindStateNum != 0)
			{
				BindStateNum = other.BindStateNum;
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
			case 10u:
				dest_.AddEntriesFrom(input, _repeated_dest_codec);
				break;
			case 21u:
				Speed = input.ReadFloat();
				break;
			case 24u:
				Smooth = input.ReadInt32();
				break;
			case 32u:
				BindStateNum = input.ReadInt32();
				break;
			}
		}
	}
}
