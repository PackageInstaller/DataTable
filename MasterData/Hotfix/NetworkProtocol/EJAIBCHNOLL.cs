using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EJAIBCHNOLL : IMessage<EJAIBCHNOLL>, IMessage, IEquatable<EJAIBCHNOLL>, IDeepCloneable<EJAIBCHNOLL>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class PFOACBGJPJP
	{
		public sealed class PJMLMFEPPAO : IMessage<PJMLMFEPPAO>, IMessage, IEquatable<PJMLMFEPPAO>, IDeepCloneable<PJMLMFEPPAO>, IBufferMessage
		{
			private static readonly MessageParser<PJMLMFEPPAO> MMNJJHHIGGP = new MessageParser<PJMLMFEPPAO>(() => new PJMLMFEPPAO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MNHMBMIKLBC = 1;

			private static readonly MapField<uint, uint>.Codec GGMEPNJPAAH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> BLKEIOKHKNA = new MapField<uint, uint>();

			public const int KIGCEOECNJE = 2;

			private static readonly FieldCodec<NJEDNGHNLKB> ENINFMMIPOJ = FieldCodec.ForMessage(18u, NJEDNGHNLKB.IDHIIDONIOL);

			private readonly RepeatedField<NJEDNGHNLKB> PFFKIDLFKIG = new RepeatedField<NJEDNGHNLKB>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PJMLMFEPPAO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EJAIBCHNOLL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> HIDBMNGDACF => BLKEIOKHKNA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<NJEDNGHNLKB> OCEJPGIHFOB => PFFKIDLFKIG;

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
						BLKEIOKHKNA.AddEntriesFrom(ref NJLELAOLJLP, GGMEPNJPAAH);
						break;
					case 18u:
						PFFKIDLFKIG.AddEntriesFrom(ref NJLELAOLJLP, ENINFMMIPOJ);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += BLKEIOKHKNA.CalculateSize(GGMEPNJPAAH);
				num += PFFKIDLFKIG.CalculateSize(ENINFMMIPOJ);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PJMLMFEPPAO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!HIDBMNGDACF.Equals(FAGMGGJEEDO.HIDBMNGDACF))
				{
					return false;
				}
				if (!PFFKIDLFKIG.Equals(FAGMGGJEEDO.PFFKIDLFKIG))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BLKEIOKHKNA.WriteTo(ref PIDKCNDGKEF, GGMEPNJPAAH);
				PFFKIDLFKIG.WriteTo(ref PIDKCNDGKEF, ENINFMMIPOJ);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PJMLMFEPPAO(PJMLMFEPPAO FAGMGGJEEDO)
				: this()
			{
				BLKEIOKHKNA = FAGMGGJEEDO.BLKEIOKHKNA.Clone();
				PFFKIDLFKIG = FAGMGGJEEDO.PFFKIDLFKIG.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PJMLMFEPPAO Clone()
			{
				return new PJMLMFEPPAO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PJMLMFEPPAO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BLKEIOKHKNA.Add(FAGMGGJEEDO.BLKEIOKHKNA);
					PFFKIDLFKIG.Add(FAGMGGJEEDO.PFFKIDLFKIG);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= HIDBMNGDACF.GetHashCode();
				num ^= PFFKIDLFKIG.GetHashCode();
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
			public PJMLMFEPPAO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PJMLMFEPPAO);
			}
		}

		public sealed class BJOFKALNDIG : IMessage<BJOFKALNDIG>, IMessage, IEquatable<BJOFKALNDIG>, IDeepCloneable<BJOFKALNDIG>, IBufferMessage
		{
			private static readonly MessageParser<BJOFKALNDIG> MMNJJHHIGGP = new MessageParser<BJOFKALNDIG>(() => new BJOFKALNDIG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LCCPONNLFDL = 1;

			private uint GGFGHKEDIDM;

			public const int FBMELGGHDHA = 2;

			private uint FLFOEKPLICD;

			public const int LJBIJJGOFLL = 3;

			private long OMAJABJDNOB;

			public const int IPJALCGCCNN = 4;

			private uint MGFLFBDHIIC;

			public const int AHCNLPAANGE = 5;

			private PJMLMFEPPAO KDDNCDJCOLM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BJOFKALNDIG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EJAIBCHNOLL.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PJANDAKLMFD
			{
				get
				{
					return GGFGHKEDIDM;
				}
				set
				{
					GGFGHKEDIDM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PLOJGEPEHHL
			{
				get
				{
					return FLFOEKPLICD;
				}
				set
				{
					FLFOEKPLICD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long OLHCEDOOEKK
			{
				get
				{
					return OMAJABJDNOB;
				}
				set
				{
					OMAJABJDNOB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OHFFKFNEOPP
			{
				get
				{
					return MGFLFBDHIIC;
				}
				set
				{
					MGFLFBDHIIC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PJMLMFEPPAO JBMJPPELOOF
			{
				get
				{
					return KDDNCDJCOLM;
				}
				set
				{
					KDDNCDJCOLM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BJOFKALNDIG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.PJANDAKLMFD != 0)
				{
					PJANDAKLMFD = FAGMGGJEEDO.PJANDAKLMFD;
				}
				if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
				{
					PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
				}
				if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
				{
					OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
				}
				if (FAGMGGJEEDO.OHFFKFNEOPP != 0)
				{
					OHFFKFNEOPP = FAGMGGJEEDO.OHFFKFNEOPP;
				}
				if (FAGMGGJEEDO.KDDNCDJCOLM != null)
				{
					if (KDDNCDJCOLM == null)
					{
						JBMJPPELOOF = new PJMLMFEPPAO();
					}
					JBMJPPELOOF.MergeFrom(FAGMGGJEEDO.JBMJPPELOOF);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (PJANDAKLMFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PJANDAKLMFD);
				}
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
				}
				if (OLHCEDOOEKK != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
				}
				if (OHFFKFNEOPP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OHFFKFNEOPP);
				}
				if (KDDNCDJCOLM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JBMJPPELOOF);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BJOFKALNDIG()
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BJOFKALNDIG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BJOFKALNDIG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PJANDAKLMFD != FAGMGGJEEDO.PJANDAKLMFD)
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
				{
					return false;
				}
				if (OHFFKFNEOPP != FAGMGGJEEDO.OHFFKFNEOPP)
				{
					return false;
				}
				if (!object.Equals(JBMJPPELOOF, FAGMGGJEEDO.JBMJPPELOOF))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (PJANDAKLMFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(PJANDAKLMFD);
				}
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
				}
				if (OLHCEDOOEKK != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
				}
				if (OHFFKFNEOPP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(OHFFKFNEOPP);
				}
				if (KDDNCDJCOLM != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(JBMJPPELOOF);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (PJANDAKLMFD != 0)
				{
					num ^= PJANDAKLMFD.GetHashCode();
				}
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
				if (OLHCEDOOEKK != 0L)
				{
					num ^= OLHCEDOOEKK.GetHashCode();
				}
				if (OHFFKFNEOPP != 0)
				{
					num ^= OHFFKFNEOPP.GetHashCode();
				}
				if (KDDNCDJCOLM != null)
				{
					num ^= JBMJPPELOOF.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BJOFKALNDIG(BJOFKALNDIG FAGMGGJEEDO)
				: this()
			{
				GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
				MGFLFBDHIIC = FAGMGGJEEDO.MGFLFBDHIIC;
				KDDNCDJCOLM = ((FAGMGGJEEDO.KDDNCDJCOLM != null) ? FAGMGGJEEDO.KDDNCDJCOLM.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BJOFKALNDIG Clone()
			{
				return new BJOFKALNDIG(this);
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
						PJANDAKLMFD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
						break;
					case 32u:
						OHFFKFNEOPP = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						if (KDDNCDJCOLM == null)
						{
							JBMJPPELOOF = new PJMLMFEPPAO();
						}
						NJLELAOLJLP.ReadMessage(JBMJPPELOOF);
						break;
					}
				}
			}
		}

		public sealed class LENOPOHNOGD : IMessage<LENOPOHNOGD>, IMessage, IEquatable<LENOPOHNOGD>, IDeepCloneable<LENOPOHNOGD>, IBufferMessage
		{
			private static readonly MessageParser<LENOPOHNOGD> MMNJJHHIGGP = new MessageParser<LENOPOHNOGD>(() => new LENOPOHNOGD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGKFBHKANLA = 1;

			private uint ANIGEPFCIAD;

			public const int CLCNCIJILLL = 2;

			private static readonly FieldCodec<BJOFKALNDIG> JAHDEKGOLIA = FieldCodec.ForMessage(18u, BJOFKALNDIG.IDHIIDONIOL);

			private readonly RepeatedField<BJOFKALNDIG> JAHCAJPGKKC = new RepeatedField<BJOFKALNDIG>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LENOPOHNOGD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EJAIBCHNOLL.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
			public RepeatedField<BJOFKALNDIG> CGEIPFNNNGC => JAHCAJPGKKC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				num += JAHCAJPGKKC.CalculateSize(JAHDEKGOLIA);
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
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				num ^= JAHCAJPGKKC.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LENOPOHNOGD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				JAHCAJPGKKC.WriteTo(ref PIDKCNDGKEF, JAHDEKGOLIA);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LENOPOHNOGD(LENOPOHNOGD FAGMGGJEEDO)
				: this()
			{
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				JAHCAJPGKKC = FAGMGGJEEDO.JAHCAJPGKKC.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LENOPOHNOGD Clone()
			{
				return new LENOPOHNOGD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LENOPOHNOGD()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LENOPOHNOGD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (!JAHCAJPGKKC.Equals(FAGMGGJEEDO.JAHCAJPGKKC))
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
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						JAHCAJPGKKC.AddEntriesFrom(ref NJLELAOLJLP, JAHDEKGOLIA);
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
			public void MergeFrom(LENOPOHNOGD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
					}
					JAHCAJPGKKC.Add(FAGMGGJEEDO.JAHCAJPGKKC);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<EJAIBCHNOLL> MMNJJHHIGGP = new MessageParser<EJAIBCHNOLL>(() => new EJAIBCHNOLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFCAKFPJHFM = 1;

	private static readonly MapField<uint, PFOACBGJPJP.LENOPOHNOGD>.Codec BPCHOLAGGJO = new MapField<uint, PFOACBGJPJP.LENOPOHNOGD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PFOACBGJPJP.LENOPOHNOGD.IDHIIDONIOL), 10u);

	private readonly MapField<uint, PFOACBGJPJP.LENOPOHNOGD> GKNOFDAMCNM = new MapField<uint, PFOACBGJPJP.LENOPOHNOGD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EJAIBCHNOLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovTechReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PFOACBGJPJP.LENOPOHNOGD> ILJDJBABADG => GKNOFDAMCNM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GKNOFDAMCNM.CalculateSize(BPCHOLAGGJO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				GKNOFDAMCNM.AddEntriesFrom(ref NJLELAOLJLP, BPCHOLAGGJO);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EJAIBCHNOLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ILJDJBABADG.Equals(FAGMGGJEEDO.ILJDJBABADG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJAIBCHNOLL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJAIBCHNOLL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ILJDJBABADG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EJAIBCHNOLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GKNOFDAMCNM.Add(FAGMGGJEEDO.GKNOFDAMCNM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJAIBCHNOLL Clone()
	{
		return new EJAIBCHNOLL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJAIBCHNOLL(EJAIBCHNOLL FAGMGGJEEDO)
		: this()
	{
		GKNOFDAMCNM = FAGMGGJEEDO.GKNOFDAMCNM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GKNOFDAMCNM.WriteTo(ref PIDKCNDGKEF, BPCHOLAGGJO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
