using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NCPCFPEHFOC : IMessage<NCPCFPEHFOC>, IMessage, IEquatable<NCPCFPEHFOC>, IDeepCloneable<NCPCFPEHFOC>, IBufferMessage
{
	public enum CJGONAAIFCC
	{
		None = 0,
		AttrStealData = 10,
		AttrStolenData = 11
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IEKMBCMEAMJ
	{
		public sealed class EKEMDFAGCBH : IMessage<EKEMDFAGCBH>, IMessage, IEquatable<EKEMDFAGCBH>, IDeepCloneable<EKEMDFAGCBH>, IBufferMessage
		{
			private static readonly MessageParser<EKEMDFAGCBH> MMNJJHHIGGP = new MessageParser<EKEMDFAGCBH>(() => new EKEMDFAGCBH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NLGGHJNICEG = 1;

			private bool FMFJJELPHBG;

			public const int ACLNFIAONCF = 2;

			private long IIFELCMJOIJ;

			public const int ENHMBNKCPFA = 3;

			private long COPNPHBEINI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EKEMDFAGCBH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NCPCFPEHFOC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[Obsolete]
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool GNNLCJGPGOP
			{
				get
				{
					return FMFJJELPHBG;
				}
				set
				{
					FMFJJELPHBG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long PIGLDIEKPBE
			{
				get
				{
					return IIFELCMJOIJ;
				}
				set
				{
					IIFELCMJOIJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long IGFOLMNGMHJ
			{
				get
				{
					return COPNPHBEINI;
				}
				set
				{
					COPNPHBEINI = value;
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
			public void MergeFrom(EKEMDFAGCBH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GNNLCJGPGOP)
					{
						GNNLCJGPGOP = FAGMGGJEEDO.GNNLCJGPGOP;
					}
					if (FAGMGGJEEDO.PIGLDIEKPBE != 0L)
					{
						PIGLDIEKPBE = FAGMGGJEEDO.PIGLDIEKPBE;
					}
					if (FAGMGGJEEDO.IGFOLMNGMHJ != 0L)
					{
						IGFOLMNGMHJ = FAGMGGJEEDO.IGFOLMNGMHJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EKEMDFAGCBH()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (GNNLCJGPGOP)
				{
					num ^= GNNLCJGPGOP.GetHashCode();
				}
				if (PIGLDIEKPBE != 0L)
				{
					num ^= PIGLDIEKPBE.GetHashCode();
				}
				if (IGFOLMNGMHJ != 0L)
				{
					num ^= IGFOLMNGMHJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EKEMDFAGCBH(EKEMDFAGCBH FAGMGGJEEDO)
				: this()
			{
				FMFJJELPHBG = FAGMGGJEEDO.FMFJJELPHBG;
				IIFELCMJOIJ = FAGMGGJEEDO.IIFELCMJOIJ;
				COPNPHBEINI = FAGMGGJEEDO.COPNPHBEINI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GNNLCJGPGOP)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(GNNLCJGPGOP);
				}
				if (PIGLDIEKPBE != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt64(PIGLDIEKPBE);
				}
				if (IGFOLMNGMHJ != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(IGFOLMNGMHJ);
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
				if (GNNLCJGPGOP)
				{
					num += 2;
				}
				if (PIGLDIEKPBE != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(PIGLDIEKPBE);
				}
				if (IGFOLMNGMHJ != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(IGFOLMNGMHJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EKEMDFAGCBH Clone()
			{
				return new EKEMDFAGCBH(this);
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
						GNNLCJGPGOP = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						PIGLDIEKPBE = NJLELAOLJLP.ReadInt64();
						break;
					case 24u:
						IGFOLMNGMHJ = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EKEMDFAGCBH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GNNLCJGPGOP != FAGMGGJEEDO.GNNLCJGPGOP)
				{
					return false;
				}
				if (PIGLDIEKPBE != FAGMGGJEEDO.PIGLDIEKPBE)
				{
					return false;
				}
				if (IGFOLMNGMHJ != FAGMGGJEEDO.IGFOLMNGMHJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EKEMDFAGCBH);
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
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class AJLJBHNGAAD : IMessage<AJLJBHNGAAD>, IMessage, IEquatable<AJLJBHNGAAD>, IDeepCloneable<AJLJBHNGAAD>, IBufferMessage
		{
			private static readonly MessageParser<AJLJBHNGAAD> MMNJJHHIGGP = new MessageParser<AJLJBHNGAAD>(() => new AJLJBHNGAAD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HIBKJHLILPE = 1;

			private EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH GMHKEPJKMIJ;

			public const int GGOPDJGMJFF = 2;

			private int KOEICHKBNBM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AJLJBHNGAAD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NCPCFPEHFOC.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH AHJPDMPGKDO
			{
				get
				{
					return GMHKEPJKMIJ;
				}
				set
				{
					GMHKEPJKMIJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int DHPJKIPIGDD
			{
				get
				{
					return KOEICHKBNBM;
				}
				set
				{
					KOEICHKBNBM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (AHJPDMPGKDO != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)AHJPDMPGKDO);
				}
				if (DHPJKIPIGDD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(DHPJKIPIGDD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (AHJPDMPGKDO != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
				{
					num ^= AHJPDMPGKDO.GetHashCode();
				}
				if (DHPJKIPIGDD != 0)
				{
					num ^= DHPJKIPIGDD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AJLJBHNGAAD()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (AHJPDMPGKDO != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)AHJPDMPGKDO);
				}
				if (DHPJKIPIGDD != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(DHPJKIPIGDD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AJLJBHNGAAD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (AHJPDMPGKDO != FAGMGGJEEDO.AHJPDMPGKDO)
				{
					return false;
				}
				if (DHPJKIPIGDD != FAGMGGJEEDO.DHPJKIPIGDD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AJLJBHNGAAD Clone()
			{
				return new AJLJBHNGAAD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AJLJBHNGAAD(AJLJBHNGAAD FAGMGGJEEDO)
				: this()
			{
				GMHKEPJKMIJ = FAGMGGJEEDO.GMHKEPJKMIJ;
				KOEICHKBNBM = FAGMGGJEEDO.KOEICHKBNBM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AJLJBHNGAAD);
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
						AHJPDMPGKDO = (EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						DHPJKIPIGDD = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AJLJBHNGAAD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.AHJPDMPGKDO != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
					{
						AHJPDMPGKDO = FAGMGGJEEDO.AHJPDMPGKDO;
					}
					if (FAGMGGJEEDO.DHPJKIPIGDD != 0)
					{
						DHPJKIPIGDD = FAGMGGJEEDO.DHPJKIPIGDD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<NCPCFPEHFOC> MMNJJHHIGGP = new MessageParser<NCPCFPEHFOC>(() => new NCPCFPEHFOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int JBEJHFCMLMN = 2;

	private long MJCDHJFGGIO;

	public const int IHDFEHHNBNO = 3;

	private uint HKGLNDHNBNG;

	public const int NOGMGKOLKCG = 4;

	private uint OLKAEFLCCIG;

	public const int DNPFHLEKPHP = 5;

	private uint LMAKLAFHFPL;

	public const int FEPICEPHOGE = 10;

	public const int MBIGMPBNLKO = 11;

	private object AJCIMNFLBOJ;

	private CJGONAAIFCC AEOCJMKPFGF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NCPCFPEHFOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HFJNHNJKMAA
	{
		get
		{
			return HKGLNDHNBNG;
		}
		set
		{
			HKGLNDHNBNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AHAEDOHAKAD
	{
		get
		{
			return OLKAEFLCCIG;
		}
		set
		{
			OLKAEFLCCIG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AHLBCANLLJG
	{
		get
		{
			return LMAKLAFHFPL;
		}
		set
		{
			LMAKLAFHFPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEKMBCMEAMJ.EKEMDFAGCBH HBNJPPKLMNC
	{
		get
		{
			if (AEOCJMKPFGF != CJGONAAIFCC.AttrStealData)
			{
				return null;
			}
			return (IEKMBCMEAMJ.EKEMDFAGCBH)AJCIMNFLBOJ;
		}
		set
		{
			AJCIMNFLBOJ = value;
			AEOCJMKPFGF = ((value != null) ? CJGONAAIFCC.AttrStealData : CJGONAAIFCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEKMBCMEAMJ.AJLJBHNGAAD LOFAEJECMMI
	{
		get
		{
			if (AEOCJMKPFGF != CJGONAAIFCC.AttrStolenData)
			{
				return null;
			}
			return (IEKMBCMEAMJ.AJLJBHNGAAD)AJCIMNFLBOJ;
		}
		set
		{
			AJCIMNFLBOJ = value;
			AEOCJMKPFGF = ((value != null) ? CJGONAAIFCC.AttrStolenData : CJGONAAIFCC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJGONAAIFCC NAEKAAMONDG => AEOCJMKPFGF;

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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				HFJNHNJKMAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AHAEDOHAKAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AHLBCANLLJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
			{
				IEKMBCMEAMJ.EKEMDFAGCBH eKEMDFAGCBH = new IEKMBCMEAMJ.EKEMDFAGCBH();
				if (AEOCJMKPFGF == CJGONAAIFCC.AttrStealData)
				{
					eKEMDFAGCBH.MergeFrom(HBNJPPKLMNC);
				}
				NJLELAOLJLP.ReadMessage(eKEMDFAGCBH);
				HBNJPPKLMNC = eKEMDFAGCBH;
				break;
			}
			case 90u:
			{
				IEKMBCMEAMJ.AJLJBHNGAAD aJLJBHNGAAD = new IEKMBCMEAMJ.AJLJBHNGAAD();
				if (AEOCJMKPFGF == CJGONAAIFCC.AttrStolenData)
				{
					aJLJBHNGAAD.MergeFrom(LOFAEJECMMI);
				}
				NJLELAOLJLP.ReadMessage(aJLJBHNGAAD);
				LOFAEJECMMI = aJLJBHNGAAD;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCPCFPEHFOC(NCPCFPEHFOC FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		HKGLNDHNBNG = FAGMGGJEEDO.HKGLNDHNBNG;
		OLKAEFLCCIG = FAGMGGJEEDO.OLKAEFLCCIG;
		LMAKLAFHFPL = FAGMGGJEEDO.LMAKLAFHFPL;
		switch (FAGMGGJEEDO.NAEKAAMONDG)
		{
		case CJGONAAIFCC.AttrStealData:
			HBNJPPKLMNC = FAGMGGJEEDO.HBNJPPKLMNC.Clone();
			break;
		case CJGONAAIFCC.AttrStolenData:
			LOFAEJECMMI = FAGMGGJEEDO.LOFAEJECMMI.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void PMMNBMONLJH()
	{
		AEOCJMKPFGF = CJGONAAIFCC.None;
		AJCIMNFLBOJ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCPCFPEHFOC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NCPCFPEHFOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
		{
			MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
		}
		if (FAGMGGJEEDO.HFJNHNJKMAA != 0)
		{
			HFJNHNJKMAA = FAGMGGJEEDO.HFJNHNJKMAA;
		}
		if (FAGMGGJEEDO.AHAEDOHAKAD != 0)
		{
			AHAEDOHAKAD = FAGMGGJEEDO.AHAEDOHAKAD;
		}
		if (FAGMGGJEEDO.AHLBCANLLJG != 0)
		{
			AHLBCANLLJG = FAGMGGJEEDO.AHLBCANLLJG;
		}
		switch (FAGMGGJEEDO.NAEKAAMONDG)
		{
		case CJGONAAIFCC.AttrStealData:
			if (HBNJPPKLMNC == null)
			{
				HBNJPPKLMNC = new IEKMBCMEAMJ.EKEMDFAGCBH();
			}
			HBNJPPKLMNC.MergeFrom(FAGMGGJEEDO.HBNJPPKLMNC);
			break;
		case CJGONAAIFCC.AttrStolenData:
			if (LOFAEJECMMI == null)
			{
				LOFAEJECMMI = new IEKMBCMEAMJ.AJLJBHNGAAD();
			}
			LOFAEJECMMI.MergeFrom(FAGMGGJEEDO.LOFAEJECMMI);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NCPCFPEHFOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (HFJNHNJKMAA != FAGMGGJEEDO.HFJNHNJKMAA)
		{
			return false;
		}
		if (AHAEDOHAKAD != FAGMGGJEEDO.AHAEDOHAKAD)
		{
			return false;
		}
		if (AHLBCANLLJG != FAGMGGJEEDO.AHLBCANLLJG)
		{
			return false;
		}
		if (!object.Equals(HBNJPPKLMNC, FAGMGGJEEDO.HBNJPPKLMNC))
		{
			return false;
		}
		if (!object.Equals(LOFAEJECMMI, FAGMGGJEEDO.LOFAEJECMMI))
		{
			return false;
		}
		if (NAEKAAMONDG != FAGMGGJEEDO.NAEKAAMONDG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
		}
		if (HFJNHNJKMAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HFJNHNJKMAA);
		}
		if (AHAEDOHAKAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AHAEDOHAKAD);
		}
		if (AHLBCANLLJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AHLBCANLLJG);
		}
		if (AEOCJMKPFGF == CJGONAAIFCC.AttrStealData)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(HBNJPPKLMNC);
		}
		if (AEOCJMKPFGF == CJGONAAIFCC.AttrStolenData)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(LOFAEJECMMI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
		}
		if (HFJNHNJKMAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFJNHNJKMAA);
		}
		if (AHAEDOHAKAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHAEDOHAKAD);
		}
		if (AHLBCANLLJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHLBCANLLJG);
		}
		if (AEOCJMKPFGF == CJGONAAIFCC.AttrStealData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HBNJPPKLMNC);
		}
		if (AEOCJMKPFGF == CJGONAAIFCC.AttrStolenData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOFAEJECMMI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (HFJNHNJKMAA != 0)
		{
			num ^= HFJNHNJKMAA.GetHashCode();
		}
		if (AHAEDOHAKAD != 0)
		{
			num ^= AHAEDOHAKAD.GetHashCode();
		}
		if (AHLBCANLLJG != 0)
		{
			num ^= AHLBCANLLJG.GetHashCode();
		}
		if (AEOCJMKPFGF == CJGONAAIFCC.AttrStealData)
		{
			num ^= HBNJPPKLMNC.GetHashCode();
		}
		if (AEOCJMKPFGF == CJGONAAIFCC.AttrStolenData)
		{
			num ^= LOFAEJECMMI.GetHashCode();
		}
		num ^= (int)AEOCJMKPFGF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCPCFPEHFOC()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCPCFPEHFOC Clone()
	{
		return new NCPCFPEHFOC(this);
	}
}
