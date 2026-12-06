using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DNDFEJLBELI : IMessage<DNDFEJLBELI>, IMessage, IEquatable<DNDFEJLBELI>, IDeepCloneable<DNDFEJLBELI>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FCHPLCNBJOF
	{
		public enum LBPFELOJJLB
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("Marching")]
			Marching,
			[OriginalName("Playing")]
			Playing
		}

		public sealed class GICBECNGAAC : IMessage<GICBECNGAAC>, IMessage, IEquatable<GICBECNGAAC>, IDeepCloneable<GICBECNGAAC>, IBufferMessage
		{
			private static readonly MessageParser<GICBECNGAAC> MMNJJHHIGGP = new MessageParser<GICBECNGAAC>(() => new GICBECNGAAC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int LKPBJFDBGIJ = 2;

			private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

			public const int DGCFEKDPCGF = 3;

			private uint KFJGJLMFAFP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GICBECNGAAC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNDFEJLBELI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NJPHIOHJBJJ
			{
				get
				{
					return KFJGJLMFAFP;
				}
				set
				{
					KFJGJLMFAFP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GICBECNGAAC Clone()
			{
				return new GICBECNGAAC(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				num ^= BBNALJPIKLN.GetHashCode();
				if (NJPHIOHJBJJ != 0)
				{
					num ^= NJPHIOHJBJJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
				if (NJPHIOHJBJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(NJPHIOHJBJJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GICBECNGAAC(GICBECNGAAC FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
				KFJGJLMFAFP = FAGMGGJEEDO.KFJGJLMFAFP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 16u:
					case 18u:
						BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
						break;
					case 24u:
						NJPHIOHJBJJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GICBECNGAAC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
					if (FAGMGGJEEDO.NJPHIOHJBJJ != 0)
					{
						NJPHIOHJBJJ = FAGMGGJEEDO.NJPHIOHJBJJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GICBECNGAAC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
				{
					return false;
				}
				if (NJPHIOHJBJJ != FAGMGGJEEDO.NJPHIOHJBJJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GICBECNGAAC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
				if (NJPHIOHJBJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NJPHIOHJBJJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GICBECNGAAC()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class JNKALKGNNAF : IMessage<JNKALKGNNAF>, IMessage, IEquatable<JNKALKGNNAF>, IDeepCloneable<JNKALKGNNAF>, IBufferMessage
		{
			private static readonly MessageParser<JNKALKGNNAF> MMNJJHHIGGP = new MessageParser<JNKALKGNNAF>(() => new JNKALKGNNAF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DCNKPNMMNFE = 1;

			private uint HJNAFFBFFLN;

			public const int BKMJPKFBMHM = 2;

			private static readonly FieldCodec<uint> GEHEKIGBFEF = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> EJDIIPHGEJD = new RepeatedField<uint>();

			public const int AGKACFFOMEG = 3;

			private uint INNCKILGHPN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JNKALKGNNAF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNDFEJLBELI.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PNHBNHHPGEF
			{
				get
				{
					return HJNAFFBFFLN;
				}
				set
				{
					HJNAFFBFFLN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> MOJENHHBOMH => EJDIIPHGEJD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public JNKALKGNNAF Clone()
			{
				return new JNKALKGNNAF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (PNHBNHHPGEF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(PNHBNHHPGEF);
				}
				EJDIIPHGEJD.WriteTo(ref PIDKCNDGKEF, GEHEKIGBFEF);
				if (BOFNDDFNGMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JNKALKGNNAF()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JNKALKGNNAF(JNKALKGNNAF FAGMGGJEEDO)
				: this()
			{
				HJNAFFBFFLN = FAGMGGJEEDO.HJNAFFBFFLN;
				EJDIIPHGEJD = FAGMGGJEEDO.EJDIIPHGEJD.Clone();
				INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JNKALKGNNAF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PNHBNHHPGEF != FAGMGGJEEDO.PNHBNHHPGEF)
				{
					return false;
				}
				if (!EJDIIPHGEJD.Equals(FAGMGGJEEDO.EJDIIPHGEJD))
				{
					return false;
				}
				if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						PNHBNHHPGEF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
					case 18u:
						EJDIIPHGEJD.AddEntriesFrom(ref NJLELAOLJLP, GEHEKIGBFEF);
						break;
					case 24u:
						BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JNKALKGNNAF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (PNHBNHHPGEF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PNHBNHHPGEF);
				}
				num += EJDIIPHGEJD.CalculateSize(GEHEKIGBFEF);
				if (BOFNDDFNGMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JNKALKGNNAF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PNHBNHHPGEF != 0)
					{
						PNHBNHHPGEF = FAGMGGJEEDO.PNHBNHHPGEF;
					}
					EJDIIPHGEJD.Add(FAGMGGJEEDO.EJDIIPHGEJD);
					if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
					{
						BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (PNHBNHHPGEF != 0)
				{
					num ^= PNHBNHHPGEF.GetHashCode();
				}
				num ^= EJDIIPHGEJD.GetHashCode();
				if (BOFNDDFNGMD != 0)
				{
					num ^= BOFNDDFNGMD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<DNDFEJLBELI> MMNJJHHIGGP = new MessageParser<DNDFEJLBELI>(() => new DNDFEJLBELI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private FCHPLCNBJOF.LBPFELOJJLB ENGLNJNNAOJ;

	public const int GNHDJFKFFBF = 2;

	private static readonly FieldCodec<FCHPLCNBJOF.GICBECNGAAC> LCKNPBLHAFP = FieldCodec.ForMessage(18u, FCHPLCNBJOF.GICBECNGAAC.IDHIIDONIOL);

	private readonly RepeatedField<FCHPLCNBJOF.GICBECNGAAC> OGPECADBACO = new RepeatedField<FCHPLCNBJOF.GICBECNGAAC>();

	public const int FNHMMFJLFEO = 3;

	private uint NFKCCBGBOFE;

	public const int OLELFKJAJEO = 4;

	private AAOGAKBJMDP LIFKCPAMMNO;

	public const int JMCJEGIBDFJ = 5;

	private AAOGAKBJMDP ENNAGGKPKNC;

	public const int MGPHPIAJPHE = 14;

	private APFCNDMIIBI HBCBFDGPCKE;

	public const int EBPKCGOHPKD = 16;

	private uint ADIGBNCLOPB;

	public const int NJCCJFHIEGE = 17;

	private DBNNKOCHMEF CEIPIGHJEFL;

	public const int NIMHLGCOLLJ = 18;

	private OOADCNAOJLM AENOMBINGGL;

	public const int FEAMDFMHKAP = 24;

	private uint OPKOFAEIGAF;

	public const int INFINKNGGAO = 23;

	private static readonly MapField<uint, AHMLCADFPMC>.Codec DFGGHFOHDME = new MapField<uint, AHMLCADFPMC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AHMLCADFPMC.IDHIIDONIOL), 186u);

	private readonly MapField<uint, AHMLCADFPMC> ICMEPNNBPKG = new MapField<uint, AHMLCADFPMC>();

	public const int DLHJJACKHHE = 26;

	private ODNBGGKMOPJ IDKPFOOAKGM;

	public const int NOEGFCHMDDE = 27;

	private static readonly MapField<uint, uint>.Codec DLJNAJCGLKG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 218u);

	private readonly MapField<uint, uint> LOABCDOIMMO = new MapField<uint, uint>();

	public const int MEHMNJDGBPH = 28;

	private static readonly FieldCodec<EKMDAFPJNFC> JLCGLBDBPNL = FieldCodec.ForMessage(226u, EKMDAFPJNFC.IDHIIDONIOL);

	private readonly RepeatedField<EKMDAFPJNFC> CFJLNFPLJOE = new RepeatedField<EKMDAFPJNFC>();

	public const int DFBBDJKEHAP = 30;

	private static readonly FieldCodec<MGEELPFFJCH> GJLNIOBIIJO = FieldCodec.ForMessage(242u, MGEELPFFJCH.IDHIIDONIOL);

	private readonly RepeatedField<MGEELPFFJCH> JIDGMMGBHAC = new RepeatedField<MGEELPFFJCH>();

	public const int NLCFCDBLDOM = 31;

	private KKJJEMLFHDJ FJKEHPOJMMH;

	public const int AAHFLAGEEGH = 32;

	private CEAODCAJDKB DANADNGAOFA;

	public const int MAHBAPAAABN = 9;

	private static readonly FieldCodec<uint> GBEANGIGHDM = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> EEEDOFPBONE = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DNDFEJLBELI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FCHPLCNBJOF.LBPFELOJJLB OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FCHPLCNBJOF.GICBECNGAAC> NJBFHPBJMMG => OGPECADBACO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MBMOHNNDCME
	{
		get
		{
			return NFKCCBGBOFE;
		}
		set
		{
			NFKCCBGBOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP HJPKPEDKABM
	{
		get
		{
			return LIFKCPAMMNO;
		}
		set
		{
			LIFKCPAMMNO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APFCNDMIIBI ACDACCOFKCK
	{
		get
		{
			return HBCBFDGPCKE;
		}
		set
		{
			HBCBFDGPCKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBNNKOCHMEF MFHLNIOHNNB
	{
		get
		{
			return CEIPIGHJEFL;
		}
		set
		{
			CEIPIGHJEFL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOADCNAOJLM BPCDOBFCFGC
	{
		get
		{
			return AENOMBINGGL;
		}
		set
		{
			AENOMBINGGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IBJICGNLELG
	{
		get
		{
			return OPKOFAEIGAF;
		}
		set
		{
			OPKOFAEIGAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, AHMLCADFPMC> KAPNPJNFFNI => ICMEPNNBPKG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public ODNBGGKMOPJ AALKBLFIMHA
	{
		get
		{
			return IDKPFOOAKGM;
		}
		set
		{
			IDKPFOOAKGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> HDCFBIDPOGI => LOABCDOIMMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EKMDAFPJNFC> FFBMNJKKICC => CFJLNFPLJOE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MGEELPFFJCH> OEIGHCEAABJ => JIDGMMGBHAC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKJJEMLFHDJ HOHOBPPBMGA
	{
		get
		{
			return FJKEHPOJMMH;
		}
		set
		{
			FJKEHPOJMMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEAODCAJDKB AAEFPNPCKAA
	{
		get
		{
			return DANADNGAOFA;
		}
		set
		{
			DANADNGAOFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NOLPNJNJMGM => EEEDOFPBONE;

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
				OFCHBADIANN = (FCHPLCNBJOF.LBPFELOJJLB)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				OGPECADBACO.AddEntriesFrom(ref NJLELAOLJLP, LCKNPBLHAFP);
				break;
			case 24u:
				MBMOHNNDCME = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (LIFKCPAMMNO == null)
				{
					HJPKPEDKABM = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HJPKPEDKABM);
				break;
			case 42u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 72u:
			case 74u:
				EEEDOFPBONE.AddEntriesFrom(ref NJLELAOLJLP, GBEANGIGHDM);
				break;
			case 114u:
				if (HBCBFDGPCKE == null)
				{
					ACDACCOFKCK = new APFCNDMIIBI();
				}
				NJLELAOLJLP.ReadMessage(ACDACCOFKCK);
				break;
			case 128u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
				if (CEIPIGHJEFL == null)
				{
					MFHLNIOHNNB = new DBNNKOCHMEF();
				}
				NJLELAOLJLP.ReadMessage(MFHLNIOHNNB);
				break;
			case 146u:
				if (AENOMBINGGL == null)
				{
					BPCDOBFCFGC = new OOADCNAOJLM();
				}
				NJLELAOLJLP.ReadMessage(BPCDOBFCFGC);
				break;
			case 186u:
				ICMEPNNBPKG.AddEntriesFrom(ref NJLELAOLJLP, DFGGHFOHDME);
				break;
			case 192u:
				IBJICGNLELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 210u:
				if (IDKPFOOAKGM == null)
				{
					AALKBLFIMHA = new ODNBGGKMOPJ();
				}
				NJLELAOLJLP.ReadMessage(AALKBLFIMHA);
				break;
			case 218u:
				LOABCDOIMMO.AddEntriesFrom(ref NJLELAOLJLP, DLJNAJCGLKG);
				break;
			case 226u:
				CFJLNFPLJOE.AddEntriesFrom(ref NJLELAOLJLP, JLCGLBDBPNL);
				break;
			case 242u:
				JIDGMMGBHAC.AddEntriesFrom(ref NJLELAOLJLP, GJLNIOBIIJO);
				break;
			case 250u:
				if (FJKEHPOJMMH == null)
				{
					HOHOBPPBMGA = new KKJJEMLFHDJ();
				}
				NJLELAOLJLP.ReadMessage(HOHOBPPBMGA);
				break;
			case 258u:
				if (DANADNGAOFA == null)
				{
					AAEFPNPCKAA = new CEAODCAJDKB();
				}
				NJLELAOLJLP.ReadMessage(AAEFPNPCKAA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += OGPECADBACO.CalculateSize(LCKNPBLHAFP);
		if (MBMOHNNDCME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBMOHNNDCME);
		}
		if (LIFKCPAMMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (HBCBFDGPCKE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACDACCOFKCK);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (CEIPIGHJEFL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MFHLNIOHNNB);
		}
		if (AENOMBINGGL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BPCDOBFCFGC);
		}
		if (IBJICGNLELG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IBJICGNLELG);
		}
		num += ICMEPNNBPKG.CalculateSize(DFGGHFOHDME);
		if (IDKPFOOAKGM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AALKBLFIMHA);
		}
		num += LOABCDOIMMO.CalculateSize(DLJNAJCGLKG);
		num += CFJLNFPLJOE.CalculateSize(JLCGLBDBPNL);
		num += JIDGMMGBHAC.CalculateSize(GJLNIOBIIJO);
		if (FJKEHPOJMMH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HOHOBPPBMGA);
		}
		if (DANADNGAOFA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AAEFPNPCKAA);
		}
		num += EEEDOFPBONE.CalculateSize(GBEANGIGHDM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		OGPECADBACO.WriteTo(ref PIDKCNDGKEF, LCKNPBLHAFP);
		if (MBMOHNNDCME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MBMOHNNDCME);
		}
		if (LIFKCPAMMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		EEEDOFPBONE.WriteTo(ref PIDKCNDGKEF, GBEANGIGHDM);
		if (HBCBFDGPCKE != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(ACDACCOFKCK);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (CEIPIGHJEFL != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(MFHLNIOHNNB);
		}
		if (AENOMBINGGL != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(BPCDOBFCFGC);
		}
		ICMEPNNBPKG.WriteTo(ref PIDKCNDGKEF, DFGGHFOHDME);
		if (IBJICGNLELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(IBJICGNLELG);
		}
		if (IDKPFOOAKGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(AALKBLFIMHA);
		}
		LOABCDOIMMO.WriteTo(ref PIDKCNDGKEF, DLJNAJCGLKG);
		CFJLNFPLJOE.WriteTo(ref PIDKCNDGKEF, JLCGLBDBPNL);
		JIDGMMGBHAC.WriteTo(ref PIDKCNDGKEF, GJLNIOBIIJO);
		if (FJKEHPOJMMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(HOHOBPPBMGA);
		}
		if (DANADNGAOFA != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(AAEFPNPCKAA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNDFEJLBELI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= OGPECADBACO.GetHashCode();
		if (MBMOHNNDCME != 0)
		{
			num ^= MBMOHNNDCME.GetHashCode();
		}
		if (LIFKCPAMMNO != null)
		{
			num ^= HJPKPEDKABM.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (HBCBFDGPCKE != null)
		{
			num ^= ACDACCOFKCK.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (CEIPIGHJEFL != null)
		{
			num ^= MFHLNIOHNNB.GetHashCode();
		}
		if (AENOMBINGGL != null)
		{
			num ^= BPCDOBFCFGC.GetHashCode();
		}
		if (IBJICGNLELG != 0)
		{
			num ^= IBJICGNLELG.GetHashCode();
		}
		num ^= KAPNPJNFFNI.GetHashCode();
		if (IDKPFOOAKGM != null)
		{
			num ^= AALKBLFIMHA.GetHashCode();
		}
		num ^= HDCFBIDPOGI.GetHashCode();
		num ^= CFJLNFPLJOE.GetHashCode();
		num ^= JIDGMMGBHAC.GetHashCode();
		if (FJKEHPOJMMH != null)
		{
			num ^= HOHOBPPBMGA.GetHashCode();
		}
		if (DANADNGAOFA != null)
		{
			num ^= AAEFPNPCKAA.GetHashCode();
		}
		num ^= EEEDOFPBONE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNDFEJLBELI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNDFEJLBELI Clone()
	{
		return new DNDFEJLBELI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DNDFEJLBELI(DNDFEJLBELI FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		OGPECADBACO = FAGMGGJEEDO.OGPECADBACO.Clone();
		NFKCCBGBOFE = FAGMGGJEEDO.NFKCCBGBOFE;
		LIFKCPAMMNO = ((FAGMGGJEEDO.LIFKCPAMMNO != null) ? FAGMGGJEEDO.LIFKCPAMMNO.Clone() : null);
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		HBCBFDGPCKE = ((FAGMGGJEEDO.HBCBFDGPCKE != null) ? FAGMGGJEEDO.HBCBFDGPCKE.Clone() : null);
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		CEIPIGHJEFL = ((FAGMGGJEEDO.CEIPIGHJEFL != null) ? FAGMGGJEEDO.CEIPIGHJEFL.Clone() : null);
		AENOMBINGGL = ((FAGMGGJEEDO.AENOMBINGGL != null) ? FAGMGGJEEDO.AENOMBINGGL.Clone() : null);
		OPKOFAEIGAF = FAGMGGJEEDO.OPKOFAEIGAF;
		ICMEPNNBPKG = FAGMGGJEEDO.ICMEPNNBPKG.Clone();
		IDKPFOOAKGM = ((FAGMGGJEEDO.IDKPFOOAKGM != null) ? FAGMGGJEEDO.IDKPFOOAKGM.Clone() : null);
		LOABCDOIMMO = FAGMGGJEEDO.LOABCDOIMMO.Clone();
		CFJLNFPLJOE = FAGMGGJEEDO.CFJLNFPLJOE.Clone();
		JIDGMMGBHAC = FAGMGGJEEDO.JIDGMMGBHAC.Clone();
		FJKEHPOJMMH = ((FAGMGGJEEDO.FJKEHPOJMMH != null) ? FAGMGGJEEDO.FJKEHPOJMMH.Clone() : null);
		DANADNGAOFA = ((FAGMGGJEEDO.DANADNGAOFA != null) ? FAGMGGJEEDO.DANADNGAOFA.Clone() : null);
		EEEDOFPBONE = FAGMGGJEEDO.EEEDOFPBONE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DNDFEJLBELI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (!OGPECADBACO.Equals(FAGMGGJEEDO.OGPECADBACO))
		{
			return false;
		}
		if (MBMOHNNDCME != FAGMGGJEEDO.MBMOHNNDCME)
		{
			return false;
		}
		if (!object.Equals(HJPKPEDKABM, FAGMGGJEEDO.HJPKPEDKABM))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(ACDACCOFKCK, FAGMGGJEEDO.ACDACCOFKCK))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!object.Equals(MFHLNIOHNNB, FAGMGGJEEDO.MFHLNIOHNNB))
		{
			return false;
		}
		if (!object.Equals(BPCDOBFCFGC, FAGMGGJEEDO.BPCDOBFCFGC))
		{
			return false;
		}
		if (IBJICGNLELG != FAGMGGJEEDO.IBJICGNLELG)
		{
			return false;
		}
		if (!KAPNPJNFFNI.Equals(FAGMGGJEEDO.KAPNPJNFFNI))
		{
			return false;
		}
		if (!object.Equals(AALKBLFIMHA, FAGMGGJEEDO.AALKBLFIMHA))
		{
			return false;
		}
		if (!HDCFBIDPOGI.Equals(FAGMGGJEEDO.HDCFBIDPOGI))
		{
			return false;
		}
		if (!CFJLNFPLJOE.Equals(FAGMGGJEEDO.CFJLNFPLJOE))
		{
			return false;
		}
		if (!JIDGMMGBHAC.Equals(FAGMGGJEEDO.JIDGMMGBHAC))
		{
			return false;
		}
		if (!object.Equals(HOHOBPPBMGA, FAGMGGJEEDO.HOHOBPPBMGA))
		{
			return false;
		}
		if (!object.Equals(AAEFPNPCKAA, FAGMGGJEEDO.AAEFPNPCKAA))
		{
			return false;
		}
		if (!EEEDOFPBONE.Equals(FAGMGGJEEDO.EEEDOFPBONE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DNDFEJLBELI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		OGPECADBACO.Add(FAGMGGJEEDO.OGPECADBACO);
		if (FAGMGGJEEDO.MBMOHNNDCME != 0)
		{
			MBMOHNNDCME = FAGMGGJEEDO.MBMOHNNDCME;
		}
		if (FAGMGGJEEDO.LIFKCPAMMNO != null)
		{
			if (LIFKCPAMMNO == null)
			{
				HJPKPEDKABM = new AAOGAKBJMDP();
			}
			HJPKPEDKABM.MergeFrom(FAGMGGJEEDO.HJPKPEDKABM);
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new AAOGAKBJMDP();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.HBCBFDGPCKE != null)
		{
			if (HBCBFDGPCKE == null)
			{
				ACDACCOFKCK = new APFCNDMIIBI();
			}
			ACDACCOFKCK.MergeFrom(FAGMGGJEEDO.ACDACCOFKCK);
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.CEIPIGHJEFL != null)
		{
			if (CEIPIGHJEFL == null)
			{
				MFHLNIOHNNB = new DBNNKOCHMEF();
			}
			MFHLNIOHNNB.MergeFrom(FAGMGGJEEDO.MFHLNIOHNNB);
		}
		if (FAGMGGJEEDO.AENOMBINGGL != null)
		{
			if (AENOMBINGGL == null)
			{
				BPCDOBFCFGC = new OOADCNAOJLM();
			}
			BPCDOBFCFGC.MergeFrom(FAGMGGJEEDO.BPCDOBFCFGC);
		}
		if (FAGMGGJEEDO.IBJICGNLELG != 0)
		{
			IBJICGNLELG = FAGMGGJEEDO.IBJICGNLELG;
		}
		ICMEPNNBPKG.Add(FAGMGGJEEDO.ICMEPNNBPKG);
		if (FAGMGGJEEDO.IDKPFOOAKGM != null)
		{
			if (IDKPFOOAKGM == null)
			{
				AALKBLFIMHA = new ODNBGGKMOPJ();
			}
			AALKBLFIMHA.MergeFrom(FAGMGGJEEDO.AALKBLFIMHA);
		}
		LOABCDOIMMO.Add(FAGMGGJEEDO.LOABCDOIMMO);
		CFJLNFPLJOE.Add(FAGMGGJEEDO.CFJLNFPLJOE);
		JIDGMMGBHAC.Add(FAGMGGJEEDO.JIDGMMGBHAC);
		if (FAGMGGJEEDO.FJKEHPOJMMH != null)
		{
			if (FJKEHPOJMMH == null)
			{
				HOHOBPPBMGA = new KKJJEMLFHDJ();
			}
			HOHOBPPBMGA.MergeFrom(FAGMGGJEEDO.HOHOBPPBMGA);
		}
		if (FAGMGGJEEDO.DANADNGAOFA != null)
		{
			if (DANADNGAOFA == null)
			{
				AAEFPNPCKAA = new CEAODCAJDKB();
			}
			AAEFPNPCKAA.MergeFrom(FAGMGGJEEDO.AAEFPNPCKAA);
		}
		EEEDOFPBONE.Add(FAGMGGJEEDO.EEEDOFPBONE);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
