using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KFJCEKBMONE : IMessage<KFJCEKBMONE>, IMessage, IEquatable<KFJCEKBMONE>, IDeepCloneable<KFJCEKBMONE>, IBufferMessage
{
	private static readonly MessageParser<KFJCEKBMONE> MMNJJHHIGGP = new MessageParser<KFJCEKBMONE>(() => new KFJCEKBMONE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MKIKFMOOHKM = 1;

	private CAEGLBFAMDG PKICACDCCIK;

	public const int PNKEKGFDOFI = 2;

	private LIPACBGJBON EPGFJHKJODJ;

	public const int GPEOHJHDALF = 3;

	private uint EJILDLBHBHD;

	public const int AICINMIMEBJ = 4;

	private uint IPEHGPKJDNI;

	public const int HKKJGKJLOCO = 5;

	private uint IIELOHJILDO;

	public const int AOELHFIGHAK = 6;

	private uint LOLHAMLIKIJ;

	public const int PAIMCPPOHAI = 7;

	private ulong BCMPLBCHPBF;

	public const int HKGGPAFENDE = 8;

	private long OJJODOPPFAD;

	public const int MCKJFGMELCJ = 9;

	private uint PDGGBLMLMIL;

	public const int GBPEFEAOJMJ = 10;

	private uint MGGILPOKGDM;

	public const int JEOOLOGJFFE = 11;

	private uint ANMFMBJAFBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KFJCEKBMONE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG JBGLLFEKJMH
	{
		get
		{
			return PKICACDCCIK;
		}
		set
		{
			PKICACDCCIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIPACBGJBON AHPPPHNPKEJ
	{
		get
		{
			return EPGFJHKJODJ;
		}
		set
		{
			EPGFJHKJODJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IMKAMHENCMK
	{
		get
		{
			return EJILDLBHBHD;
		}
		set
		{
			EJILDLBHBHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GNALGAMAGIF
	{
		get
		{
			return IPEHGPKJDNI;
		}
		set
		{
			IPEHGPKJDNI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPLDLDFPHNI
	{
		get
		{
			return IIELOHJILDO;
		}
		set
		{
			IIELOHJILDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMBIIAEIJFH
	{
		get
		{
			return LOLHAMLIKIJ;
		}
		set
		{
			LOLHAMLIKIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LNOGPCDJGOH
	{
		get
		{
			return OJJODOPPFAD;
		}
		set
		{
			OJJODOPPFAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BHNHGHMEJOD
	{
		get
		{
			return PDGGBLMLMIL;
		}
		set
		{
			PDGGBLMLMIL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DKNCJEPGFOG
	{
		get
		{
			return MGGILPOKGDM;
		}
		set
		{
			MGGILPOKGDM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FACMIBLKGMI
	{
		get
		{
			return ANMFMBJAFBA;
		}
		set
		{
			ANMFMBJAFBA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KFJCEKBMONE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JBGLLFEKJMH, FAGMGGJEEDO.JBGLLFEKJMH))
		{
			return false;
		}
		if (AHPPPHNPKEJ != FAGMGGJEEDO.AHPPPHNPKEJ)
		{
			return false;
		}
		if (IMKAMHENCMK != FAGMGGJEEDO.IMKAMHENCMK)
		{
			return false;
		}
		if (GNALGAMAGIF != FAGMGGJEEDO.GNALGAMAGIF)
		{
			return false;
		}
		if (JPLDLDFPHNI != FAGMGGJEEDO.JPLDLDFPHNI)
		{
			return false;
		}
		if (PMBIIAEIJFH != FAGMGGJEEDO.PMBIIAEIJFH)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (LNOGPCDJGOH != FAGMGGJEEDO.LNOGPCDJGOH)
		{
			return false;
		}
		if (BHNHGHMEJOD != FAGMGGJEEDO.BHNHGHMEJOD)
		{
			return false;
		}
		if (DKNCJEPGFOG != FAGMGGJEEDO.DKNCJEPGFOG)
		{
			return false;
		}
		if (FACMIBLKGMI != FAGMGGJEEDO.FACMIBLKGMI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PKICACDCCIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBGLLFEKJMH);
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AHPPPHNPKEJ);
		}
		if (IMKAMHENCMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMKAMHENCMK);
		}
		if (GNALGAMAGIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNALGAMAGIF);
		}
		if (JPLDLDFPHNI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPLDLDFPHNI);
		}
		if (PMBIIAEIJFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMBIIAEIJFH);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (LNOGPCDJGOH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LNOGPCDJGOH);
		}
		if (BHNHGHMEJOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHNHGHMEJOD);
		}
		if (DKNCJEPGFOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKNCJEPGFOG);
		}
		if (FACMIBLKGMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FACMIBLKGMI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFJCEKBMONE(KFJCEKBMONE FAGMGGJEEDO)
		: this()
	{
		PKICACDCCIK = ((FAGMGGJEEDO.PKICACDCCIK != null) ? FAGMGGJEEDO.PKICACDCCIK.Clone() : null);
		EPGFJHKJODJ = FAGMGGJEEDO.EPGFJHKJODJ;
		EJILDLBHBHD = FAGMGGJEEDO.EJILDLBHBHD;
		IPEHGPKJDNI = FAGMGGJEEDO.IPEHGPKJDNI;
		IIELOHJILDO = FAGMGGJEEDO.IIELOHJILDO;
		LOLHAMLIKIJ = FAGMGGJEEDO.LOLHAMLIKIJ;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		OJJODOPPFAD = FAGMGGJEEDO.OJJODOPPFAD;
		PDGGBLMLMIL = FAGMGGJEEDO.PDGGBLMLMIL;
		MGGILPOKGDM = FAGMGGJEEDO.MGGILPOKGDM;
		ANMFMBJAFBA = FAGMGGJEEDO.ANMFMBJAFBA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KFJCEKBMONE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PKICACDCCIK != null)
		{
			if (PKICACDCCIK == null)
			{
				JBGLLFEKJMH = new CAEGLBFAMDG();
			}
			JBGLLFEKJMH.MergeFrom(FAGMGGJEEDO.JBGLLFEKJMH);
		}
		if (FAGMGGJEEDO.AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			AHPPPHNPKEJ = FAGMGGJEEDO.AHPPPHNPKEJ;
		}
		if (FAGMGGJEEDO.IMKAMHENCMK != 0)
		{
			IMKAMHENCMK = FAGMGGJEEDO.IMKAMHENCMK;
		}
		if (FAGMGGJEEDO.GNALGAMAGIF != 0)
		{
			GNALGAMAGIF = FAGMGGJEEDO.GNALGAMAGIF;
		}
		if (FAGMGGJEEDO.JPLDLDFPHNI != 0)
		{
			JPLDLDFPHNI = FAGMGGJEEDO.JPLDLDFPHNI;
		}
		if (FAGMGGJEEDO.PMBIIAEIJFH != 0)
		{
			PMBIIAEIJFH = FAGMGGJEEDO.PMBIIAEIJFH;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.LNOGPCDJGOH != 0L)
		{
			LNOGPCDJGOH = FAGMGGJEEDO.LNOGPCDJGOH;
		}
		if (FAGMGGJEEDO.BHNHGHMEJOD != 0)
		{
			BHNHGHMEJOD = FAGMGGJEEDO.BHNHGHMEJOD;
		}
		if (FAGMGGJEEDO.DKNCJEPGFOG != 0)
		{
			DKNCJEPGFOG = FAGMGGJEEDO.DKNCJEPGFOG;
		}
		if (FAGMGGJEEDO.FACMIBLKGMI != 0)
		{
			FACMIBLKGMI = FAGMGGJEEDO.FACMIBLKGMI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PKICACDCCIK != null)
		{
			num ^= JBGLLFEKJMH.GetHashCode();
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			num ^= AHPPPHNPKEJ.GetHashCode();
		}
		if (IMKAMHENCMK != 0)
		{
			num ^= IMKAMHENCMK.GetHashCode();
		}
		if (GNALGAMAGIF != 0)
		{
			num ^= GNALGAMAGIF.GetHashCode();
		}
		if (JPLDLDFPHNI != 0)
		{
			num ^= JPLDLDFPHNI.GetHashCode();
		}
		if (PMBIIAEIJFH != 0)
		{
			num ^= PMBIIAEIJFH.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (LNOGPCDJGOH != 0L)
		{
			num ^= LNOGPCDJGOH.GetHashCode();
		}
		if (BHNHGHMEJOD != 0)
		{
			num ^= BHNHGHMEJOD.GetHashCode();
		}
		if (DKNCJEPGFOG != 0)
		{
			num ^= DKNCJEPGFOG.GetHashCode();
		}
		if (FACMIBLKGMI != 0)
		{
			num ^= FACMIBLKGMI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFJCEKBMONE()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				if (PKICACDCCIK == null)
				{
					JBGLLFEKJMH = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(JBGLLFEKJMH);
				break;
			case 16u:
				AHPPPHNPKEJ = (LIPACBGJBON)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				IMKAMHENCMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GNALGAMAGIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JPLDLDFPHNI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PMBIIAEIJFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 64u:
				LNOGPCDJGOH = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				BHNHGHMEJOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DKNCJEPGFOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				FACMIBLKGMI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFJCEKBMONE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PKICACDCCIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JBGLLFEKJMH);
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)AHPPPHNPKEJ);
		}
		if (IMKAMHENCMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IMKAMHENCMK);
		}
		if (GNALGAMAGIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GNALGAMAGIF);
		}
		if (JPLDLDFPHNI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JPLDLDFPHNI);
		}
		if (PMBIIAEIJFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PMBIIAEIJFH);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (LNOGPCDJGOH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(LNOGPCDJGOH);
		}
		if (BHNHGHMEJOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BHNHGHMEJOD);
		}
		if (DKNCJEPGFOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DKNCJEPGFOG);
		}
		if (FACMIBLKGMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(FACMIBLKGMI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFJCEKBMONE Clone()
	{
		return new KFJCEKBMONE(this);
	}
}
