using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class CombatCmdMove : IMessage<CombatCmdMove>, IMessage, IEquatable<CombatCmdMove>, IDeepCloneable<CombatCmdMove>
{
	private static readonly MessageParser<CombatCmdMove> _parser = new MessageParser<CombatCmdMove>(() => new CombatCmdMove());

	private UnknownFieldSet _unknownFields;

	public const int DestFieldNumber = 1;

	private static readonly FieldCodec<Vector3> _repeated_dest_codec = FieldCodec.ForMessage(10u, Vector3.Parser);

	private readonly RepeatedField<Vector3> dest_ = new RepeatedField<Vector3>();

	public const int SpeedFieldNumber = 2;

	private float speed_;

	public const int WithRunActionFieldNumber = 3;

	private bool withRunAction_;

	public const int SmoothFieldNumber = 4;

	private int smooth_;

	public const int ManualFieldNumber = 5;

	private bool manual_;

	[DebuggerNonUserCode]
	public static MessageParser<CombatCmdMove> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool WithRunAction
	{
		get
		{
			return withRunAction_;
		}
		set
		{
			withRunAction_ = value;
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
	public bool Manual
	{
		get
		{
			return manual_;
		}
		set
		{
			manual_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdMove()
	{
	}

	[DebuggerNonUserCode]
	public CombatCmdMove(CombatCmdMove other)
		: this()
	{
		dest_ = other.dest_.Clone();
		speed_ = other.speed_;
		withRunAction_ = other.withRunAction_;
		smooth_ = other.smooth_;
		manual_ = other.manual_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CombatCmdMove Clone()
	{
		return new CombatCmdMove(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CombatCmdMove);
	}

	[DebuggerNonUserCode]
	public bool Equals(CombatCmdMove other)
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
		if (WithRunAction != other.WithRunAction)
		{
			return false;
		}
		if (Smooth != other.Smooth)
		{
			return false;
		}
		if (Manual != other.Manual)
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
		if (WithRunAction)
		{
			num ^= WithRunAction.GetHashCode();
		}
		if (Smooth != 0)
		{
			num ^= Smooth.GetHashCode();
		}
		if (Manual)
		{
			num ^= Manual.GetHashCode();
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
		if (WithRunAction)
		{
			output.WriteRawTag(24);
			output.WriteBool(WithRunAction);
		}
		if (Smooth != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Smooth);
		}
		if (Manual)
		{
			output.WriteRawTag(40);
			output.WriteBool(Manual);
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
		if (WithRunAction)
		{
			num += 2;
		}
		if (Smooth != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Smooth);
		}
		if (Manual)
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
	public void MergeFrom(CombatCmdMove other)
	{
		if (other != null)
		{
			dest_.Add(other.dest_);
			if (other.Speed != 0f)
			{
				Speed = other.Speed;
			}
			if (other.WithRunAction)
			{
				WithRunAction = other.WithRunAction;
			}
			if (other.Smooth != 0)
			{
				Smooth = other.Smooth;
			}
			if (other.Manual)
			{
				Manual = other.Manual;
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
				WithRunAction = input.ReadBool();
				break;
			case 32u:
				Smooth = input.ReadInt32();
				break;
			case 40u:
				Manual = input.ReadBool();
				break;
			}
		}
	}
}
