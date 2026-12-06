using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBFMOKFIKFI : FNJFJGIKAEC, IMessage<MBFMOKFIKFI>, IMessage, IEquatable<MBFMOKFIKFI>, IDeepCloneable<MBFMOKFIKFI>
{
	private static readonly MessageParser<MBFMOKFIKFI> MMNJJHHIGGP = new MessageParser<MBFMOKFIKFI>(() => new MBFMOKFIKFI());

	public const int DPFHIFBOMON = 1;

	private long MPDGFGNCCCF;

	public const int AIPACMLEIPE = 2;

	private uint MFLMOHJIMCL;

	public const int IOEAGELMEOK = 3;

	private uint IMJCLEGHIMC;

	public const int ENJKGFHIIHN = 4;

	private static readonly FieldCodec<long> IELIFCDLGNA = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> GDMFDENPKGB = new RepeatedField<long>();

	public const int OMCECJLKAKA = 5;

	private uint AOJEBELKCGG;

	public const int MDLGBJKNMMK = 6;

	private uint COJCBFKACCD;

	public const int GLGEJMGCMBC = 7;

	private uint GJBPHABIFOJ;

	public const int OEHAIILENHB = 8;

	private static readonly FieldCodec<ulong> KGAOHNKCOCF = FieldCodec.ForUInt64(66u);

	private readonly RepeatedField<ulong> CLKABBBCNMJ = new RepeatedField<ulong>();

	public const int DABHAAKABIE = 9;

	private uint DPIPNLNBOKA;

	public const int ACJOIOJCNFI = 10;

	private static readonly MapField<uint, uint>.Codec OKIJNAADGFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> OHHNPFCDMGA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MBFMOKFIKFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SquadTalentGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public long NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPJDLHKGOPE
	{
		get
		{
			return MFLMOHJIMCL;
		}
		set
		{
			MFLMOHJIMCL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCHHOCAJNAE
	{
		get
		{
			return IMJCLEGHIMC;
		}
		set
		{
			IMJCLEGHIMC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> KBEHADKODKE => GDMFDENPKGB;

	[DebuggerNonUserCode]
	public uint KLOAHFAOKCP
	{
		get
		{
			return AOJEBELKCGG;
		}
		set
		{
			AOJEBELKCGG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AFCKCGOPEPP
	{
		get
		{
			return COJCBFKACCD;
		}
		set
		{
			COJCBFKACCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EINNMEAJECF
	{
		get
		{
			return GJBPHABIFOJ;
		}
		set
		{
			GJBPHABIFOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ulong> ENDDHAGGNMD => CLKABBBCNMJ;

	[DebuggerNonUserCode]
	public uint CMJPAJMEKPD
	{
		get
		{
			return DPIPNLNBOKA;
		}
		set
		{
			DPIPNLNBOKA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JINKPHMFNAN => OHHNPFCDMGA;

	public long ALHBKKJKIEO
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[(ushort)/*Error near IL_0003: Stack underflow*/];
			if (System.Runtime.CompilerServices.Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint KPJCICDMBAE => DPJDLHKGOPE;

	public uint JAPILGANGGB => HCHHOCAJNAE;

	public RepeatedField<long> DDLOGEDKODA => KBEHADKODKE;

	public uint ALIEKLKFKJL => KLOAHFAOKCP;

	public uint AFIBIPACKNA => AFCKCGOPEPP;

	public uint NMGACIFOFIH => EINNMEAJECF;

	public RepeatedField<ulong> NHBBHDLBAKD => ENDDHAGGNMD;

	public uint GIIFELOFDKH => CMJPAJMEKPD;

	public MapField<uint, uint> HJIEKEMOAPE => JINKPHMFNAN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MBFMOKFIKFI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NDOJOCLFNJM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NDOJOCLFNJM);
		}
		if (DPJDLHKGOPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPJDLHKGOPE);
		}
		if (HCHHOCAJNAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCHHOCAJNAE);
		}
		num += GDMFDENPKGB.CalculateSize(IELIFCDLGNA);
		if (KLOAHFAOKCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLOAHFAOKCP);
		}
		if (AFCKCGOPEPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFCKCGOPEPP);
		}
		if (EINNMEAJECF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EINNMEAJECF);
		}
		num += CLKABBBCNMJ.CalculateSize(KGAOHNKCOCF);
		if (CMJPAJMEKPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMJPAJMEKPD);
		}
		return num + OHHNPFCDMGA.CalculateSize(OKIJNAADGFM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NDOJOCLFNJM != 0L)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (DPJDLHKGOPE != 0)
		{
			num ^= DPJDLHKGOPE.GetHashCode();
		}
		if (HCHHOCAJNAE != 0)
		{
			num ^= HCHHOCAJNAE.GetHashCode();
		}
		num ^= GDMFDENPKGB.GetHashCode();
		if (KLOAHFAOKCP != 0)
		{
			num ^= KLOAHFAOKCP.GetHashCode();
		}
		if (AFCKCGOPEPP != 0)
		{
			num ^= AFCKCGOPEPP.GetHashCode();
		}
		if (EINNMEAJECF != 0)
		{
			num ^= EINNMEAJECF.GetHashCode();
		}
		num ^= CLKABBBCNMJ.GetHashCode();
		if (CMJPAJMEKPD != 0)
		{
			num ^= CMJPAJMEKPD.GetHashCode();
		}
		return num ^ JINKPHMFNAN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NDOJOCLFNJM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(NDOJOCLFNJM);
		}
		if (DPJDLHKGOPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DPJDLHKGOPE);
		}
		if (HCHHOCAJNAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HCHHOCAJNAE);
		}
		GDMFDENPKGB.WriteTo(PIDKCNDGKEF, IELIFCDLGNA);
		if (KLOAHFAOKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KLOAHFAOKCP);
		}
		if (AFCKCGOPEPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AFCKCGOPEPP);
		}
		if (EINNMEAJECF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EINNMEAJECF);
		}
		CLKABBBCNMJ.WriteTo(PIDKCNDGKEF, KGAOHNKCOCF);
		if (CMJPAJMEKPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CMJPAJMEKPD);
		}
		OHHNPFCDMGA.WriteTo(PIDKCNDGKEF, OKIJNAADGFM);
	}

	public override long GetID()
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[(ushort)/*Error near IL_0003: Stack underflow*/];
		if (System.Runtime.CompilerServices.Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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
				NDOJOCLFNJM = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				DPJDLHKGOPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HCHHOCAJNAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GDMFDENPKGB.AddEntriesFrom(NJLELAOLJLP, IELIFCDLGNA);
				break;
			case 40u:
				KLOAHFAOKCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AFCKCGOPEPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EINNMEAJECF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				CLKABBBCNMJ.AddEntriesFrom(NJLELAOLJLP, KGAOHNKCOCF);
				break;
			case 72u:
				CMJPAJMEKPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				OHHNPFCDMGA.AddEntriesFrom(NJLELAOLJLP, OKIJNAADGFM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBFMOKFIKFI);
	}

	[DebuggerNonUserCode]
	public MBFMOKFIKFI(MBFMOKFIKFI FAGMGGJEEDO)
		: this()
	{
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		MFLMOHJIMCL = FAGMGGJEEDO.MFLMOHJIMCL;
		IMJCLEGHIMC = FAGMGGJEEDO.IMJCLEGHIMC;
		GDMFDENPKGB = FAGMGGJEEDO.GDMFDENPKGB.Clone();
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG;
		COJCBFKACCD = FAGMGGJEEDO.COJCBFKACCD;
		GJBPHABIFOJ = FAGMGGJEEDO.GJBPHABIFOJ;
		CLKABBBCNMJ = FAGMGGJEEDO.CLKABBBCNMJ.Clone();
		DPIPNLNBOKA = FAGMGGJEEDO.DPIPNLNBOKA;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBFMOKFIKFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0L)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.DPJDLHKGOPE != 0)
			{
				DPJDLHKGOPE = FAGMGGJEEDO.DPJDLHKGOPE;
			}
			if (FAGMGGJEEDO.HCHHOCAJNAE != 0)
			{
				HCHHOCAJNAE = FAGMGGJEEDO.HCHHOCAJNAE;
			}
			GDMFDENPKGB.Add(FAGMGGJEEDO.GDMFDENPKGB);
			if (FAGMGGJEEDO.KLOAHFAOKCP != 0)
			{
				KLOAHFAOKCP = FAGMGGJEEDO.KLOAHFAOKCP;
			}
			if (FAGMGGJEEDO.AFCKCGOPEPP != 0)
			{
				AFCKCGOPEPP = FAGMGGJEEDO.AFCKCGOPEPP;
			}
			if (FAGMGGJEEDO.EINNMEAJECF != 0)
			{
				EINNMEAJECF = FAGMGGJEEDO.EINNMEAJECF;
			}
			CLKABBBCNMJ.Add(FAGMGGJEEDO.CLKABBBCNMJ);
			if (FAGMGGJEEDO.CMJPAJMEKPD != 0)
			{
				CMJPAJMEKPD = FAGMGGJEEDO.CMJPAJMEKPD;
			}
			OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MBFMOKFIKFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (DPJDLHKGOPE != FAGMGGJEEDO.DPJDLHKGOPE)
		{
			return false;
		}
		if (HCHHOCAJNAE != FAGMGGJEEDO.HCHHOCAJNAE)
		{
			return false;
		}
		if (!GDMFDENPKGB.Equals(FAGMGGJEEDO.GDMFDENPKGB))
		{
			return false;
		}
		if (KLOAHFAOKCP != FAGMGGJEEDO.KLOAHFAOKCP)
		{
			return false;
		}
		if (AFCKCGOPEPP != FAGMGGJEEDO.AFCKCGOPEPP)
		{
			return false;
		}
		if (EINNMEAJECF != FAGMGGJEEDO.EINNMEAJECF)
		{
			return false;
		}
		if (!CLKABBBCNMJ.Equals(FAGMGGJEEDO.CLKABBBCNMJ))
		{
			return false;
		}
		if (CMJPAJMEKPD != FAGMGGJEEDO.CMJPAJMEKPD)
		{
			return false;
		}
		if (!JINKPHMFNAN.Equals(FAGMGGJEEDO.JINKPHMFNAN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MBFMOKFIKFI Clone()
	{
		return new MBFMOKFIKFI(this);
	}
}
