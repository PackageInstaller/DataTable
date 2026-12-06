using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class CombatCmdTurn : IMessage<CombatCmdTurn>, IMessage, IEquatable<CombatCmdTurn>, IDeepCloneable<CombatCmdTurn>
{
	private static readonly MessageParser<CombatCmdTurn> _parser = new MessageParser<CombatCmdTurn>(() => new CombatCmdTurn());

	private UnknownFieldSet _unknownFields;

	public const int DirFieldNumber = 1;

	private Vector3 dir_;

	public const int SmoothFieldNumber = 2;

	private int smooth_;

	public const int BindStateNumFieldNumber = 3;

	private int bindStateNum_;

	[DebuggerNonUserCode]
	public static MessageParser<CombatCmdTurn> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public Vector3 Dir
	{
		get
		{
			return dir_;
		}
		set
		{
			dir_ = value;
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
	public CombatCmdTurn()
	{
	}

	[DebuggerNonUserCode]
	public CombatCmdTurn(CombatCmdTurn other)
		: this()
	{
		dir_ = ((other.dir_ != null) ? other.dir_.Clone() : null);
		smooth_ = other.smooth_;
		bindStateNum_ = other.bindStateNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CombatCmdTurn Clone()
	{
		return new CombatCmdTurn(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CombatCmdTurn);
	}

	[DebuggerNonUserCode]
	public bool Equals(CombatCmdTurn other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Dir, other.Dir))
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
		if (dir_ != null)
		{
			num ^= Dir.GetHashCode();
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
		if (dir_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Dir);
		}
		if (Smooth != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Smooth);
		}
		if (BindStateNum != 0)
		{
			output.WriteRawTag(24);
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
		if (dir_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Dir);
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
	public void MergeFrom(CombatCmdTurn other)
	{
		if (other == null)
		{
			return;
		}
		if (other.dir_ != null)
		{
			if (dir_ == null)
			{
				Dir = new Vector3();
			}
			Dir.MergeFrom(other.Dir);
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
				if (dir_ == null)
				{
					Dir = new Vector3();
				}
				input.ReadMessage(Dir);
				break;
			case 16u:
				Smooth = input.ReadInt32();
				break;
			case 24u:
				BindStateNum = input.ReadInt32();
				break;
			}
		}
	}
}
