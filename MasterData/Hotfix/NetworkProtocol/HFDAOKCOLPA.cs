using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HFDAOKCOLPA : IMessage<HFDAOKCOLPA>, IMessage, IEquatable<HFDAOKCOLPA>, IDeepCloneable<HFDAOKCOLPA>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class EOBOADDIBEA
	{
		public sealed class CAGDOIBEKCC : IMessage<CAGDOIBEKCC>, IMessage, IEquatable<CAGDOIBEKCC>, IDeepCloneable<CAGDOIBEKCC>, IBufferMessage
		{
			private static readonly MessageParser<CAGDOIBEKCC> MMNJJHHIGGP = new MessageParser<CAGDOIBEKCC>(() => new CAGDOIBEKCC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KDNDIOKOEIB = 1;

			private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CAGDOIBEKCC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HFDAOKCOLPA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CAGDOIBEKCC(CAGDOIBEKCC FAGMGGJEEDO)
				: this()
			{
				CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NLDIEBOKMDP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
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
				num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CAGDOIBEKCC);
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
						CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CAGDOIBEKCC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CAGDOIBEKCC Clone()
			{
				return new CAGDOIBEKCC(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CAGDOIBEKCC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CAGDOIBEKCC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class IIJLCPCLNAP : IMessage<IIJLCPCLNAP>, IMessage, IEquatable<IIJLCPCLNAP>, IDeepCloneable<IIJLCPCLNAP>, IBufferMessage
		{
			private static readonly MessageParser<IIJLCPCLNAP> MMNJJHHIGGP = new MessageParser<IIJLCPCLNAP>(() => new IIJLCPCLNAP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JIHHBJANJJA = 1;

			private static readonly MapField<uint, bool>.Codec CIBONJMDDIE = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

			private readonly MapField<uint, bool> ENHAAJJLNOA = new MapField<uint, bool>();

			public const int FFDGBFNLDNE = 2;

			private int DBEBALPKLMK;

			public const int AFDLJKJACPF = 3;

			private uint ENKHHFMNEDH;

			public const int NCINFPFKICI = 4;

			private uint JIOBJNKOKNA;

			public const int OGAPKMBIPOM = 5;

			private uint CKAJPHFPLLA;

			public const int DKAMLGPCAON = 6;

			private bool DFOPBLMJJKN;

			public const int PAGALNMJDCI = 7;

			private uint JOCNMJGAJCI;

			public const int EPHBOBANECC = 8;

			private static readonly MapField<uint, CAGDOIBEKCC>.Codec NOIFMHBNOOK = new MapField<uint, CAGDOIBEKCC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CAGDOIBEKCC.IDHIIDONIOL), 66u);

			private readonly MapField<uint, CAGDOIBEKCC> NHLAPIJOLNK = new MapField<uint, CAGDOIBEKCC>();

			public const int EKIKOHGBOFL = 9;

			private long MAEAGGIBHEA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IIJLCPCLNAP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HFDAOKCOLPA.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, bool> HBHJAJLEION => ENHAAJJLNOA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int OKPIFHHGFAN
			{
				get
				{
					return DBEBALPKLMK;
				}
				set
				{
					DBEBALPKLMK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JECALPKCGAH
			{
				get
				{
					return ENKHHFMNEDH;
				}
				set
				{
					ENKHHFMNEDH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BMPKMJAHGJB
			{
				get
				{
					return JIOBJNKOKNA;
				}
				set
				{
					JIOBJNKOKNA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DNGKFEIIPPF
			{
				get
				{
					return CKAJPHFPLLA;
				}
				set
				{
					CKAJPHFPLLA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HGOLLIJAOMA
			{
				get
				{
					return DFOPBLMJJKN;
				}
				set
				{
					DFOPBLMJJKN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JMALINFNAMM
			{
				get
				{
					return JOCNMJGAJCI;
				}
				set
				{
					JOCNMJGAJCI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, CAGDOIBEKCC> FJOAHEBJHCJ => NHLAPIJOLNK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long OBLPBDEBDOB
			{
				get
				{
					return MAEAGGIBHEA;
				}
				set
				{
					MAEAGGIBHEA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= HBHJAJLEION.GetHashCode();
				if (OKPIFHHGFAN != 0)
				{
					num ^= OKPIFHHGFAN.GetHashCode();
				}
				if (JECALPKCGAH != 0)
				{
					num ^= JECALPKCGAH.GetHashCode();
				}
				if (BMPKMJAHGJB != 0)
				{
					num ^= BMPKMJAHGJB.GetHashCode();
				}
				if (DNGKFEIIPPF != 0)
				{
					num ^= DNGKFEIIPPF.GetHashCode();
				}
				if (HGOLLIJAOMA)
				{
					num ^= HGOLLIJAOMA.GetHashCode();
				}
				if (JMALINFNAMM != 0)
				{
					num ^= JMALINFNAMM.GetHashCode();
				}
				num ^= FJOAHEBJHCJ.GetHashCode();
				if (OBLPBDEBDOB != 0L)
				{
					num ^= OBLPBDEBDOB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IIJLCPCLNAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ENHAAJJLNOA.Add(FAGMGGJEEDO.ENHAAJJLNOA);
					if (FAGMGGJEEDO.OKPIFHHGFAN != 0)
					{
						OKPIFHHGFAN = FAGMGGJEEDO.OKPIFHHGFAN;
					}
					if (FAGMGGJEEDO.JECALPKCGAH != 0)
					{
						JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH;
					}
					if (FAGMGGJEEDO.BMPKMJAHGJB != 0)
					{
						BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
					}
					if (FAGMGGJEEDO.DNGKFEIIPPF != 0)
					{
						DNGKFEIIPPF = FAGMGGJEEDO.DNGKFEIIPPF;
					}
					if (FAGMGGJEEDO.HGOLLIJAOMA)
					{
						HGOLLIJAOMA = FAGMGGJEEDO.HGOLLIJAOMA;
					}
					if (FAGMGGJEEDO.JMALINFNAMM != 0)
					{
						JMALINFNAMM = FAGMGGJEEDO.JMALINFNAMM;
					}
					NHLAPIJOLNK.Add(FAGMGGJEEDO.NHLAPIJOLNK);
					if (FAGMGGJEEDO.OBLPBDEBDOB != 0L)
					{
						OBLPBDEBDOB = FAGMGGJEEDO.OBLPBDEBDOB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IIJLCPCLNAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!HBHJAJLEION.Equals(FAGMGGJEEDO.HBHJAJLEION))
				{
					return false;
				}
				if (OKPIFHHGFAN != FAGMGGJEEDO.OKPIFHHGFAN)
				{
					return false;
				}
				if (JECALPKCGAH != FAGMGGJEEDO.JECALPKCGAH)
				{
					return false;
				}
				if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
				{
					return false;
				}
				if (DNGKFEIIPPF != FAGMGGJEEDO.DNGKFEIIPPF)
				{
					return false;
				}
				if (HGOLLIJAOMA != FAGMGGJEEDO.HGOLLIJAOMA)
				{
					return false;
				}
				if (JMALINFNAMM != FAGMGGJEEDO.JMALINFNAMM)
				{
					return false;
				}
				if (!FJOAHEBJHCJ.Equals(FAGMGGJEEDO.FJOAHEBJHCJ))
				{
					return false;
				}
				if (OBLPBDEBDOB != FAGMGGJEEDO.OBLPBDEBDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				ENHAAJJLNOA.WriteTo(ref PIDKCNDGKEF, CIBONJMDDIE);
				if (OKPIFHHGFAN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(OKPIFHHGFAN);
				}
				if (JECALPKCGAH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(JECALPKCGAH);
				}
				if (BMPKMJAHGJB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BMPKMJAHGJB);
				}
				if (DNGKFEIIPPF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(DNGKFEIIPPF);
				}
				if (HGOLLIJAOMA)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteBool(HGOLLIJAOMA);
				}
				if (JMALINFNAMM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(JMALINFNAMM);
				}
				NHLAPIJOLNK.WriteTo(ref PIDKCNDGKEF, NOIFMHBNOOK);
				if (OBLPBDEBDOB != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteInt64(OBLPBDEBDOB);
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
					case 10u:
						ENHAAJJLNOA.AddEntriesFrom(ref NJLELAOLJLP, CIBONJMDDIE);
						break;
					case 16u:
						OKPIFHHGFAN = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						JECALPKCGAH = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						BMPKMJAHGJB = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						DNGKFEIIPPF = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						HGOLLIJAOMA = NJLELAOLJLP.ReadBool();
						break;
					case 56u:
						JMALINFNAMM = NJLELAOLJLP.ReadUInt32();
						break;
					case 66u:
						NHLAPIJOLNK.AddEntriesFrom(ref NJLELAOLJLP, NOIFMHBNOOK);
						break;
					case 72u:
						OBLPBDEBDOB = NJLELAOLJLP.ReadInt64();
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIJLCPCLNAP(IIJLCPCLNAP FAGMGGJEEDO)
				: this()
			{
				ENHAAJJLNOA = FAGMGGJEEDO.ENHAAJJLNOA.Clone();
				DBEBALPKLMK = FAGMGGJEEDO.DBEBALPKLMK;
				ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH;
				JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
				CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
				DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN;
				JOCNMJGAJCI = FAGMGGJEEDO.JOCNMJGAJCI;
				NHLAPIJOLNK = FAGMGGJEEDO.NHLAPIJOLNK.Clone();
				MAEAGGIBHEA = FAGMGGJEEDO.MAEAGGIBHEA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIJLCPCLNAP()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIJLCPCLNAP Clone()
			{
				return new IIJLCPCLNAP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IIJLCPCLNAP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += ENHAAJJLNOA.CalculateSize(CIBONJMDDIE);
				if (OKPIFHHGFAN != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(OKPIFHHGFAN);
				}
				if (JECALPKCGAH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JECALPKCGAH);
				}
				if (BMPKMJAHGJB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMPKMJAHGJB);
				}
				if (DNGKFEIIPPF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DNGKFEIIPPF);
				}
				if (HGOLLIJAOMA)
				{
					num += 2;
				}
				if (JMALINFNAMM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMALINFNAMM);
				}
				num += NHLAPIJOLNK.CalculateSize(NOIFMHBNOOK);
				if (OBLPBDEBDOB != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(OBLPBDEBDOB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<HFDAOKCOLPA> MMNJJHHIGGP = new MessageParser<HFDAOKCOLPA>(() => new HFDAOKCOLPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OJPCFGLGAHF = 2;

	private static readonly MapField<uint, bool>.Codec ECBFNFJIJCC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> PIBJAFIFJJF = new MapField<uint, bool>();

	public const int IIKHAAMNLJN = 3;

	private static readonly MapField<uint, bool>.Codec ENKGCOMBAKL = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> JDJJNEGIIIP = new MapField<uint, bool>();

	public const int EDNCIHCHHBG = 4;

	private static readonly MapField<uint, bool>.Codec NNCJDIPINOC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> NFOAPGCIBIM = new MapField<uint, bool>();

	public const int DLEFMELBALN = 5;

	private EOBOADDIBEA.IIJLCPCLNAP EHHIKHBBNBB;

	public const int ELHEECPCBBF = 6;

	private static readonly MapField<uint, bool>.Codec IOJONMGDKEK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 50u);

	private readonly MapField<uint, bool> KLLEHDLEHBM = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFDAOKCOLPA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(9);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> PHGGHHENEMC => PIBJAFIFJJF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> GIJJFPMKCBC => JDJJNEGIIIP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> BNGGDOALINE => NFOAPGCIBIM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOBOADDIBEA.IIJLCPCLNAP NALLJEEJOCE
	{
		get
		{
			return EHHIKHBBNBB;
		}
		set
		{
			EHHIKHBBNBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> FLJELPOEGEG => KLLEHDLEHBM;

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
			case 18u:
				PIBJAFIFJJF.AddEntriesFrom(ref NJLELAOLJLP, ECBFNFJIJCC);
				break;
			case 26u:
				JDJJNEGIIIP.AddEntriesFrom(ref NJLELAOLJLP, ENKGCOMBAKL);
				break;
			case 34u:
				NFOAPGCIBIM.AddEntriesFrom(ref NJLELAOLJLP, NNCJDIPINOC);
				break;
			case 42u:
				if (EHHIKHBBNBB == null)
				{
					NALLJEEJOCE = new EOBOADDIBEA.IIJLCPCLNAP();
				}
				NJLELAOLJLP.ReadMessage(NALLJEEJOCE);
				break;
			case 50u:
				KLLEHDLEHBM.AddEntriesFrom(ref NJLELAOLJLP, IOJONMGDKEK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFDAOKCOLPA()
	{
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
		num += PIBJAFIFJJF.CalculateSize(ECBFNFJIJCC);
		num += JDJJNEGIIIP.CalculateSize(ENKGCOMBAKL);
		num += NFOAPGCIBIM.CalculateSize(NNCJDIPINOC);
		if (EHHIKHBBNBB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NALLJEEJOCE);
		}
		num += KLLEHDLEHBM.CalculateSize(IOJONMGDKEK);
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
		num ^= PHGGHHENEMC.GetHashCode();
		num ^= GIJJFPMKCBC.GetHashCode();
		num ^= BNGGDOALINE.GetHashCode();
		if (EHHIKHBBNBB != null)
		{
			num ^= NALLJEEJOCE.GetHashCode();
		}
		num ^= FLJELPOEGEG.GetHashCode();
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
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PIBJAFIFJJF.WriteTo(ref PIDKCNDGKEF, ECBFNFJIJCC);
		JDJJNEGIIIP.WriteTo(ref PIDKCNDGKEF, ENKGCOMBAKL);
		NFOAPGCIBIM.WriteTo(ref PIDKCNDGKEF, NNCJDIPINOC);
		if (EHHIKHBBNBB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NALLJEEJOCE);
		}
		KLLEHDLEHBM.WriteTo(ref PIDKCNDGKEF, IOJONMGDKEK);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HFDAOKCOLPA FAGMGGJEEDO)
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
		if (!PHGGHHENEMC.Equals(FAGMGGJEEDO.PHGGHHENEMC))
		{
			return false;
		}
		if (!GIJJFPMKCBC.Equals(FAGMGGJEEDO.GIJJFPMKCBC))
		{
			return false;
		}
		if (!BNGGDOALINE.Equals(FAGMGGJEEDO.BNGGDOALINE))
		{
			return false;
		}
		if (!object.Equals(NALLJEEJOCE, FAGMGGJEEDO.NALLJEEJOCE))
		{
			return false;
		}
		if (!FLJELPOEGEG.Equals(FAGMGGJEEDO.FLJELPOEGEG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HFDAOKCOLPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		PIBJAFIFJJF.Add(FAGMGGJEEDO.PIBJAFIFJJF);
		JDJJNEGIIIP.Add(FAGMGGJEEDO.JDJJNEGIIIP);
		NFOAPGCIBIM.Add(FAGMGGJEEDO.NFOAPGCIBIM);
		if (FAGMGGJEEDO.EHHIKHBBNBB != null)
		{
			if (EHHIKHBBNBB == null)
			{
				NALLJEEJOCE = new EOBOADDIBEA.IIJLCPCLNAP();
			}
			NALLJEEJOCE.MergeFrom(FAGMGGJEEDO.NALLJEEJOCE);
		}
		KLLEHDLEHBM.Add(FAGMGGJEEDO.KLLEHDLEHBM);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFDAOKCOLPA Clone()
	{
		return new HFDAOKCOLPA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFDAOKCOLPA(HFDAOKCOLPA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PIBJAFIFJJF = FAGMGGJEEDO.PIBJAFIFJJF.Clone();
		JDJJNEGIIIP = FAGMGGJEEDO.JDJJNEGIIIP.Clone();
		NFOAPGCIBIM = FAGMGGJEEDO.NFOAPGCIBIM.Clone();
		EHHIKHBBNBB = ((FAGMGGJEEDO.EHHIKHBBNBB != null) ? FAGMGGJEEDO.EHHIKHBBNBB.Clone() : null);
		KLLEHDLEHBM = FAGMGGJEEDO.KLLEHDLEHBM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as HFDAOKCOLPA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
