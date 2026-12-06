using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JGOOBIJNDNJ : FNJFJGIKAEC, IMessage<JGOOBIJNDNJ>, IMessage, IEquatable<JGOOBIJNDNJ>, IDeepCloneable<JGOOBIJNDNJ>
{
	private static readonly MessageParser<JGOOBIJNDNJ> MMNJJHHIGGP = new MessageParser<JGOOBIJNDNJ>(() => new JGOOBIJNDNJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int BNIPBDAPHNK = 3;

	private uint HIGNPBFLPID;

	public const int CKDALDOGLJP = 4;

	private JPKBLHJDOAI OBNIMGELFLC;

	public const int ECDFPDMMPON = 5;

	private JPKBLHJDOAI EDFOMIANJFN;

	public const int PMDMAOAGAKK = 6;

	private int DIEBPJOPKAN;

	public const int HIAOEBLILGI = 7;

	private uint BHLNOLNPFAI;

	public const int JKLEDCAFCJB = 8;

	private uint DKCPFLLHLAL;

	public const int GGDPGAONKAO = 9;

	private uint AJMIOMJCKMH;

	public const int LFOAEFFLKBO = 10;

	private uint BPPACACDCFD;

	public const int LCEHGIOAGHE = 11;

	private uint CCPNOJPGNDI;

	public const int JPOOCELLLHE = 12;

	private string EPDNEAMFHBM = "";

	[DebuggerNonUserCode]
	public static MessageParser<JGOOBIJNDNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeDifficultyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPBEGGOGKOH
	{
		get
		{
			return HIGNPBFLPID;
		}
		set
		{
			HIGNPBFLPID = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DOALJAJKGHP
	{
		get
		{
			return OBNIMGELFLC;
		}
		set
		{
			OBNIMGELFLC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FDAJGOJMLBB
	{
		get
		{
			return EDFOMIANJFN;
		}
		set
		{
			EDFOMIANJFN = value;
		}
	}

	[DebuggerNonUserCode]
	public int ILNCPNJDGCH
	{
		get
		{
			return DIEBPJOPKAN;
		}
		set
		{
			DIEBPJOPKAN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JELGCODAICC
	{
		get
		{
			return BHLNOLNPFAI;
		}
		set
		{
			BHLNOLNPFAI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MIHHAEEDEGI
	{
		get
		{
			return DKCPFLLHLAL;
		}
		set
		{
			DKCPFLLHLAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EFLPBAFKCNO
	{
		get
		{
			return AJMIOMJCKMH;
		}
		set
		{
			AJMIOMJCKMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DKBJBFAHGBE
	{
		get
		{
			return BPPACACDCFD;
		}
		set
		{
			BPPACACDCFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLBLCMNCHPF
	{
		get
		{
			return CCPNOJPGNDI;
		}
		set
		{
			CCPNOJPGNDI = value;
		}
	}

	[DebuggerNonUserCode]
	public string JHCJDOGJDBK
	{
		get
		{
			return EPDNEAMFHBM;
		}
		set
		{
			EPDNEAMFHBM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint PLDOCPIKIBF => MPBEGGOGKOH;

	public JPKBLHJDOAI OKNBDCMAOKF => DOALJAJKGHP;

	public JPKBLHJDOAI HIFFMPDPOHD => FDAJGOJMLBB;

	public int BNGIEFMDBJD => ILNCPNJDGCH;

	public uint BEHMKEPMCJI => JELGCODAICC;

	public uint PDHMIFOADMN => MIHHAEEDEGI;

	public uint CNOINAKEJBH => EFLPBAFKCNO;

	public uint KHBDCFOGJML => DKBJBFAHGBE;

	public uint KKMMIFGPHDN => PLBLCMNCHPF;

	public string JCCMOBAMOHD => JHCJDOGJDBK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (MPBEGGOGKOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MPBEGGOGKOH);
		}
		if (OBNIMGELFLC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DOALJAJKGHP);
		}
		if (EDFOMIANJFN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FDAJGOJMLBB);
		}
		if (ILNCPNJDGCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(ILNCPNJDGCH);
		}
		if (JELGCODAICC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JELGCODAICC);
		}
		if (MIHHAEEDEGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MIHHAEEDEGI);
		}
		if (EFLPBAFKCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EFLPBAFKCNO);
		}
		if (DKBJBFAHGBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DKBJBFAHGBE);
		}
		if (PLBLCMNCHPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PLBLCMNCHPF);
		}
		if (JHCJDOGJDBK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(JHCJDOGJDBK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (MPBEGGOGKOH != 0)
		{
			num ^= MPBEGGOGKOH.GetHashCode();
		}
		if (OBNIMGELFLC != null)
		{
			num ^= DOALJAJKGHP.GetHashCode();
		}
		if (EDFOMIANJFN != null)
		{
			num ^= FDAJGOJMLBB.GetHashCode();
		}
		if (ILNCPNJDGCH != 0)
		{
			num ^= ILNCPNJDGCH.GetHashCode();
		}
		if (JELGCODAICC != 0)
		{
			num ^= JELGCODAICC.GetHashCode();
		}
		if (MIHHAEEDEGI != 0)
		{
			num ^= MIHHAEEDEGI.GetHashCode();
		}
		if (EFLPBAFKCNO != 0)
		{
			num ^= EFLPBAFKCNO.GetHashCode();
		}
		if (DKBJBFAHGBE != 0)
		{
			num ^= DKBJBFAHGBE.GetHashCode();
		}
		if (PLBLCMNCHPF != 0)
		{
			num ^= PLBLCMNCHPF.GetHashCode();
		}
		if (JHCJDOGJDBK.Length != 0)
		{
			num ^= JHCJDOGJDBK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JGOOBIJNDNJ Clone()
	{
		return new JGOOBIJNDNJ(this);
	}

	[DebuggerNonUserCode]
	public JGOOBIJNDNJ(JGOOBIJNDNJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		HIGNPBFLPID = FAGMGGJEEDO.HIGNPBFLPID;
		DOALJAJKGHP = ((FAGMGGJEEDO.OBNIMGELFLC != null) ? FAGMGGJEEDO.DOALJAJKGHP.Clone() : null);
		FDAJGOJMLBB = ((FAGMGGJEEDO.EDFOMIANJFN != null) ? FAGMGGJEEDO.FDAJGOJMLBB.Clone() : null);
		DIEBPJOPKAN = FAGMGGJEEDO.DIEBPJOPKAN;
		BHLNOLNPFAI = FAGMGGJEEDO.BHLNOLNPFAI;
		DKCPFLLHLAL = FAGMGGJEEDO.DKCPFLLHLAL;
		AJMIOMJCKMH = FAGMGGJEEDO.AJMIOMJCKMH;
		BPPACACDCFD = FAGMGGJEEDO.BPPACACDCFD;
		CCPNOJPGNDI = FAGMGGJEEDO.CCPNOJPGNDI;
		EPDNEAMFHBM = FAGMGGJEEDO.EPDNEAMFHBM;
	}

	[DebuggerNonUserCode]
	public JGOOBIJNDNJ()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(JGOOBIJNDNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (MPBEGGOGKOH != FAGMGGJEEDO.MPBEGGOGKOH)
		{
			return false;
		}
		if (!object.Equals(DOALJAJKGHP, FAGMGGJEEDO.DOALJAJKGHP))
		{
			return false;
		}
		if (!object.Equals(FDAJGOJMLBB, FAGMGGJEEDO.FDAJGOJMLBB))
		{
			return false;
		}
		if (ILNCPNJDGCH != FAGMGGJEEDO.ILNCPNJDGCH)
		{
			return false;
		}
		if (JELGCODAICC != FAGMGGJEEDO.JELGCODAICC)
		{
			return false;
		}
		if (MIHHAEEDEGI != FAGMGGJEEDO.MIHHAEEDEGI)
		{
			return false;
		}
		if (EFLPBAFKCNO != FAGMGGJEEDO.EFLPBAFKCNO)
		{
			return false;
		}
		if (DKBJBFAHGBE != FAGMGGJEEDO.DKBJBFAHGBE)
		{
			return false;
		}
		if (PLBLCMNCHPF != FAGMGGJEEDO.PLBLCMNCHPF)
		{
			return false;
		}
		if (JHCJDOGJDBK != FAGMGGJEEDO.JHCJDOGJDBK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGOOBIJNDNJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGOOBIJNDNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.MPBEGGOGKOH != 0)
		{
			MPBEGGOGKOH = FAGMGGJEEDO.MPBEGGOGKOH;
		}
		if (FAGMGGJEEDO.OBNIMGELFLC != null)
		{
			if (OBNIMGELFLC == null)
			{
				OBNIMGELFLC = new JPKBLHJDOAI();
			}
			DOALJAJKGHP.MergeFrom(FAGMGGJEEDO.DOALJAJKGHP);
		}
		if (FAGMGGJEEDO.EDFOMIANJFN != null)
		{
			if (EDFOMIANJFN == null)
			{
				EDFOMIANJFN = new JPKBLHJDOAI();
			}
			FDAJGOJMLBB.MergeFrom(FAGMGGJEEDO.FDAJGOJMLBB);
		}
		if (FAGMGGJEEDO.ILNCPNJDGCH != 0)
		{
			ILNCPNJDGCH = FAGMGGJEEDO.ILNCPNJDGCH;
		}
		if (FAGMGGJEEDO.JELGCODAICC != 0)
		{
			JELGCODAICC = FAGMGGJEEDO.JELGCODAICC;
		}
		if (FAGMGGJEEDO.MIHHAEEDEGI != 0)
		{
			MIHHAEEDEGI = FAGMGGJEEDO.MIHHAEEDEGI;
		}
		if (FAGMGGJEEDO.EFLPBAFKCNO != 0)
		{
			EFLPBAFKCNO = FAGMGGJEEDO.EFLPBAFKCNO;
		}
		if (FAGMGGJEEDO.DKBJBFAHGBE != 0)
		{
			DKBJBFAHGBE = FAGMGGJEEDO.DKBJBFAHGBE;
		}
		if (FAGMGGJEEDO.PLBLCMNCHPF != 0)
		{
			PLBLCMNCHPF = FAGMGGJEEDO.PLBLCMNCHPF;
		}
		if (FAGMGGJEEDO.JHCJDOGJDBK.Length != 0)
		{
			JHCJDOGJDBK = FAGMGGJEEDO.JHCJDOGJDBK;
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MPBEGGOGKOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (OBNIMGELFLC == null)
				{
					OBNIMGELFLC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OBNIMGELFLC);
				break;
			case 42u:
				if (EDFOMIANJFN == null)
				{
					EDFOMIANJFN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EDFOMIANJFN);
				break;
			case 48u:
				ILNCPNJDGCH = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				JELGCODAICC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MIHHAEEDEGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EFLPBAFKCNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DKBJBFAHGBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				PLBLCMNCHPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				JHCJDOGJDBK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (MPBEGGOGKOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPBEGGOGKOH);
		}
		if (OBNIMGELFLC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOALJAJKGHP);
		}
		if (EDFOMIANJFN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDAJGOJMLBB);
		}
		if (ILNCPNJDGCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ILNCPNJDGCH);
		}
		if (JELGCODAICC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JELGCODAICC);
		}
		if (MIHHAEEDEGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIHHAEEDEGI);
		}
		if (EFLPBAFKCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFLPBAFKCNO);
		}
		if (DKBJBFAHGBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKBJBFAHGBE);
		}
		if (PLBLCMNCHPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLBLCMNCHPF);
		}
		if (JHCJDOGJDBK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHCJDOGJDBK);
		}
		return num;
	}
}
