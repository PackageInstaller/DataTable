using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFFDGBJGEIC : IMessage<MFFDGBJGEIC>, IMessage, IEquatable<MFFDGBJGEIC>, IDeepCloneable<MFFDGBJGEIC>, IBufferMessage
{
	private static readonly MessageParser<MFFDGBJGEIC> MMNJJHHIGGP = new MessageParser<MFFDGBJGEIC>(() => new MFFDGBJGEIC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DACPKBFJEJK = 1;

	private uint BFPKBMJMIMO;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int DLGLBLBPFNP = 3;

	private uint HLOHLCDGMDN;

	public const int KNPLGCJIAMO = 4;

	private uint FNBDIEJNGMI;

	public const int OHDLDDKACKN = 5;

	private uint OHEKKFEFIIN;

	public const int LPDMKABEHLJ = 6;

	private uint PPEKMLDDNND;

	public const int KANBCHOFKLK = 7;

	private static readonly MapField<uint, uint>.Codec JMEIIPDAFKD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> BLLMFKLBJLB = new MapField<uint, uint>();

	public const int OLBCGDIEBBI = 8;

	private static readonly MapField<uint, uint>.Codec GJONIAENAJD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> KLHCOODIJLC = new MapField<uint, uint>();

	public const int DOOOKHEAGBB = 9;

	private static readonly MapField<uint, uint>.Codec PEPNOPELLEB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> OLFKDCKLOIA = new MapField<uint, uint>();

	public const int IOKLKHCIJDK = 10;

	private static readonly MapField<uint, uint>.Codec OAOCDJGBEKK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 82u);

	private readonly MapField<uint, uint> LLDCFOAHELG = new MapField<uint, uint>();

	public const int IAFBDCCPIMK = 11;

	private uint CNBNLFNNKFO;

	public const int ONAFLBKFEPC = 12;

	private uint NBMBLNENJAH;

	public const int MKOHNPNMLCD = 13;

	private uint OMHGFLDFIKO;

	public const int GABFNDNFIBH = 14;

	private uint OECKJNIKCBA;

	public const int HKLGPGBBGEP = 15;

	private uint MJPGMLOANAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MFFDGBJGEIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(128);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> AEBLKFOKPNL => BLLMFKLBJLB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DDBKLCEJMNC => KLHCOODIJLC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FDHBEGLAPFI => OLFKDCKLOIA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BKHAIPJHGPB => LLDCFOAHELG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EDDNDOPPFGL
	{
		get
		{
			return CNBNLFNNKFO;
		}
		set
		{
			CNBNLFNNKFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JMAJMPCCIBF
	{
		get
		{
			return NBMBLNENJAH;
		}
		set
		{
			NBMBLNENJAH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOKAMOJCKGP
	{
		get
		{
			return OMHGFLDFIKO;
		}
		set
		{
			OMHGFLDFIKO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOACFAMDEKA
	{
		get
		{
			return OECKJNIKCBA;
		}
		set
		{
			OECKJNIKCBA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CDKIMPJAELO
	{
		get
		{
			return MJPGMLOANAB;
		}
		set
		{
			MJPGMLOANAB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MFFDGBJGEIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!AEBLKFOKPNL.Equals(FAGMGGJEEDO.AEBLKFOKPNL))
		{
			return false;
		}
		if (!DDBKLCEJMNC.Equals(FAGMGGJEEDO.DDBKLCEJMNC))
		{
			return false;
		}
		if (!FDHBEGLAPFI.Equals(FAGMGGJEEDO.FDHBEGLAPFI))
		{
			return false;
		}
		if (!BKHAIPJHGPB.Equals(FAGMGGJEEDO.BKHAIPJHGPB))
		{
			return false;
		}
		if (EDDNDOPPFGL != FAGMGGJEEDO.EDDNDOPPFGL)
		{
			return false;
		}
		if (JMAJMPCCIBF != FAGMGGJEEDO.JMAJMPCCIBF)
		{
			return false;
		}
		if (BOKAMOJCKGP != FAGMGGJEEDO.BOKAMOJCKGP)
		{
			return false;
		}
		if (OOACFAMDEKA != FAGMGGJEEDO.OOACFAMDEKA)
		{
			return false;
		}
		if (CDKIMPJAELO != FAGMGGJEEDO.CDKIMPJAELO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFFDGBJGEIC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFFDGBJGEIC Clone()
	{
		return new MFFDGBJGEIC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= AEBLKFOKPNL.GetHashCode();
		num ^= DDBKLCEJMNC.GetHashCode();
		num ^= FDHBEGLAPFI.GetHashCode();
		num ^= BKHAIPJHGPB.GetHashCode();
		if (EDDNDOPPFGL != 0)
		{
			num ^= EDDNDOPPFGL.GetHashCode();
		}
		if (JMAJMPCCIBF != 0)
		{
			num ^= JMAJMPCCIBF.GetHashCode();
		}
		if (BOKAMOJCKGP != 0)
		{
			num ^= BOKAMOJCKGP.GetHashCode();
		}
		if (OOACFAMDEKA != 0)
		{
			num ^= OOACFAMDEKA.GetHashCode();
		}
		if (CDKIMPJAELO != 0)
		{
			num ^= CDKIMPJAELO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += BLLMFKLBJLB.CalculateSize(JMEIIPDAFKD);
		num += KLHCOODIJLC.CalculateSize(GJONIAENAJD);
		num += OLFKDCKLOIA.CalculateSize(PEPNOPELLEB);
		num += LLDCFOAHELG.CalculateSize(OAOCDJGBEKK);
		if (EDDNDOPPFGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDDNDOPPFGL);
		}
		if (JMAJMPCCIBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMAJMPCCIBF);
		}
		if (BOKAMOJCKGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOKAMOJCKGP);
		}
		if (OOACFAMDEKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOACFAMDEKA);
		}
		if (CDKIMPJAELO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDKIMPJAELO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFFDGBJGEIC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFFDGBJGEIC(MFFDGBJGEIC FAGMGGJEEDO)
		: this()
	{
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		BLLMFKLBJLB = FAGMGGJEEDO.BLLMFKLBJLB.Clone();
		KLHCOODIJLC = FAGMGGJEEDO.KLHCOODIJLC.Clone();
		OLFKDCKLOIA = FAGMGGJEEDO.OLFKDCKLOIA.Clone();
		LLDCFOAHELG = FAGMGGJEEDO.LLDCFOAHELG.Clone();
		CNBNLFNNKFO = FAGMGGJEEDO.CNBNLFNNKFO;
		NBMBLNENJAH = FAGMGGJEEDO.NBMBLNENJAH;
		OMHGFLDFIKO = FAGMGGJEEDO.OMHGFLDFIKO;
		OECKJNIKCBA = FAGMGGJEEDO.OECKJNIKCBA;
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFFDGBJGEIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			BLLMFKLBJLB.Add(FAGMGGJEEDO.BLLMFKLBJLB);
			KLHCOODIJLC.Add(FAGMGGJEEDO.KLHCOODIJLC);
			OLFKDCKLOIA.Add(FAGMGGJEEDO.OLFKDCKLOIA);
			LLDCFOAHELG.Add(FAGMGGJEEDO.LLDCFOAHELG);
			if (FAGMGGJEEDO.EDDNDOPPFGL != 0)
			{
				EDDNDOPPFGL = FAGMGGJEEDO.EDDNDOPPFGL;
			}
			if (FAGMGGJEEDO.JMAJMPCCIBF != 0)
			{
				JMAJMPCCIBF = FAGMGGJEEDO.JMAJMPCCIBF;
			}
			if (FAGMGGJEEDO.BOKAMOJCKGP != 0)
			{
				BOKAMOJCKGP = FAGMGGJEEDO.BOKAMOJCKGP;
			}
			if (FAGMGGJEEDO.OOACFAMDEKA != 0)
			{
				OOACFAMDEKA = FAGMGGJEEDO.OOACFAMDEKA;
			}
			if (FAGMGGJEEDO.CDKIMPJAELO != 0)
			{
				CDKIMPJAELO = FAGMGGJEEDO.CDKIMPJAELO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		BLLMFKLBJLB.WriteTo(ref PIDKCNDGKEF, JMEIIPDAFKD);
		KLHCOODIJLC.WriteTo(ref PIDKCNDGKEF, GJONIAENAJD);
		OLFKDCKLOIA.WriteTo(ref PIDKCNDGKEF, PEPNOPELLEB);
		LLDCFOAHELG.WriteTo(ref PIDKCNDGKEF, OAOCDJGBEKK);
		if (EDDNDOPPFGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(EDDNDOPPFGL);
		}
		if (JMAJMPCCIBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(JMAJMPCCIBF);
		}
		if (BOKAMOJCKGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(BOKAMOJCKGP);
		}
		if (OOACFAMDEKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(OOACFAMDEKA);
		}
		if (CDKIMPJAELO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CDKIMPJAELO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 8u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				BLLMFKLBJLB.AddEntriesFrom(ref NJLELAOLJLP, JMEIIPDAFKD);
				break;
			case 66u:
				KLHCOODIJLC.AddEntriesFrom(ref NJLELAOLJLP, GJONIAENAJD);
				break;
			case 74u:
				OLFKDCKLOIA.AddEntriesFrom(ref NJLELAOLJLP, PEPNOPELLEB);
				break;
			case 82u:
				LLDCFOAHELG.AddEntriesFrom(ref NJLELAOLJLP, OAOCDJGBEKK);
				break;
			case 88u:
				EDDNDOPPFGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				JMAJMPCCIBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				BOKAMOJCKGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				OOACFAMDEKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
