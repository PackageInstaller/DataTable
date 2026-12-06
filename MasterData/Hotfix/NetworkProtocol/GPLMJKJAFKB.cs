using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GPLMJKJAFKB : IMessage<GPLMJKJAFKB>, IMessage, IEquatable<GPLMJKJAFKB>, IDeepCloneable<GPLMJKJAFKB>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class JPINHOFCGNI
	{
		public sealed class MCHJPNGCCEI : IMessage<MCHJPNGCCEI>, IMessage, IEquatable<MCHJPNGCCEI>, IDeepCloneable<MCHJPNGCCEI>, IBufferMessage
		{
			private static readonly MessageParser<MCHJPNGCCEI> MMNJJHHIGGP = new MessageParser<MCHJPNGCCEI>(() => new MCHJPNGCCEI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MFNLPDFJGKF = 1;

			private FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA HNNJFBKCIKD;

			public const int GAJHMPMENHC = 2;

			private ByteString ILPBDICDAHL = ByteString.Empty;

			public const int KLAOKACMMFK = 3;

			private long FCOFHIKBPGD;

			public const int BPCDEHOLMAG = 4;

			private uint OKCCKPNHEDM;

			public const int NHBMOGAJCNI = 5;

			private uint DANKGOEODED;

			public const int OECFJGEHAHG = 6;

			private long EDCEHFKCHFB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MCHJPNGCCEI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GPLMJKJAFKB.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA BNPFPFMGHMC
			{
				get
				{
					return HNNJFBKCIKD;
				}
				set
				{
					HNNJFBKCIKD = value;
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ByteString GPONLGMEOKP
			{
				get
				{
					return ILPBDICDAHL;
				}
				set
				{
					ILPBDICDAHL = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long LHHNLIMKJJO
			{
				get
				{
					return FCOFHIKBPGD;
				}
				set
				{
					FCOFHIKBPGD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GFDOANFMECB
			{
				get
				{
					return OKCCKPNHEDM;
				}
				set
				{
					OKCCKPNHEDM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DHJGDEJOFCP
			{
				get
				{
					return DANKGOEODED;
				}
				set
				{
					DANKGOEODED = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long IOOHEECDNBG
			{
				get
				{
					return EDCEHFKCHFB;
				}
				set
				{
					EDCEHFKCHFB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HNNJFBKCIKD != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BNPFPFMGHMC);
				}
				if (GPONLGMEOKP.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(GPONLGMEOKP);
				}
				if (LHHNLIMKJJO != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(LHHNLIMKJJO);
				}
				if (GFDOANFMECB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GFDOANFMECB);
				}
				if (DHJGDEJOFCP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DHJGDEJOFCP);
				}
				if (IOOHEECDNBG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(IOOHEECDNBG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCHJPNGCCEI Clone()
			{
				return new MCHJPNGCCEI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCHJPNGCCEI()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MCHJPNGCCEI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HNNJFBKCIKD != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(BNPFPFMGHMC);
				}
				if (GPONLGMEOKP.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteBytes(GPONLGMEOKP);
				}
				if (LHHNLIMKJJO != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(LHHNLIMKJJO);
				}
				if (GFDOANFMECB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(GFDOANFMECB);
				}
				if (DHJGDEJOFCP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(DHJGDEJOFCP);
				}
				if (IOOHEECDNBG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteInt64(IOOHEECDNBG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MCHJPNGCCEI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.HNNJFBKCIKD != null)
				{
					if (HNNJFBKCIKD == null)
					{
						BNPFPFMGHMC = new FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA();
					}
					BNPFPFMGHMC.MergeFrom(FAGMGGJEEDO.BNPFPFMGHMC);
				}
				if (FAGMGGJEEDO.GPONLGMEOKP.Length != 0)
				{
					GPONLGMEOKP = FAGMGGJEEDO.GPONLGMEOKP;
				}
				if (FAGMGGJEEDO.LHHNLIMKJJO != 0L)
				{
					LHHNLIMKJJO = FAGMGGJEEDO.LHHNLIMKJJO;
				}
				if (FAGMGGJEEDO.GFDOANFMECB != 0)
				{
					GFDOANFMECB = FAGMGGJEEDO.GFDOANFMECB;
				}
				if (FAGMGGJEEDO.DHJGDEJOFCP != 0)
				{
					DHJGDEJOFCP = FAGMGGJEEDO.DHJGDEJOFCP;
				}
				if (FAGMGGJEEDO.IOOHEECDNBG != 0L)
				{
					IOOHEECDNBG = FAGMGGJEEDO.IOOHEECDNBG;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
						if (HNNJFBKCIKD == null)
						{
							BNPFPFMGHMC = new FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA();
						}
						NJLELAOLJLP.ReadMessage(BNPFPFMGHMC);
						break;
					case 18u:
						GPONLGMEOKP = NJLELAOLJLP.ReadBytes();
						break;
					case 24u:
						LHHNLIMKJJO = NJLELAOLJLP.ReadInt64();
						break;
					case 32u:
						GFDOANFMECB = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						DHJGDEJOFCP = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						IOOHEECDNBG = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCHJPNGCCEI(MCHJPNGCCEI FAGMGGJEEDO)
				: this()
			{
				HNNJFBKCIKD = ((FAGMGGJEEDO.HNNJFBKCIKD != null) ? FAGMGGJEEDO.HNNJFBKCIKD.Clone() : null);
				ILPBDICDAHL = FAGMGGJEEDO.ILPBDICDAHL;
				FCOFHIKBPGD = FAGMGGJEEDO.FCOFHIKBPGD;
				OKCCKPNHEDM = FAGMGGJEEDO.OKCCKPNHEDM;
				DANKGOEODED = FAGMGGJEEDO.DANKGOEODED;
				EDCEHFKCHFB = FAGMGGJEEDO.EDCEHFKCHFB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HNNJFBKCIKD != null)
				{
					num ^= BNPFPFMGHMC.GetHashCode();
				}
				if (GPONLGMEOKP.Length != 0)
				{
					num ^= GPONLGMEOKP.GetHashCode();
				}
				if (LHHNLIMKJJO != 0L)
				{
					num ^= LHHNLIMKJJO.GetHashCode();
				}
				if (GFDOANFMECB != 0)
				{
					num ^= GFDOANFMECB.GetHashCode();
				}
				if (DHJGDEJOFCP != 0)
				{
					num ^= DHJGDEJOFCP.GetHashCode();
				}
				if (IOOHEECDNBG != 0L)
				{
					num ^= IOOHEECDNBG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MCHJPNGCCEI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(BNPFPFMGHMC, FAGMGGJEEDO.BNPFPFMGHMC))
				{
					return false;
				}
				if (GPONLGMEOKP != FAGMGGJEEDO.GPONLGMEOKP)
				{
					return false;
				}
				if (LHHNLIMKJJO != FAGMGGJEEDO.LHHNLIMKJJO)
				{
					return false;
				}
				if (GFDOANFMECB != FAGMGGJEEDO.GFDOANFMECB)
				{
					return false;
				}
				if (DHJGDEJOFCP != FAGMGGJEEDO.DHJGDEJOFCP)
				{
					return false;
				}
				if (IOOHEECDNBG != FAGMGGJEEDO.IOOHEECDNBG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<GPLMJKJAFKB> MMNJJHHIGGP = new MessageParser<GPLMJKJAFKB>(() => new GPLMJKJAFKB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int LHBPAEGLLKL = 8;

	private static readonly MapField<uint, JPINHOFCGNI.MCHJPNGCCEI>.Codec MLIDNICLEKD = new MapField<uint, JPINHOFCGNI.MCHJPNGCCEI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JPINHOFCGNI.MCHJPNGCCEI.IDHIIDONIOL), 66u);

	private readonly MapField<uint, JPINHOFCGNI.MCHJPNGCCEI> LGCLAAGFCJI = new MapField<uint, JPINHOFCGNI.MCHJPNGCCEI>();

	public const int LAJALFJENKH = 5;

	private KDLIPBGCCCA PIHDDFKBLJN;

	public const int OAAFKDNHGLJ = 10;

	private CONCICJNLAD MFDJAPCJGPJ;

	public const int EODHJMLEMFJ = 6;

	private ECPAPIINCNE AECEGLACDOJ;

	public const int OMAJCLAEAPA = 7;

	private ByteString MFIHMCNMFLG = ByteString.Empty;

	public const int LGGHMEGCALN = 11;

	private uint MJLALMLBKDN;

	public const int GDOFAOABMAM = 12;

	private static readonly FieldCodec<MELCILJEJDL> PMOJACFDLCM = FieldCodec.ForMessage(98u, MELCILJEJDL.IDHIIDONIOL);

	private readonly RepeatedField<MELCILJEJDL> NCDAOBMJODG = new RepeatedField<MELCILJEJDL>();

	public const int PCOHKLDAGIG = 13;

	private ulong MNJKIFFDCGF;

	public const int NOEAALLHBPH = 16;

	private static readonly MapField<uint, ByteString>.Codec PDMBMKOKMGF = new MapField<uint, ByteString>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBytes(18u, ByteString.Empty), 130u);

	private readonly MapField<uint, ByteString> BHODLNPPOHI = new MapField<uint, ByteString>();

	public const int EJOKPOGLHOE = 17;

	private ulong AKEIIHNAOKB;

	public const int HIIKFCODIDI = 15;

	private static readonly MapField<uint, JGEJDADBKBG>.Codec HFKBPNGLMEG = new MapField<uint, JGEJDADBKBG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGEJDADBKBG.IDHIIDONIOL), 122u);

	private readonly MapField<uint, JGEJDADBKBG> AOFNEBPJKMM = new MapField<uint, JGEJDADBKBG>();

	public const int DJKLDEIJHMC = 18;

	private static readonly MapField<uint, NKBDAEFCAIL>.Codec KPEJPGBICKJ = new MapField<uint, NKBDAEFCAIL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NKBDAEFCAIL.IDHIIDONIOL), 146u);

	private readonly MapField<uint, NKBDAEFCAIL> EFIEEIJIMDG = new MapField<uint, NKBDAEFCAIL>();

	public const int FBBHOLIPCOL = 19;

	private OIGKOIMDAHL JBAIDAAEPAC;

	public const int BIFPJJPHJBP = 20;

	private MACCJLECEOM HNNHCKLCADE;

	public const int ONKDKNEPKCH = 21;

	private uint LEKMNOFJNIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GPLMJKJAFKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JPINHOFCGNI.MCHJPNGCCEI> GNDLPDGPEAF => LGCLAAGFCJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDLIPBGCCCA IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CONCICJNLAD GHBMOGLGNPK
	{
		get
		{
			return MFDJAPCJGPJ;
		}
		set
		{
			MFDJAPCJGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public ECPAPIINCNE HDHNOKJMIIH
	{
		get
		{
			return AECEGLACDOJ;
		}
		set
		{
			AECEGLACDOJ = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString CDDKHDOFCJF
	{
		get
		{
			return MFIHMCNMFLG;
		}
		set
		{
			MFIHMCNMFLG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[Obsolete]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<MELCILJEJDL> PAFPLMFJJKD => NCDAOBMJODG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<uint, ByteString> HPCMEBDCOOO => BHODLNPPOHI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong CINGKCFMPDI
	{
		get
		{
			return AKEIIHNAOKB;
		}
		set
		{
			AKEIIHNAOKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JGEJDADBKBG> GEPANONDPMF => AOFNEBPJKMM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NKBDAEFCAIL> ALOBMBOPBDE => EFIEEIJIMDG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIGKOIMDAHL HBDGIAABNCK
	{
		get
		{
			return JBAIDAAEPAC;
		}
		set
		{
			JBAIDAAEPAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MACCJLECEOM DACANBNNOOD
	{
		get
		{
			return HNNHCKLCADE;
		}
		set
		{
			HNNHCKLCADE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CDMHGKFDPDK
	{
		get
		{
			return LEKMNOFJNIK;
		}
		set
		{
			LEKMNOFJNIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GPLMJKJAFKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		LGCLAAGFCJI.Add(FAGMGGJEEDO.LGCLAAGFCJI);
		if (FAGMGGJEEDO.PIHDDFKBLJN != null)
		{
			if (PIHDDFKBLJN == null)
			{
				IILPPJKCLIO = new KDLIPBGCCCA();
			}
			IILPPJKCLIO.MergeFrom(FAGMGGJEEDO.IILPPJKCLIO);
		}
		if (FAGMGGJEEDO.MFDJAPCJGPJ != null)
		{
			if (MFDJAPCJGPJ == null)
			{
				GHBMOGLGNPK = new CONCICJNLAD();
			}
			GHBMOGLGNPK.MergeFrom(FAGMGGJEEDO.GHBMOGLGNPK);
		}
		if (FAGMGGJEEDO.AECEGLACDOJ != null)
		{
			if (AECEGLACDOJ == null)
			{
				HDHNOKJMIIH = new ECPAPIINCNE();
			}
			HDHNOKJMIIH.MergeFrom(FAGMGGJEEDO.HDHNOKJMIIH);
		}
		if (FAGMGGJEEDO.CDDKHDOFCJF.Length != 0)
		{
			CDDKHDOFCJF = FAGMGGJEEDO.CDDKHDOFCJF;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		NCDAOBMJODG.Add(FAGMGGJEEDO.NCDAOBMJODG);
		if (FAGMGGJEEDO.IAFJDOGNNLM != 0L)
		{
			IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
		}
		BHODLNPPOHI.Add(FAGMGGJEEDO.BHODLNPPOHI);
		if (FAGMGGJEEDO.CINGKCFMPDI != 0L)
		{
			CINGKCFMPDI = FAGMGGJEEDO.CINGKCFMPDI;
		}
		AOFNEBPJKMM.Add(FAGMGGJEEDO.AOFNEBPJKMM);
		EFIEEIJIMDG.Add(FAGMGGJEEDO.EFIEEIJIMDG);
		if (FAGMGGJEEDO.JBAIDAAEPAC != null)
		{
			if (JBAIDAAEPAC == null)
			{
				HBDGIAABNCK = new OIGKOIMDAHL();
			}
			HBDGIAABNCK.MergeFrom(FAGMGGJEEDO.HBDGIAABNCK);
		}
		if (FAGMGGJEEDO.HNNHCKLCADE != null)
		{
			if (HNNHCKLCADE == null)
			{
				DACANBNNOOD = new MACCJLECEOM();
			}
			DACANBNNOOD.MergeFrom(FAGMGGJEEDO.DACANBNNOOD);
		}
		if (FAGMGGJEEDO.CDMHGKFDPDK != 0)
		{
			CDMHGKFDPDK = FAGMGGJEEDO.CDMHGKFDPDK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		num ^= GNDLPDGPEAF.GetHashCode();
		if (PIHDDFKBLJN != null)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (MFDJAPCJGPJ != null)
		{
			num ^= GHBMOGLGNPK.GetHashCode();
		}
		if (AECEGLACDOJ != null)
		{
			num ^= HDHNOKJMIIH.GetHashCode();
		}
		if (CDDKHDOFCJF.Length != 0)
		{
			num ^= CDDKHDOFCJF.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= NCDAOBMJODG.GetHashCode();
		if (IAFJDOGNNLM != 0L)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		num ^= HPCMEBDCOOO.GetHashCode();
		if (CINGKCFMPDI != 0L)
		{
			num ^= CINGKCFMPDI.GetHashCode();
		}
		num ^= GEPANONDPMF.GetHashCode();
		num ^= ALOBMBOPBDE.GetHashCode();
		if (JBAIDAAEPAC != null)
		{
			num ^= HBDGIAABNCK.GetHashCode();
		}
		if (HNNHCKLCADE != null)
		{
			num ^= DACANBNNOOD.GetHashCode();
		}
		if (CDMHGKFDPDK != 0)
		{
			num ^= CDMHGKFDPDK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		num += LGCLAAGFCJI.CalculateSize(MLIDNICLEKD);
		if (PIHDDFKBLJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IILPPJKCLIO);
		}
		if (MFDJAPCJGPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GHBMOGLGNPK);
		}
		if (AECEGLACDOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HDHNOKJMIIH);
		}
		if (CDDKHDOFCJF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(CDDKHDOFCJF);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += NCDAOBMJODG.CalculateSize(PMOJACFDLCM);
		if (IAFJDOGNNLM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IAFJDOGNNLM);
		}
		num += BHODLNPPOHI.CalculateSize(PDMBMKOKMGF);
		if (CINGKCFMPDI != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(CINGKCFMPDI);
		}
		num += AOFNEBPJKMM.CalculateSize(HFKBPNGLMEG);
		num += EFIEEIJIMDG.CalculateSize(KPEJPGBICKJ);
		if (JBAIDAAEPAC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HBDGIAABNCK);
		}
		if (HNNHCKLCADE != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DACANBNNOOD);
		}
		if (CDMHGKFDPDK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CDMHGKFDPDK);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 42u:
				if (PIHDDFKBLJN == null)
				{
					IILPPJKCLIO = new KDLIPBGCCCA();
				}
				NJLELAOLJLP.ReadMessage(IILPPJKCLIO);
				break;
			case 50u:
				if (AECEGLACDOJ == null)
				{
					HDHNOKJMIIH = new ECPAPIINCNE();
				}
				NJLELAOLJLP.ReadMessage(HDHNOKJMIIH);
				break;
			case 58u:
				CDDKHDOFCJF = NJLELAOLJLP.ReadBytes();
				break;
			case 66u:
				LGCLAAGFCJI.AddEntriesFrom(ref NJLELAOLJLP, MLIDNICLEKD);
				break;
			case 82u:
				if (MFDJAPCJGPJ == null)
				{
					GHBMOGLGNPK = new CONCICJNLAD();
				}
				NJLELAOLJLP.ReadMessage(GHBMOGLGNPK);
				break;
			case 88u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				NCDAOBMJODG.AddEntriesFrom(ref NJLELAOLJLP, PMOJACFDLCM);
				break;
			case 104u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt64();
				break;
			case 122u:
				AOFNEBPJKMM.AddEntriesFrom(ref NJLELAOLJLP, HFKBPNGLMEG);
				break;
			case 130u:
				BHODLNPPOHI.AddEntriesFrom(ref NJLELAOLJLP, PDMBMKOKMGF);
				break;
			case 136u:
				CINGKCFMPDI = NJLELAOLJLP.ReadUInt64();
				break;
			case 146u:
				EFIEEIJIMDG.AddEntriesFrom(ref NJLELAOLJLP, KPEJPGBICKJ);
				break;
			case 154u:
				if (JBAIDAAEPAC == null)
				{
					HBDGIAABNCK = new OIGKOIMDAHL();
				}
				NJLELAOLJLP.ReadMessage(HBDGIAABNCK);
				break;
			case 162u:
				if (HNNHCKLCADE == null)
				{
					DACANBNNOOD = new MACCJLECEOM();
				}
				NJLELAOLJLP.ReadMessage(DACANBNNOOD);
				break;
			case 168u:
				CDMHGKFDPDK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPLMJKJAFKB Clone()
	{
		return new GPLMJKJAFKB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPLMJKJAFKB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GPLMJKJAFKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!GNDLPDGPEAF.Equals(FAGMGGJEEDO.GNDLPDGPEAF))
		{
			return false;
		}
		if (!object.Equals(IILPPJKCLIO, FAGMGGJEEDO.IILPPJKCLIO))
		{
			return false;
		}
		if (!object.Equals(GHBMOGLGNPK, FAGMGGJEEDO.GHBMOGLGNPK))
		{
			return false;
		}
		if (!object.Equals(HDHNOKJMIIH, FAGMGGJEEDO.HDHNOKJMIIH))
		{
			return false;
		}
		if (CDDKHDOFCJF != FAGMGGJEEDO.CDDKHDOFCJF)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!NCDAOBMJODG.Equals(FAGMGGJEEDO.NCDAOBMJODG))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (!HPCMEBDCOOO.Equals(FAGMGGJEEDO.HPCMEBDCOOO))
		{
			return false;
		}
		if (CINGKCFMPDI != FAGMGGJEEDO.CINGKCFMPDI)
		{
			return false;
		}
		if (!GEPANONDPMF.Equals(FAGMGGJEEDO.GEPANONDPMF))
		{
			return false;
		}
		if (!ALOBMBOPBDE.Equals(FAGMGGJEEDO.ALOBMBOPBDE))
		{
			return false;
		}
		if (!object.Equals(HBDGIAABNCK, FAGMGGJEEDO.HBDGIAABNCK))
		{
			return false;
		}
		if (!object.Equals(DACANBNNOOD, FAGMGGJEEDO.DACANBNNOOD))
		{
			return false;
		}
		if (CDMHGKFDPDK != FAGMGGJEEDO.CDMHGKFDPDK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (PIHDDFKBLJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(IILPPJKCLIO);
		}
		if (AECEGLACDOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HDHNOKJMIIH);
		}
		if (CDDKHDOFCJF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteBytes(CDDKHDOFCJF);
		}
		LGCLAAGFCJI.WriteTo(ref PIDKCNDGKEF, MLIDNICLEKD);
		if (MFDJAPCJGPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(GHBMOGLGNPK);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		NCDAOBMJODG.WriteTo(ref PIDKCNDGKEF, PMOJACFDLCM);
		if (IAFJDOGNNLM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt64(IAFJDOGNNLM);
		}
		AOFNEBPJKMM.WriteTo(ref PIDKCNDGKEF, HFKBPNGLMEG);
		BHODLNPPOHI.WriteTo(ref PIDKCNDGKEF, PDMBMKOKMGF);
		if (CINGKCFMPDI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt64(CINGKCFMPDI);
		}
		EFIEEIJIMDG.WriteTo(ref PIDKCNDGKEF, KPEJPGBICKJ);
		if (JBAIDAAEPAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(HBDGIAABNCK);
		}
		if (HNNHCKLCADE != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(DACANBNNOOD);
		}
		if (CDMHGKFDPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(CDMHGKFDPDK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPLMJKJAFKB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPLMJKJAFKB(GPLMJKJAFKB FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		LGCLAAGFCJI = FAGMGGJEEDO.LGCLAAGFCJI.Clone();
		PIHDDFKBLJN = ((FAGMGGJEEDO.PIHDDFKBLJN != null) ? FAGMGGJEEDO.PIHDDFKBLJN.Clone() : null);
		MFDJAPCJGPJ = ((FAGMGGJEEDO.MFDJAPCJGPJ != null) ? FAGMGGJEEDO.MFDJAPCJGPJ.Clone() : null);
		AECEGLACDOJ = ((FAGMGGJEEDO.AECEGLACDOJ != null) ? FAGMGGJEEDO.AECEGLACDOJ.Clone() : null);
		MFIHMCNMFLG = FAGMGGJEEDO.MFIHMCNMFLG;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		NCDAOBMJODG = FAGMGGJEEDO.NCDAOBMJODG.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		BHODLNPPOHI = FAGMGGJEEDO.BHODLNPPOHI.Clone();
		AKEIIHNAOKB = FAGMGGJEEDO.AKEIIHNAOKB;
		AOFNEBPJKMM = FAGMGGJEEDO.AOFNEBPJKMM.Clone();
		EFIEEIJIMDG = FAGMGGJEEDO.EFIEEIJIMDG.Clone();
		JBAIDAAEPAC = ((FAGMGGJEEDO.JBAIDAAEPAC != null) ? FAGMGGJEEDO.JBAIDAAEPAC.Clone() : null);
		HNNHCKLCADE = ((FAGMGGJEEDO.HNNHCKLCADE != null) ? FAGMGGJEEDO.HNNHCKLCADE.Clone() : null);
		LEKMNOFJNIK = FAGMGGJEEDO.LEKMNOFJNIK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
