using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AOGHKBBKKJA : IMessage<AOGHKBBKKJA>, IMessage, IEquatable<AOGHKBBKKJA>, IDeepCloneable<AOGHKBBKKJA>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class NFJBICJFHHL
	{
		public enum DDBAACPNIEC
		{
			[OriginalName("Default")]
			Default,
			[OriginalName("Quest")]
			Quest,
			[OriginalName("RoomNotice")]
			RoomNotice
		}

		public enum GLKHHCDNLIJ
		{
			[OriginalName("None")]
			None,
			[OriginalName("Doing")]
			Doing,
			[OriginalName("Finished")]
			Finished
		}

		public sealed class EEAKBMMINMB : IMessage<EEAKBMMINMB>, IMessage, IEquatable<EEAKBMMINMB>, IDeepCloneable<EEAKBMMINMB>, IBufferMessage
		{
			private static readonly MessageParser<EEAKBMMINMB> MMNJJHHIGGP = new MessageParser<EEAKBMMINMB>(() => new EEAKBMMINMB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int GMIJBHMMJPH = 2;

			private int JCBGFDPAJJD;

			public const int LBKPOOHMEDI = 3;

			private int CBJNICELMIF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EEAKBMMINMB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AOGHKBBKKJA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int DLNMMODBIIJ
			{
				get
				{
					return JCBGFDPAJJD;
				}
				set
				{
					JCBGFDPAJJD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int KAACOKCAKKA
			{
				get
				{
					return CBJNICELMIF;
				}
				set
				{
					CBJNICELMIF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(EEAKBMMINMB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
					{
						DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
					}
					if (FAGMGGJEEDO.KAACOKCAKKA != 0)
					{
						KAACOKCAKKA = FAGMGGJEEDO.KAACOKCAKKA;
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EEAKBMMINMB FAGMGGJEEDO)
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
				if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
				{
					return false;
				}
				if (KAACOKCAKKA != FAGMGGJEEDO.KAACOKCAKKA)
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (DLNMMODBIIJ != 0)
				{
					num ^= DLNMMODBIIJ.GetHashCode();
				}
				if (KAACOKCAKKA != 0)
				{
					num ^= KAACOKCAKKA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EEAKBMMINMB(EEAKBMMINMB FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
				CBJNICELMIF = FAGMGGJEEDO.CBJNICELMIF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (DLNMMODBIIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(DLNMMODBIIJ);
				}
				if (KAACOKCAKKA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(KAACOKCAKKA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (DLNMMODBIIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(DLNMMODBIIJ);
				}
				if (KAACOKCAKKA != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(KAACOKCAKKA);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DLNMMODBIIJ = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						KAACOKCAKKA = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EEAKBMMINMB Clone()
			{
				return new EEAKBMMINMB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EEAKBMMINMB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EEAKBMMINMB()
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
		}

		public sealed class MAMAGALNENF : IMessage<MAMAGALNENF>, IMessage, IEquatable<MAMAGALNENF>, IDeepCloneable<MAMAGALNENF>, IBufferMessage
		{
			public enum LEOACNKJLML
			{
				None = 0,
				Counter = 3
			}

			private static readonly MessageParser<MAMAGALNENF> MMNJJHHIGGP = new MessageParser<MAMAGALNENF>(() => new MAMAGALNENF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int BMAMHMJOHBL = 2;

			private DDBAACPNIEC KEDGLHMJMIG;

			public const int FDKHLMIMDFN = 4;

			private uint KNMOEHPGIFE;

			public const int BAMMLPEEBMM = 3;

			private object ADCPJPLDBEE;

			private LEOACNKJLML FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MAMAGALNENF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => AOGHKBBKKJA.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public DDBAACPNIEC GKKGIDAEMFK
			{
				get
				{
					return KEDGLHMJMIG;
				}
				set
				{
					KEDGLHMJMIG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NIGNAOPNOIE
			{
				get
				{
					return KNMOEHPGIFE;
				}
				set
				{
					KNMOEHPGIFE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EEAKBMMINMB JHMIBOOBGDB
			{
				get
				{
					if (FMJKOJJGBMA != LEOACNKJLML.Counter)
					{
						return null;
					}
					return (EEAKBMMINMB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LEOACNKJLML.Counter : LEOACNKJLML.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LEOACNKJLML OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MAMAGALNENF Clone()
			{
				return new MAMAGALNENF(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MAMAGALNENF FAGMGGJEEDO)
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
				if (GKKGIDAEMFK != FAGMGGJEEDO.GKKGIDAEMFK)
				{
					return false;
				}
				if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
				{
					return false;
				}
				if (!object.Equals(JHMIBOOBGDB, FAGMGGJEEDO.JHMIBOOBGDB))
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MAMAGALNENF(MAMAGALNENF FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				KEDGLHMJMIG = FAGMGGJEEDO.KEDGLHMJMIG;
				KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
				LEOACNKJLML lEOACNKJLML = FAGMGGJEEDO.OCBKOKIHDOB;
				if (lEOACNKJLML == LEOACNKJLML.Counter)
				{
					JHMIBOOBGDB = FAGMGGJEEDO.JHMIBOOBGDB.Clone();
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MAMAGALNENF()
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
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = LEOACNKJLML.None;
				ADCPJPLDBEE = null;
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
				if (GKKGIDAEMFK != DDBAACPNIEC.Default)
				{
					num ^= GKKGIDAEMFK.GetHashCode();
				}
				if (NIGNAOPNOIE != 0)
				{
					num ^= NIGNAOPNOIE.GetHashCode();
				}
				if (FMJKOJJGBMA == LEOACNKJLML.Counter)
				{
					num ^= JHMIBOOBGDB.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
				if (GKKGIDAEMFK != DDBAACPNIEC.Default)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GKKGIDAEMFK);
				}
				if (NIGNAOPNOIE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
				}
				if (FMJKOJJGBMA == LEOACNKJLML.Counter)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JHMIBOOBGDB);
				}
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (GKKGIDAEMFK != DDBAACPNIEC.Default)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)GKKGIDAEMFK);
				}
				if (FMJKOJJGBMA == LEOACNKJLML.Counter)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(JHMIBOOBGDB);
				}
				if (NIGNAOPNOIE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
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
				return Equals(FAGMGGJEEDO as MAMAGALNENF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
						GKKGIDAEMFK = (DDBAACPNIEC)NJLELAOLJLP.ReadEnum();
						break;
					case 26u:
					{
						EEAKBMMINMB eEAKBMMINMB = new EEAKBMMINMB();
						if (FMJKOJJGBMA == LEOACNKJLML.Counter)
						{
							eEAKBMMINMB.MergeFrom(JHMIBOOBGDB);
						}
						NJLELAOLJLP.ReadMessage(eEAKBMMINMB);
						JHMIBOOBGDB = eEAKBMMINMB;
						break;
					}
					case 32u:
						NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MAMAGALNENF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.GKKGIDAEMFK != DDBAACPNIEC.Default)
				{
					GKKGIDAEMFK = FAGMGGJEEDO.GKKGIDAEMFK;
				}
				if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
				{
					NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
				}
				LEOACNKJLML lEOACNKJLML = FAGMGGJEEDO.OCBKOKIHDOB;
				if (lEOACNKJLML == LEOACNKJLML.Counter)
				{
					if (JHMIBOOBGDB == null)
					{
						JHMIBOOBGDB = new EEAKBMMINMB();
					}
					JHMIBOOBGDB.MergeFrom(FAGMGGJEEDO.JHMIBOOBGDB);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<AOGHKBBKKJA> MMNJJHHIGGP = new MessageParser<AOGHKBBKKJA>(() => new AOGHKBBKKJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BMAMHMJOHBL = 2;

	private NFJBICJFHHL.DDBAACPNIEC KEDGLHMJMIG;

	public const int PNOFBLHLOIM = 3;

	private NFJBICJFHHL.GLKHHCDNLIJ ENGLNJNNAOJ;

	public const int FEOOHKEPAGL = 4;

	private uint GDOOKHFBDMI;

	public const int BAMMLPEEBMM = 5;

	private static readonly FieldCodec<NFJBICJFHHL.EEAKBMMINMB> DFCNMLNEEDN = FieldCodec.ForMessage(42u, NFJBICJFHHL.EEAKBMMINMB.IDHIIDONIOL);

	private readonly RepeatedField<NFJBICJFHHL.EEAKBMMINMB> IPGBDGGIDJP = new RepeatedField<NFJBICJFHHL.EEAKBMMINMB>();

	public const int FDKHLMIMDFN = 6;

	private uint KNMOEHPGIFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AOGHKBBKKJA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFJBICJFHHL.DDBAACPNIEC GKKGIDAEMFK
	{
		get
		{
			return KEDGLHMJMIG;
		}
		set
		{
			KEDGLHMJMIG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFJBICJFHHL.GLKHHCDNLIJ OFCHBADIANN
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HKLPGGLPNJM
	{
		get
		{
			return GDOOKHFBDMI;
		}
		set
		{
			GDOOKHFBDMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NFJBICJFHHL.EEAKBMMINMB> JHMIBOOBGDB => IPGBDGGIDJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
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
		if (GKKGIDAEMFK != NFJBICJFHHL.DDBAACPNIEC.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GKKGIDAEMFK);
		}
		if (OFCHBADIANN != NFJBICJFHHL.GLKHHCDNLIJ.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (HKLPGGLPNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKLPGGLPNJM);
		}
		num += IPGBDGGIDJP.CalculateSize(DFCNMLNEEDN);
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOGHKBBKKJA()
	{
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
		if (GKKGIDAEMFK != NFJBICJFHHL.DDBAACPNIEC.Default)
		{
			num ^= GKKGIDAEMFK.GetHashCode();
		}
		if (OFCHBADIANN != NFJBICJFHHL.GLKHHCDNLIJ.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (HKLPGGLPNJM != 0)
		{
			num ^= HKLPGGLPNJM.GetHashCode();
		}
		num ^= IPGBDGGIDJP.GetHashCode();
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				GKKGIDAEMFK = (NFJBICJFHHL.DDBAACPNIEC)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				OFCHBADIANN = (NFJBICJFHHL.GLKHHCDNLIJ)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				HKLPGGLPNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				IPGBDGGIDJP.AddEntriesFrom(ref NJLELAOLJLP, DFCNMLNEEDN);
				break;
			case 48u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOGHKBBKKJA(AOGHKBBKKJA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KEDGLHMJMIG = FAGMGGJEEDO.KEDGLHMJMIG;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		GDOOKHFBDMI = FAGMGGJEEDO.GDOOKHFBDMI;
		IPGBDGGIDJP = FAGMGGJEEDO.IPGBDGGIDJP.Clone();
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AOGHKBBKKJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GKKGIDAEMFK != NFJBICJFHHL.DDBAACPNIEC.Default)
			{
				GKKGIDAEMFK = FAGMGGJEEDO.GKKGIDAEMFK;
			}
			if (FAGMGGJEEDO.OFCHBADIANN != NFJBICJFHHL.GLKHHCDNLIJ.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.HKLPGGLPNJM != 0)
			{
				HKLPGGLPNJM = FAGMGGJEEDO.HKLPGGLPNJM;
			}
			IPGBDGGIDJP.Add(FAGMGGJEEDO.IPGBDGGIDJP);
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GKKGIDAEMFK != NFJBICJFHHL.DDBAACPNIEC.Default)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)GKKGIDAEMFK);
		}
		if (OFCHBADIANN != NFJBICJFHHL.GLKHHCDNLIJ.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (HKLPGGLPNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HKLPGGLPNJM);
		}
		IPGBDGGIDJP.WriteTo(ref PIDKCNDGKEF, DFCNMLNEEDN);
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOGHKBBKKJA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AOGHKBBKKJA FAGMGGJEEDO)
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
		if (GKKGIDAEMFK != FAGMGGJEEDO.GKKGIDAEMFK)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (HKLPGGLPNJM != FAGMGGJEEDO.HKLPGGLPNJM)
		{
			return false;
		}
		if (!IPGBDGGIDJP.Equals(FAGMGGJEEDO.IPGBDGGIDJP))
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOGHKBBKKJA Clone()
	{
		return new AOGHKBBKKJA(this);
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
}
