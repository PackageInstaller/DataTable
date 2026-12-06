using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICINGNDDFEK : FNJFJGIKAEC, IMessage<ICINGNDDFEK>, IMessage, IEquatable<ICINGNDDFEK>, IDeepCloneable<ICINGNDDFEK>
{
	private static readonly MessageParser<ICINGNDDFEK> MMNJJHHIGGP = new MessageParser<ICINGNDDFEK>(() => new ICINGNDDFEK());

	public const int NLDGCBLOLOF = 1;

	private uint BPNFBODOAIK;

	public const int DPFHIFBOMON = 2;

	private static readonly FieldCodec<uint> PLCNLNHMFLG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MPDGFGNCCCF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ICINGNDDFEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPointReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DOAFPNNGGOP
	{
		get
		{
			return BPNFBODOAIK;
		}
		set
		{
			BPNFBODOAIK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NDOJOCLFNJM => MPDGFGNCCCF;

	[DebuggerNonUserCode]
	public ICINGNDDFEK(ICINGNDDFEK FAGMGGJEEDO)
		: this()
	{
		BPNFBODOAIK = FAGMGGJEEDO.BPNFBODOAIK;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DOAFPNNGGOP != 0)
		{
			num ^= DOAFPNNGGOP.GetHashCode();
		}
		return num ^ MPDGFGNCCCF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DOAFPNNGGOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOAFPNNGGOP);
		}
		return num + MPDGFGNCCCF.CalculateSize(PLCNLNHMFLG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ICINGNDDFEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DOAFPNNGGOP != FAGMGGJEEDO.DOAFPNNGGOP)
		{
			return false;
		}
		if (!MPDGFGNCCCF.Equals(FAGMGGJEEDO.MPDGFGNCCCF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICINGNDDFEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DOAFPNNGGOP != 0)
			{
				DOAFPNNGGOP = FAGMGGJEEDO.DOAFPNNGGOP;
			}
			MPDGFGNCCCF.Add(FAGMGGJEEDO.MPDGFGNCCCF);
		}
	}

	public override long GetID()
	{
		return DOAFPNNGGOP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DOAFPNNGGOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DOAFPNNGGOP);
		}
		MPDGFGNCCCF.WriteTo(PIDKCNDGKEF, PLCNLNHMFLG);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICINGNDDFEK);
	}

	[DebuggerNonUserCode]
	public ICINGNDDFEK()
	{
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
				DOAFPNNGGOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MPDGFGNCCCF.AddEntriesFrom(NJLELAOLJLP, PLCNLNHMFLG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ICINGNDDFEK Clone()
	{
		return new ICINGNDDFEK(this);
	}
}
