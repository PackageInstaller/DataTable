using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HJLOMHGHACH : IMessage<HJLOMHGHACH>, IMessage, IEquatable<HJLOMHGHACH>, IDeepCloneable<HJLOMHGHACH>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FNJJJBEMOAE
	{
		public enum BAPMGGGGKNG
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("Move")]
			Move,
			[OriginalName("Monitor")]
			Monitor
		}

		public sealed class CCMGJNFIAAL : IMessage<CCMGJNFIAAL>, IMessage, IEquatable<CCMGJNFIAAL>, IDeepCloneable<CCMGJNFIAAL>, IBufferMessage
		{
			private static readonly MessageParser<CCMGJNFIAAL> MMNJJHHIGGP = new MessageParser<CCMGJNFIAAL>(() => new CCMGJNFIAAL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DGHNCAGCHOB = 1;

			private ulong DCNICAAHIGN;

			public const int GFEPDLLMBIK = 4;

			private KDIKNDHONGM IKJABADJMGB;

			public const int KFMBMDDLIFG = 5;

			private GIBAHFAHIFM LIIDHDOPCFF;

			public const int LDBGPLNEDFL = 6;

			private bool DOMCILJPAJE;

			public const int OJECHPMHACE = 7;

			private MFOCBPNGPFI FAMPOOOOBCJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CCMGJNFIAAL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HJLOMHGHACH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong FCDEFPPDGBN
			{
				get
				{
					return DCNICAAHIGN;
				}
				set
				{
					DCNICAAHIGN = value;
				}
			}

			[DebuggerNonUserCode]
			[Obsolete]
			[GeneratedCode("protoc", null)]
			public KDIKNDHONGM EKKCDMOBMPC
			{
				get
				{
					return IKJABADJMGB;
				}
				set
				{
					IKJABADJMGB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[Obsolete]
			[DebuggerNonUserCode]
			public GIBAHFAHIFM MGDMLAGADBO
			{
				get
				{
					return LIIDHDOPCFF;
				}
				set
				{
					LIIDHDOPCFF = value;
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IGIGMFBACPM
			{
				get
				{
					return DOMCILJPAJE;
				}
				set
				{
					DOMCILJPAJE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MFOCBPNGPFI NDMLNFIJCLI
			{
				get
				{
					return FAMPOOOOBCJ;
				}
				set
				{
					FAMPOOOOBCJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CCMGJNFIAAL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (FCDEFPPDGBN != FAGMGGJEEDO.FCDEFPPDGBN)
				{
					return false;
				}
				if (!object.Equals(EKKCDMOBMPC, FAGMGGJEEDO.EKKCDMOBMPC))
				{
					return false;
				}
				if (!object.Equals(MGDMLAGADBO, FAGMGGJEEDO.MGDMLAGADBO))
				{
					return false;
				}
				if (IGIGMFBACPM != FAGMGGJEEDO.IGIGMFBACPM)
				{
					return false;
				}
				if (!object.Equals(NDMLNFIJCLI, FAGMGGJEEDO.NDMLNFIJCLI))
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (FCDEFPPDGBN != 0L)
				{
					num ^= FCDEFPPDGBN.GetHashCode();
				}
				if (IKJABADJMGB != null)
				{
					num ^= EKKCDMOBMPC.GetHashCode();
				}
				if (LIIDHDOPCFF != null)
				{
					num ^= MGDMLAGADBO.GetHashCode();
				}
				if (IGIGMFBACPM)
				{
					num ^= IGIGMFBACPM.GetHashCode();
				}
				if (FAMPOOOOBCJ != null)
				{
					num ^= NDMLNFIJCLI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CCMGJNFIAAL()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FCDEFPPDGBN != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(FCDEFPPDGBN);
				}
				if (IKJABADJMGB != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EKKCDMOBMPC);
				}
				if (LIIDHDOPCFF != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MGDMLAGADBO);
				}
				if (IGIGMFBACPM)
				{
					num += 2;
				}
				if (FAMPOOOOBCJ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NDMLNFIJCLI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CCMGJNFIAAL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.FCDEFPPDGBN != 0L)
				{
					FCDEFPPDGBN = FAGMGGJEEDO.FCDEFPPDGBN;
				}
				if (FAGMGGJEEDO.IKJABADJMGB != null)
				{
					if (IKJABADJMGB == null)
					{
						EKKCDMOBMPC = new KDIKNDHONGM();
					}
					EKKCDMOBMPC.MergeFrom(FAGMGGJEEDO.EKKCDMOBMPC);
				}
				if (FAGMGGJEEDO.LIIDHDOPCFF != null)
				{
					if (LIIDHDOPCFF == null)
					{
						MGDMLAGADBO = new GIBAHFAHIFM();
					}
					MGDMLAGADBO.MergeFrom(FAGMGGJEEDO.MGDMLAGADBO);
				}
				if (FAGMGGJEEDO.IGIGMFBACPM)
				{
					IGIGMFBACPM = FAGMGGJEEDO.IGIGMFBACPM;
				}
				if (FAGMGGJEEDO.FAMPOOOOBCJ != null)
				{
					if (FAMPOOOOBCJ == null)
					{
						NDMLNFIJCLI = new MFOCBPNGPFI();
					}
					NDMLNFIJCLI.MergeFrom(FAGMGGJEEDO.NDMLNFIJCLI);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CCMGJNFIAAL(CCMGJNFIAAL FAGMGGJEEDO)
				: this()
			{
				DCNICAAHIGN = FAGMGGJEEDO.DCNICAAHIGN;
				IKJABADJMGB = ((FAGMGGJEEDO.IKJABADJMGB != null) ? FAGMGGJEEDO.IKJABADJMGB.Clone() : null);
				LIIDHDOPCFF = ((FAGMGGJEEDO.LIIDHDOPCFF != null) ? FAGMGGJEEDO.LIIDHDOPCFF.Clone() : null);
				DOMCILJPAJE = FAGMGGJEEDO.DOMCILJPAJE;
				FAMPOOOOBCJ = ((FAGMGGJEEDO.FAMPOOOOBCJ != null) ? FAGMGGJEEDO.FAMPOOOOBCJ.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CCMGJNFIAAL Clone()
			{
				return new CCMGJNFIAAL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CCMGJNFIAAL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FCDEFPPDGBN != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(FCDEFPPDGBN);
				}
				if (IKJABADJMGB != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(EKKCDMOBMPC);
				}
				if (LIIDHDOPCFF != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(MGDMLAGADBO);
				}
				if (IGIGMFBACPM)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteBool(IGIGMFBACPM);
				}
				if (FAMPOOOOBCJ != null)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(NDMLNFIJCLI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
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
						FCDEFPPDGBN = NJLELAOLJLP.ReadUInt64();
						break;
					case 34u:
						if (IKJABADJMGB == null)
						{
							EKKCDMOBMPC = new KDIKNDHONGM();
						}
						NJLELAOLJLP.ReadMessage(EKKCDMOBMPC);
						break;
					case 42u:
						if (LIIDHDOPCFF == null)
						{
							MGDMLAGADBO = new GIBAHFAHIFM();
						}
						NJLELAOLJLP.ReadMessage(MGDMLAGADBO);
						break;
					case 48u:
						IGIGMFBACPM = NJLELAOLJLP.ReadBool();
						break;
					case 58u:
						if (FAMPOOOOBCJ == null)
						{
							NDMLNFIJCLI = new MFOCBPNGPFI();
						}
						NJLELAOLJLP.ReadMessage(NDMLNFIJCLI);
						break;
					}
				}
			}
		}

		public sealed class GAAABELCFLB : IMessage<GAAABELCFLB>, IMessage, IEquatable<GAAABELCFLB>, IDeepCloneable<GAAABELCFLB>, IBufferMessage
		{
			private static readonly MessageParser<GAAABELCFLB> MMNJJHHIGGP = new MessageParser<GAAABELCFLB>(() => new GAAABELCFLB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BPOFIGGBBCA = 1;

			private static readonly MapField<uint, bool>.Codec HHILFGNAFPP = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

			private readonly MapField<uint, bool> MJDIIALJCAK = new MapField<uint, bool>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GAAABELCFLB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HJLOMHGHACH.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, bool> APPDAIOGELF => MJDIIALJCAK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= APPDAIOGELF.GetHashCode();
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
				MJDIIALJCAK.WriteTo(ref PIDKCNDGKEF, HHILFGNAFPP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GAAABELCFLB()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GAAABELCFLB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GAAABELCFLB Clone()
			{
				return new GAAABELCFLB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += MJDIIALJCAK.CalculateSize(HHILFGNAFPP);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GAAABELCFLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MJDIIALJCAK.Add(FAGMGGJEEDO.MJDIIALJCAK);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						MJDIIALJCAK.AddEntriesFrom(ref NJLELAOLJLP, HHILFGNAFPP);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GAAABELCFLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!APPDAIOGELF.Equals(FAGMGGJEEDO.APPDAIOGELF))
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GAAABELCFLB(GAAABELCFLB FAGMGGJEEDO)
				: this()
			{
				MJDIIALJCAK = FAGMGGJEEDO.MJDIIALJCAK.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<HJLOMHGHACH> MMNJJHHIGGP = new MessageParser<HJLOMHGHACH>(() => new HJLOMHGHACH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DGHNCAGCHOB = 1;

	private ulong DCNICAAHIGN;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int PONOKGEPKOG = 3;

	private uint ANKENFMPIKA;

	public const int GANJKIFJGNL = 4;

	private uint HMDNPLIMFDN;

	public const int AHPCCAMPION = 5;

	private uint FGKHLDKKLJL;

	public const int PNOFBLHLOIM = 6;

	private FNJJJBEMOAE.BAPMGGGGKNG ENGLNJNNAOJ;

	public const int IBDANEAIKPI = 7;

	private uint JFCMEMECAFO;

	public const int DPDLCKNBLHI = 8;

	private uint IPKIPGLJCFO;

	public const int CMDENMLPJFF = 9;

	private uint AMCKELPLAJA;

	public const int OEJODKMGLDO = 10;

	private uint LOPEJALLJGG;

	public const int MBHAEAPBFIE = 11;

	private uint CIDJNEGLKNG;

	public const int CAJJHEILAHO = 12;

	private GDLIIIJNPAE MAGNBNPIICL;

	public const int OBHJHIBHDPD = 13;

	private uint ODPBANIPLNM;

	public const int LDBGPLNEDFL = 14;

	private bool DOMCILJPAJE;

	public const int JMOCKICGPNB = 15;

	private static readonly FieldCodec<uint> JFDMAOJPKGL = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> PKHCBCIBKOD = new RepeatedField<uint>();

	public const int CPHGJKEPAPG = 16;

	private uint DLDDAHJJDIO;

	public const int IFDGBIKAIDP = 17;

	private uint ECGNGHNHPJI;

	public const int NDEDCECJFKA = 18;

	private static readonly MapField<uint, bool>.Codec JOLBELEMBLD = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 146u);

	private readonly MapField<uint, bool> HCINPOLFBML = new MapField<uint, bool>();

	public const int HPHFNFJCNKP = 19;

	private static readonly MapField<uint, FNJJJBEMOAE.GAAABELCFLB>.Codec DJIMMNIAJDD = new MapField<uint, FNJJJBEMOAE.GAAABELCFLB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FNJJJBEMOAE.GAAABELCFLB.IDHIIDONIOL), 154u);

	private readonly MapField<uint, FNJJJBEMOAE.GAAABELCFLB> KBGNHLLHLCE = new MapField<uint, FNJJJBEMOAE.GAAABELCFLB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HJLOMHGHACH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong FCDEFPPDGBN
	{
		get
		{
			return DCNICAAHIGN;
		}
		set
		{
			DCNICAAHIGN = value;
		}
	}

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
	public uint KKKCENBMFKI
	{
		get
		{
			return ANKENFMPIKA;
		}
		set
		{
			ANKENFMPIKA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNJJJBEMOAE.BAPMGGGGKNG OFCHBADIANN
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
	public uint JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PHJOMGFOPOK
	{
		get
		{
			return IPKIPGLJCFO;
		}
		set
		{
			IPKIPGLJCFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint OGLFOGIGCLB
	{
		get
		{
			return AMCKELPLAJA;
		}
		set
		{
			AMCKELPLAJA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHNOPIJEJMA
	{
		get
		{
			return LOPEJALLJGG;
		}
		set
		{
			LOPEJALLJGG = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AGDGOLDIADA
	{
		get
		{
			return CIDJNEGLKNG;
		}
		set
		{
			CIDJNEGLKNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDLIIIJNPAE CIDJMOHOENG
	{
		get
		{
			return MAGNBNPIICL;
		}
		set
		{
			MAGNBNPIICL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DFBLLFKCJKJ
	{
		get
		{
			return ODPBANIPLNM;
		}
		set
		{
			ODPBANIPLNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IGIGMFBACPM
	{
		get
		{
			return DOMCILJPAJE;
		}
		set
		{
			DOMCILJPAJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FNOJBNFCHLC => PKHCBCIBKOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NCIGKMGMEJI
	{
		get
		{
			return DLDDAHJJDIO;
		}
		set
		{
			DLDDAHJJDIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> OILCFCDLLCC => HCINPOLFBML;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FNJJJBEMOAE.GAAABELCFLB> BIOAKGPNECO => KBGNHLLHLCE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HJLOMHGHACH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FCDEFPPDGBN != FAGMGGJEEDO.FCDEFPPDGBN)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (PHJOMGFOPOK != FAGMGGJEEDO.PHJOMGFOPOK)
		{
			return false;
		}
		if (OGLFOGIGCLB != FAGMGGJEEDO.OGLFOGIGCLB)
		{
			return false;
		}
		if (FHNOPIJEJMA != FAGMGGJEEDO.FHNOPIJEJMA)
		{
			return false;
		}
		if (AGDGOLDIADA != FAGMGGJEEDO.AGDGOLDIADA)
		{
			return false;
		}
		if (!object.Equals(CIDJMOHOENG, FAGMGGJEEDO.CIDJMOHOENG))
		{
			return false;
		}
		if (DFBLLFKCJKJ != FAGMGGJEEDO.DFBLLFKCJKJ)
		{
			return false;
		}
		if (IGIGMFBACPM != FAGMGGJEEDO.IGIGMFBACPM)
		{
			return false;
		}
		if (!PKHCBCIBKOD.Equals(FAGMGGJEEDO.PKHCBCIBKOD))
		{
			return false;
		}
		if (NCIGKMGMEJI != FAGMGGJEEDO.NCIGKMGMEJI)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (!OILCFCDLLCC.Equals(FAGMGGJEEDO.OILCFCDLLCC))
		{
			return false;
		}
		if (!BIOAKGPNECO.Equals(FAGMGGJEEDO.BIOAKGPNECO))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FCDEFPPDGBN != 0L)
		{
			num ^= FCDEFPPDGBN.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KKKCENBMFKI != 0)
		{
			num ^= KKKCENBMFKI.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (OFCHBADIANN != FNJJJBEMOAE.BAPMGGGGKNG.Normal)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (JENMMJFKBCO != 0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (PHJOMGFOPOK != 0)
		{
			num ^= PHJOMGFOPOK.GetHashCode();
		}
		if (OGLFOGIGCLB != 0)
		{
			num ^= OGLFOGIGCLB.GetHashCode();
		}
		if (FHNOPIJEJMA != 0)
		{
			num ^= FHNOPIJEJMA.GetHashCode();
		}
		if (AGDGOLDIADA != 0)
		{
			num ^= AGDGOLDIADA.GetHashCode();
		}
		if (MAGNBNPIICL != null)
		{
			num ^= CIDJMOHOENG.GetHashCode();
		}
		if (DFBLLFKCJKJ != 0)
		{
			num ^= DFBLLFKCJKJ.GetHashCode();
		}
		if (IGIGMFBACPM)
		{
			num ^= IGIGMFBACPM.GetHashCode();
		}
		num ^= PKHCBCIBKOD.GetHashCode();
		if (NCIGKMGMEJI != 0)
		{
			num ^= NCIGKMGMEJI.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		num ^= OILCFCDLLCC.GetHashCode();
		num ^= BIOAKGPNECO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJLOMHGHACH(HJLOMHGHACH FAGMGGJEEDO)
		: this()
	{
		DCNICAAHIGN = FAGMGGJEEDO.DCNICAAHIGN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		IPKIPGLJCFO = FAGMGGJEEDO.IPKIPGLJCFO;
		AMCKELPLAJA = FAGMGGJEEDO.AMCKELPLAJA;
		LOPEJALLJGG = FAGMGGJEEDO.LOPEJALLJGG;
		CIDJNEGLKNG = FAGMGGJEEDO.CIDJNEGLKNG;
		MAGNBNPIICL = ((FAGMGGJEEDO.MAGNBNPIICL != null) ? FAGMGGJEEDO.MAGNBNPIICL.Clone() : null);
		ODPBANIPLNM = FAGMGGJEEDO.ODPBANIPLNM;
		DOMCILJPAJE = FAGMGGJEEDO.DOMCILJPAJE;
		PKHCBCIBKOD = FAGMGGJEEDO.PKHCBCIBKOD.Clone();
		DLDDAHJJDIO = FAGMGGJEEDO.DLDDAHJJDIO;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		HCINPOLFBML = FAGMGGJEEDO.HCINPOLFBML.Clone();
		KBGNHLLHLCE = FAGMGGJEEDO.KBGNHLLHLCE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FCDEFPPDGBN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(FCDEFPPDGBN);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KKKCENBMFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IJKEAFKNBND);
		}
		if (OFCHBADIANN != FNJJJBEMOAE.BAPMGGGGKNG.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (JENMMJFKBCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JENMMJFKBCO);
		}
		if (PHJOMGFOPOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PHJOMGFOPOK);
		}
		if (OGLFOGIGCLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OGLFOGIGCLB);
		}
		if (FHNOPIJEJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FHNOPIJEJMA);
		}
		if (AGDGOLDIADA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(AGDGOLDIADA);
		}
		if (MAGNBNPIICL != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(CIDJMOHOENG);
		}
		if (DFBLLFKCJKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(DFBLLFKCJKJ);
		}
		if (IGIGMFBACPM)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteBool(IGIGMFBACPM);
		}
		PKHCBCIBKOD.WriteTo(ref PIDKCNDGKEF, JFDMAOJPKGL);
		if (NCIGKMGMEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(NCIGKMGMEJI);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		HCINPOLFBML.WriteTo(ref PIDKCNDGKEF, JOLBELEMBLD);
		KBGNHLLHLCE.WriteTo(ref PIDKCNDGKEF, DJIMMNIAJDD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FCDEFPPDGBN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FCDEFPPDGBN);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KKKCENBMFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJKEAFKNBND);
		}
		if (OFCHBADIANN != FNJJJBEMOAE.BAPMGGGGKNG.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (JENMMJFKBCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JENMMJFKBCO);
		}
		if (PHJOMGFOPOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHJOMGFOPOK);
		}
		if (OGLFOGIGCLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGLFOGIGCLB);
		}
		if (FHNOPIJEJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHNOPIJEJMA);
		}
		if (AGDGOLDIADA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGDGOLDIADA);
		}
		if (MAGNBNPIICL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CIDJMOHOENG);
		}
		if (DFBLLFKCJKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFBLLFKCJKJ);
		}
		if (IGIGMFBACPM)
		{
			num += 2;
		}
		num += PKHCBCIBKOD.CalculateSize(JFDMAOJPKGL);
		if (NCIGKMGMEJI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NCIGKMGMEJI);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		num += HCINPOLFBML.CalculateSize(JOLBELEMBLD);
		num += KBGNHLLHLCE.CalculateSize(DJIMMNIAJDD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJLOMHGHACH()
	{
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
				FCDEFPPDGBN = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IJKEAFKNBND = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OFCHBADIANN = (FNJJJBEMOAE.BAPMGGGGKNG)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				JENMMJFKBCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PHJOMGFOPOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OGLFOGIGCLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				FHNOPIJEJMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				AGDGOLDIADA = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (MAGNBNPIICL == null)
				{
					CIDJMOHOENG = new GDLIIIJNPAE();
				}
				NJLELAOLJLP.ReadMessage(CIDJMOHOENG);
				break;
			case 104u:
				DFBLLFKCJKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				IGIGMFBACPM = NJLELAOLJLP.ReadBool();
				break;
			case 120u:
			case 122u:
				PKHCBCIBKOD.AddEntriesFrom(ref NJLELAOLJLP, JFDMAOJPKGL);
				break;
			case 128u:
				NCIGKMGMEJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 146u:
				HCINPOLFBML.AddEntriesFrom(ref NJLELAOLJLP, JOLBELEMBLD);
				break;
			case 154u:
				KBGNHLLHLCE.AddEntriesFrom(ref NJLELAOLJLP, DJIMMNIAJDD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HJLOMHGHACH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FCDEFPPDGBN != 0L)
		{
			FCDEFPPDGBN = FAGMGGJEEDO.FCDEFPPDGBN;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KKKCENBMFKI != 0)
		{
			KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
		}
		if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
		{
			BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != FNJJJBEMOAE.BAPMGGGGKNG.Normal)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		if (FAGMGGJEEDO.JENMMJFKBCO != 0)
		{
			JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
		}
		if (FAGMGGJEEDO.PHJOMGFOPOK != 0)
		{
			PHJOMGFOPOK = FAGMGGJEEDO.PHJOMGFOPOK;
		}
		if (FAGMGGJEEDO.OGLFOGIGCLB != 0)
		{
			OGLFOGIGCLB = FAGMGGJEEDO.OGLFOGIGCLB;
		}
		if (FAGMGGJEEDO.FHNOPIJEJMA != 0)
		{
			FHNOPIJEJMA = FAGMGGJEEDO.FHNOPIJEJMA;
		}
		if (FAGMGGJEEDO.AGDGOLDIADA != 0)
		{
			AGDGOLDIADA = FAGMGGJEEDO.AGDGOLDIADA;
		}
		if (FAGMGGJEEDO.MAGNBNPIICL != null)
		{
			if (MAGNBNPIICL == null)
			{
				CIDJMOHOENG = new GDLIIIJNPAE();
			}
			CIDJMOHOENG.MergeFrom(FAGMGGJEEDO.CIDJMOHOENG);
		}
		if (FAGMGGJEEDO.DFBLLFKCJKJ != 0)
		{
			DFBLLFKCJKJ = FAGMGGJEEDO.DFBLLFKCJKJ;
		}
		if (FAGMGGJEEDO.IGIGMFBACPM)
		{
			IGIGMFBACPM = FAGMGGJEEDO.IGIGMFBACPM;
		}
		PKHCBCIBKOD.Add(FAGMGGJEEDO.PKHCBCIBKOD);
		if (FAGMGGJEEDO.NCIGKMGMEJI != 0)
		{
			NCIGKMGMEJI = FAGMGGJEEDO.NCIGKMGMEJI;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
		HCINPOLFBML.Add(FAGMGGJEEDO.HCINPOLFBML);
		KBGNHLLHLCE.Add(FAGMGGJEEDO.KBGNHLLHLCE);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJLOMHGHACH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJLOMHGHACH Clone()
	{
		return new HJLOMHGHACH(this);
	}
}
