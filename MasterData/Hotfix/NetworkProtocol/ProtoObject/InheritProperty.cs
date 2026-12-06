using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class InheritProperty : IMessage<InheritProperty>, IMessage, IEquatable<InheritProperty>, IDeepCloneable<InheritProperty>, IBufferMessage
{
	private static readonly MessageParser<InheritProperty> _parser = new MessageParser<InheritProperty>(() => new InheritProperty());

	private UnknownFieldSet _unknownFields;

	public const int HpFieldNumber = 101;

	private int hp_;

	public const int ApFieldNumber = 102;

	private int ap_;

	public const int WillValueFieldNumber = 103;

	private int willValue_;

	public const int ShieldHpFieldNumber = 104;

	private int shieldHp_;

	public const int PotentialFieldNumber = 105;

	private int potential_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<InheritProperty> Parser => _parser;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GunReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Hp
	{
		get
		{
			return hp_;
		}
		set
		{
			hp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Ap
	{
		get
		{
			return ap_;
		}
		set
		{
			ap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WillValue
	{
		get
		{
			return willValue_;
		}
		set
		{
			willValue_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ShieldHp
	{
		get
		{
			return shieldHp_;
		}
		set
		{
			shieldHp_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int Potential
	{
		get
		{
			return potential_;
		}
		set
		{
			potential_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InheritProperty()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InheritProperty(InheritProperty other)
		: this()
	{
		hp_ = other.hp_;
		ap_ = other.ap_;
		willValue_ = other.willValue_;
		shieldHp_ = other.shieldHp_;
		potential_ = other.potential_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InheritProperty Clone()
	{
		return new InheritProperty(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as InheritProperty);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InheritProperty other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Hp != other.Hp)
		{
			return false;
		}
		if (Ap != other.Ap)
		{
			return false;
		}
		if (WillValue != other.WillValue)
		{
			return false;
		}
		if (ShieldHp != other.ShieldHp)
		{
			return false;
		}
		if (Potential != other.Potential)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
		}
		if (Ap != 0)
		{
			num ^= Ap.GetHashCode();
		}
		if (WillValue != 0)
		{
			num ^= WillValue.GetHashCode();
		}
		if (ShieldHp != 0)
		{
			num ^= ShieldHp.GetHashCode();
		}
		if (Potential != 0)
		{
			num ^= Potential.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Hp != 0)
		{
			output.WriteRawTag(168, 6);
			output.WriteInt32(Hp);
		}
		if (Ap != 0)
		{
			output.WriteRawTag(176, 6);
			output.WriteInt32(Ap);
		}
		if (WillValue != 0)
		{
			output.WriteRawTag(184, 6);
			output.WriteInt32(WillValue);
		}
		if (ShieldHp != 0)
		{
			output.WriteRawTag(192, 6);
			output.WriteInt32(ShieldHp);
		}
		if (Potential != 0)
		{
			output.WriteRawTag(200, 6);
			output.WriteInt32(Potential);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Hp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Hp);
		}
		if (Ap != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Ap);
		}
		if (WillValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WillValue);
		}
		if (ShieldHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShieldHp);
		}
		if (Potential != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Potential);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(InheritProperty other)
	{
		if (other != null)
		{
			if (other.Hp != 0)
			{
				Hp = other.Hp;
			}
			if (other.Ap != 0)
			{
				Ap = other.Ap;
			}
			if (other.WillValue != 0)
			{
				WillValue = other.WillValue;
			}
			if (other.ShieldHp != 0)
			{
				ShieldHp = other.ShieldHp;
			}
			if (other.Potential != 0)
			{
				Potential = other.Potential;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 808u:
				Hp = input.ReadInt32();
				break;
			case 816u:
				Ap = input.ReadInt32();
				break;
			case 824u:
				WillValue = input.ReadInt32();
				break;
			case 832u:
				ShieldHp = input.ReadInt32();
				break;
			case 840u:
				Potential = input.ReadInt32();
				break;
			}
		}
	}
}
