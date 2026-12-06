using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCLCPGDKKFJ : FNJFJGIKAEC, IMessage<FCLCPGDKKFJ>, IMessage, IEquatable<FCLCPGDKKFJ>, IDeepCloneable<FCLCPGDKKFJ>
{
	private static readonly MessageParser<FCLCPGDKKFJ> MMNJJHHIGGP = new MessageParser<FCLCPGDKKFJ>(() => new FCLCPGDKKFJ());

	public const int HJDNKEPKHHH = 1;

	private uint PPJFKPJODJB;

	public const int BEGBLHENJHM = 2;

	private static readonly FieldCodec<uint> LJHKFGFIKFJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LOFIGDBOIND = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FCLCPGDKKFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2TargetReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NNOABMEPPBB
	{
		get
		{
			return PPJFKPJODJB;
		}
		set
		{
			PPJFKPJODJB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AEBGIGLHENM => LOFIGDBOIND;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCLCPGDKKFJ);
	}

	[DebuggerNonUserCode]
	public FCLCPGDKKFJ(FCLCPGDKKFJ FAGMGGJEEDO)
		: this()
	{
		PPJFKPJODJB = FAGMGGJEEDO.PPJFKPJODJB;
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NNOABMEPPBB != 0)
		{
			num ^= NNOABMEPPBB.GetHashCode();
		}
		return num ^ LOFIGDBOIND.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(FCLCPGDKKFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NNOABMEPPBB != FAGMGGJEEDO.NNOABMEPPBB)
		{
			return false;
		}
		if (!LOFIGDBOIND.Equals(FAGMGGJEEDO.LOFIGDBOIND))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NNOABMEPPBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNOABMEPPBB);
		}
		return num + LOFIGDBOIND.CalculateSize(LJHKFGFIKFJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCLCPGDKKFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NNOABMEPPBB != 0)
			{
				NNOABMEPPBB = FAGMGGJEEDO.NNOABMEPPBB;
			}
			LOFIGDBOIND.Add(FAGMGGJEEDO.LOFIGDBOIND);
		}
	}

	[DebuggerNonUserCode]
	public FCLCPGDKKFJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NNOABMEPPBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NNOABMEPPBB);
		}
		LOFIGDBOIND.WriteTo(PIDKCNDGKEF, LJHKFGFIKFJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				NNOABMEPPBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LOFIGDBOIND.AddEntriesFrom(NJLELAOLJLP, LJHKFGFIKFJ);
				break;
			}
		}
	}

	public override long GetID()
	{
		return NNOABMEPPBB;
	}

	[DebuggerNonUserCode]
	public FCLCPGDKKFJ Clone()
	{
		return new FCLCPGDKKFJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
