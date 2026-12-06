using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CEAEFDODDFO : IMessage<CEAEFDODDFO>, IMessage, IEquatable<CEAEFDODDFO>, IDeepCloneable<CEAEFDODDFO>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class HDOKLJCEFMP
	{
		public sealed class FBMMGAMDBOK : IMessage<FBMMGAMDBOK>, IMessage, IEquatable<FBMMGAMDBOK>, IDeepCloneable<FBMMGAMDBOK>, IBufferMessage
		{
			private static readonly MessageParser<FBMMGAMDBOK> MMNJJHHIGGP = new MessageParser<FBMMGAMDBOK>(() => new FBMMGAMDBOK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AIKNDDGBIDL = 1;

			private DKKCFKMMLAF EKHGKBKCIMK;

			public const int KHNKGAIBBEF = 4;

			private static readonly FieldCodec<HKGFMLAFBLD> EKCMHFFEMKL = FieldCodec.ForMessage(34u, HKGFMLAFBLD.IDHIIDONIOL);

			private readonly RepeatedField<HKGFMLAFBLD> FPAFEEAPIID = new RepeatedField<HKGFMLAFBLD>();

			public const int KLAFCPALODO = 5;

			private uint PAMAPKBHEPD;

			public const int JFPDNDIAJGH = 6;

			private static readonly FieldCodec<DLPPKGMLIID> BEAEGNCNOPO = FieldCodec.ForMessage(50u, DLPPKGMLIID.IDHIIDONIOL);

			private readonly RepeatedField<DLPPKGMLIID> KPMLOFPCMHB = new RepeatedField<DLPPKGMLIID>();

			public const int LKJEALDLNJN = 7;

			private static readonly FieldCodec<uint> JIHGJHDAHIG = FieldCodec.ForUInt32(58u);

			private readonly RepeatedField<uint> LAFLBAKGJAE = new RepeatedField<uint>();

			public const int HAIDOICEGIH = 8;

			private static readonly FieldCodec<BLKGNMKEDLH> NIPEIMEECMB = FieldCodec.ForMessage(66u, BLKGNMKEDLH.IDHIIDONIOL);

			private readonly RepeatedField<BLKGNMKEDLH> EMMBANKFKIO = new RepeatedField<BLKGNMKEDLH>();

			public const int LEKHLBLCNFF = 9;

			private static readonly FieldCodec<KJJMGKGAOAK> BJOMPOLAKHF = FieldCodec.ForMessage(74u, KJJMGKGAOAK.IDHIIDONIOL);

			private readonly RepeatedField<KJJMGKGAOAK> EPOHCOOJPGF = new RepeatedField<KJJMGKGAOAK>();

			public const int NFBAPCAKPMJ = 10;

			private static readonly FieldCodec<uint> CJJGKBGBKCE = FieldCodec.ForUInt32(82u);

			private readonly RepeatedField<uint> HFCCLFFFEOD = new RepeatedField<uint>();

			public const int AFAFFJHLEAN = 11;

			private PBFKEBDAPEC GCEAGDLGEDD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FBMMGAMDBOK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => CEAEFDODDFO.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKKCFKMMLAF HHCCPINIOMA
			{
				get
				{
					return EKHGKBKCIMK;
				}
				set
				{
					EKHGKBKCIMK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			[Obsolete]
			public RepeatedField<HKGFMLAFBLD> PPBLDKLONID => FPAFEEAPIID;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ICIEBHFAEHN
			{
				get
				{
					return PAMAPKBHEPD;
				}
				set
				{
					PAMAPKBHEPD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<DLPPKGMLIID> AMMJLLGNEGC => KPMLOFPCMHB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MEKILAIFELI => LAFLBAKGJAE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<BLKGNMKEDLH> ABBLKNDPPEL => EMMBANKFKIO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<KJJMGKGAOAK> GLDDEPGHLOH => EPOHCOOJPGF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> KGIGFIKLNDJ => HFCCLFFFEOD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PBFKEBDAPEC CNJPLDLMLKO
			{
				get
				{
					return GCEAGDLGEDD;
				}
				set
				{
					GCEAGDLGEDD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (EKHGKBKCIMK != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HHCCPINIOMA);
				}
				num += FPAFEEAPIID.CalculateSize(EKCMHFFEMKL);
				if (ICIEBHFAEHN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ICIEBHFAEHN);
				}
				num += KPMLOFPCMHB.CalculateSize(BEAEGNCNOPO);
				num += LAFLBAKGJAE.CalculateSize(JIHGJHDAHIG);
				num += EMMBANKFKIO.CalculateSize(NIPEIMEECMB);
				num += EPOHCOOJPGF.CalculateSize(BJOMPOLAKHF);
				num += HFCCLFFFEOD.CalculateSize(CJJGKBGBKCE);
				if (GCEAGDLGEDD != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CNJPLDLMLKO);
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FBMMGAMDBOK()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FBMMGAMDBOK(FBMMGAMDBOK FAGMGGJEEDO)
				: this()
			{
				EKHGKBKCIMK = ((FAGMGGJEEDO.EKHGKBKCIMK != null) ? FAGMGGJEEDO.EKHGKBKCIMK.Clone() : null);
				FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
				PAMAPKBHEPD = FAGMGGJEEDO.PAMAPKBHEPD;
				KPMLOFPCMHB = FAGMGGJEEDO.KPMLOFPCMHB.Clone();
				LAFLBAKGJAE = FAGMGGJEEDO.LAFLBAKGJAE.Clone();
				EMMBANKFKIO = FAGMGGJEEDO.EMMBANKFKIO.Clone();
				EPOHCOOJPGF = FAGMGGJEEDO.EPOHCOOJPGF.Clone();
				HFCCLFFFEOD = FAGMGGJEEDO.HFCCLFFFEOD.Clone();
				GCEAGDLGEDD = ((FAGMGGJEEDO.GCEAGDLGEDD != null) ? FAGMGGJEEDO.GCEAGDLGEDD.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FBMMGAMDBOK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(HHCCPINIOMA, FAGMGGJEEDO.HHCCPINIOMA))
				{
					return false;
				}
				if (!FPAFEEAPIID.Equals(FAGMGGJEEDO.FPAFEEAPIID))
				{
					return false;
				}
				if (ICIEBHFAEHN != FAGMGGJEEDO.ICIEBHFAEHN)
				{
					return false;
				}
				if (!KPMLOFPCMHB.Equals(FAGMGGJEEDO.KPMLOFPCMHB))
				{
					return false;
				}
				if (!LAFLBAKGJAE.Equals(FAGMGGJEEDO.LAFLBAKGJAE))
				{
					return false;
				}
				if (!EMMBANKFKIO.Equals(FAGMGGJEEDO.EMMBANKFKIO))
				{
					return false;
				}
				if (!EPOHCOOJPGF.Equals(FAGMGGJEEDO.EPOHCOOJPGF))
				{
					return false;
				}
				if (!HFCCLFFFEOD.Equals(FAGMGGJEEDO.HFCCLFFFEOD))
				{
					return false;
				}
				if (!object.Equals(CNJPLDLMLKO, FAGMGGJEEDO.CNJPLDLMLKO))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (EKHGKBKCIMK != null)
				{
					num ^= HHCCPINIOMA.GetHashCode();
				}
				num ^= FPAFEEAPIID.GetHashCode();
				if (ICIEBHFAEHN != 0)
				{
					num ^= ICIEBHFAEHN.GetHashCode();
				}
				num ^= KPMLOFPCMHB.GetHashCode();
				num ^= LAFLBAKGJAE.GetHashCode();
				num ^= EMMBANKFKIO.GetHashCode();
				num ^= EPOHCOOJPGF.GetHashCode();
				num ^= HFCCLFFFEOD.GetHashCode();
				if (GCEAGDLGEDD != null)
				{
					num ^= CNJPLDLMLKO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FBMMGAMDBOK Clone()
			{
				return new FBMMGAMDBOK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EKHGKBKCIMK != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(HHCCPINIOMA);
				}
				FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, EKCMHFFEMKL);
				if (ICIEBHFAEHN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(ICIEBHFAEHN);
				}
				KPMLOFPCMHB.WriteTo(ref PIDKCNDGKEF, BEAEGNCNOPO);
				LAFLBAKGJAE.WriteTo(ref PIDKCNDGKEF, JIHGJHDAHIG);
				EMMBANKFKIO.WriteTo(ref PIDKCNDGKEF, NIPEIMEECMB);
				EPOHCOOJPGF.WriteTo(ref PIDKCNDGKEF, BJOMPOLAKHF);
				HFCCLFFFEOD.WriteTo(ref PIDKCNDGKEF, CJJGKBGBKCE);
				if (GCEAGDLGEDD != null)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(CNJPLDLMLKO);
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
						if (EKHGKBKCIMK == null)
						{
							HHCCPINIOMA = new DKKCFKMMLAF();
						}
						NJLELAOLJLP.ReadMessage(HHCCPINIOMA);
						break;
					case 34u:
						FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, EKCMHFFEMKL);
						break;
					case 40u:
						ICIEBHFAEHN = NJLELAOLJLP.ReadUInt32();
						break;
					case 50u:
						KPMLOFPCMHB.AddEntriesFrom(ref NJLELAOLJLP, BEAEGNCNOPO);
						break;
					case 56u:
					case 58u:
						LAFLBAKGJAE.AddEntriesFrom(ref NJLELAOLJLP, JIHGJHDAHIG);
						break;
					case 66u:
						EMMBANKFKIO.AddEntriesFrom(ref NJLELAOLJLP, NIPEIMEECMB);
						break;
					case 74u:
						EPOHCOOJPGF.AddEntriesFrom(ref NJLELAOLJLP, BJOMPOLAKHF);
						break;
					case 80u:
					case 82u:
						HFCCLFFFEOD.AddEntriesFrom(ref NJLELAOLJLP, CJJGKBGBKCE);
						break;
					case 90u:
						if (GCEAGDLGEDD == null)
						{
							CNJPLDLMLKO = new PBFKEBDAPEC();
						}
						NJLELAOLJLP.ReadMessage(CNJPLDLMLKO);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FBMMGAMDBOK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.EKHGKBKCIMK != null)
				{
					if (EKHGKBKCIMK == null)
					{
						HHCCPINIOMA = new DKKCFKMMLAF();
					}
					HHCCPINIOMA.MergeFrom(FAGMGGJEEDO.HHCCPINIOMA);
				}
				FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
				if (FAGMGGJEEDO.ICIEBHFAEHN != 0)
				{
					ICIEBHFAEHN = FAGMGGJEEDO.ICIEBHFAEHN;
				}
				KPMLOFPCMHB.Add(FAGMGGJEEDO.KPMLOFPCMHB);
				LAFLBAKGJAE.Add(FAGMGGJEEDO.LAFLBAKGJAE);
				EMMBANKFKIO.Add(FAGMGGJEEDO.EMMBANKFKIO);
				EPOHCOOJPGF.Add(FAGMGGJEEDO.EPOHCOOJPGF);
				HFCCLFFFEOD.Add(FAGMGGJEEDO.HFCCLFFFEOD);
				if (FAGMGGJEEDO.GCEAGDLGEDD != null)
				{
					if (GCEAGDLGEDD == null)
					{
						CNJPLDLMLKO = new PBFKEBDAPEC();
					}
					CNJPLDLMLKO.MergeFrom(FAGMGGJEEDO.CNJPLDLMLKO);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FBMMGAMDBOK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<CEAEFDODDFO> MMNJJHHIGGP = new MessageParser<CEAEFDODDFO>(() => new CEAEFDODDFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MGOBGABJPAH = 41;

	private uint ECDFHGINCPC;

	public const int HLBAODPAFKL = 2;

	private long BKCOGPJPJMM;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int HDLMDJKPPLK = 31;

	private uint MIOIFGPHPEB;

	public const int MMJIGHEBBJM = 5;

	private uint GHLPFFMGECG;

	public const int BDGGDCNFBAA = 54;

	private uint GJMCACDIKGO;

	public const int BEHPBBFNDMO = 6;

	private uint LKELOPHJIEH;

	public const int JIIMONIKLDH = 4;

	private uint JNBLGGAHCHG;

	public const int AFHLNIIMNFG = 42;

	private static readonly FieldCodec<uint> FDLDPBDCBFE = FieldCodec.ForUInt32(338u);

	private readonly RepeatedField<uint> KDFJDIMCIEF = new RepeatedField<uint>();

	public const int MHEOPOMPOIL = 43;

	private static readonly FieldCodec<uint> FKICDBPACIK = FieldCodec.ForUInt32(346u);

	private readonly RepeatedField<uint> HBHDEINNCCI = new RepeatedField<uint>();

	public const int NDDOFEOIJLE = 45;

	private static readonly FieldCodec<ulong> DIMDHMCGKNO = FieldCodec.ForUInt64(362u);

	private readonly RepeatedField<ulong> CMLFJAELPNA = new RepeatedField<ulong>();

	public const int GLHAPGFIJNM = 46;

	private static readonly MapField<ulong, uint>.Codec LEDCMLPGLFK = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 370u);

	private readonly MapField<ulong, uint> OOFODBBBJKM = new MapField<ulong, uint>();

	public const int LGEKOHDHJFA = 44;

	private bool PDFABAHOCCC;

	public const int IACBPNOGLPA = 34;

	private MEIMFDABNLB FNFNAMAJIIO;

	public const int DNOKLIDCBDK = 35;

	private static readonly MapField<uint, uint>.Codec JFFCEBNHNDN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 282u);

	private readonly MapField<uint, uint> NBJGHOBONLL = new MapField<uint, uint>();

	public const int NJPIIDOLIKM = 36;

	private uint HAGMFFEHDFH;

	public const int KHOOGHMJCLP = 30;

	private HDOKLJCEFMP.FBMMGAMDBOK EKLKMJIAOCI;

	public const int JFJIDCIFDNC = 40;

	private uint MKMLNINLJNK;

	public const int HOHICELGHDB = 47;

	private bool EEOIPEOOKBE;

	public const int DFBKECOHJJL = 50;

	private DNGADFMMIEE NBBIBCPJJOE;

	public const int OJOMEINAJOK = 51;

	private static readonly FieldCodec<uint> IPBKNHJCBGE = FieldCodec.ForUInt32(410u);

	private readonly RepeatedField<uint> PJLHAJAJIDJ = new RepeatedField<uint>();

	public const int LPLDGGHEHMC = 52;

	private static readonly FieldCodec<uint> OMMMMBOKNMF = FieldCodec.ForUInt32(418u);

	private readonly RepeatedField<uint> EAMJFCBJNPJ = new RepeatedField<uint>();

	public const int AGKACFFOMEG = 53;

	private uint INNCKILGHPN;

	public const int NLDMCJDJABE = 55;

	private static readonly FieldCodec<FFEFCPKIPME> EBLIMAMJCCL = FieldCodec.ForMessage(442u, FFEFCPKIPME.IDHIIDONIOL);

	private readonly RepeatedField<FFEFCPKIPME> NNCADGBLCPD = new RepeatedField<FFEFCPKIPME>();

	public const int LHGMELMCAMA = 56;

	private uint GJAFKOFOMII;

	public const int PNCEAIAMKNP = 57;

	private IICHMKNFKGC HDOFMHJEPJD;

	public const int MNHODADHOMB = 58;

	private uint DPNABIIBJGN;

	public const int BMEOIEDEDFI = 59;

	private static readonly FieldCodec<uint> HIDHCJDDEFC = FieldCodec.ForUInt32(474u);

	private readonly RepeatedField<uint> DOIOMCHPFEM = new RepeatedField<uint>();

	public const int DNHHAOJJCKJ = 60;

	private static readonly FieldCodec<ulong> HDCPIIINPHE = FieldCodec.ForUInt64(482u);

	private readonly RepeatedField<ulong> APHJDIEHNFI = new RepeatedField<ulong>();

	public const int NPDKNIAKKIB = 61;

	private ulong EHONBJLPIHB;

	public const int NOMLOFEHAPB = 62;

	private uint FHNHJIAGHHC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CEAEFDODDFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMLLHAMHPFL
	{
		get
		{
			return MIOIFGPHPEB;
		}
		set
		{
			MIOIFGPHPEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMDNLBCMGBO
	{
		get
		{
			return GHLPFFMGECG;
		}
		set
		{
			GHLPFFMGECG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJAMBANEMFE
	{
		get
		{
			return GJMCACDIKGO;
		}
		set
		{
			GJMCACDIKGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MMINIJCHMDB
	{
		get
		{
			return JNBLGGAHCHG;
		}
		set
		{
			JNBLGGAHCHG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IPBAKPFEIOL => KDFJDIMCIEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FIBMEDLEBAH => HBHDEINNCCI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> MICIAEFKDCO => CMLFJAELPNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, uint> DMPGPBOGBFI => OOFODBBBJKM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LHNPJIGPEJM
	{
		get
		{
			return PDFABAHOCCC;
		}
		set
		{
			PDFABAHOCCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEIMFDABNLB LBPJFICJPJO
	{
		get
		{
			return FNFNAMAJIIO;
		}
		set
		{
			FNFNAMAJIIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OFEDLIIMPDF => NBJGHOBONLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LBKPFDBNIMI
	{
		get
		{
			return HAGMFFEHDFH;
		}
		set
		{
			HAGMFFEHDFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDOKLJCEFMP.FBMMGAMDBOK JPDMBBLKAOK
	{
		get
		{
			return EKLKMJIAOCI;
		}
		set
		{
			EKLKMJIAOCI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BIAOBIMDAOB
	{
		get
		{
			return MKMLNINLJNK;
		}
		set
		{
			MKMLNINLJNK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BBKKODBGECB
	{
		get
		{
			return EEOIPEOOKBE;
		}
		set
		{
			EEOIPEOOKBE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DNGADFMMIEE GNJKHHNHNDO
	{
		get
		{
			return NBBIBCPJJOE;
		}
		set
		{
			NBBIBCPJJOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EGJNBIMCHIK => PJLHAJAJIDJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FMJKKLNJBLA => EAMJFCBJNPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FFEFCPKIPME> ENEBFIJHPAE => NNCADGBLCPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPCCCBGCKFH
	{
		get
		{
			return GJAFKOFOMII;
		}
		set
		{
			GJAFKOFOMII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IICHMKNFKGC HEBPKOOKFJM
	{
		get
		{
			return HDOFMHJEPJD;
		}
		set
		{
			HDOFMHJEPJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPFHIBEHGEA
	{
		get
		{
			return DPNABIIBJGN;
		}
		set
		{
			DPNABIIBJGN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NEBNEDNGIJN => DOIOMCHPFEM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> LMKMLHHMKJL => APHJDIEHNFI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PKNGOHMNAHM
	{
		get
		{
			return EHONBJLPIHB;
		}
		set
		{
			EHONBJLPIHB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MMINIJCHMDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 242u:
				if (EKLKMJIAOCI == null)
				{
					JPDMBBLKAOK = new HDOKLJCEFMP.FBMMGAMDBOK();
				}
				NJLELAOLJLP.ReadMessage(JPDMBBLKAOK);
				break;
			case 248u:
				PMLLHAMHPFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 272u:
				LBPJFICJPJO = (MEIMFDABNLB)NJLELAOLJLP.ReadEnum();
				break;
			case 282u:
				NBJGHOBONLL.AddEntriesFrom(ref NJLELAOLJLP, JFFCEBNHNDN);
				break;
			case 288u:
				LBKPFDBNIMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 320u:
				BIAOBIMDAOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 328u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 336u:
			case 338u:
				KDFJDIMCIEF.AddEntriesFrom(ref NJLELAOLJLP, FDLDPBDCBFE);
				break;
			case 344u:
			case 346u:
				HBHDEINNCCI.AddEntriesFrom(ref NJLELAOLJLP, FKICDBPACIK);
				break;
			case 352u:
				LHNPJIGPEJM = NJLELAOLJLP.ReadBool();
				break;
			case 360u:
			case 362u:
				CMLFJAELPNA.AddEntriesFrom(ref NJLELAOLJLP, DIMDHMCGKNO);
				break;
			case 370u:
				OOFODBBBJKM.AddEntriesFrom(ref NJLELAOLJLP, LEDCMLPGLFK);
				break;
			case 376u:
				BBKKODBGECB = NJLELAOLJLP.ReadBool();
				break;
			case 402u:
				if (NBBIBCPJJOE == null)
				{
					GNJKHHNHNDO = new DNGADFMMIEE();
				}
				NJLELAOLJLP.ReadMessage(GNJKHHNHNDO);
				break;
			case 408u:
			case 410u:
				PJLHAJAJIDJ.AddEntriesFrom(ref NJLELAOLJLP, IPBKNHJCBGE);
				break;
			case 416u:
			case 418u:
				EAMJFCBJNPJ.AddEntriesFrom(ref NJLELAOLJLP, OMMMMBOKNMF);
				break;
			case 424u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 432u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 442u:
				NNCADGBLCPD.AddEntriesFrom(ref NJLELAOLJLP, EBLIMAMJCCL);
				break;
			case 448u:
				KPCCCBGCKFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 458u:
				if (HDOFMHJEPJD == null)
				{
					HEBPKOOKFJM = new IICHMKNFKGC();
				}
				NJLELAOLJLP.ReadMessage(HEBPKOOKFJM);
				break;
			case 464u:
				LPFHIBEHGEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 472u:
			case 474u:
				DOIOMCHPFEM.AddEntriesFrom(ref NJLELAOLJLP, HIDHCJDDEFC);
				break;
			case 480u:
			case 482u:
				APHJDIEHNFI.AddEntriesFrom(ref NJLELAOLJLP, HDCPIIINPHE);
				break;
			case 488u:
				PKNGOHMNAHM = NJLELAOLJLP.ReadUInt64();
				break;
			case 496u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CEAEFDODDFO FAGMGGJEEDO)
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
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (PMLLHAMHPFL != FAGMGGJEEDO.PMLLHAMHPFL)
		{
			return false;
		}
		if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
		{
			return false;
		}
		if (HJAMBANEMFE != FAGMGGJEEDO.HJAMBANEMFE)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (MMINIJCHMDB != FAGMGGJEEDO.MMINIJCHMDB)
		{
			return false;
		}
		if (!KDFJDIMCIEF.Equals(FAGMGGJEEDO.KDFJDIMCIEF))
		{
			return false;
		}
		if (!HBHDEINNCCI.Equals(FAGMGGJEEDO.HBHDEINNCCI))
		{
			return false;
		}
		if (!CMLFJAELPNA.Equals(FAGMGGJEEDO.CMLFJAELPNA))
		{
			return false;
		}
		if (!DMPGPBOGBFI.Equals(FAGMGGJEEDO.DMPGPBOGBFI))
		{
			return false;
		}
		if (LHNPJIGPEJM != FAGMGGJEEDO.LHNPJIGPEJM)
		{
			return false;
		}
		if (LBPJFICJPJO != FAGMGGJEEDO.LBPJFICJPJO)
		{
			return false;
		}
		if (!OFEDLIIMPDF.Equals(FAGMGGJEEDO.OFEDLIIMPDF))
		{
			return false;
		}
		if (LBKPFDBNIMI != FAGMGGJEEDO.LBKPFDBNIMI)
		{
			return false;
		}
		if (!object.Equals(JPDMBBLKAOK, FAGMGGJEEDO.JPDMBBLKAOK))
		{
			return false;
		}
		if (BIAOBIMDAOB != FAGMGGJEEDO.BIAOBIMDAOB)
		{
			return false;
		}
		if (BBKKODBGECB != FAGMGGJEEDO.BBKKODBGECB)
		{
			return false;
		}
		if (!object.Equals(GNJKHHNHNDO, FAGMGGJEEDO.GNJKHHNHNDO))
		{
			return false;
		}
		if (!PJLHAJAJIDJ.Equals(FAGMGGJEEDO.PJLHAJAJIDJ))
		{
			return false;
		}
		if (!EAMJFCBJNPJ.Equals(FAGMGGJEEDO.EAMJFCBJNPJ))
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (!NNCADGBLCPD.Equals(FAGMGGJEEDO.NNCADGBLCPD))
		{
			return false;
		}
		if (KPCCCBGCKFH != FAGMGGJEEDO.KPCCCBGCKFH)
		{
			return false;
		}
		if (!object.Equals(HEBPKOOKFJM, FAGMGGJEEDO.HEBPKOOKFJM))
		{
			return false;
		}
		if (LPFHIBEHGEA != FAGMGGJEEDO.LPFHIBEHGEA)
		{
			return false;
		}
		if (!DOIOMCHPFEM.Equals(FAGMGGJEEDO.DOIOMCHPFEM))
		{
			return false;
		}
		if (!APHJDIEHNFI.Equals(FAGMGGJEEDO.APHJDIEHNFI))
		{
			return false;
		}
		if (PKNGOHMNAHM != FAGMGGJEEDO.PKNGOHMNAHM)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CEAEFDODDFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
		{
			PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.PMLLHAMHPFL != 0)
		{
			PMLLHAMHPFL = FAGMGGJEEDO.PMLLHAMHPFL;
		}
		if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
		{
			LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
		}
		if (FAGMGGJEEDO.HJAMBANEMFE != 0)
		{
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
		}
		if (FAGMGGJEEDO.GEHDGIPELJC != 0)
		{
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
		}
		if (FAGMGGJEEDO.MMINIJCHMDB != 0)
		{
			MMINIJCHMDB = FAGMGGJEEDO.MMINIJCHMDB;
		}
		KDFJDIMCIEF.Add(FAGMGGJEEDO.KDFJDIMCIEF);
		HBHDEINNCCI.Add(FAGMGGJEEDO.HBHDEINNCCI);
		CMLFJAELPNA.Add(FAGMGGJEEDO.CMLFJAELPNA);
		OOFODBBBJKM.Add(FAGMGGJEEDO.OOFODBBBJKM);
		if (FAGMGGJEEDO.LHNPJIGPEJM)
		{
			LHNPJIGPEJM = FAGMGGJEEDO.LHNPJIGPEJM;
		}
		if (FAGMGGJEEDO.LBPJFICJPJO != MEIMFDABNLB.None)
		{
			LBPJFICJPJO = FAGMGGJEEDO.LBPJFICJPJO;
		}
		NBJGHOBONLL.Add(FAGMGGJEEDO.NBJGHOBONLL);
		if (FAGMGGJEEDO.LBKPFDBNIMI != 0)
		{
			LBKPFDBNIMI = FAGMGGJEEDO.LBKPFDBNIMI;
		}
		if (FAGMGGJEEDO.EKLKMJIAOCI != null)
		{
			if (EKLKMJIAOCI == null)
			{
				JPDMBBLKAOK = new HDOKLJCEFMP.FBMMGAMDBOK();
			}
			JPDMBBLKAOK.MergeFrom(FAGMGGJEEDO.JPDMBBLKAOK);
		}
		if (FAGMGGJEEDO.BIAOBIMDAOB != 0)
		{
			BIAOBIMDAOB = FAGMGGJEEDO.BIAOBIMDAOB;
		}
		if (FAGMGGJEEDO.BBKKODBGECB)
		{
			BBKKODBGECB = FAGMGGJEEDO.BBKKODBGECB;
		}
		if (FAGMGGJEEDO.NBBIBCPJJOE != null)
		{
			if (NBBIBCPJJOE == null)
			{
				GNJKHHNHNDO = new DNGADFMMIEE();
			}
			GNJKHHNHNDO.MergeFrom(FAGMGGJEEDO.GNJKHHNHNDO);
		}
		PJLHAJAJIDJ.Add(FAGMGGJEEDO.PJLHAJAJIDJ);
		EAMJFCBJNPJ.Add(FAGMGGJEEDO.EAMJFCBJNPJ);
		if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
		{
			BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
		}
		NNCADGBLCPD.Add(FAGMGGJEEDO.NNCADGBLCPD);
		if (FAGMGGJEEDO.KPCCCBGCKFH != 0)
		{
			KPCCCBGCKFH = FAGMGGJEEDO.KPCCCBGCKFH;
		}
		if (FAGMGGJEEDO.HDOFMHJEPJD != null)
		{
			if (HDOFMHJEPJD == null)
			{
				HEBPKOOKFJM = new IICHMKNFKGC();
			}
			HEBPKOOKFJM.MergeFrom(FAGMGGJEEDO.HEBPKOOKFJM);
		}
		if (FAGMGGJEEDO.LPFHIBEHGEA != 0)
		{
			LPFHIBEHGEA = FAGMGGJEEDO.LPFHIBEHGEA;
		}
		DOIOMCHPFEM.Add(FAGMGGJEEDO.DOIOMCHPFEM);
		APHJDIEHNFI.Add(FAGMGGJEEDO.APHJDIEHNFI);
		if (FAGMGGJEEDO.PKNGOHMNAHM != 0L)
		{
			PKNGOHMNAHM = FAGMGGJEEDO.PKNGOHMNAHM;
		}
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
		{
			HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (MMINIJCHMDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MMINIJCHMDB);
		}
		if (LMDNLBCMGBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		if (EKLKMJIAOCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteMessage(JPDMBBLKAOK);
		}
		if (PMLLHAMHPFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(PMLLHAMHPFL);
		}
		if (LBPJFICJPJO != MEIMFDABNLB.None)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteEnum((int)LBPJFICJPJO);
		}
		NBJGHOBONLL.WriteTo(ref PIDKCNDGKEF, JFFCEBNHNDN);
		if (LBKPFDBNIMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 2);
			PIDKCNDGKEF.WriteUInt32(LBKPFDBNIMI);
		}
		if (BIAOBIMDAOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteUInt32(BIAOBIMDAOB);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 2);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		KDFJDIMCIEF.WriteTo(ref PIDKCNDGKEF, FDLDPBDCBFE);
		HBHDEINNCCI.WriteTo(ref PIDKCNDGKEF, FKICDBPACIK);
		if (LHNPJIGPEJM)
		{
			PIDKCNDGKEF.WriteRawTag(224, 2);
			PIDKCNDGKEF.WriteBool(LHNPJIGPEJM);
		}
		CMLFJAELPNA.WriteTo(ref PIDKCNDGKEF, DIMDHMCGKNO);
		OOFODBBBJKM.WriteTo(ref PIDKCNDGKEF, LEDCMLPGLFK);
		if (BBKKODBGECB)
		{
			PIDKCNDGKEF.WriteRawTag(248, 2);
			PIDKCNDGKEF.WriteBool(BBKKODBGECB);
		}
		if (NBBIBCPJJOE != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 3);
			PIDKCNDGKEF.WriteMessage(GNJKHHNHNDO);
		}
		PJLHAJAJIDJ.WriteTo(ref PIDKCNDGKEF, IPBKNHJCBGE);
		EAMJFCBJNPJ.WriteTo(ref PIDKCNDGKEF, OMMMMBOKNMF);
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 3);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (HJAMBANEMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 3);
			PIDKCNDGKEF.WriteUInt32(HJAMBANEMFE);
		}
		NNCADGBLCPD.WriteTo(ref PIDKCNDGKEF, EBLIMAMJCCL);
		if (KPCCCBGCKFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 3);
			PIDKCNDGKEF.WriteUInt32(KPCCCBGCKFH);
		}
		if (HDOFMHJEPJD != null)
		{
			PIDKCNDGKEF.WriteRawTag(202, 3);
			PIDKCNDGKEF.WriteMessage(HEBPKOOKFJM);
		}
		if (LPFHIBEHGEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 3);
			PIDKCNDGKEF.WriteUInt32(LPFHIBEHGEA);
		}
		DOIOMCHPFEM.WriteTo(ref PIDKCNDGKEF, HIDHCJDDEFC);
		APHJDIEHNFI.WriteTo(ref PIDKCNDGKEF, HDCPIIINPHE);
		if (PKNGOHMNAHM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(232, 3);
			PIDKCNDGKEF.WriteUInt64(PKNGOHMNAHM);
		}
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 3);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (PMLLHAMHPFL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PMLLHAMHPFL);
		}
		if (LMDNLBCMGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
		}
		if (HJAMBANEMFE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HJAMBANEMFE);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		if (MMINIJCHMDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMINIJCHMDB);
		}
		num += KDFJDIMCIEF.CalculateSize(FDLDPBDCBFE);
		num += HBHDEINNCCI.CalculateSize(FKICDBPACIK);
		num += CMLFJAELPNA.CalculateSize(DIMDHMCGKNO);
		num += OOFODBBBJKM.CalculateSize(LEDCMLPGLFK);
		if (LHNPJIGPEJM)
		{
			num += 3;
		}
		if (LBPJFICJPJO != MEIMFDABNLB.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)LBPJFICJPJO);
		}
		num += NBJGHOBONLL.CalculateSize(JFFCEBNHNDN);
		if (LBKPFDBNIMI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LBKPFDBNIMI);
		}
		if (EKLKMJIAOCI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JPDMBBLKAOK);
		}
		if (BIAOBIMDAOB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BIAOBIMDAOB);
		}
		if (BBKKODBGECB)
		{
			num += 3;
		}
		if (NBBIBCPJJOE != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GNJKHHNHNDO);
		}
		num += PJLHAJAJIDJ.CalculateSize(IPBKNHJCBGE);
		num += EAMJFCBJNPJ.CalculateSize(OMMMMBOKNMF);
		if (BOFNDDFNGMD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		num += NNCADGBLCPD.CalculateSize(EBLIMAMJCCL);
		if (KPCCCBGCKFH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KPCCCBGCKFH);
		}
		if (HDOFMHJEPJD != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HEBPKOOKFJM);
		}
		if (LPFHIBEHGEA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LPFHIBEHGEA);
		}
		num += DOIOMCHPFEM.CalculateSize(HIDHCJDDEFC);
		num += APHJDIEHNFI.CalculateSize(HDCPIIINPHE);
		if (PKNGOHMNAHM != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(PKNGOHMNAHM);
		}
		if (HOHEFNPLCLH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (PMLLHAMHPFL != 0)
		{
			num ^= PMLLHAMHPFL.GetHashCode();
		}
		if (LMDNLBCMGBO != 0)
		{
			num ^= LMDNLBCMGBO.GetHashCode();
		}
		if (HJAMBANEMFE != 0)
		{
			num ^= HJAMBANEMFE.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		if (MMINIJCHMDB != 0)
		{
			num ^= MMINIJCHMDB.GetHashCode();
		}
		num ^= KDFJDIMCIEF.GetHashCode();
		num ^= HBHDEINNCCI.GetHashCode();
		num ^= CMLFJAELPNA.GetHashCode();
		num ^= DMPGPBOGBFI.GetHashCode();
		if (LHNPJIGPEJM)
		{
			num ^= LHNPJIGPEJM.GetHashCode();
		}
		if (LBPJFICJPJO != MEIMFDABNLB.None)
		{
			num ^= LBPJFICJPJO.GetHashCode();
		}
		num ^= OFEDLIIMPDF.GetHashCode();
		if (LBKPFDBNIMI != 0)
		{
			num ^= LBKPFDBNIMI.GetHashCode();
		}
		if (EKLKMJIAOCI != null)
		{
			num ^= JPDMBBLKAOK.GetHashCode();
		}
		if (BIAOBIMDAOB != 0)
		{
			num ^= BIAOBIMDAOB.GetHashCode();
		}
		if (BBKKODBGECB)
		{
			num ^= BBKKODBGECB.GetHashCode();
		}
		if (NBBIBCPJJOE != null)
		{
			num ^= GNJKHHNHNDO.GetHashCode();
		}
		num ^= PJLHAJAJIDJ.GetHashCode();
		num ^= EAMJFCBJNPJ.GetHashCode();
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		num ^= NNCADGBLCPD.GetHashCode();
		if (KPCCCBGCKFH != 0)
		{
			num ^= KPCCCBGCKFH.GetHashCode();
		}
		if (HDOFMHJEPJD != null)
		{
			num ^= HEBPKOOKFJM.GetHashCode();
		}
		if (LPFHIBEHGEA != 0)
		{
			num ^= LPFHIBEHGEA.GetHashCode();
		}
		num ^= DOIOMCHPFEM.GetHashCode();
		num ^= APHJDIEHNFI.GetHashCode();
		if (PKNGOHMNAHM != 0L)
		{
			num ^= PKNGOHMNAHM.GetHashCode();
		}
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEAEFDODDFO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEAEFDODDFO Clone()
	{
		return new CEAEFDODDFO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEAEFDODDFO(CEAEFDODDFO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		MIOIFGPHPEB = FAGMGGJEEDO.MIOIFGPHPEB;
		GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		JNBLGGAHCHG = FAGMGGJEEDO.JNBLGGAHCHG;
		KDFJDIMCIEF = FAGMGGJEEDO.KDFJDIMCIEF.Clone();
		HBHDEINNCCI = FAGMGGJEEDO.HBHDEINNCCI.Clone();
		CMLFJAELPNA = FAGMGGJEEDO.CMLFJAELPNA.Clone();
		OOFODBBBJKM = FAGMGGJEEDO.OOFODBBBJKM.Clone();
		PDFABAHOCCC = FAGMGGJEEDO.PDFABAHOCCC;
		FNFNAMAJIIO = FAGMGGJEEDO.FNFNAMAJIIO;
		NBJGHOBONLL = FAGMGGJEEDO.NBJGHOBONLL.Clone();
		HAGMFFEHDFH = FAGMGGJEEDO.HAGMFFEHDFH;
		EKLKMJIAOCI = ((FAGMGGJEEDO.EKLKMJIAOCI != null) ? FAGMGGJEEDO.EKLKMJIAOCI.Clone() : null);
		MKMLNINLJNK = FAGMGGJEEDO.MKMLNINLJNK;
		EEOIPEOOKBE = FAGMGGJEEDO.EEOIPEOOKBE;
		NBBIBCPJJOE = ((FAGMGGJEEDO.NBBIBCPJJOE != null) ? FAGMGGJEEDO.NBBIBCPJJOE.Clone() : null);
		PJLHAJAJIDJ = FAGMGGJEEDO.PJLHAJAJIDJ.Clone();
		EAMJFCBJNPJ = FAGMGGJEEDO.EAMJFCBJNPJ.Clone();
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		NNCADGBLCPD = FAGMGGJEEDO.NNCADGBLCPD.Clone();
		GJAFKOFOMII = FAGMGGJEEDO.GJAFKOFOMII;
		HDOFMHJEPJD = ((FAGMGGJEEDO.HDOFMHJEPJD != null) ? FAGMGGJEEDO.HDOFMHJEPJD.Clone() : null);
		DPNABIIBJGN = FAGMGGJEEDO.DPNABIIBJGN;
		DOIOMCHPFEM = FAGMGGJEEDO.DOIOMCHPFEM.Clone();
		APHJDIEHNFI = FAGMGGJEEDO.APHJDIEHNFI.Clone();
		EHONBJLPIHB = FAGMGGJEEDO.EHONBJLPIHB;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEAEFDODDFO);
	}
}
