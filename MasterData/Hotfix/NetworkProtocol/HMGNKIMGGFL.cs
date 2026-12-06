using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HMGNKIMGGFL : IMessage<HMGNKIMGGFL>, IMessage, IEquatable<HMGNKIMGGFL>, IDeepCloneable<HMGNKIMGGFL>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class EKFBCCKKNHJ
	{
		public sealed class PDCNOAFOADD : IMessage<PDCNOAFOADD>, IMessage, IEquatable<PDCNOAFOADD>, IDeepCloneable<PDCNOAFOADD>, IBufferMessage
		{
			private static readonly MessageParser<PDCNOAFOADD> MMNJJHHIGGP = new MessageParser<PDCNOAFOADD>(() => new PDCNOAFOADD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANMHDHEOICH = 1;

			private uint LACDDELCCFI;

			public const int EBDPIOOMBKC = 2;

			private static readonly MapField<uint, uint>.Codec LCLMACEFGEP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> CIGKPOKDFBG = new MapField<uint, uint>();

			public const int FBMELGGHDHA = 3;

			private uint FLFOEKPLICD;

			public const int CFIKHIBCKCI = 4;

			private uint LOJNGGLGEEC;

			public const int CPJPFJHGMOM = 5;

			private static readonly FieldCodec<AKDHKEJHJKH> ELJCDMAAAHK = FieldCodec.ForMessage(42u, AKDHKEJHJKH.IDHIIDONIOL);

			private readonly RepeatedField<AKDHKEJHJKH> CGIAGJIABPJ = new RepeatedField<AKDHKEJHJKH>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PDCNOAFOADD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HMGNKIMGGFL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PHFCPKNENHD
			{
				get
				{
					return LACDDELCCFI;
				}
				set
				{
					LACDDELCCFI = value;
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> FDEIHAENNAL => CIGKPOKDFBG;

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
			public uint NAEJIDJEDKH
			{
				get
				{
					return LOJNGGLGEEC;
				}
				set
				{
					LOJNGGLGEEC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<AKDHKEJHJKH> MPLAEMJPPCL => CGIAGJIABPJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PDCNOAFOADD(PDCNOAFOADD FAGMGGJEEDO)
				: this()
			{
				LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
				CIGKPOKDFBG = FAGMGGJEEDO.CIGKPOKDFBG.Clone();
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
				CGIAGJIABPJ = FAGMGGJEEDO.CGIAGJIABPJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PDCNOAFOADD Clone()
			{
				return new PDCNOAFOADD(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PDCNOAFOADD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
				{
					return false;
				}
				if (!FDEIHAENNAL.Equals(FAGMGGJEEDO.FDEIHAENNAL))
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
				{
					return false;
				}
				if (!CGIAGJIABPJ.Equals(FAGMGGJEEDO.CGIAGJIABPJ))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PDCNOAFOADD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PDCNOAFOADD()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (PHFCPKNENHD != 0)
				{
					num ^= PHFCPKNENHD.GetHashCode();
				}
				num ^= FDEIHAENNAL.GetHashCode();
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
				if (NAEJIDJEDKH != 0)
				{
					num ^= NAEJIDJEDKH.GetHashCode();
				}
				num ^= CGIAGJIABPJ.GetHashCode();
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
				if (PHFCPKNENHD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
				}
				CIGKPOKDFBG.WriteTo(ref PIDKCNDGKEF, LCLMACEFGEP);
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
				}
				if (NAEJIDJEDKH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
				}
				CGIAGJIABPJ.WriteTo(ref PIDKCNDGKEF, ELJCDMAAAHK);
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
				if (PHFCPKNENHD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
				}
				num += CIGKPOKDFBG.CalculateSize(LCLMACEFGEP);
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
				}
				if (NAEJIDJEDKH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
				}
				num += CGIAGJIABPJ.CalculateSize(ELJCDMAAAHK);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PDCNOAFOADD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PHFCPKNENHD != 0)
					{
						PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
					}
					CIGKPOKDFBG.Add(FAGMGGJEEDO.CIGKPOKDFBG);
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
					if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
					{
						NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
					}
					CGIAGJIABPJ.Add(FAGMGGJEEDO.CGIAGJIABPJ);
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						CIGKPOKDFBG.AddEntriesFrom(ref NJLELAOLJLP, LCLMACEFGEP);
						break;
					case 24u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						CGIAGJIABPJ.AddEntriesFrom(ref NJLELAOLJLP, ELJCDMAAAHK);
						break;
					}
				}
			}
		}

		public sealed class OGBGJMDNONA : IMessage<OGBGJMDNONA>, IMessage, IEquatable<OGBGJMDNONA>, IDeepCloneable<OGBGJMDNONA>, IBufferMessage
		{
			private static readonly MessageParser<OGBGJMDNONA> MMNJJHHIGGP = new MessageParser<OGBGJMDNONA>(() => new OGBGJMDNONA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PPCKKBGEFDM = 1;

			private uint MOMPLOLFABI;

			public const int OHACBHCINEC = 2;

			private uint BHCJDGMIOEG;

			public const int AJFEKIFGAPP = 3;

			private uint FKJDPPBLGOM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OGBGJMDNONA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HMGNKIMGGFL.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CEBIILFIKEG
			{
				get
				{
					return MOMPLOLFABI;
				}
				set
				{
					MOMPLOLFABI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DNOKAONNHLI
			{
				get
				{
					return BHCJDGMIOEG;
				}
				set
				{
					BHCJDGMIOEG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HBDAGFPJBFF
			{
				get
				{
					return FKJDPPBLGOM;
				}
				set
				{
					FKJDPPBLGOM = value;
				}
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
						CEBIILFIKEG = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DNOKAONNHLI = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						HBDAGFPJBFF = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OGBGJMDNONA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CEBIILFIKEG != FAGMGGJEEDO.CEBIILFIKEG)
				{
					return false;
				}
				if (DNOKAONNHLI != FAGMGGJEEDO.DNOKAONNHLI)
				{
					return false;
				}
				if (HBDAGFPJBFF != FAGMGGJEEDO.HBDAGFPJBFF)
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
				if (CEBIILFIKEG != 0)
				{
					num ^= CEBIILFIKEG.GetHashCode();
				}
				if (DNOKAONNHLI != 0)
				{
					num ^= DNOKAONNHLI.GetHashCode();
				}
				if (HBDAGFPJBFF != 0)
				{
					num ^= HBDAGFPJBFF.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OGBGJMDNONA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CEBIILFIKEG != 0)
					{
						CEBIILFIKEG = FAGMGGJEEDO.CEBIILFIKEG;
					}
					if (FAGMGGJEEDO.DNOKAONNHLI != 0)
					{
						DNOKAONNHLI = FAGMGGJEEDO.DNOKAONNHLI;
					}
					if (FAGMGGJEEDO.HBDAGFPJBFF != 0)
					{
						HBDAGFPJBFF = FAGMGGJEEDO.HBDAGFPJBFF;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public OGBGJMDNONA(OGBGJMDNONA FAGMGGJEEDO)
				: this()
			{
				MOMPLOLFABI = FAGMGGJEEDO.MOMPLOLFABI;
				BHCJDGMIOEG = FAGMGGJEEDO.BHCJDGMIOEG;
				FKJDPPBLGOM = FAGMGGJEEDO.FKJDPPBLGOM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OGBGJMDNONA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OGBGJMDNONA Clone()
			{
				return new OGBGJMDNONA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OGBGJMDNONA()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CEBIILFIKEG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CEBIILFIKEG);
				}
				if (DNOKAONNHLI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DNOKAONNHLI);
				}
				if (HBDAGFPJBFF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(HBDAGFPJBFF);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (CEBIILFIKEG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CEBIILFIKEG);
				}
				if (DNOKAONNHLI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DNOKAONNHLI);
				}
				if (HBDAGFPJBFF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HBDAGFPJBFF);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class BNJHKJCNPPI : IMessage<BNJHKJCNPPI>, IMessage, IEquatable<BNJHKJCNPPI>, IDeepCloneable<BNJHKJCNPPI>, IBufferMessage
		{
			private static readonly MessageParser<BNJHKJCNPPI> MMNJJHHIGGP = new MessageParser<BNJHKJCNPPI>(() => new BNJHKJCNPPI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int POGAANBALDK = 2;

			private static readonly MapField<uint, OGBGJMDNONA>.Codec DMGLFBDHEKG = new MapField<uint, OGBGJMDNONA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OGBGJMDNONA.IDHIIDONIOL), 18u);

			private readonly MapField<uint, OGBGJMDNONA> EKIICIPLDOK = new MapField<uint, OGBGJMDNONA>();

			public const int OHACBHCINEC = 4;

			private uint BHCJDGMIOEG;

			public const int HNLOIGJMMKH = 5;

			private uint JGAJHECLPLP;

			public const int DOOBCMMNEGD = 6;

			private long GECJFGCMPJG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BNJHKJCNPPI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HMGNKIMGGFL.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, OGBGJMDNONA> PFHOELLBLBF => EKIICIPLDOK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DNOKAONNHLI
			{
				get
				{
					return BHCJDGMIOEG;
				}
				set
				{
					BHCJDGMIOEG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NABIANFCOKP
			{
				get
				{
					return JGAJHECLPLP;
				}
				set
				{
					JGAJHECLPLP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long IAOOMKHPKAL
			{
				get
				{
					return GECJFGCMPJG;
				}
				set
				{
					GECJFGCMPJG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BNJHKJCNPPI()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BNJHKJCNPPI Clone()
			{
				return new BNJHKJCNPPI(this);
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += EKIICIPLDOK.CalculateSize(DMGLFBDHEKG);
				if (DNOKAONNHLI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DNOKAONNHLI);
				}
				if (NABIANFCOKP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NABIANFCOKP);
				}
				if (IAOOMKHPKAL != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(IAOOMKHPKAL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BNJHKJCNPPI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					EKIICIPLDOK.Add(FAGMGGJEEDO.EKIICIPLDOK);
					if (FAGMGGJEEDO.DNOKAONNHLI != 0)
					{
						DNOKAONNHLI = FAGMGGJEEDO.DNOKAONNHLI;
					}
					if (FAGMGGJEEDO.NABIANFCOKP != 0)
					{
						NABIANFCOKP = FAGMGGJEEDO.NABIANFCOKP;
					}
					if (FAGMGGJEEDO.IAOOMKHPKAL != 0L)
					{
						IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				EKIICIPLDOK.WriteTo(ref PIDKCNDGKEF, DMGLFBDHEKG);
				if (DNOKAONNHLI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(DNOKAONNHLI);
				}
				if (NABIANFCOKP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(NABIANFCOKP);
				}
				if (IAOOMKHPKAL != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteInt64(IAOOMKHPKAL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= PFHOELLBLBF.GetHashCode();
				if (DNOKAONNHLI != 0)
				{
					num ^= DNOKAONNHLI.GetHashCode();
				}
				if (NABIANFCOKP != 0)
				{
					num ^= NABIANFCOKP.GetHashCode();
				}
				if (IAOOMKHPKAL != 0L)
				{
					num ^= IAOOMKHPKAL.GetHashCode();
				}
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
				return Equals(FAGMGGJEEDO as BNJHKJCNPPI);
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
					case 18u:
						EKIICIPLDOK.AddEntriesFrom(ref NJLELAOLJLP, DMGLFBDHEKG);
						break;
					case 32u:
						DNOKAONNHLI = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						NABIANFCOKP = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						IAOOMKHPKAL = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BNJHKJCNPPI(BNJHKJCNPPI FAGMGGJEEDO)
				: this()
			{
				EKIICIPLDOK = FAGMGGJEEDO.EKIICIPLDOK.Clone();
				BHCJDGMIOEG = FAGMGGJEEDO.BHCJDGMIOEG;
				JGAJHECLPLP = FAGMGGJEEDO.JGAJHECLPLP;
				GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BNJHKJCNPPI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!PFHOELLBLBF.Equals(FAGMGGJEEDO.PFHOELLBLBF))
				{
					return false;
				}
				if (DNOKAONNHLI != FAGMGGJEEDO.DNOKAONNHLI)
				{
					return false;
				}
				if (NABIANFCOKP != FAGMGGJEEDO.NABIANFCOKP)
				{
					return false;
				}
				if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<HMGNKIMGGFL> MMNJJHHIGGP = new MessageParser<HMGNKIMGGFL>(() => new HMGNKIMGGFL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int MPCCEBFGKLE = 2;

	private EKFBCCKKNHJ.PDCNOAFOADD APLMBMLHEEJ;

	public const int BNCOFHEOADN = 3;

	private uint FLNOILDEHCE;

	public const int KMEHOPPMAGI = 4;

	private EKFBCCKKNHJ.BNJHKJCNPPI FGDCBCHFDHF;

	public const int ACMNPJPINKB = 5;

	private bool LHNKGHHBGLH;

	public const int PGDICCPJIMO = 6;

	private uint LEEGEFDPOFE;

	public const int PPGAEALIMFM = 7;

	private bool JJPAFPNIFDK;

	public const int KPGKIFOBJMA = 8;

	private uint IFLHGHNCLOF;

	public const int POGONLGAOND = 9;

	private uint JGJGONNJLGE;

	public const int NCCDBGHDJHO = 10;

	private uint KLAENCLEOHP;

	public const int AIKGOLGDKDM = 11;

	private bool CLMLCNDGGMI;

	public const int KLAOKACMMFK = 12;

	private long FCOFHIKBPGD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HMGNKIMGGFL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKFBCCKKNHJ.PDCNOAFOADD KNGCLOMJAEB
	{
		get
		{
			return APLMBMLHEEJ;
		}
		set
		{
			APLMBMLHEEJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FOONLJNCPFB
	{
		get
		{
			return FLNOILDEHCE;
		}
		set
		{
			FLNOILDEHCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKFBCCKKNHJ.BNJHKJCNPPI PHLDJPJEFPJ
	{
		get
		{
			return FGDCBCHFDHF;
		}
		set
		{
			FGDCBCHFDHF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FJAGHJMDNHI
	{
		get
		{
			return LHNKGHHBGLH;
		}
		set
		{
			LHNKGHHBGLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EBHKAMIIPNN
	{
		get
		{
			return JJPAFPNIFDK;
		}
		set
		{
			JJPAFPNIFDK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JLLBCAKPNIM
	{
		get
		{
			return IFLHGHNCLOF;
		}
		set
		{
			IFLHGHNCLOF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EBHPKGAKJLB
	{
		get
		{
			return JGJGONNJLGE;
		}
		set
		{
			JGJGONNJLGE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DNDFOBFNFKG
	{
		get
		{
			return KLAENCLEOHP;
		}
		set
		{
			KLAENCLEOHP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PMDCHNBCOHJ
	{
		get
		{
			return CLMLCNDGGMI;
		}
		set
		{
			CLMLCNDGGMI = value;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (APLMBMLHEEJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KNGCLOMJAEB);
		}
		if (FOONLJNCPFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FOONLJNCPFB);
		}
		if (FGDCBCHFDHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PHLDJPJEFPJ);
		}
		if (FJAGHJMDNHI)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(FJAGHJMDNHI);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (EBHKAMIIPNN)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(EBHKAMIIPNN);
		}
		if (JLLBCAKPNIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JLLBCAKPNIM);
		}
		if (EBHPKGAKJLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EBHPKGAKJLB);
		}
		if (DNDFOBFNFKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DNDFOBFNFKG);
		}
		if (PMDCHNBCOHJ)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(PMDCHNBCOHJ);
		}
		if (LHHNLIMKJJO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt64(LHHNLIMKJJO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HMGNKIMGGFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (!object.Equals(KNGCLOMJAEB, FAGMGGJEEDO.KNGCLOMJAEB))
		{
			return false;
		}
		if (FOONLJNCPFB != FAGMGGJEEDO.FOONLJNCPFB)
		{
			return false;
		}
		if (!object.Equals(PHLDJPJEFPJ, FAGMGGJEEDO.PHLDJPJEFPJ))
		{
			return false;
		}
		if (FJAGHJMDNHI != FAGMGGJEEDO.FJAGHJMDNHI)
		{
			return false;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (EBHKAMIIPNN != FAGMGGJEEDO.EBHKAMIIPNN)
		{
			return false;
		}
		if (JLLBCAKPNIM != FAGMGGJEEDO.JLLBCAKPNIM)
		{
			return false;
		}
		if (EBHPKGAKJLB != FAGMGGJEEDO.EBHPKGAKJLB)
		{
			return false;
		}
		if (DNDFOBFNFKG != FAGMGGJEEDO.DNDFOBFNFKG)
		{
			return false;
		}
		if (PMDCHNBCOHJ != FAGMGGJEEDO.PMDCHNBCOHJ)
		{
			return false;
		}
		if (LHHNLIMKJJO != FAGMGGJEEDO.LHHNLIMKJJO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMGNKIMGGFL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (APLMBMLHEEJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KNGCLOMJAEB);
		}
		if (FOONLJNCPFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOONLJNCPFB);
		}
		if (FGDCBCHFDHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PHLDJPJEFPJ);
		}
		if (FJAGHJMDNHI)
		{
			num += 2;
		}
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (EBHKAMIIPNN)
		{
			num += 2;
		}
		if (JLLBCAKPNIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLLBCAKPNIM);
		}
		if (EBHPKGAKJLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBHPKGAKJLB);
		}
		if (DNDFOBFNFKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNDFOBFNFKG);
		}
		if (PMDCHNBCOHJ)
		{
			num += 2;
		}
		if (LHHNLIMKJJO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LHHNLIMKJJO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMGNKIMGGFL(HMGNKIMGGFL FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		APLMBMLHEEJ = ((FAGMGGJEEDO.APLMBMLHEEJ != null) ? FAGMGGJEEDO.APLMBMLHEEJ.Clone() : null);
		FLNOILDEHCE = FAGMGGJEEDO.FLNOILDEHCE;
		FGDCBCHFDHF = ((FAGMGGJEEDO.FGDCBCHFDHF != null) ? FAGMGGJEEDO.FGDCBCHFDHF.Clone() : null);
		LHNKGHHBGLH = FAGMGGJEEDO.LHNKGHHBGLH;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		JJPAFPNIFDK = FAGMGGJEEDO.JJPAFPNIFDK;
		IFLHGHNCLOF = FAGMGGJEEDO.IFLHGHNCLOF;
		JGJGONNJLGE = FAGMGGJEEDO.JGJGONNJLGE;
		KLAENCLEOHP = FAGMGGJEEDO.KLAENCLEOHP;
		CLMLCNDGGMI = FAGMGGJEEDO.CLMLCNDGGMI;
		FCOFHIKBPGD = FAGMGGJEEDO.FCOFHIKBPGD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (APLMBMLHEEJ != null)
		{
			num ^= KNGCLOMJAEB.GetHashCode();
		}
		if (FOONLJNCPFB != 0)
		{
			num ^= FOONLJNCPFB.GetHashCode();
		}
		if (FGDCBCHFDHF != null)
		{
			num ^= PHLDJPJEFPJ.GetHashCode();
		}
		if (FJAGHJMDNHI)
		{
			num ^= FJAGHJMDNHI.GetHashCode();
		}
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (EBHKAMIIPNN)
		{
			num ^= EBHKAMIIPNN.GetHashCode();
		}
		if (JLLBCAKPNIM != 0)
		{
			num ^= JLLBCAKPNIM.GetHashCode();
		}
		if (EBHPKGAKJLB != 0)
		{
			num ^= EBHPKGAKJLB.GetHashCode();
		}
		if (DNDFOBFNFKG != 0)
		{
			num ^= DNDFOBFNFKG.GetHashCode();
		}
		if (PMDCHNBCOHJ)
		{
			num ^= PMDCHNBCOHJ.GetHashCode();
		}
		if (LHHNLIMKJJO != 0L)
		{
			num ^= LHHNLIMKJJO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HMGNKIMGGFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
		{
			LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
		}
		if (FAGMGGJEEDO.APLMBMLHEEJ != null)
		{
			if (APLMBMLHEEJ == null)
			{
				KNGCLOMJAEB = new EKFBCCKKNHJ.PDCNOAFOADD();
			}
			KNGCLOMJAEB.MergeFrom(FAGMGGJEEDO.KNGCLOMJAEB);
		}
		if (FAGMGGJEEDO.FOONLJNCPFB != 0)
		{
			FOONLJNCPFB = FAGMGGJEEDO.FOONLJNCPFB;
		}
		if (FAGMGGJEEDO.FGDCBCHFDHF != null)
		{
			if (FGDCBCHFDHF == null)
			{
				PHLDJPJEFPJ = new EKFBCCKKNHJ.BNJHKJCNPPI();
			}
			PHLDJPJEFPJ.MergeFrom(FAGMGGJEEDO.PHLDJPJEFPJ);
		}
		if (FAGMGGJEEDO.FJAGHJMDNHI)
		{
			FJAGHJMDNHI = FAGMGGJEEDO.FJAGHJMDNHI;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.EBHKAMIIPNN)
		{
			EBHKAMIIPNN = FAGMGGJEEDO.EBHKAMIIPNN;
		}
		if (FAGMGGJEEDO.JLLBCAKPNIM != 0)
		{
			JLLBCAKPNIM = FAGMGGJEEDO.JLLBCAKPNIM;
		}
		if (FAGMGGJEEDO.EBHPKGAKJLB != 0)
		{
			EBHPKGAKJLB = FAGMGGJEEDO.EBHPKGAKJLB;
		}
		if (FAGMGGJEEDO.DNDFOBFNFKG != 0)
		{
			DNDFOBFNFKG = FAGMGGJEEDO.DNDFOBFNFKG;
		}
		if (FAGMGGJEEDO.PMDCHNBCOHJ)
		{
			PMDCHNBCOHJ = FAGMGGJEEDO.PMDCHNBCOHJ;
		}
		if (FAGMGGJEEDO.LHHNLIMKJJO != 0L)
		{
			LHHNLIMKJJO = FAGMGGJEEDO.LHHNLIMKJJO;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMGNKIMGGFL()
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (APLMBMLHEEJ == null)
				{
					KNGCLOMJAEB = new EKFBCCKKNHJ.PDCNOAFOADD();
				}
				NJLELAOLJLP.ReadMessage(KNGCLOMJAEB);
				break;
			case 24u:
				FOONLJNCPFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (FGDCBCHFDHF == null)
				{
					PHLDJPJEFPJ = new EKFBCCKKNHJ.BNJHKJCNPPI();
				}
				NJLELAOLJLP.ReadMessage(PHLDJPJEFPJ);
				break;
			case 40u:
				FJAGHJMDNHI = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EBHKAMIIPNN = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				JLLBCAKPNIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EBHPKGAKJLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DNDFOBFNFKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				PMDCHNBCOHJ = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				LHHNLIMKJJO = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMGNKIMGGFL Clone()
	{
		return new HMGNKIMGGFL(this);
	}
}
