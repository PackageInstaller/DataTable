using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPBDMKFBHCN : FNJFJGIKAEC, IMessage<FPBDMKFBHCN>, IMessage, IEquatable<FPBDMKFBHCN>, IDeepCloneable<FPBDMKFBHCN>
{
	private static readonly MessageParser<FPBDMKFBHCN> MMNJJHHIGGP = new MessageParser<FPBDMKFBHCN>(() => new FPBDMKFBHCN());

	public const int KHHLMMEKGMD = 1;

	private uint OCGGDPOMALA;

	public const int PFEOLANIEIO = 2;

	private static readonly FieldCodec<uint> DFCLDLOKEMK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OLIPKAMPHLN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FPBDMKFBHCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2DialogueTypeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EMKCLGHMPGB
	{
		get
		{
			return OCGGDPOMALA;
		}
		set
		{
			OCGGDPOMALA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACKKEJFBADC => OLIPKAMPHLN;

	[DebuggerNonUserCode]
	public void MergeFrom(FPBDMKFBHCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EMKCLGHMPGB != 0)
			{
				EMKCLGHMPGB = FAGMGGJEEDO.EMKCLGHMPGB;
			}
			OLIPKAMPHLN.Add(FAGMGGJEEDO.OLIPKAMPHLN);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EMKCLGHMPGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EMKCLGHMPGB);
		}
		OLIPKAMPHLN.WriteTo(PIDKCNDGKEF, DFCLDLOKEMK);
	}

	[DebuggerNonUserCode]
	public FPBDMKFBHCN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EMKCLGHMPGB != 0)
		{
			num ^= EMKCLGHMPGB.GetHashCode();
		}
		return num ^ OLIPKAMPHLN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return EMKCLGHMPGB;
	}

	[DebuggerNonUserCode]
	public bool Equals(FPBDMKFBHCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EMKCLGHMPGB != FAGMGGJEEDO.EMKCLGHMPGB)
		{
			return false;
		}
		if (!OLIPKAMPHLN.Equals(FAGMGGJEEDO.OLIPKAMPHLN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FPBDMKFBHCN(FPBDMKFBHCN FAGMGGJEEDO)
		: this()
	{
		OCGGDPOMALA = FAGMGGJEEDO.OCGGDPOMALA;
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EMKCLGHMPGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMKCLGHMPGB);
		}
		return num + OLIPKAMPHLN.CalculateSize(DFCLDLOKEMK);
	}

	[DebuggerNonUserCode]
	public FPBDMKFBHCN Clone()
	{
		return new FPBDMKFBHCN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPBDMKFBHCN);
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
				EMKCLGHMPGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OLIPKAMPHLN.AddEntriesFrom(NJLELAOLJLP, DFCLDLOKEMK);
				break;
			}
		}
	}
}
