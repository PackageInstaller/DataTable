using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OMOMHONAKNK : IMessage<OMOMHONAKNK>, IMessage, IEquatable<OMOMHONAKNK>, IDeepCloneable<OMOMHONAKNK>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class HNDPPLHPJMJ
	{
		public sealed class DMKCLBMNADB : IMessage<DMKCLBMNADB>, IMessage, IEquatable<DMKCLBMNADB>, IDeepCloneable<DMKCLBMNADB>, IBufferMessage
		{
			private static readonly MessageParser<DMKCLBMNADB> MMNJJHHIGGP = new MessageParser<DMKCLBMNADB>(() => new DMKCLBMNADB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int LKLGFFBMGNN = 2;

			private static readonly FieldCodec<uint> FHEILIHGHIP = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> BLBHJKJBAKM = new RepeatedField<uint>();

			public const int CMGABGCFEAK = 4;

			private uint HDPAEJAFLKM;

			public const int ABCLHHADCNE = 6;

			private static readonly MapField<uint, uint>.Codec OADIAACIHDP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

			private readonly MapField<uint, uint> JIAFAOLABGD = new MapField<uint, uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DMKCLBMNADB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => OMOMHONAKNK.AJBGJDMNCDO.NestedTypes.get_Item(0);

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> AMOOGBFOCCJ => BLBHJKJBAKM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BGJBFPMDLLO
			{
				get
				{
					return HDPAEJAFLKM;
				}
				set
				{
					HDPAEJAFLKM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> EKBJJJFAGDB => JIAFAOLABGD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				BLBHJKJBAKM.WriteTo(ref PIDKCNDGKEF, FHEILIHGHIP);
				if (BGJBFPMDLLO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BGJBFPMDLLO);
				}
				JIAFAOLABGD.WriteTo(ref PIDKCNDGKEF, OADIAACIHDP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DMKCLBMNADB(DMKCLBMNADB FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM.Clone();
				HDPAEJAFLKM = FAGMGGJEEDO.HDPAEJAFLKM;
				JIAFAOLABGD = FAGMGGJEEDO.JIAFAOLABGD.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DMKCLBMNADB Clone()
			{
				return new DMKCLBMNADB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				num ^= BLBHJKJBAKM.GetHashCode();
				if (BGJBFPMDLLO != 0)
				{
					num ^= BGJBFPMDLLO.GetHashCode();
				}
				num ^= EKBJJJFAGDB.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
					case 18u:
						BLBHJKJBAKM.AddEntriesFrom(ref NJLELAOLJLP, FHEILIHGHIP);
						break;
					case 32u:
						BGJBFPMDLLO = NJLELAOLJLP.ReadUInt32();
						break;
					case 50u:
						JIAFAOLABGD.AddEntriesFrom(ref NJLELAOLJLP, OADIAACIHDP);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DMKCLBMNADB()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DMKCLBMNADB FAGMGGJEEDO)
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
				if (!BLBHJKJBAKM.Equals(FAGMGGJEEDO.BLBHJKJBAKM))
				{
					return false;
				}
				if (BGJBFPMDLLO != FAGMGGJEEDO.BGJBFPMDLLO)
				{
					return false;
				}
				if (!EKBJJJFAGDB.Equals(FAGMGGJEEDO.EKBJJJFAGDB))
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				num += BLBHJKJBAKM.CalculateSize(FHEILIHGHIP);
				if (BGJBFPMDLLO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BGJBFPMDLLO);
				}
				num += JIAFAOLABGD.CalculateSize(OADIAACIHDP);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DMKCLBMNADB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DMKCLBMNADB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					BLBHJKJBAKM.Add(FAGMGGJEEDO.BLBHJKJBAKM);
					if (FAGMGGJEEDO.BGJBFPMDLLO != 0)
					{
						BGJBFPMDLLO = FAGMGGJEEDO.BGJBFPMDLLO;
					}
					JIAFAOLABGD.Add(FAGMGGJEEDO.JIAFAOLABGD);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class HPPEOIPPKFM : IMessage<HPPEOIPPKFM>, IMessage, IEquatable<HPPEOIPPKFM>, IDeepCloneable<HPPEOIPPKFM>, IBufferMessage
		{
			private static readonly MessageParser<HPPEOIPPKFM> MMNJJHHIGGP = new MessageParser<HPPEOIPPKFM>(() => new HPPEOIPPKFM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int FBMELGGHDHA = 2;

			private uint FLFOEKPLICD;

			public const int JOOMPHEADEN = 3;

			private uint KLIJMCBEFHG;

			public const int JOLNGDMHPNB = 4;

			private static readonly MapField<uint, uint>.Codec INFKLIECCEK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

			private readonly MapField<uint, uint> HBDLGPGFIIF = new MapField<uint, uint>();

			public const int AMKEMJBHCPP = 5;

			private bool ECBHKJFBFII;

			public const int JPGEJGIKLJH = 6;

			private ulong OJHLAMKNLAB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HPPEOIPPKFM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OMOMHONAKNK.AJBGJDMNCDO.NestedTypes.get_Item(1);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GCICHIBJGAK
			{
				get
				{
					return KLIJMCBEFHG;
				}
				set
				{
					KLIJMCBEFHG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> LKBIHLPMBJG => HBDLGPGFIIF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool NJKCHEDCHIL
			{
				get
				{
					return ECBHKJFBFII;
				}
				set
				{
					ECBHKJFBFII = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong ABBPAMNLFBO
			{
				get
				{
					return OJHLAMKNLAB;
				}
				set
				{
					OJHLAMKNLAB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HPPEOIPPKFM(HPPEOIPPKFM FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				KLIJMCBEFHG = FAGMGGJEEDO.KLIJMCBEFHG;
				HBDLGPGFIIF = FAGMGGJEEDO.HBDLGPGFIIF.Clone();
				ECBHKJFBFII = FAGMGGJEEDO.ECBHKJFBFII;
				OJHLAMKNLAB = FAGMGGJEEDO.OJHLAMKNLAB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HPPEOIPPKFM FAGMGGJEEDO)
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
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				if (GCICHIBJGAK != FAGMGGJEEDO.GCICHIBJGAK)
				{
					return false;
				}
				if (!LKBIHLPMBJG.Equals(FAGMGGJEEDO.LKBIHLPMBJG))
				{
					return false;
				}
				if (NJKCHEDCHIL != FAGMGGJEEDO.NJKCHEDCHIL)
				{
					return false;
				}
				if (ABBPAMNLFBO != FAGMGGJEEDO.ABBPAMNLFBO)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HPPEOIPPKFM()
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HPPEOIPPKFM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HPPEOIPPKFM Clone()
			{
				return new HPPEOIPPKFM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HPPEOIPPKFM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
					if (FAGMGGJEEDO.GCICHIBJGAK != 0)
					{
						GCICHIBJGAK = FAGMGGJEEDO.GCICHIBJGAK;
					}
					HBDLGPGFIIF.Add(FAGMGGJEEDO.HBDLGPGFIIF);
					if (FAGMGGJEEDO.NJKCHEDCHIL)
					{
						NJKCHEDCHIL = FAGMGGJEEDO.NJKCHEDCHIL;
					}
					if (FAGMGGJEEDO.ABBPAMNLFBO != 0L)
					{
						ABBPAMNLFBO = FAGMGGJEEDO.ABBPAMNLFBO;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
				}
				if (GCICHIBJGAK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GCICHIBJGAK);
				}
				HBDLGPGFIIF.WriteTo(ref PIDKCNDGKEF, INFKLIECCEK);
				if (NJKCHEDCHIL)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteBool(NJKCHEDCHIL);
				}
				if (ABBPAMNLFBO != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt64(ABBPAMNLFBO);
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
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						GCICHIBJGAK = NJLELAOLJLP.ReadUInt32();
						break;
					case 34u:
						HBDLGPGFIIF.AddEntriesFrom(ref NJLELAOLJLP, INFKLIECCEK);
						break;
					case 40u:
						NJKCHEDCHIL = NJLELAOLJLP.ReadBool();
						break;
					case 48u:
						ABBPAMNLFBO = NJLELAOLJLP.ReadUInt64();
						break;
					}
				}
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
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
				if (GCICHIBJGAK != 0)
				{
					num ^= GCICHIBJGAK.GetHashCode();
				}
				num ^= LKBIHLPMBJG.GetHashCode();
				if (NJKCHEDCHIL)
				{
					num ^= NJKCHEDCHIL.GetHashCode();
				}
				if (ABBPAMNLFBO != 0L)
				{
					num ^= ABBPAMNLFBO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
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
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
				}
				if (GCICHIBJGAK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GCICHIBJGAK);
				}
				num += HBDLGPGFIIF.CalculateSize(INFKLIECCEK);
				if (NJKCHEDCHIL)
				{
					num += 2;
				}
				if (ABBPAMNLFBO != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(ABBPAMNLFBO);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class FJNHEGFLCPO : IMessage<FJNHEGFLCPO>, IMessage, IEquatable<FJNHEGFLCPO>, IDeepCloneable<FJNHEGFLCPO>, IBufferMessage
		{
			private static readonly MessageParser<FJNHEGFLCPO> MMNJJHHIGGP = new MessageParser<FJNHEGFLCPO>(() => new FJNHEGFLCPO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OBGIGJFKJFK = 1;

			private static readonly MapField<uint, uint>.Codec NKJNLFOKKFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> MNEEJJCPHGG = new MapField<uint, uint>();

			public const int ONBDJFDFIAF = 2;

			private static readonly MapField<uint, uint>.Codec DBIGGPIDNNH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> IMJLFDCHMHM = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FJNHEGFLCPO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OMOMHONAKNK.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> GIMLNLPPEGE => MNEEJJCPHGG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> AELFOGLJFOM => IMJLFDCHMHM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += MNEEJJCPHGG.CalculateSize(NKJNLFOKKFM);
				num += IMJLFDCHMHM.CalculateSize(DBIGGPIDNNH);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				MNEEJJCPHGG.WriteTo(ref PIDKCNDGKEF, NKJNLFOKKFM);
				IMJLFDCHMHM.WriteTo(ref PIDKCNDGKEF, DBIGGPIDNNH);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FJNHEGFLCPO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MNEEJJCPHGG.Add(FAGMGGJEEDO.MNEEJJCPHGG);
					IMJLFDCHMHM.Add(FAGMGGJEEDO.IMJLFDCHMHM);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FJNHEGFLCPO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!GIMLNLPPEGE.Equals(FAGMGGJEEDO.GIMLNLPPEGE))
				{
					return false;
				}
				if (!AELFOGLJFOM.Equals(FAGMGGJEEDO.AELFOGLJFOM))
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
				num ^= GIMLNLPPEGE.GetHashCode();
				num ^= AELFOGLJFOM.GetHashCode();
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
						MNEEJJCPHGG.AddEntriesFrom(ref NJLELAOLJLP, NKJNLFOKKFM);
						break;
					case 18u:
						IMJLFDCHMHM.AddEntriesFrom(ref NJLELAOLJLP, DBIGGPIDNNH);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FJNHEGFLCPO(FJNHEGFLCPO FAGMGGJEEDO)
				: this()
			{
				MNEEJJCPHGG = FAGMGGJEEDO.MNEEJJCPHGG.Clone();
				IMJLFDCHMHM = FAGMGGJEEDO.IMJLFDCHMHM.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FJNHEGFLCPO Clone()
			{
				return new FJNHEGFLCPO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FJNHEGFLCPO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FJNHEGFLCPO);
			}
		}
	}

	private static readonly MessageParser<OMOMHONAKNK> MMNJJHHIGGP = new MessageParser<OMOMHONAKNK>(() => new OMOMHONAKNK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGGGNINABEN = 1;

	private static readonly MapField<uint, HNDPPLHPJMJ.DMKCLBMNADB>.Codec ENHAIIPEJDC = new MapField<uint, HNDPPLHPJMJ.DMKCLBMNADB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNDPPLHPJMJ.DMKCLBMNADB.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HNDPPLHPJMJ.DMKCLBMNADB> JNAJJFDMPFA = new MapField<uint, HNDPPLHPJMJ.DMKCLBMNADB>();

	public const int LLLJPIKJAPN = 2;

	private static readonly MapField<uint, HNDPPLHPJMJ.HPPEOIPPKFM>.Codec IFEHCLBJFOL = new MapField<uint, HNDPPLHPJMJ.HPPEOIPPKFM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNDPPLHPJMJ.HPPEOIPPKFM.IDHIIDONIOL), 18u);

	private readonly MapField<uint, HNDPPLHPJMJ.HPPEOIPPKFM> PGNJGJFNECM = new MapField<uint, HNDPPLHPJMJ.HPPEOIPPKFM>();

	public const int HNIJBLMHPGM = 3;

	private static readonly MapField<uint, uint>.Codec FODLAIBKKLK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> IBLEBKNBANF = new MapField<uint, uint>();

	public const int MMIOOCALNIF = 4;

	private LHLOIAGEOLL ALFEOMJDEJL;

	public const int DCNKPNMMNFE = 5;

	private uint HJNAFFBFFLN;

	public const int DACPKBFJEJK = 6;

	private static readonly MapField<uint, HNDPPLHPJMJ.FJNHEGFLCPO>.Codec BKPCANOFNGM = new MapField<uint, HNDPPLHPJMJ.FJNHEGFLCPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HNDPPLHPJMJ.FJNHEGFLCPO.IDHIIDONIOL), 50u);

	private readonly MapField<uint, HNDPPLHPJMJ.FJNHEGFLCPO> BFPKBMJMIMO = new MapField<uint, HNDPPLHPJMJ.FJNHEGFLCPO>();

	public const int GFPGPFCIOEK = 7;

	private static readonly FieldCodec<uint> ICCPOOKAFAG = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> HOLEHCIFLAA = new RepeatedField<uint>();

	public const int IHNPEMKCFGB = 8;

	private uint MHJPNMIHNBC;

	public const int LMHBODJCIPI = 9;

	private static readonly FieldCodec<uint> PFCCGDABHAC = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> EAMCDHCCBDA = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OMOMHONAKNK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HNDPPLHPJMJ.DMKCLBMNADB> INIMKBCKKIK => JNAJJFDMPFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HNDPPLHPJMJ.HPPEOIPPKFM> NAFMLNDGLNP => PGNJGJFNECM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HACBDIIADKA => IBLEBKNBANF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHLOIAGEOLL LJDLEPMJMDL
	{
		get
		{
			return ALFEOMJDEJL;
		}
		set
		{
			ALFEOMJDEJL = value;
		}
	}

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
	public MapField<uint, HNDPPLHPJMJ.FJNHEGFLCPO> JOFKANPGNHN => BFPKBMJMIMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CGGLKOOFIGN => HOLEHCIFLAA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JLCOGMEHEME
	{
		get
		{
			return MHJPNMIHNBC;
		}
		set
		{
			MHJPNMIHNBC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LMLFIDJNDKM => EAMCDHCCBDA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= INIMKBCKKIK.GetHashCode();
		num ^= NAFMLNDGLNP.GetHashCode();
		num ^= HACBDIIADKA.GetHashCode();
		if (ALFEOMJDEJL != null)
		{
			num ^= LJDLEPMJMDL.GetHashCode();
		}
		if (PNHBNHHPGEF != 0)
		{
			num ^= PNHBNHHPGEF.GetHashCode();
		}
		num ^= JOFKANPGNHN.GetHashCode();
		num ^= HOLEHCIFLAA.GetHashCode();
		if (JLCOGMEHEME != 0)
		{
			num ^= JLCOGMEHEME.GetHashCode();
		}
		num ^= EAMCDHCCBDA.GetHashCode();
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
				JNAJJFDMPFA.AddEntriesFrom(ref NJLELAOLJLP, ENHAIIPEJDC);
				break;
			case 18u:
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
				break;
			case 26u:
				IBLEBKNBANF.AddEntriesFrom(ref NJLELAOLJLP, FODLAIBKKLK);
				break;
			case 34u:
				if (ALFEOMJDEJL == null)
				{
					LJDLEPMJMDL = new LHLOIAGEOLL();
				}
				NJLELAOLJLP.ReadMessage(LJDLEPMJMDL);
				break;
			case 40u:
				PNHBNHHPGEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				BFPKBMJMIMO.AddEntriesFrom(ref NJLELAOLJLP, BKPCANOFNGM);
				break;
			case 56u:
			case 58u:
				HOLEHCIFLAA.AddEntriesFrom(ref NJLELAOLJLP, ICCPOOKAFAG);
				break;
			case 64u:
				JLCOGMEHEME = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				EAMCDHCCBDA.AddEntriesFrom(ref NJLELAOLJLP, PFCCGDABHAC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMOMHONAKNK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OMOMHONAKNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		JNAJJFDMPFA.Add(FAGMGGJEEDO.JNAJJFDMPFA);
		PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
		IBLEBKNBANF.Add(FAGMGGJEEDO.IBLEBKNBANF);
		if (FAGMGGJEEDO.ALFEOMJDEJL != null)
		{
			if (ALFEOMJDEJL == null)
			{
				LJDLEPMJMDL = new LHLOIAGEOLL();
			}
			LJDLEPMJMDL.MergeFrom(FAGMGGJEEDO.LJDLEPMJMDL);
		}
		if (FAGMGGJEEDO.PNHBNHHPGEF != 0)
		{
			PNHBNHHPGEF = FAGMGGJEEDO.PNHBNHHPGEF;
		}
		BFPKBMJMIMO.Add(FAGMGGJEEDO.BFPKBMJMIMO);
		HOLEHCIFLAA.Add(FAGMGGJEEDO.HOLEHCIFLAA);
		if (FAGMGGJEEDO.JLCOGMEHEME != 0)
		{
			JLCOGMEHEME = FAGMGGJEEDO.JLCOGMEHEME;
		}
		EAMCDHCCBDA.Add(FAGMGGJEEDO.EAMCDHCCBDA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMOMHONAKNK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMOMHONAKNK Clone()
	{
		return new OMOMHONAKNK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JNAJJFDMPFA.WriteTo(ref PIDKCNDGKEF, ENHAIIPEJDC);
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
		IBLEBKNBANF.WriteTo(ref PIDKCNDGKEF, FODLAIBKKLK);
		if (ALFEOMJDEJL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LJDLEPMJMDL);
		}
		if (PNHBNHHPGEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PNHBNHHPGEF);
		}
		BFPKBMJMIMO.WriteTo(ref PIDKCNDGKEF, BKPCANOFNGM);
		HOLEHCIFLAA.WriteTo(ref PIDKCNDGKEF, ICCPOOKAFAG);
		if (JLCOGMEHEME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JLCOGMEHEME);
		}
		EAMCDHCCBDA.WriteTo(ref PIDKCNDGKEF, PFCCGDABHAC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMOMHONAKNK(OMOMHONAKNK FAGMGGJEEDO)
		: this()
	{
		JNAJJFDMPFA = FAGMGGJEEDO.JNAJJFDMPFA.Clone();
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		IBLEBKNBANF = FAGMGGJEEDO.IBLEBKNBANF.Clone();
		ALFEOMJDEJL = ((FAGMGGJEEDO.ALFEOMJDEJL != null) ? FAGMGGJEEDO.ALFEOMJDEJL.Clone() : null);
		HJNAFFBFFLN = FAGMGGJEEDO.HJNAFFBFFLN;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO.Clone();
		HOLEHCIFLAA = FAGMGGJEEDO.HOLEHCIFLAA.Clone();
		MHJPNMIHNBC = FAGMGGJEEDO.MHJPNMIHNBC;
		EAMCDHCCBDA = FAGMGGJEEDO.EAMCDHCCBDA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OMOMHONAKNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!INIMKBCKKIK.Equals(FAGMGGJEEDO.INIMKBCKKIK))
		{
			return false;
		}
		if (!NAFMLNDGLNP.Equals(FAGMGGJEEDO.NAFMLNDGLNP))
		{
			return false;
		}
		if (!HACBDIIADKA.Equals(FAGMGGJEEDO.HACBDIIADKA))
		{
			return false;
		}
		if (!object.Equals(LJDLEPMJMDL, FAGMGGJEEDO.LJDLEPMJMDL))
		{
			return false;
		}
		if (PNHBNHHPGEF != FAGMGGJEEDO.PNHBNHHPGEF)
		{
			return false;
		}
		if (!JOFKANPGNHN.Equals(FAGMGGJEEDO.JOFKANPGNHN))
		{
			return false;
		}
		if (!HOLEHCIFLAA.Equals(FAGMGGJEEDO.HOLEHCIFLAA))
		{
			return false;
		}
		if (JLCOGMEHEME != FAGMGGJEEDO.JLCOGMEHEME)
		{
			return false;
		}
		if (!EAMCDHCCBDA.Equals(FAGMGGJEEDO.EAMCDHCCBDA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JNAJJFDMPFA.CalculateSize(ENHAIIPEJDC);
		num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
		num += IBLEBKNBANF.CalculateSize(FODLAIBKKLK);
		if (ALFEOMJDEJL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LJDLEPMJMDL);
		}
		if (PNHBNHHPGEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNHBNHHPGEF);
		}
		num += BFPKBMJMIMO.CalculateSize(BKPCANOFNGM);
		num += HOLEHCIFLAA.CalculateSize(ICCPOOKAFAG);
		if (JLCOGMEHEME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLCOGMEHEME);
		}
		num += EAMCDHCCBDA.CalculateSize(PFCCGDABHAC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
