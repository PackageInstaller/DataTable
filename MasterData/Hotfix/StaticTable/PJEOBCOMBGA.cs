using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PJEOBCOMBGA : FNJFJGIKAEC, IMessage<PJEOBCOMBGA>, IMessage, IEquatable<PJEOBCOMBGA>, IDeepCloneable<PJEOBCOMBGA>
{
	private static readonly MessageParser<PJEOBCOMBGA> MMNJJHHIGGP = new MessageParser<PJEOBCOMBGA>(() => new PJEOBCOMBGA());

	public const int GIMIGMCKJIG = 1;

	private uint BALMKAOKOCF;

	public const int DAIEGPHMGKK = 2;

	private JPKBLHJDOAI NJCNHCMLIDI;

	public const int JCJEJEHGCFE = 3;

	private JPKBLHJDOAI MKJOGGNJDHC;

	public const int NCBFDFAIOHO = 4;

	private JPKBLHJDOAI CAOBFKLKLPB;

	public const int LKOCAGHOMPK = 5;

	private JPKBLHJDOAI BICBLBNLFHL;

	public const int MGJLNDBICPJ = 6;

	private JPKBLHJDOAI LKKHBLGBHBJ;

	public const int KONANCMINJL = 7;

	private uint FKKPBEFCIBG;

	public const int ONCCBOAOIGK = 8;

	private uint JNCDLPBGMPJ;

	public const int HPDEOIEDOAM = 9;

	private uint BOFHJGNOOKN;

	public const int AGHJAFMGEOM = 10;

	private uint KFOJLGONHBA;

	public const int BJCAJJEAOFC = 11;

	private static readonly FieldCodec<uint> AMFJAEIFECO = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> CFOJLDEABFM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PJEOBCOMBGA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EventOptionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBJOFFMMNJP
	{
		get
		{
			return BALMKAOKOCF;
		}
		set
		{
			BALMKAOKOCF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CLHKEDLBBCC
	{
		get
		{
			return NJCNHCMLIDI;
		}
		set
		{
			NJCNHCMLIDI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NPNEIGPEGJL
	{
		get
		{
			return MKJOGGNJDHC;
		}
		set
		{
			MKJOGGNJDHC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PEICOIFCAKE
	{
		get
		{
			return CAOBFKLKLPB;
		}
		set
		{
			CAOBFKLKLPB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GJBBFADONNI
	{
		get
		{
			return BICBLBNLFHL;
		}
		set
		{
			BICBLBNLFHL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MIOOBIPPLLO
	{
		get
		{
			return LKKHBLGBHBJ;
		}
		set
		{
			LKKHBLGBHBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IJMACLEHMLN
	{
		get
		{
			return FKKPBEFCIBG;
		}
		set
		{
			FKKPBEFCIBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KOCLANMCDDN
	{
		get
		{
			return JNCDLPBGMPJ;
		}
		set
		{
			JNCDLPBGMPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BEJKMFLHLPO
	{
		get
		{
			return BOFHJGNOOKN;
		}
		set
		{
			BOFHJGNOOKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MECDMDGLPDG
	{
		get
		{
			return KFOJLGONHBA;
		}
		set
		{
			KFOJLGONHBA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NPPGAGLODBF => CFOJLDEABFM;

	public uint MCJABGGPMHB => CBJOFFMMNJP;

	public JPKBLHJDOAI ONFCFPAMDHD => CLHKEDLBBCC;

	public JPKBLHJDOAI DCOFMNNHAON => NPNEIGPEGJL;

	public JPKBLHJDOAI LJMNLDKFLAJ => PEICOIFCAKE;

	public JPKBLHJDOAI NMPOEGFJAPL => GJBBFADONNI;

	public JPKBLHJDOAI FDHEBANIEEN => MIOOBIPPLLO;

	public uint FBOHIEHAIEK => IJMACLEHMLN;

	public uint JNCBNFNDCDE => KOCLANMCDDN;

	public uint FKJOIOICOPO => BEJKMFLHLPO;

	public uint NIIJEIIAGPC => MECDMDGLPDG;

	public RepeatedField<uint> LGIMEGHNOFE => NPPGAGLODBF;

	[DebuggerNonUserCode]
	public PJEOBCOMBGA Clone()
	{
		return new PJEOBCOMBGA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBJOFFMMNJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBJOFFMMNJP);
		}
		if (NJCNHCMLIDI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CLHKEDLBBCC);
		}
		if (MKJOGGNJDHC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NPNEIGPEGJL);
		}
		if (CAOBFKLKLPB != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PEICOIFCAKE);
		}
		if (BICBLBNLFHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GJBBFADONNI);
		}
		if (LKKHBLGBHBJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MIOOBIPPLLO);
		}
		if (IJMACLEHMLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IJMACLEHMLN);
		}
		if (KOCLANMCDDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KOCLANMCDDN);
		}
		if (BEJKMFLHLPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BEJKMFLHLPO);
		}
		if (MECDMDGLPDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MECDMDGLPDG);
		}
		CFOJLDEABFM.WriteTo(PIDKCNDGKEF, AMFJAEIFECO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBJOFFMMNJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBJOFFMMNJP);
		}
		if (NJCNHCMLIDI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CLHKEDLBBCC);
		}
		if (MKJOGGNJDHC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NPNEIGPEGJL);
		}
		if (CAOBFKLKLPB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEICOIFCAKE);
		}
		if (BICBLBNLFHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GJBBFADONNI);
		}
		if (LKKHBLGBHBJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MIOOBIPPLLO);
		}
		if (IJMACLEHMLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJMACLEHMLN);
		}
		if (KOCLANMCDDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOCLANMCDDN);
		}
		if (BEJKMFLHLPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BEJKMFLHLPO);
		}
		if (MECDMDGLPDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MECDMDGLPDG);
		}
		return num + CFOJLDEABFM.CalculateSize(AMFJAEIFECO);
	}

	public override long GetID()
	{
		return CBJOFFMMNJP;
	}

	[DebuggerNonUserCode]
	public PJEOBCOMBGA(PJEOBCOMBGA FAGMGGJEEDO)
		: this()
	{
		BALMKAOKOCF = FAGMGGJEEDO.BALMKAOKOCF;
		CLHKEDLBBCC = ((FAGMGGJEEDO.NJCNHCMLIDI != null) ? FAGMGGJEEDO.CLHKEDLBBCC.Clone() : null);
		NPNEIGPEGJL = ((FAGMGGJEEDO.MKJOGGNJDHC != null) ? FAGMGGJEEDO.NPNEIGPEGJL.Clone() : null);
		PEICOIFCAKE = ((FAGMGGJEEDO.CAOBFKLKLPB != null) ? FAGMGGJEEDO.PEICOIFCAKE.Clone() : null);
		GJBBFADONNI = ((FAGMGGJEEDO.BICBLBNLFHL != null) ? FAGMGGJEEDO.GJBBFADONNI.Clone() : null);
		MIOOBIPPLLO = ((FAGMGGJEEDO.LKKHBLGBHBJ != null) ? FAGMGGJEEDO.MIOOBIPPLLO.Clone() : null);
		FKKPBEFCIBG = FAGMGGJEEDO.FKKPBEFCIBG;
		JNCDLPBGMPJ = FAGMGGJEEDO.JNCDLPBGMPJ;
		BOFHJGNOOKN = FAGMGGJEEDO.BOFHJGNOOKN;
		KFOJLGONHBA = FAGMGGJEEDO.KFOJLGONHBA;
		CFOJLDEABFM = FAGMGGJEEDO.CFOJLDEABFM.Clone();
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
				CBJOFFMMNJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (NJCNHCMLIDI == null)
				{
					NJCNHCMLIDI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NJCNHCMLIDI);
				break;
			case 26u:
				if (MKJOGGNJDHC == null)
				{
					MKJOGGNJDHC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKJOGGNJDHC);
				break;
			case 34u:
				if (CAOBFKLKLPB == null)
				{
					CAOBFKLKLPB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CAOBFKLKLPB);
				break;
			case 42u:
				if (BICBLBNLFHL == null)
				{
					BICBLBNLFHL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BICBLBNLFHL);
				break;
			case 50u:
				if (LKKHBLGBHBJ == null)
				{
					LKKHBLGBHBJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LKKHBLGBHBJ);
				break;
			case 56u:
				IJMACLEHMLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KOCLANMCDDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BEJKMFLHLPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MECDMDGLPDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				CFOJLDEABFM.AddEntriesFrom(NJLELAOLJLP, AMFJAEIFECO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJEOBCOMBGA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PJEOBCOMBGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CBJOFFMMNJP != 0)
		{
			CBJOFFMMNJP = FAGMGGJEEDO.CBJOFFMMNJP;
		}
		if (FAGMGGJEEDO.NJCNHCMLIDI != null)
		{
			if (NJCNHCMLIDI == null)
			{
				NJCNHCMLIDI = new JPKBLHJDOAI();
			}
			CLHKEDLBBCC.MergeFrom(FAGMGGJEEDO.CLHKEDLBBCC);
		}
		if (FAGMGGJEEDO.MKJOGGNJDHC != null)
		{
			if (MKJOGGNJDHC == null)
			{
				MKJOGGNJDHC = new JPKBLHJDOAI();
			}
			NPNEIGPEGJL.MergeFrom(FAGMGGJEEDO.NPNEIGPEGJL);
		}
		if (FAGMGGJEEDO.CAOBFKLKLPB != null)
		{
			if (CAOBFKLKLPB == null)
			{
				CAOBFKLKLPB = new JPKBLHJDOAI();
			}
			PEICOIFCAKE.MergeFrom(FAGMGGJEEDO.PEICOIFCAKE);
		}
		if (FAGMGGJEEDO.BICBLBNLFHL != null)
		{
			if (BICBLBNLFHL == null)
			{
				BICBLBNLFHL = new JPKBLHJDOAI();
			}
			GJBBFADONNI.MergeFrom(FAGMGGJEEDO.GJBBFADONNI);
		}
		if (FAGMGGJEEDO.LKKHBLGBHBJ != null)
		{
			if (LKKHBLGBHBJ == null)
			{
				LKKHBLGBHBJ = new JPKBLHJDOAI();
			}
			MIOOBIPPLLO.MergeFrom(FAGMGGJEEDO.MIOOBIPPLLO);
		}
		if (FAGMGGJEEDO.IJMACLEHMLN != 0)
		{
			IJMACLEHMLN = FAGMGGJEEDO.IJMACLEHMLN;
		}
		if (FAGMGGJEEDO.KOCLANMCDDN != 0)
		{
			KOCLANMCDDN = FAGMGGJEEDO.KOCLANMCDDN;
		}
		if (FAGMGGJEEDO.BEJKMFLHLPO != 0)
		{
			BEJKMFLHLPO = FAGMGGJEEDO.BEJKMFLHLPO;
		}
		if (FAGMGGJEEDO.MECDMDGLPDG != 0)
		{
			MECDMDGLPDG = FAGMGGJEEDO.MECDMDGLPDG;
		}
		CFOJLDEABFM.Add(FAGMGGJEEDO.CFOJLDEABFM);
	}

	[DebuggerNonUserCode]
	public bool Equals(PJEOBCOMBGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBJOFFMMNJP != FAGMGGJEEDO.CBJOFFMMNJP)
		{
			return false;
		}
		if (!object.Equals(CLHKEDLBBCC, FAGMGGJEEDO.CLHKEDLBBCC))
		{
			return false;
		}
		if (!object.Equals(NPNEIGPEGJL, FAGMGGJEEDO.NPNEIGPEGJL))
		{
			return false;
		}
		if (!object.Equals(PEICOIFCAKE, FAGMGGJEEDO.PEICOIFCAKE))
		{
			return false;
		}
		if (!object.Equals(GJBBFADONNI, FAGMGGJEEDO.GJBBFADONNI))
		{
			return false;
		}
		if (!object.Equals(MIOOBIPPLLO, FAGMGGJEEDO.MIOOBIPPLLO))
		{
			return false;
		}
		if (IJMACLEHMLN != FAGMGGJEEDO.IJMACLEHMLN)
		{
			return false;
		}
		if (KOCLANMCDDN != FAGMGGJEEDO.KOCLANMCDDN)
		{
			return false;
		}
		if (BEJKMFLHLPO != FAGMGGJEEDO.BEJKMFLHLPO)
		{
			return false;
		}
		if (MECDMDGLPDG != FAGMGGJEEDO.MECDMDGLPDG)
		{
			return false;
		}
		if (!CFOJLDEABFM.Equals(FAGMGGJEEDO.CFOJLDEABFM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PJEOBCOMBGA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBJOFFMMNJP != 0)
		{
			num ^= CBJOFFMMNJP.GetHashCode();
		}
		if (NJCNHCMLIDI != null)
		{
			num ^= CLHKEDLBBCC.GetHashCode();
		}
		if (MKJOGGNJDHC != null)
		{
			num ^= NPNEIGPEGJL.GetHashCode();
		}
		if (CAOBFKLKLPB != null)
		{
			num ^= PEICOIFCAKE.GetHashCode();
		}
		if (BICBLBNLFHL != null)
		{
			num ^= GJBBFADONNI.GetHashCode();
		}
		if (LKKHBLGBHBJ != null)
		{
			num ^= MIOOBIPPLLO.GetHashCode();
		}
		if (IJMACLEHMLN != 0)
		{
			num ^= IJMACLEHMLN.GetHashCode();
		}
		if (KOCLANMCDDN != 0)
		{
			num ^= KOCLANMCDDN.GetHashCode();
		}
		if (BEJKMFLHLPO != 0)
		{
			num ^= BEJKMFLHLPO.GetHashCode();
		}
		if (MECDMDGLPDG != 0)
		{
			num ^= MECDMDGLPDG.GetHashCode();
		}
		return num ^ CFOJLDEABFM.GetHashCode();
	}
}
