using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GDLKHMMGMAF : IMessage<GDLKHMMGMAF>, IMessage, IEquatable<GDLKHMMGMAF>, IDeepCloneable<GDLKHMMGMAF>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class OONAIACGBMD
	{
		public enum BAKHNFDHEKH
		{
			[OriginalName("normal")]
			Normal,
			[OriginalName("task")]
			Task,
			[OriginalName("skill")]
			Skill,
			[OriginalName("max")]
			Max
		}

		public sealed class FFIIKHFKHNE : IMessage<FFIIKHFKHNE>, IMessage, IEquatable<FFIIKHFKHNE>, IDeepCloneable<FFIIKHFKHNE>, IBufferMessage
		{
			private static readonly MessageParser<FFIIKHFKHNE> MMNJJHHIGGP = new MessageParser<FFIIKHFKHNE>(() => new FFIIKHFKHNE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANHEJGGPGEF = 1;

			private uint NJLOIHHEDON;

			public const int DLFFILOFFON = 2;

			private uint LIJGMACMOMD;

			public const int LLCOKIABKGI = 3;

			private GNKHKCEOOLH HGFJOGOGMKB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FFIIKHFKHNE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GDLKHMMGMAF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			[Obsolete]
			public uint KPKKJEPOBKD
			{
				get
				{
					return NJLOIHHEDON;
				}
				set
				{
					NJLOIHHEDON = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MMLPFCPBHDF
			{
				get
				{
					return LIJGMACMOMD;
				}
				set
				{
					LIJGMACMOMD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GNKHKCEOOLH NEJFFKHNOIK
			{
				get
				{
					return HGFJOGOGMKB;
				}
				set
				{
					HGFJOGOGMKB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FFIIKHFKHNE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
				{
					KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
				}
				if (FAGMGGJEEDO.MMLPFCPBHDF != 0)
				{
					MMLPFCPBHDF = FAGMGGJEEDO.MMLPFCPBHDF;
				}
				if (FAGMGGJEEDO.HGFJOGOGMKB != null)
				{
					if (HGFJOGOGMKB == null)
					{
						NEJFFKHNOIK = new GNKHKCEOOLH();
					}
					NEJFFKHNOIK.MergeFrom(FAGMGGJEEDO.NEJFFKHNOIK);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (KPKKJEPOBKD != 0)
				{
					num ^= KPKKJEPOBKD.GetHashCode();
				}
				if (MMLPFCPBHDF != 0)
				{
					num ^= MMLPFCPBHDF.GetHashCode();
				}
				if (HGFJOGOGMKB != null)
				{
					num ^= NEJFFKHNOIK.GetHashCode();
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
						KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						MMLPFCPBHDF = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						if (HGFJOGOGMKB == null)
						{
							NEJFFKHNOIK = new GNKHKCEOOLH();
						}
						NJLELAOLJLP.ReadMessage(NEJFFKHNOIK);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FFIIKHFKHNE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KPKKJEPOBKD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
				}
				if (MMLPFCPBHDF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MMLPFCPBHDF);
				}
				if (HGFJOGOGMKB != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(NEJFFKHNOIK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public FFIIKHFKHNE(FFIIKHFKHNE FAGMGGJEEDO)
				: this()
			{
				NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
				LIJGMACMOMD = FAGMGGJEEDO.LIJGMACMOMD;
				HGFJOGOGMKB = ((FAGMGGJEEDO.HGFJOGOGMKB != null) ? FAGMGGJEEDO.HGFJOGOGMKB.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KPKKJEPOBKD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
				}
				if (MMLPFCPBHDF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MMLPFCPBHDF);
				}
				if (HGFJOGOGMKB != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NEJFFKHNOIK);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FFIIKHFKHNE()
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
			public bool Equals(FFIIKHFKHNE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KPKKJEPOBKD != FAGMGGJEEDO.KPKKJEPOBKD)
				{
					return false;
				}
				if (MMLPFCPBHDF != FAGMGGJEEDO.MMLPFCPBHDF)
				{
					return false;
				}
				if (!object.Equals(NEJFFKHNOIK, FAGMGGJEEDO.NEJFFKHNOIK))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FFIIKHFKHNE Clone()
			{
				return new FFIIKHFKHNE(this);
			}
		}
	}

	private static readonly MessageParser<GDLKHMMGMAF> MMNJJHHIGGP = new MessageParser<GDLKHMMGMAF>(() => new GDLKHMMGMAF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKNBDCFPPJI = 2;

	private static readonly FieldCodec<uint> NFOHMNGGGHO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KPBMEDDENHG = new RepeatedField<uint>();

	public const int BLDHNFJGENL = 4;

	private static readonly FieldCodec<OONAIACGBMD.FFIIKHFKHNE> OGJFPGEEJCJ = FieldCodec.ForMessage(34u, OONAIACGBMD.FFIIKHFKHNE.IDHIIDONIOL);

	private readonly RepeatedField<OONAIACGBMD.FFIIKHFKHNE> HGMGJPNANOG = new RepeatedField<OONAIACGBMD.FFIIKHFKHNE>();

	public const int AJAOKKHAJMM = 5;

	private static readonly FieldCodec<uint> IMAIMDKADOE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NOGILLEDLJH = new RepeatedField<uint>();

	public const int KBANMKFFOEG = 6;

	private static readonly FieldCodec<uint> PHJADHPLFOO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> NLIGJBBOJEP = new RepeatedField<uint>();

	public const int JIIMONIKLDH = 7;

	private static readonly FieldCodec<uint> OAMAHGNDIFC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> JNBLGGAHCHG = new RepeatedField<uint>();

	public const int JBALGKPHLEJ = 8;

	private uint DALFCHHGPHP;

	public const int IBPKJPADCCG = 9;

	private long HEKPDIIFGML;

	public const int KDKDJMAGIAH = 10;

	private static readonly FieldCodec<uint> GAGAOFMNHNP = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> CMGMIDCIBBI = new RepeatedField<uint>();

	public const int GOIMIOBPBIJ = 11;

	private bool GMGKFOOLEOJ;

	public const int LHKEPHCACIA = 12;

	private static readonly FieldCodec<GNKHKCEOOLH> JJAEMBLGMAN = FieldCodec.ForMessage(98u, GNKHKCEOOLH.IDHIIDONIOL);

	private readonly RepeatedField<GNKHKCEOOLH> BCDNCEDHBEH = new RepeatedField<GNKHKCEOOLH>();

	public const int GCIALHGHNJA = 13;

	private static readonly FieldCodec<GNKHKCEOOLH> HADBGEBOAGF = FieldCodec.ForMessage(106u, GNKHKCEOOLH.IDHIIDONIOL);

	private readonly RepeatedField<GNKHKCEOOLH> JIOJPOONAFJ = new RepeatedField<GNKHKCEOOLH>();

	public const int EFOMLGOLCII = 14;

	private static readonly FieldCodec<GNKHKCEOOLH> GAHLMOEFOBL = FieldCodec.ForMessage(114u, GNKHKCEOOLH.IDHIIDONIOL);

	private readonly RepeatedField<GNKHKCEOOLH> KECJPKKMNOL = new RepeatedField<GNKHKCEOOLH>();

	public const int GFPNAFAMGMI = 15;

	private bool AMHHIOAINKN;

	public const int NOGMBFJDLKP = 16;

	private static readonly FieldCodec<uint> BDJHBOKFNDI = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> JOMAGBHDOGA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GDLKHMMGMAF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(5);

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

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OILLENKPGHL => KPBMEDDENHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OONAIACGBMD.FFIIKHFKHNE> OGCNBDFNMGE => HGMGJPNANOG;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DOAMHBFLDIN => NOGILLEDLJH;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NAPPCMGJOOJ => NLIGJBBOJEP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MMINIJCHMDB => JNBLGGAHCHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HKMLGPCAHDL
	{
		get
		{
			return DALFCHHGPHP;
		}
		set
		{
			DALFCHHGPHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FDDNOOFADIG
	{
		get
		{
			return HEKPDIIFGML;
		}
		set
		{
			HEKPDIIFGML = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CECPMODPPCL => CMGMIDCIBBI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BHJDAHJBDJC
	{
		get
		{
			return GMGKFOOLEOJ;
		}
		set
		{
			GMGKFOOLEOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GNKHKCEOOLH> ENJJEAELFIH => BCDNCEDHBEH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GNKHKCEOOLH> ANJJDGHKKEF => JIOJPOONAFJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GNKHKCEOOLH> AKCFIJEHFDK => KECJPKKMNOL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OIFMFNLBGJA
	{
		get
		{
			return AMHHIOAINKN;
		}
		set
		{
			AMHHIOAINKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> POKGOCOPHEE => JOMAGBHDOGA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KPBMEDDENHG.WriteTo(ref PIDKCNDGKEF, NFOHMNGGGHO);
		HGMGJPNANOG.WriteTo(ref PIDKCNDGKEF, OGJFPGEEJCJ);
		NOGILLEDLJH.WriteTo(ref PIDKCNDGKEF, IMAIMDKADOE);
		NLIGJBBOJEP.WriteTo(ref PIDKCNDGKEF, PHJADHPLFOO);
		JNBLGGAHCHG.WriteTo(ref PIDKCNDGKEF, OAMAHGNDIFC);
		if (HKMLGPCAHDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HKMLGPCAHDL);
		}
		if (FDDNOOFADIG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(FDDNOOFADIG);
		}
		CMGMIDCIBBI.WriteTo(ref PIDKCNDGKEF, GAGAOFMNHNP);
		if (BHJDAHJBDJC)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(BHJDAHJBDJC);
		}
		BCDNCEDHBEH.WriteTo(ref PIDKCNDGKEF, JJAEMBLGMAN);
		JIOJPOONAFJ.WriteTo(ref PIDKCNDGKEF, HADBGEBOAGF);
		KECJPKKMNOL.WriteTo(ref PIDKCNDGKEF, GAHLMOEFOBL);
		if (OIFMFNLBGJA)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteBool(OIFMFNLBGJA);
		}
		JOMAGBHDOGA.WriteTo(ref PIDKCNDGKEF, BDJHBOKFNDI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= KPBMEDDENHG.GetHashCode();
		num ^= HGMGJPNANOG.GetHashCode();
		num ^= NOGILLEDLJH.GetHashCode();
		num ^= NLIGJBBOJEP.GetHashCode();
		num ^= JNBLGGAHCHG.GetHashCode();
		if (HKMLGPCAHDL != 0)
		{
			num ^= HKMLGPCAHDL.GetHashCode();
		}
		if (FDDNOOFADIG != 0L)
		{
			num ^= FDDNOOFADIG.GetHashCode();
		}
		num ^= CMGMIDCIBBI.GetHashCode();
		if (BHJDAHJBDJC)
		{
			num ^= BHJDAHJBDJC.GetHashCode();
		}
		num ^= BCDNCEDHBEH.GetHashCode();
		num ^= JIOJPOONAFJ.GetHashCode();
		num ^= KECJPKKMNOL.GetHashCode();
		if (OIFMFNLBGJA)
		{
			num ^= OIFMFNLBGJA.GetHashCode();
		}
		num ^= JOMAGBHDOGA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GDLKHMMGMAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KPBMEDDENHG.Add(FAGMGGJEEDO.KPBMEDDENHG);
			HGMGJPNANOG.Add(FAGMGGJEEDO.HGMGJPNANOG);
			NOGILLEDLJH.Add(FAGMGGJEEDO.NOGILLEDLJH);
			NLIGJBBOJEP.Add(FAGMGGJEEDO.NLIGJBBOJEP);
			JNBLGGAHCHG.Add(FAGMGGJEEDO.JNBLGGAHCHG);
			if (FAGMGGJEEDO.HKMLGPCAHDL != 0)
			{
				HKMLGPCAHDL = FAGMGGJEEDO.HKMLGPCAHDL;
			}
			if (FAGMGGJEEDO.FDDNOOFADIG != 0L)
			{
				FDDNOOFADIG = FAGMGGJEEDO.FDDNOOFADIG;
			}
			CMGMIDCIBBI.Add(FAGMGGJEEDO.CMGMIDCIBBI);
			if (FAGMGGJEEDO.BHJDAHJBDJC)
			{
				BHJDAHJBDJC = FAGMGGJEEDO.BHJDAHJBDJC;
			}
			BCDNCEDHBEH.Add(FAGMGGJEEDO.BCDNCEDHBEH);
			JIOJPOONAFJ.Add(FAGMGGJEEDO.JIOJPOONAFJ);
			KECJPKKMNOL.Add(FAGMGGJEEDO.KECJPKKMNOL);
			if (FAGMGGJEEDO.OIFMFNLBGJA)
			{
				OIFMFNLBGJA = FAGMGGJEEDO.OIFMFNLBGJA;
			}
			JOMAGBHDOGA.Add(FAGMGGJEEDO.JOMAGBHDOGA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDLKHMMGMAF(GDLKHMMGMAF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KPBMEDDENHG = FAGMGGJEEDO.KPBMEDDENHG.Clone();
		HGMGJPNANOG = FAGMGGJEEDO.HGMGJPNANOG.Clone();
		NOGILLEDLJH = FAGMGGJEEDO.NOGILLEDLJH.Clone();
		NLIGJBBOJEP = FAGMGGJEEDO.NLIGJBBOJEP.Clone();
		JNBLGGAHCHG = FAGMGGJEEDO.JNBLGGAHCHG.Clone();
		DALFCHHGPHP = FAGMGGJEEDO.DALFCHHGPHP;
		HEKPDIIFGML = FAGMGGJEEDO.HEKPDIIFGML;
		CMGMIDCIBBI = FAGMGGJEEDO.CMGMIDCIBBI.Clone();
		GMGKFOOLEOJ = FAGMGGJEEDO.GMGKFOOLEOJ;
		BCDNCEDHBEH = FAGMGGJEEDO.BCDNCEDHBEH.Clone();
		JIOJPOONAFJ = FAGMGGJEEDO.JIOJPOONAFJ.Clone();
		KECJPKKMNOL = FAGMGGJEEDO.KECJPKKMNOL.Clone();
		AMHHIOAINKN = FAGMGGJEEDO.AMHHIOAINKN;
		JOMAGBHDOGA = FAGMGGJEEDO.JOMAGBHDOGA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GDLKHMMGMAF FAGMGGJEEDO)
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
		if (!KPBMEDDENHG.Equals(FAGMGGJEEDO.KPBMEDDENHG))
		{
			return false;
		}
		if (!HGMGJPNANOG.Equals(FAGMGGJEEDO.HGMGJPNANOG))
		{
			return false;
		}
		if (!NOGILLEDLJH.Equals(FAGMGGJEEDO.NOGILLEDLJH))
		{
			return false;
		}
		if (!NLIGJBBOJEP.Equals(FAGMGGJEEDO.NLIGJBBOJEP))
		{
			return false;
		}
		if (!JNBLGGAHCHG.Equals(FAGMGGJEEDO.JNBLGGAHCHG))
		{
			return false;
		}
		if (HKMLGPCAHDL != FAGMGGJEEDO.HKMLGPCAHDL)
		{
			return false;
		}
		if (FDDNOOFADIG != FAGMGGJEEDO.FDDNOOFADIG)
		{
			return false;
		}
		if (!CMGMIDCIBBI.Equals(FAGMGGJEEDO.CMGMIDCIBBI))
		{
			return false;
		}
		if (BHJDAHJBDJC != FAGMGGJEEDO.BHJDAHJBDJC)
		{
			return false;
		}
		if (!BCDNCEDHBEH.Equals(FAGMGGJEEDO.BCDNCEDHBEH))
		{
			return false;
		}
		if (!JIOJPOONAFJ.Equals(FAGMGGJEEDO.JIOJPOONAFJ))
		{
			return false;
		}
		if (!KECJPKKMNOL.Equals(FAGMGGJEEDO.KECJPKKMNOL))
		{
			return false;
		}
		if (OIFMFNLBGJA != FAGMGGJEEDO.OIFMFNLBGJA)
		{
			return false;
		}
		if (!JOMAGBHDOGA.Equals(FAGMGGJEEDO.JOMAGBHDOGA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDLKHMMGMAF);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KPBMEDDENHG.AddEntriesFrom(ref NJLELAOLJLP, NFOHMNGGGHO);
				break;
			case 34u:
				HGMGJPNANOG.AddEntriesFrom(ref NJLELAOLJLP, OGJFPGEEJCJ);
				break;
			case 40u:
			case 42u:
				NOGILLEDLJH.AddEntriesFrom(ref NJLELAOLJLP, IMAIMDKADOE);
				break;
			case 48u:
			case 50u:
				NLIGJBBOJEP.AddEntriesFrom(ref NJLELAOLJLP, PHJADHPLFOO);
				break;
			case 56u:
			case 58u:
				JNBLGGAHCHG.AddEntriesFrom(ref NJLELAOLJLP, OAMAHGNDIFC);
				break;
			case 64u:
				HKMLGPCAHDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				FDDNOOFADIG = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
			case 82u:
				CMGMIDCIBBI.AddEntriesFrom(ref NJLELAOLJLP, GAGAOFMNHNP);
				break;
			case 88u:
				BHJDAHJBDJC = NJLELAOLJLP.ReadBool();
				break;
			case 98u:
				BCDNCEDHBEH.AddEntriesFrom(ref NJLELAOLJLP, JJAEMBLGMAN);
				break;
			case 106u:
				JIOJPOONAFJ.AddEntriesFrom(ref NJLELAOLJLP, HADBGEBOAGF);
				break;
			case 114u:
				KECJPKKMNOL.AddEntriesFrom(ref NJLELAOLJLP, GAHLMOEFOBL);
				break;
			case 120u:
				OIFMFNLBGJA = NJLELAOLJLP.ReadBool();
				break;
			case 128u:
			case 130u:
				JOMAGBHDOGA.AddEntriesFrom(ref NJLELAOLJLP, BDJHBOKFNDI);
				break;
			}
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
		num += KPBMEDDENHG.CalculateSize(NFOHMNGGGHO);
		num += HGMGJPNANOG.CalculateSize(OGJFPGEEJCJ);
		num += NOGILLEDLJH.CalculateSize(IMAIMDKADOE);
		num += NLIGJBBOJEP.CalculateSize(PHJADHPLFOO);
		num += JNBLGGAHCHG.CalculateSize(OAMAHGNDIFC);
		if (HKMLGPCAHDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKMLGPCAHDL);
		}
		if (FDDNOOFADIG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FDDNOOFADIG);
		}
		num += CMGMIDCIBBI.CalculateSize(GAGAOFMNHNP);
		if (BHJDAHJBDJC)
		{
			num += 2;
		}
		num += BCDNCEDHBEH.CalculateSize(JJAEMBLGMAN);
		num += JIOJPOONAFJ.CalculateSize(HADBGEBOAGF);
		num += KECJPKKMNOL.CalculateSize(GAHLMOEFOBL);
		if (OIFMFNLBGJA)
		{
			num += 2;
		}
		num += JOMAGBHDOGA.CalculateSize(BDJHBOKFNDI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDLKHMMGMAF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDLKHMMGMAF Clone()
	{
		return new GDLKHMMGMAF(this);
	}
}
