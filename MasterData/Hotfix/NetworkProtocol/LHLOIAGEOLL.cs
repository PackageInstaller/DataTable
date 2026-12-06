using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHLOIAGEOLL : IMessage<LHLOIAGEOLL>, IMessage, IEquatable<LHLOIAGEOLL>, IDeepCloneable<LHLOIAGEOLL>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class PIENEKOAFEK
	{
		public sealed class FNBNLPCFHLB : IMessage<FNBNLPCFHLB>, IMessage, IEquatable<FNBNLPCFHLB>, IDeepCloneable<FNBNLPCFHLB>, IBufferMessage
		{
			private static readonly MessageParser<FNBNLPCFHLB> MMNJJHHIGGP = new MessageParser<FNBNLPCFHLB>(() => new FNBNLPCFHLB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int CMGABGCFEAK = 4;

			private uint HDPAEJAFLKM;

			public const int LNPPLLICBDM = 5;

			private static readonly MapField<uint, uint>.Codec EDHFNGCJOCK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

			private readonly MapField<uint, uint> CNJLHJBPDIK = new MapField<uint, uint>();

			public const int ABCLHHADCNE = 6;

			private static readonly MapField<uint, uint>.Codec OADIAACIHDP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

			private readonly MapField<uint, uint> JIAFAOLABGD = new MapField<uint, uint>();

			public const int LKLGFFBMGNN = 7;

			private static readonly FieldCodec<uint> FHEILIHGHIP = FieldCodec.ForUInt32(58u);

			private readonly RepeatedField<uint> BLBHJKJBAKM = new RepeatedField<uint>();

			public const int GDKHBOOJABM = 8;

			private uint AGOIOPCCHFG;

			public const int ONAFLBKFEPC = 9;

			private uint NBMBLNENJAH;

			public const int MKOHNPNMLCD = 10;

			private uint OMHGFLDFIKO;

			public const int GABFNDNFIBH = 11;

			private uint OECKJNIKCBA;

			public const int GGKFBHKANLA = 12;

			private uint ANIGEPFCIAD;

			public const int EOEJBKCJHDN = 13;

			private uint GOEDPBMGIJF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FNBNLPCFHLB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LHLOIAGEOLL.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
			public MapField<uint, uint> FMAHAJBOPCJ => CNJLHJBPDIK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> EKBJJJFAGDB => JIAFAOLABGD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> AMOOGBFOCCJ => BLBHJKJBAKM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FNLEFMLEHNK
			{
				get
				{
					return AGOIOPCCHFG;
				}
				set
				{
					AGOIOPCCHFG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JMAJMPCCIBF
			{
				get
				{
					return NBMBLNENJAH;
				}
				set
				{
					NBMBLNENJAH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOKAMOJCKGP
			{
				get
				{
					return OMHGFLDFIKO;
				}
				set
				{
					OMHGFLDFIKO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OOACFAMDEKA
			{
				get
				{
					return OECKJNIKCBA;
				}
				set
				{
					OECKJNIKCBA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public uint LBDGHMGBFPJ
			{
				get
				{
					return GOEDPBMGIJF;
				}
				set
				{
					GOEDPBMGIJF = value;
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (BGJBFPMDLLO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BGJBFPMDLLO);
				}
				num += CNJLHJBPDIK.CalculateSize(EDHFNGCJOCK);
				num += JIAFAOLABGD.CalculateSize(OADIAACIHDP);
				num += BLBHJKJBAKM.CalculateSize(FHEILIHGHIP);
				if (FNLEFMLEHNK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
				}
				if (JMAJMPCCIBF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMAJMPCCIBF);
				}
				if (BOKAMOJCKGP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOKAMOJCKGP);
				}
				if (OOACFAMDEKA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OOACFAMDEKA);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (LBDGHMGBFPJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LBDGHMGBFPJ);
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
				if (BGJBFPMDLLO != 0)
				{
					num ^= BGJBFPMDLLO.GetHashCode();
				}
				num ^= FMAHAJBOPCJ.GetHashCode();
				num ^= EKBJJJFAGDB.GetHashCode();
				num ^= BLBHJKJBAKM.GetHashCode();
				if (FNLEFMLEHNK != 0)
				{
					num ^= FNLEFMLEHNK.GetHashCode();
				}
				if (JMAJMPCCIBF != 0)
				{
					num ^= JMAJMPCCIBF.GetHashCode();
				}
				if (BOKAMOJCKGP != 0)
				{
					num ^= BOKAMOJCKGP.GetHashCode();
				}
				if (OOACFAMDEKA != 0)
				{
					num ^= OOACFAMDEKA.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (LBDGHMGBFPJ != 0)
				{
					num ^= LBDGHMGBFPJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FNBNLPCFHLB()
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
			public void MergeFrom(FNBNLPCFHLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.BGJBFPMDLLO != 0)
					{
						BGJBFPMDLLO = FAGMGGJEEDO.BGJBFPMDLLO;
					}
					CNJLHJBPDIK.Add(FAGMGGJEEDO.CNJLHJBPDIK);
					JIAFAOLABGD.Add(FAGMGGJEEDO.JIAFAOLABGD);
					BLBHJKJBAKM.Add(FAGMGGJEEDO.BLBHJKJBAKM);
					if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
					{
						FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
					}
					if (FAGMGGJEEDO.JMAJMPCCIBF != 0)
					{
						JMAJMPCCIBF = FAGMGGJEEDO.JMAJMPCCIBF;
					}
					if (FAGMGGJEEDO.BOKAMOJCKGP != 0)
					{
						BOKAMOJCKGP = FAGMGGJEEDO.BOKAMOJCKGP;
					}
					if (FAGMGGJEEDO.OOACFAMDEKA != 0)
					{
						OOACFAMDEKA = FAGMGGJEEDO.OOACFAMDEKA;
					}
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
					}
					if (FAGMGGJEEDO.LBDGHMGBFPJ != 0)
					{
						LBDGHMGBFPJ = FAGMGGJEEDO.LBDGHMGBFPJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FNBNLPCFHLB FAGMGGJEEDO)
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
				if (BGJBFPMDLLO != FAGMGGJEEDO.BGJBFPMDLLO)
				{
					return false;
				}
				if (!FMAHAJBOPCJ.Equals(FAGMGGJEEDO.FMAHAJBOPCJ))
				{
					return false;
				}
				if (!EKBJJJFAGDB.Equals(FAGMGGJEEDO.EKBJJJFAGDB))
				{
					return false;
				}
				if (!BLBHJKJBAKM.Equals(FAGMGGJEEDO.BLBHJKJBAKM))
				{
					return false;
				}
				if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
				{
					return false;
				}
				if (JMAJMPCCIBF != FAGMGGJEEDO.JMAJMPCCIBF)
				{
					return false;
				}
				if (BOKAMOJCKGP != FAGMGGJEEDO.BOKAMOJCKGP)
				{
					return false;
				}
				if (OOACFAMDEKA != FAGMGGJEEDO.OOACFAMDEKA)
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (LBDGHMGBFPJ != FAGMGGJEEDO.LBDGHMGBFPJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FNBNLPCFHLB);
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
					case 32u:
						BGJBFPMDLLO = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						CNJLHJBPDIK.AddEntriesFrom(ref NJLELAOLJLP, EDHFNGCJOCK);
						break;
					case 50u:
						JIAFAOLABGD.AddEntriesFrom(ref NJLELAOLJLP, OADIAACIHDP);
						break;
					case 56u:
					case 58u:
						BLBHJKJBAKM.AddEntriesFrom(ref NJLELAOLJLP, FHEILIHGHIP);
						break;
					case 64u:
						FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
						break;
					case 72u:
						JMAJMPCCIBF = NJLELAOLJLP.ReadUInt32();
						break;
					case 80u:
						BOKAMOJCKGP = NJLELAOLJLP.ReadUInt32();
						break;
					case 88u:
						OOACFAMDEKA = NJLELAOLJLP.ReadUInt32();
						break;
					case 96u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 104u:
						LBDGHMGBFPJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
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
				if (BGJBFPMDLLO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BGJBFPMDLLO);
				}
				CNJLHJBPDIK.WriteTo(ref PIDKCNDGKEF, EDHFNGCJOCK);
				JIAFAOLABGD.WriteTo(ref PIDKCNDGKEF, OADIAACIHDP);
				BLBHJKJBAKM.WriteTo(ref PIDKCNDGKEF, FHEILIHGHIP);
				if (FNLEFMLEHNK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
				}
				if (JMAJMPCCIBF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteUInt32(JMAJMPCCIBF);
				}
				if (BOKAMOJCKGP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteUInt32(BOKAMOJCKGP);
				}
				if (OOACFAMDEKA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(88);
					PIDKCNDGKEF.WriteUInt32(OOACFAMDEKA);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(96);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (LBDGHMGBFPJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(104);
					PIDKCNDGKEF.WriteUInt32(LBDGHMGBFPJ);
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
			public FNBNLPCFHLB(FNBNLPCFHLB FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				HDPAEJAFLKM = FAGMGGJEEDO.HDPAEJAFLKM;
				CNJLHJBPDIK = FAGMGGJEEDO.CNJLHJBPDIK.Clone();
				JIAFAOLABGD = FAGMGGJEEDO.JIAFAOLABGD.Clone();
				BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM.Clone();
				AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
				NBMBLNENJAH = FAGMGGJEEDO.NBMBLNENJAH;
				OMHGFLDFIKO = FAGMGGJEEDO.OMHGFLDFIKO;
				OECKJNIKCBA = FAGMGGJEEDO.OECKJNIKCBA;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				GOEDPBMGIJF = FAGMGGJEEDO.GOEDPBMGIJF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FNBNLPCFHLB Clone()
			{
				return new FNBNLPCFHLB(this);
			}
		}

		public sealed class MGKIHFDNIAI : IMessage<MGKIHFDNIAI>, IMessage, IEquatable<MGKIHFDNIAI>, IDeepCloneable<MGKIHFDNIAI>, IBufferMessage
		{
			private static readonly MessageParser<MGKIHFDNIAI> MMNJJHHIGGP = new MessageParser<MGKIHFDNIAI>(() => new MGKIHFDNIAI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MGOBGABJPAH = 1;

			private uint ECDFHGINCPC;

			public const int LGJGEALGIBK = 2;

			private uint JCGGNJMJEHE;

			public const int KCHOHIOIEMK = 3;

			private uint JNGMPMPOBIA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MGKIHFDNIAI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => LHLOIAGEOLL.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OOPCDMFNNIE
			{
				get
				{
					return JCGGNJMJEHE;
				}
				set
				{
					JCGGNJMJEHE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CPNDFIDKOMJ
			{
				get
				{
					return JNGMPMPOBIA;
				}
				set
				{
					JNGMPMPOBIA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MGKIHFDNIAI(MGKIHFDNIAI FAGMGGJEEDO)
				: this()
			{
				ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
				JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
				JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
					case 8u:
						LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (LDGIGHCJCIM != 0)
				{
					num ^= LDGIGHCJCIM.GetHashCode();
				}
				if (OOPCDMFNNIE != 0)
				{
					num ^= OOPCDMFNNIE.GetHashCode();
				}
				if (CPNDFIDKOMJ != 0)
				{
					num ^= CPNDFIDKOMJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MGKIHFDNIAI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MGKIHFDNIAI()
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
			public bool Equals(MGKIHFDNIAI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
				{
					return false;
				}
				if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
				{
					return false;
				}
				if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (LDGIGHCJCIM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
				}
				if (OOPCDMFNNIE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
				}
				if (CPNDFIDKOMJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MGKIHFDNIAI Clone()
			{
				return new MGKIHFDNIAI(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (LDGIGHCJCIM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
				}
				if (OOPCDMFNNIE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
				}
				if (CPNDFIDKOMJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MGKIHFDNIAI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
					{
						LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
					}
					if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
					{
						OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
					}
					if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
					{
						CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class DKFHMMAGIKM : IMessage<DKFHMMAGIKM>, IMessage, IEquatable<DKFHMMAGIKM>, IDeepCloneable<DKFHMMAGIKM>, IBufferMessage
		{
			private static readonly MessageParser<DKFHMMAGIKM> MMNJJHHIGGP = new MessageParser<DKFHMMAGIKM>(() => new DKFHMMAGIKM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int OCGHPKAEPFL = 2;

			private uint AADOIBGMNHK;

			public const int FBMELGGHDHA = 3;

			private uint FLFOEKPLICD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DKFHMMAGIKM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LHLOIAGEOLL.AJBGJDMNCDO.NestedTypes.get_Item(3);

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
			public uint DNKINNAGKKE
			{
				get
				{
					return AADOIBGMNHK;
				}
				set
				{
					AADOIBGMNHK = value;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (DNKINNAGKKE != 0)
				{
					num ^= DNKINNAGKKE.GetHashCode();
				}
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DKFHMMAGIKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.DNKINNAGKKE != 0)
					{
						DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
					}
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (DNKINNAGKKE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DNKINNAGKKE);
				}
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKFHMMAGIKM()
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
			public bool Equals(DKFHMMAGIKM FAGMGGJEEDO)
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
				if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (DNKINNAGKKE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DNKINNAGKKE);
				}
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DKFHMMAGIKM(DKFHMMAGIKM FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DKFHMMAGIKM);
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
						DNKINNAGKKE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DKFHMMAGIKM Clone()
			{
				return new DKFHMMAGIKM(this);
			}
		}
	}

	private static readonly MessageParser<LHLOIAGEOLL> MMNJJHHIGGP = new MessageParser<LHLOIAGEOLL>(() => new LHLOIAGEOLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int NKAICOFODJC = 3;

	private static readonly FieldCodec<uint> GFIGOEGEKGC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PKEKPMCBONB = new RepeatedField<uint>();

	public const int LFDMKHBDOGK = 4;

	private static readonly FieldCodec<uint> CFNLJIOINNF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AIKCKPBIHFL = new RepeatedField<uint>();

	public const int GGGGNINABEN = 5;

	private static readonly MapField<uint, PIENEKOAFEK.FNBNLPCFHLB>.Codec ENHAIIPEJDC = new MapField<uint, PIENEKOAFEK.FNBNLPCFHLB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PIENEKOAFEK.FNBNLPCFHLB.IDHIIDONIOL), 42u);

	private readonly MapField<uint, PIENEKOAFEK.FNBNLPCFHLB> JNAJJFDMPFA = new MapField<uint, PIENEKOAFEK.FNBNLPCFHLB>();

	public const int NOFOOCMELHL = 6;

	private PIENEKOAFEK.MGKIHFDNIAI GBGPLEHNEID;

	public const int BIPLOBKMJNH = 7;

	private uint CHILOPCFFCG;

	public const int FCABEGLAPDP = 8;

	private uint ONKBKJGLJBB;

	public const int POJEBDLCEAE = 9;

	private uint FMJPDFJCJFK;

	public const int JOLNGDMHPNB = 10;

	private static readonly MapField<uint, uint>.Codec INFKLIECCEK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 82u);

	private readonly MapField<uint, uint> HBDLGPGFIIF = new MapField<uint, uint>();

	public const int BNHPFJJAKHJ = 11;

	private long NNHACBABHDO;

	public const int KLFBLKFCJGJ = 12;

	private long POLININGJPP;

	public const int LGJGEALGIBK = 13;

	private uint JCGGNJMJEHE;

	public const int ECKODLGBBBL = 14;

	private uint HBINEANDIBA;

	public const int INAPIPGAAGM = 15;

	private uint GPIKEELHIFI;

	public const int JPGNMJFIMAJ = 16;

	private uint PHOMPFCLAOM;

	public const int CBDKANIEJJC = 17;

	private static readonly MapField<uint, uint>.Codec LIIINDMBGHI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 138u);

	private readonly MapField<uint, uint> LDJBBOBCAPM = new MapField<uint, uint>();

	public const int NANKIMFAPHJ = 18;

	private static readonly MapField<uint, uint>.Codec NCLBDCGGIDI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 146u);

	private readonly MapField<uint, uint> NGMDJILNOEC = new MapField<uint, uint>();

	public const int ELCDKFFEDLA = 19;

	private uint HIGCDMAPHKE;

	public const int NKFAFMFLEEP = 20;

	private static readonly MapField<uint, uint>.Codec EGPLJCGILJC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 162u);

	private readonly MapField<uint, uint> CKABFGPNHFF = new MapField<uint, uint>();

	public const int JPGEJGIKLJH = 21;

	private ulong OJHLAMKNLAB;

	public const int HGFJKGALHEN = 22;

	private static readonly FieldCodec<PIENEKOAFEK.DKFHMMAGIKM> DGDGHMPIHJC = FieldCodec.ForMessage(178u, PIENEKOAFEK.DKFHMMAGIKM.IDHIIDONIOL);

	private readonly RepeatedField<PIENEKOAFEK.DKFHMMAGIKM> PNIEGDFLHHF = new RepeatedField<PIENEKOAFEK.DKFHMMAGIKM>();

	public const int EAIEHKJHMBM = 23;

	private uint BCGLOGHIKBJ;

	public const int CKPAECGALBE = 24;

	private uint FOBLKFDAAAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LHLOIAGEOLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GEHOGGPABCP => PKEKPMCBONB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BJJKNIFBDJK => AIKCKPBIHFL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PIENEKOAFEK.FNBNLPCFHLB> INIMKBCKKIK => JNAJJFDMPFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIENEKOAFEK.MGKIHFDNIAI NEPGIDBICHN
	{
		get
		{
			return GBGPLEHNEID;
		}
		set
		{
			GBGPLEHNEID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KLGAGJHCPPE
	{
		get
		{
			return CHILOPCFFCG;
		}
		set
		{
			CHILOPCFFCG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NDKGMBABKHB
	{
		get
		{
			return ONKBKJGLJBB;
		}
		set
		{
			ONKBKJGLJBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DDJINOLCCNE
	{
		get
		{
			return FMJPDFJCJFK;
		}
		set
		{
			FMJPDFJCJFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> LKBIHLPMBJG => HBDLGPGFIIF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLBAJCHBLKB
	{
		get
		{
			return NNHACBABHDO;
		}
		set
		{
			NNHACBABHDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GGKGJKFBDGL
	{
		get
		{
			return POLININGJPP;
		}
		set
		{
			POLININGJPP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JFGFKAOJJNP
	{
		get
		{
			return HBINEANDIBA;
		}
		set
		{
			HBINEANDIBA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPIOPMOFAID
	{
		get
		{
			return GPIKEELHIFI;
		}
		set
		{
			GPIKEELHIFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PIEFDDBBIOK
	{
		get
		{
			return PHOMPFCLAOM;
		}
		set
		{
			PHOMPFCLAOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> MCACIJBFFEH => LDJBBOBCAPM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FNBAKCLHCIB => NGMDJILNOEC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JHKIEBMGDAE
	{
		get
		{
			return HIGCDMAPHKE;
		}
		set
		{
			HIGCDMAPHKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OLGAJHEJIHC => CKABFGPNHFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public RepeatedField<PIENEKOAFEK.DKFHMMAGIKM> GKCKMEJAGEH => PNIEGDFLHHF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EDPCIBOCAMK
	{
		get
		{
			return BCGLOGHIKBJ;
		}
		set
		{
			BCGLOGHIKBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OPBKBLCDMEO
	{
		get
		{
			return FOBLKFDAAAD;
		}
		set
		{
			FOBLKFDAAAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += PKEKPMCBONB.CalculateSize(GFIGOEGEKGC);
		num += AIKCKPBIHFL.CalculateSize(CFNLJIOINNF);
		num += JNAJJFDMPFA.CalculateSize(ENHAIIPEJDC);
		if (GBGPLEHNEID != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		if (KLGAGJHCPPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLGAGJHCPPE);
		}
		if (NDKGMBABKHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDKGMBABKHB);
		}
		if (DDJINOLCCNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDJINOLCCNE);
		}
		num += HBDLGPGFIIF.CalculateSize(INFKLIECCEK);
		if (OLBAJCHBLKB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLBAJCHBLKB);
		}
		if (GGKGJKFBDGL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGKGJKFBDGL);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (JFGFKAOJJNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFGFKAOJJNP);
		}
		if (JPIOPMOFAID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPIOPMOFAID);
		}
		if (PIEFDDBBIOK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PIEFDDBBIOK);
		}
		num += LDJBBOBCAPM.CalculateSize(LIIINDMBGHI);
		num += NGMDJILNOEC.CalculateSize(NCLBDCGGIDI);
		if (JHKIEBMGDAE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JHKIEBMGDAE);
		}
		num += CKABFGPNHFF.CalculateSize(EGPLJCGILJC);
		if (ABBPAMNLFBO != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(ABBPAMNLFBO);
		}
		num += PNIEGDFLHHF.CalculateSize(DGDGHMPIHJC);
		if (EDPCIBOCAMK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EDPCIBOCAMK);
		}
		if (OPBKBLCDMEO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OPBKBLCDMEO);
		}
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
	public bool Equals(LHLOIAGEOLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!PKEKPMCBONB.Equals(FAGMGGJEEDO.PKEKPMCBONB))
		{
			return false;
		}
		if (!AIKCKPBIHFL.Equals(FAGMGGJEEDO.AIKCKPBIHFL))
		{
			return false;
		}
		if (!INIMKBCKKIK.Equals(FAGMGGJEEDO.INIMKBCKKIK))
		{
			return false;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (KLGAGJHCPPE != FAGMGGJEEDO.KLGAGJHCPPE)
		{
			return false;
		}
		if (NDKGMBABKHB != FAGMGGJEEDO.NDKGMBABKHB)
		{
			return false;
		}
		if (DDJINOLCCNE != FAGMGGJEEDO.DDJINOLCCNE)
		{
			return false;
		}
		if (!LKBIHLPMBJG.Equals(FAGMGGJEEDO.LKBIHLPMBJG))
		{
			return false;
		}
		if (OLBAJCHBLKB != FAGMGGJEEDO.OLBAJCHBLKB)
		{
			return false;
		}
		if (GGKGJKFBDGL != FAGMGGJEEDO.GGKGJKFBDGL)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (JFGFKAOJJNP != FAGMGGJEEDO.JFGFKAOJJNP)
		{
			return false;
		}
		if (JPIOPMOFAID != FAGMGGJEEDO.JPIOPMOFAID)
		{
			return false;
		}
		if (PIEFDDBBIOK != FAGMGGJEEDO.PIEFDDBBIOK)
		{
			return false;
		}
		if (!MCACIJBFFEH.Equals(FAGMGGJEEDO.MCACIJBFFEH))
		{
			return false;
		}
		if (!FNBAKCLHCIB.Equals(FAGMGGJEEDO.FNBAKCLHCIB))
		{
			return false;
		}
		if (JHKIEBMGDAE != FAGMGGJEEDO.JHKIEBMGDAE)
		{
			return false;
		}
		if (!OLGAJHEJIHC.Equals(FAGMGGJEEDO.OLGAJHEJIHC))
		{
			return false;
		}
		if (ABBPAMNLFBO != FAGMGGJEEDO.ABBPAMNLFBO)
		{
			return false;
		}
		if (!PNIEGDFLHHF.Equals(FAGMGGJEEDO.PNIEGDFLHHF))
		{
			return false;
		}
		if (EDPCIBOCAMK != FAGMGGJEEDO.EDPCIBOCAMK)
		{
			return false;
		}
		if (OPBKBLCDMEO != FAGMGGJEEDO.OPBKBLCDMEO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHLOIAGEOLL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHLOIAGEOLL(LHLOIAGEOLL FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		PKEKPMCBONB = FAGMGGJEEDO.PKEKPMCBONB.Clone();
		AIKCKPBIHFL = FAGMGGJEEDO.AIKCKPBIHFL.Clone();
		JNAJJFDMPFA = FAGMGGJEEDO.JNAJJFDMPFA.Clone();
		GBGPLEHNEID = ((FAGMGGJEEDO.GBGPLEHNEID != null) ? FAGMGGJEEDO.GBGPLEHNEID.Clone() : null);
		CHILOPCFFCG = FAGMGGJEEDO.CHILOPCFFCG;
		ONKBKJGLJBB = FAGMGGJEEDO.ONKBKJGLJBB;
		FMJPDFJCJFK = FAGMGGJEEDO.FMJPDFJCJFK;
		HBDLGPGFIIF = FAGMGGJEEDO.HBDLGPGFIIF.Clone();
		NNHACBABHDO = FAGMGGJEEDO.NNHACBABHDO;
		POLININGJPP = FAGMGGJEEDO.POLININGJPP;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		HBINEANDIBA = FAGMGGJEEDO.HBINEANDIBA;
		GPIKEELHIFI = FAGMGGJEEDO.GPIKEELHIFI;
		PHOMPFCLAOM = FAGMGGJEEDO.PHOMPFCLAOM;
		LDJBBOBCAPM = FAGMGGJEEDO.LDJBBOBCAPM.Clone();
		NGMDJILNOEC = FAGMGGJEEDO.NGMDJILNOEC.Clone();
		HIGCDMAPHKE = FAGMGGJEEDO.HIGCDMAPHKE;
		CKABFGPNHFF = FAGMGGJEEDO.CKABFGPNHFF.Clone();
		OJHLAMKNLAB = FAGMGGJEEDO.OJHLAMKNLAB;
		PNIEGDFLHHF = FAGMGGJEEDO.PNIEGDFLHHF.Clone();
		BCGLOGHIKBJ = FAGMGGJEEDO.BCGLOGHIKBJ;
		FOBLKFDAAAD = FAGMGGJEEDO.FOBLKFDAAAD;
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
	public void MergeFrom(LHLOIAGEOLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		PKEKPMCBONB.Add(FAGMGGJEEDO.PKEKPMCBONB);
		AIKCKPBIHFL.Add(FAGMGGJEEDO.AIKCKPBIHFL);
		JNAJJFDMPFA.Add(FAGMGGJEEDO.JNAJJFDMPFA);
		if (FAGMGGJEEDO.GBGPLEHNEID != null)
		{
			if (GBGPLEHNEID == null)
			{
				NEPGIDBICHN = new PIENEKOAFEK.MGKIHFDNIAI();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
		}
		if (FAGMGGJEEDO.KLGAGJHCPPE != 0)
		{
			KLGAGJHCPPE = FAGMGGJEEDO.KLGAGJHCPPE;
		}
		if (FAGMGGJEEDO.NDKGMBABKHB != 0)
		{
			NDKGMBABKHB = FAGMGGJEEDO.NDKGMBABKHB;
		}
		if (FAGMGGJEEDO.DDJINOLCCNE != 0)
		{
			DDJINOLCCNE = FAGMGGJEEDO.DDJINOLCCNE;
		}
		HBDLGPGFIIF.Add(FAGMGGJEEDO.HBDLGPGFIIF);
		if (FAGMGGJEEDO.OLBAJCHBLKB != 0L)
		{
			OLBAJCHBLKB = FAGMGGJEEDO.OLBAJCHBLKB;
		}
		if (FAGMGGJEEDO.GGKGJKFBDGL != 0L)
		{
			GGKGJKFBDGL = FAGMGGJEEDO.GGKGJKFBDGL;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.JFGFKAOJJNP != 0)
		{
			JFGFKAOJJNP = FAGMGGJEEDO.JFGFKAOJJNP;
		}
		if (FAGMGGJEEDO.JPIOPMOFAID != 0)
		{
			JPIOPMOFAID = FAGMGGJEEDO.JPIOPMOFAID;
		}
		if (FAGMGGJEEDO.PIEFDDBBIOK != 0)
		{
			PIEFDDBBIOK = FAGMGGJEEDO.PIEFDDBBIOK;
		}
		LDJBBOBCAPM.Add(FAGMGGJEEDO.LDJBBOBCAPM);
		NGMDJILNOEC.Add(FAGMGGJEEDO.NGMDJILNOEC);
		if (FAGMGGJEEDO.JHKIEBMGDAE != 0)
		{
			JHKIEBMGDAE = FAGMGGJEEDO.JHKIEBMGDAE;
		}
		CKABFGPNHFF.Add(FAGMGGJEEDO.CKABFGPNHFF);
		if (FAGMGGJEEDO.ABBPAMNLFBO != 0L)
		{
			ABBPAMNLFBO = FAGMGGJEEDO.ABBPAMNLFBO;
		}
		PNIEGDFLHHF.Add(FAGMGGJEEDO.PNIEGDFLHHF);
		if (FAGMGGJEEDO.EDPCIBOCAMK != 0)
		{
			EDPCIBOCAMK = FAGMGGJEEDO.EDPCIBOCAMK;
		}
		if (FAGMGGJEEDO.OPBKBLCDMEO != 0)
		{
			OPBKBLCDMEO = FAGMGGJEEDO.OPBKBLCDMEO;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= PKEKPMCBONB.GetHashCode();
		num ^= AIKCKPBIHFL.GetHashCode();
		num ^= INIMKBCKKIK.GetHashCode();
		if (GBGPLEHNEID != null)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		if (KLGAGJHCPPE != 0)
		{
			num ^= KLGAGJHCPPE.GetHashCode();
		}
		if (NDKGMBABKHB != 0)
		{
			num ^= NDKGMBABKHB.GetHashCode();
		}
		if (DDJINOLCCNE != 0)
		{
			num ^= DDJINOLCCNE.GetHashCode();
		}
		num ^= LKBIHLPMBJG.GetHashCode();
		if (OLBAJCHBLKB != 0L)
		{
			num ^= OLBAJCHBLKB.GetHashCode();
		}
		if (GGKGJKFBDGL != 0L)
		{
			num ^= GGKGJKFBDGL.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (JFGFKAOJJNP != 0)
		{
			num ^= JFGFKAOJJNP.GetHashCode();
		}
		if (JPIOPMOFAID != 0)
		{
			num ^= JPIOPMOFAID.GetHashCode();
		}
		if (PIEFDDBBIOK != 0)
		{
			num ^= PIEFDDBBIOK.GetHashCode();
		}
		num ^= MCACIJBFFEH.GetHashCode();
		num ^= FNBAKCLHCIB.GetHashCode();
		if (JHKIEBMGDAE != 0)
		{
			num ^= JHKIEBMGDAE.GetHashCode();
		}
		num ^= OLGAJHEJIHC.GetHashCode();
		if (ABBPAMNLFBO != 0L)
		{
			num ^= ABBPAMNLFBO.GetHashCode();
		}
		num ^= PNIEGDFLHHF.GetHashCode();
		if (EDPCIBOCAMK != 0)
		{
			num ^= EDPCIBOCAMK.GetHashCode();
		}
		if (OPBKBLCDMEO != 0)
		{
			num ^= OPBKBLCDMEO.GetHashCode();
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				PKEKPMCBONB.AddEntriesFrom(ref NJLELAOLJLP, GFIGOEGEKGC);
				break;
			case 32u:
			case 34u:
				AIKCKPBIHFL.AddEntriesFrom(ref NJLELAOLJLP, CFNLJIOINNF);
				break;
			case 42u:
				JNAJJFDMPFA.AddEntriesFrom(ref NJLELAOLJLP, ENHAIIPEJDC);
				break;
			case 50u:
				if (GBGPLEHNEID == null)
				{
					NEPGIDBICHN = new PIENEKOAFEK.MGKIHFDNIAI();
				}
				NJLELAOLJLP.ReadMessage(NEPGIDBICHN);
				break;
			case 56u:
				KLGAGJHCPPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				NDKGMBABKHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DDJINOLCCNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				HBDLGPGFIIF.AddEntriesFrom(ref NJLELAOLJLP, INFKLIECCEK);
				break;
			case 88u:
				OLBAJCHBLKB = NJLELAOLJLP.ReadInt64();
				break;
			case 96u:
				GGKGJKFBDGL = NJLELAOLJLP.ReadInt64();
				break;
			case 104u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				JFGFKAOJJNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				JPIOPMOFAID = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				PIEFDDBBIOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
				LDJBBOBCAPM.AddEntriesFrom(ref NJLELAOLJLP, LIIINDMBGHI);
				break;
			case 146u:
				NGMDJILNOEC.AddEntriesFrom(ref NJLELAOLJLP, NCLBDCGGIDI);
				break;
			case 152u:
				JHKIEBMGDAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				CKABFGPNHFF.AddEntriesFrom(ref NJLELAOLJLP, EGPLJCGILJC);
				break;
			case 168u:
				ABBPAMNLFBO = NJLELAOLJLP.ReadUInt64();
				break;
			case 178u:
				PNIEGDFLHHF.AddEntriesFrom(ref NJLELAOLJLP, DGDGHMPIHJC);
				break;
			case 184u:
				EDPCIBOCAMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				OPBKBLCDMEO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHLOIAGEOLL Clone()
	{
		return new LHLOIAGEOLL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHLOIAGEOLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		PKEKPMCBONB.WriteTo(ref PIDKCNDGKEF, GFIGOEGEKGC);
		AIKCKPBIHFL.WriteTo(ref PIDKCNDGKEF, CFNLJIOINNF);
		JNAJJFDMPFA.WriteTo(ref PIDKCNDGKEF, ENHAIIPEJDC);
		if (GBGPLEHNEID != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		if (KLGAGJHCPPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KLGAGJHCPPE);
		}
		if (NDKGMBABKHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NDKGMBABKHB);
		}
		if (DDJINOLCCNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DDJINOLCCNE);
		}
		HBDLGPGFIIF.WriteTo(ref PIDKCNDGKEF, INFKLIECCEK);
		if (OLBAJCHBLKB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(OLBAJCHBLKB);
		}
		if (GGKGJKFBDGL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt64(GGKGJKFBDGL);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (JFGFKAOJJNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(JFGFKAOJJNP);
		}
		if (JPIOPMOFAID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(JPIOPMOFAID);
		}
		if (PIEFDDBBIOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(PIEFDDBBIOK);
		}
		LDJBBOBCAPM.WriteTo(ref PIDKCNDGKEF, LIIINDMBGHI);
		NGMDJILNOEC.WriteTo(ref PIDKCNDGKEF, NCLBDCGGIDI);
		if (JHKIEBMGDAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(JHKIEBMGDAE);
		}
		CKABFGPNHFF.WriteTo(ref PIDKCNDGKEF, EGPLJCGILJC);
		if (ABBPAMNLFBO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt64(ABBPAMNLFBO);
		}
		PNIEGDFLHHF.WriteTo(ref PIDKCNDGKEF, DGDGHMPIHJC);
		if (EDPCIBOCAMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(EDPCIBOCAMK);
		}
		if (OPBKBLCDMEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(OPBKBLCDMEO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
