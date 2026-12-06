using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KCMIDGCNKOC : IMessage<KCMIDGCNKOC>, IMessage, IEquatable<KCMIDGCNKOC>, IDeepCloneable<KCMIDGCNKOC>, IBufferMessage
{
	private static readonly MessageParser<KCMIDGCNKOC> MMNJJHHIGGP = new MessageParser<KCMIDGCNKOC>(() => new KCMIDGCNKOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int PEOKCJEPLOM = 2;

	private MLMMPBJOBEN LILKJIPEBLI;

	public const int JAKGCPPDEKM = 3;

	private static readonly FieldCodec<CPKPJHPBCGO> ABBGDHOIOIM = FieldCodec.ForMessage(26u, CPKPJHPBCGO.IDHIIDONIOL);

	private readonly RepeatedField<CPKPJHPBCGO> JEEEEHNIMLB = new RepeatedField<CPKPJHPBCGO>();

	public const int EDLGMNOGDFB = 4;

	private static readonly FieldCodec<GDHOLMALIPN> OHEEJACHDHF = FieldCodec.ForMessage(34u, GDHOLMALIPN.IDHIIDONIOL);

	private readonly RepeatedField<GDHOLMALIPN> GFFALPCOPBO = new RepeatedField<GDHOLMALIPN>();

	public const int MJIOAJNCLOE = 5;

	private static readonly FieldCodec<uint> MFHKLCBIHNG = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> FCDEGELAMAH = new RepeatedField<uint>();

	public const int IEOHLCIJDPD = 6;

	private static readonly FieldCodec<uint> FGGKFICEDDL = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> KEALFBJJJAM = new RepeatedField<uint>();

	public const int MDOHPFLCMNI = 8;

	private static readonly FieldCodec<MJLAHDIFEKC> MDIGEDOGCBD = FieldCodec.ForMessage(66u, MJLAHDIFEKC.IDHIIDONIOL);

	private readonly RepeatedField<MJLAHDIFEKC> BBLMJPFIHNO = new RepeatedField<MJLAHDIFEKC>();

	public const int LNHHJLONDEE = 9;

	private static readonly FieldCodec<POLHCKFKBCK> CIAAKIKDBCN = FieldCodec.ForMessage(74u, POLHCKFKBCK.IDHIIDONIOL);

	private readonly RepeatedField<POLHCKFKBCK> BIGNDLEJPNP = new RepeatedField<POLHCKFKBCK>();

	public const int FICDMFOMPHF = 10;

	private static readonly MapField<ulong, int>.Codec OILNKKKEGKC = new MapField<ulong, int>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<ulong, int> FJMLFEMHABN = new MapField<ulong, int>();

	public const int AGNEJFBGMNM = 11;

	private uint GOLHNJKLLFO;

	public const int EECIALGOKOC = 12;

	private uint EHEBAEJNODK;

	public const int INMEHEILEAA = 13;

	private JOEDJDHKDEJ MHLEHGOOFJE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KCMIDGCNKOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public MLMMPBJOBEN BDPDMBDPMOK
	{
		get
		{
			return LILKJIPEBLI;
		}
		set
		{
			LILKJIPEBLI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CPKPJHPBCGO> IBPMKGLKAGO => JEEEEHNIMLB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GDHOLMALIPN> KFNMHJOJCOP => GFFALPCOPBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PEIHLAHFANF => FCDEGELAMAH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MHNMNIPNPKH => KEALFBJJJAM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MJLAHDIFEKC> ANKEMIDIDLG => BBLMJPFIHNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<POLHCKFKBCK> GJNGKHMFFCA => BIGNDLEJPNP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, int> BMFAOGJCOKA => FJMLFEMHABN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OJAMJHDEFBP
	{
		get
		{
			return GOLHNJKLLFO;
		}
		set
		{
			GOLHNJKLLFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HGDHIJIIABJ
	{
		get
		{
			return EHEBAEJNODK;
		}
		set
		{
			EHEBAEJNODK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOEDJDHKDEJ KDPMGHPGLEI
	{
		get
		{
			return MHLEHGOOFJE;
		}
		set
		{
			MHLEHGOOFJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KCMIDGCNKOC(KCMIDGCNKOC FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		LILKJIPEBLI = ((FAGMGGJEEDO.LILKJIPEBLI != null) ? FAGMGGJEEDO.LILKJIPEBLI.Clone() : null);
		JEEEEHNIMLB = FAGMGGJEEDO.JEEEEHNIMLB.Clone();
		GFFALPCOPBO = FAGMGGJEEDO.GFFALPCOPBO.Clone();
		FCDEGELAMAH = FAGMGGJEEDO.FCDEGELAMAH.Clone();
		KEALFBJJJAM = FAGMGGJEEDO.KEALFBJJJAM.Clone();
		BBLMJPFIHNO = FAGMGGJEEDO.BBLMJPFIHNO.Clone();
		BIGNDLEJPNP = FAGMGGJEEDO.BIGNDLEJPNP.Clone();
		FJMLFEMHABN = FAGMGGJEEDO.FJMLFEMHABN.Clone();
		GOLHNJKLLFO = FAGMGGJEEDO.GOLHNJKLLFO;
		EHEBAEJNODK = FAGMGGJEEDO.EHEBAEJNODK;
		MHLEHGOOFJE = ((FAGMGGJEEDO.MHLEHGOOFJE != null) ? FAGMGGJEEDO.MHLEHGOOFJE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KCMIDGCNKOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.LILKJIPEBLI != null)
		{
			if (LILKJIPEBLI == null)
			{
				BDPDMBDPMOK = new MLMMPBJOBEN();
			}
			BDPDMBDPMOK.MergeFrom(FAGMGGJEEDO.BDPDMBDPMOK);
		}
		JEEEEHNIMLB.Add(FAGMGGJEEDO.JEEEEHNIMLB);
		GFFALPCOPBO.Add(FAGMGGJEEDO.GFFALPCOPBO);
		FCDEGELAMAH.Add(FAGMGGJEEDO.FCDEGELAMAH);
		KEALFBJJJAM.Add(FAGMGGJEEDO.KEALFBJJJAM);
		BBLMJPFIHNO.Add(FAGMGGJEEDO.BBLMJPFIHNO);
		BIGNDLEJPNP.Add(FAGMGGJEEDO.BIGNDLEJPNP);
		FJMLFEMHABN.Add(FAGMGGJEEDO.FJMLFEMHABN);
		if (FAGMGGJEEDO.OJAMJHDEFBP != 0)
		{
			OJAMJHDEFBP = FAGMGGJEEDO.OJAMJHDEFBP;
		}
		if (FAGMGGJEEDO.HGDHIJIIABJ != 0)
		{
			HGDHIJIIABJ = FAGMGGJEEDO.HGDHIJIIABJ;
		}
		if (FAGMGGJEEDO.MHLEHGOOFJE != null)
		{
			if (MHLEHGOOFJE == null)
			{
				KDPMGHPGLEI = new JOEDJDHKDEJ();
			}
			KDPMGHPGLEI.MergeFrom(FAGMGGJEEDO.KDPMGHPGLEI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (LILKJIPEBLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BDPDMBDPMOK);
		}
		JEEEEHNIMLB.WriteTo(ref PIDKCNDGKEF, ABBGDHOIOIM);
		GFFALPCOPBO.WriteTo(ref PIDKCNDGKEF, OHEEJACHDHF);
		FCDEGELAMAH.WriteTo(ref PIDKCNDGKEF, MFHKLCBIHNG);
		KEALFBJJJAM.WriteTo(ref PIDKCNDGKEF, FGGKFICEDDL);
		BBLMJPFIHNO.WriteTo(ref PIDKCNDGKEF, MDIGEDOGCBD);
		BIGNDLEJPNP.WriteTo(ref PIDKCNDGKEF, CIAAKIKDBCN);
		FJMLFEMHABN.WriteTo(ref PIDKCNDGKEF, OILNKKKEGKC);
		if (OJAMJHDEFBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OJAMJHDEFBP);
		}
		if (HGDHIJIIABJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HGDHIJIIABJ);
		}
		if (MHLEHGOOFJE != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(KDPMGHPGLEI);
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
		return Equals(FAGMGGJEEDO as KCMIDGCNKOC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KCMIDGCNKOC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KCMIDGCNKOC Clone()
	{
		return new KCMIDGCNKOC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KCMIDGCNKOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!object.Equals(BDPDMBDPMOK, FAGMGGJEEDO.BDPDMBDPMOK))
		{
			return false;
		}
		if (!JEEEEHNIMLB.Equals(FAGMGGJEEDO.JEEEEHNIMLB))
		{
			return false;
		}
		if (!GFFALPCOPBO.Equals(FAGMGGJEEDO.GFFALPCOPBO))
		{
			return false;
		}
		if (!FCDEGELAMAH.Equals(FAGMGGJEEDO.FCDEGELAMAH))
		{
			return false;
		}
		if (!KEALFBJJJAM.Equals(FAGMGGJEEDO.KEALFBJJJAM))
		{
			return false;
		}
		if (!BBLMJPFIHNO.Equals(FAGMGGJEEDO.BBLMJPFIHNO))
		{
			return false;
		}
		if (!BIGNDLEJPNP.Equals(FAGMGGJEEDO.BIGNDLEJPNP))
		{
			return false;
		}
		if (!BMFAOGJCOKA.Equals(FAGMGGJEEDO.BMFAOGJCOKA))
		{
			return false;
		}
		if (OJAMJHDEFBP != FAGMGGJEEDO.OJAMJHDEFBP)
		{
			return false;
		}
		if (HGDHIJIIABJ != FAGMGGJEEDO.HGDHIJIIABJ)
		{
			return false;
		}
		if (!object.Equals(KDPMGHPGLEI, FAGMGGJEEDO.KDPMGHPGLEI))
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
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (LILKJIPEBLI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDPDMBDPMOK);
		}
		num += JEEEEHNIMLB.CalculateSize(ABBGDHOIOIM);
		num += GFFALPCOPBO.CalculateSize(OHEEJACHDHF);
		num += FCDEGELAMAH.CalculateSize(MFHKLCBIHNG);
		num += KEALFBJJJAM.CalculateSize(FGGKFICEDDL);
		num += BBLMJPFIHNO.CalculateSize(MDIGEDOGCBD);
		num += BIGNDLEJPNP.CalculateSize(CIAAKIKDBCN);
		num += FJMLFEMHABN.CalculateSize(OILNKKKEGKC);
		if (OJAMJHDEFBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJAMJHDEFBP);
		}
		if (HGDHIJIIABJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDHIJIIABJ);
		}
		if (MHLEHGOOFJE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDPMGHPGLEI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LILKJIPEBLI == null)
				{
					BDPDMBDPMOK = new MLMMPBJOBEN();
				}
				NJLELAOLJLP.ReadMessage(BDPDMBDPMOK);
				break;
			case 26u:
				JEEEEHNIMLB.AddEntriesFrom(ref NJLELAOLJLP, ABBGDHOIOIM);
				break;
			case 34u:
				GFFALPCOPBO.AddEntriesFrom(ref NJLELAOLJLP, OHEEJACHDHF);
				break;
			case 40u:
			case 42u:
				FCDEGELAMAH.AddEntriesFrom(ref NJLELAOLJLP, MFHKLCBIHNG);
				break;
			case 48u:
			case 50u:
				KEALFBJJJAM.AddEntriesFrom(ref NJLELAOLJLP, FGGKFICEDDL);
				break;
			case 66u:
				BBLMJPFIHNO.AddEntriesFrom(ref NJLELAOLJLP, MDIGEDOGCBD);
				break;
			case 74u:
				BIGNDLEJPNP.AddEntriesFrom(ref NJLELAOLJLP, CIAAKIKDBCN);
				break;
			case 82u:
				FJMLFEMHABN.AddEntriesFrom(ref NJLELAOLJLP, OILNKKKEGKC);
				break;
			case 88u:
				OJAMJHDEFBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				HGDHIJIIABJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				if (MHLEHGOOFJE == null)
				{
					KDPMGHPGLEI = new JOEDJDHKDEJ();
				}
				NJLELAOLJLP.ReadMessage(KDPMGHPGLEI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (LILKJIPEBLI != null)
		{
			num ^= BDPDMBDPMOK.GetHashCode();
		}
		num ^= JEEEEHNIMLB.GetHashCode();
		num ^= GFFALPCOPBO.GetHashCode();
		num ^= FCDEGELAMAH.GetHashCode();
		num ^= KEALFBJJJAM.GetHashCode();
		num ^= BBLMJPFIHNO.GetHashCode();
		num ^= BIGNDLEJPNP.GetHashCode();
		num ^= BMFAOGJCOKA.GetHashCode();
		if (OJAMJHDEFBP != 0)
		{
			num ^= OJAMJHDEFBP.GetHashCode();
		}
		if (HGDHIJIIABJ != 0)
		{
			num ^= HGDHIJIIABJ.GetHashCode();
		}
		if (MHLEHGOOFJE != null)
		{
			num ^= KDPMGHPGLEI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
