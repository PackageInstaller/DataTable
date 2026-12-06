using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GDMJGFANEAM : IMessage<GDMJGFANEAM>, IMessage, IEquatable<GDMJGFANEAM>, IDeepCloneable<GDMJGFANEAM>, IBufferMessage
{
	private static readonly MessageParser<GDMJGFANEAM> MMNJJHHIGGP = new MessageParser<GDMJGFANEAM>(() => new GDMJGFANEAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int PAIMCPPOHAI = 3;

	private ulong BCMPLBCHPBF;

	public const int LKPBJFDBGIJ = 4;

	private static readonly FieldCodec<BPAOCONOPLA> CDJAKNNAJPL = FieldCodec.ForMessage(34u, BPAOCONOPLA.IDHIIDONIOL);

	private readonly RepeatedField<BPAOCONOPLA> BBNALJPIKLN = new RepeatedField<BPAOCONOPLA>();

	public const int DGBFPNCDIDG = 5;

	private IEFBGMEDGMD EKJGDIFOBBL;

	public const int DLGLBLBPFNP = 6;

	private int HLOHLCDGMDN;

	public const int KENONGHDBAP = 7;

	private uint FNMFCMADMCE;

	public const int OBOCKIONCIM = 8;

	private uint BDHKELKODBM;

	public const int NGGDCFGJEBD = 9;

	private static readonly FieldCodec<uint> LODKJCBPMBO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> LFGLLIGKECP = new RepeatedField<uint>();

	public const int DJNFBKGLKAP = 10;

	private uint CLOMIOMNOFN;

	public const int EPGJDFPMKKE = 11;

	private BNDOBNBJFBP EAHJEECJBOD;

	public const int ADPKIGIFOBN = 12;

	private uint OFENODHHCLH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GDMJGFANEAM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IDCDOBMGOKG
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public RepeatedField<BPAOCONOPLA> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEFBGMEDGMD HNHIIALKKMJ
	{
		get
		{
			return EKJGDIFOBBL;
		}
		set
		{
			EKJGDIFOBBL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MMDABBJGEAC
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
	public uint BAHBPMFMOFJ
	{
		get
		{
			return FNMFCMADMCE;
		}
		set
		{
			FNMFCMADMCE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KLEOLNBFPKC
	{
		get
		{
			return BDHKELKODBM;
		}
		set
		{
			BDHKELKODBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DCPIBFHOHJJ => LFGLLIGKECP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JCBJDOENKDJ
	{
		get
		{
			return CLOMIOMNOFN;
		}
		set
		{
			CLOMIOMNOFN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP LMCGCNEBIEH
	{
		get
		{
			return EAHJEECJBOD;
		}
		set
		{
			EAHJEECJBOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPPLEFOLLLB
	{
		get
		{
			return OFENODHHCLH;
		}
		set
		{
			OFENODHHCLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (EKJGDIFOBBL != null)
		{
			num ^= HNHIIALKKMJ.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (BAHBPMFMOFJ != 0)
		{
			num ^= BAHBPMFMOFJ.GetHashCode();
		}
		if (KLEOLNBFPKC != 0)
		{
			num ^= KLEOLNBFPKC.GetHashCode();
		}
		num ^= LFGLLIGKECP.GetHashCode();
		if (JCBJDOENKDJ != 0)
		{
			num ^= JCBJDOENKDJ.GetHashCode();
		}
		if (EAHJEECJBOD != null)
		{
			num ^= LMCGCNEBIEH.GetHashCode();
		}
		if (LPPLEFOLLLB != 0)
		{
			num ^= LPPLEFOLLLB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GDMJGFANEAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.EKJGDIFOBBL != null)
		{
			if (EKJGDIFOBBL == null)
			{
				HNHIIALKKMJ = new IEFBGMEDGMD();
			}
			HNHIIALKKMJ.MergeFrom(FAGMGGJEEDO.HNHIIALKKMJ);
		}
		if (FAGMGGJEEDO.MMDABBJGEAC != 0)
		{
			MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
		}
		if (FAGMGGJEEDO.BAHBPMFMOFJ != 0)
		{
			BAHBPMFMOFJ = FAGMGGJEEDO.BAHBPMFMOFJ;
		}
		if (FAGMGGJEEDO.KLEOLNBFPKC != 0)
		{
			KLEOLNBFPKC = FAGMGGJEEDO.KLEOLNBFPKC;
		}
		LFGLLIGKECP.Add(FAGMGGJEEDO.LFGLLIGKECP);
		if (FAGMGGJEEDO.JCBJDOENKDJ != 0)
		{
			JCBJDOENKDJ = FAGMGGJEEDO.JCBJDOENKDJ;
		}
		if (FAGMGGJEEDO.EAHJEECJBOD != null)
		{
			if (EAHJEECJBOD == null)
			{
				LMCGCNEBIEH = new BNDOBNBJFBP();
			}
			LMCGCNEBIEH.MergeFrom(FAGMGGJEEDO.LMCGCNEBIEH);
		}
		if (FAGMGGJEEDO.LPPLEFOLLLB != 0)
		{
			LPPLEFOLLLB = FAGMGGJEEDO.LPPLEFOLLLB;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GDMJGFANEAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!object.Equals(HNHIIALKKMJ, FAGMGGJEEDO.HNHIIALKKMJ))
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (BAHBPMFMOFJ != FAGMGGJEEDO.BAHBPMFMOFJ)
		{
			return false;
		}
		if (KLEOLNBFPKC != FAGMGGJEEDO.KLEOLNBFPKC)
		{
			return false;
		}
		if (!LFGLLIGKECP.Equals(FAGMGGJEEDO.LFGLLIGKECP))
		{
			return false;
		}
		if (JCBJDOENKDJ != FAGMGGJEEDO.JCBJDOENKDJ)
		{
			return false;
		}
		if (!object.Equals(LMCGCNEBIEH, FAGMGGJEEDO.LMCGCNEBIEH))
		{
			return false;
		}
		if (LPPLEFOLLLB != FAGMGGJEEDO.LPPLEFOLLLB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 34u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 42u:
				if (EKJGDIFOBBL == null)
				{
					HNHIIALKKMJ = new IEFBGMEDGMD();
				}
				NJLELAOLJLP.ReadMessage(HNHIIALKKMJ);
				break;
			case 48u:
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				BAHBPMFMOFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KLEOLNBFPKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				LFGLLIGKECP.AddEntriesFrom(ref NJLELAOLJLP, LODKJCBPMBO);
				break;
			case 80u:
				JCBJDOENKDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				if (EAHJEECJBOD == null)
				{
					LMCGCNEBIEH = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(LMCGCNEBIEH);
				break;
			case 96u:
				LPPLEFOLLLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (EKJGDIFOBBL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HNHIIALKKMJ);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		if (BAHBPMFMOFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BAHBPMFMOFJ);
		}
		if (KLEOLNBFPKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KLEOLNBFPKC);
		}
		LFGLLIGKECP.WriteTo(ref PIDKCNDGKEF, LODKJCBPMBO);
		if (JCBJDOENKDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JCBJDOENKDJ);
		}
		if (EAHJEECJBOD != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(LMCGCNEBIEH);
		}
		if (LPPLEFOLLLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(LPPLEFOLLLB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDMJGFANEAM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDMJGFANEAM(GDMJGFANEAM FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		EKJGDIFOBBL = ((FAGMGGJEEDO.EKJGDIFOBBL != null) ? FAGMGGJEEDO.EKJGDIFOBBL.Clone() : null);
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
		BDHKELKODBM = FAGMGGJEEDO.BDHKELKODBM;
		LFGLLIGKECP = FAGMGGJEEDO.LFGLLIGKECP.Clone();
		CLOMIOMNOFN = FAGMGGJEEDO.CLOMIOMNOFN;
		EAHJEECJBOD = ((FAGMGGJEEDO.EAHJEECJBOD != null) ? FAGMGGJEEDO.EAHJEECJBOD.Clone() : null);
		OFENODHHCLH = FAGMGGJEEDO.OFENODHHCLH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (EKJGDIFOBBL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HNHIIALKKMJ);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
		}
		if (BAHBPMFMOFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
		}
		if (KLEOLNBFPKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLEOLNBFPKC);
		}
		num += LFGLLIGKECP.CalculateSize(LODKJCBPMBO);
		if (JCBJDOENKDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCBJDOENKDJ);
		}
		if (EAHJEECJBOD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LMCGCNEBIEH);
		}
		if (LPPLEFOLLLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPLEFOLLLB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDMJGFANEAM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDMJGFANEAM Clone()
	{
		return new GDMJGFANEAM(this);
	}
}
