using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BHFNFDCHJAA : IMessage<BHFNFDCHJAA>, IMessage, IEquatable<BHFNFDCHJAA>, IDeepCloneable<BHFNFDCHJAA>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class GKKCNDOIEDH
	{
		public sealed class DHLBHGAAFHK : IMessage<DHLBHGAAFHK>, IMessage, IEquatable<DHLBHGAAFHK>, IDeepCloneable<DHLBHGAAFHK>, IBufferMessage
		{
			public enum KBPAMHHGJAB
			{
				None = 0,
				CounterExtraForStage = 10
			}

			private static readonly MessageParser<DHLBHGAAFHK> MMNJJHHIGGP = new MessageParser<DHLBHGAAFHK>(() => new DHLBHGAAFHK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private ulong NAJBBPEDLOM;

			public const int KLHJONLHDEE = 2;

			private CCEBFJLCPEC CPPJCIIHPJG;

			public const int GMIJBHMMJPH = 3;

			private ANIBOMOMAHP JCBGFDPAJJD;

			public const int GDNMAICMJOL = 4;

			private ulong CFGFDNAHKLL;

			public const int PLIHDMGFKKL = 5;

			private bool GOFKNNGAPKF;

			public const int EIGGNPGPAFJ = 6;

			private static readonly FieldCodec<int> NPLJMBNEOIG = FieldCodec.ForInt32(50u);

			private readonly RepeatedField<int> HGICMAMILGO = new RepeatedField<int>();

			public const int LJBIJJGOFLL = 7;

			private uint OMAJABJDNOB;

			public const int MBLJAFMABNE = 8;

			private int LENDHMENFJJ;

			public const int BGHABLPGBNM = 9;

			private static readonly FieldCodec<ANMKJIGNBPJ> KIBPPPKJHNP = FieldCodec.ForMessage(74u, ANMKJIGNBPJ.IDHIIDONIOL);

			private readonly RepeatedField<ANMKJIGNBPJ> LMCOJPCKJIA = new RepeatedField<ANMKJIGNBPJ>();

			public const int HGKKEBGELCF = 10;

			private object ADCPJPLDBEE;

			private KBPAMHHGJAB FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DHLBHGAAFHK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => BHFNFDCHJAA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong BJHIGAPDGBP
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
			public CCEBFJLCPEC KJDGLCJMJHM
			{
				get
				{
					return CPPJCIIHPJG;
				}
				set
				{
					CPPJCIIHPJG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ANIBOMOMAHP DLNMMODBIIJ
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
			public ulong FDJHIJBHCCF
			{
				get
				{
					return CFGFDNAHKLL;
				}
				set
				{
					CFGFDNAHKLL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool FIGLFOALIOO
			{
				get
				{
					return GOFKNNGAPKF;
				}
				set
				{
					GOFKNNGAPKF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<int> DALHJKGPFAC => HGICMAMILGO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OLHCEDOOEKK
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
			public int LDBEPODLKMG
			{
				get
				{
					return LENDHMENFJJ;
				}
				set
				{
					LENDHMENFJJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ANMKJIGNBPJ> NKEPAHGBMGN => LMCOJPCKJIA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENHAFPKFBIC CPPCOJEFPOK
			{
				get
				{
					if (FMJKOJJGBMA != KBPAMHHGJAB.CounterExtraForStage)
					{
						return null;
					}
					return (ENHAFPKFBIC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? KBPAMHHGJAB.CounterExtraForStage : KBPAMHHGJAB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KBPAMHHGJAB OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DHLBHGAAFHK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DHLBHGAAFHK(DHLBHGAAFHK FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				CPPJCIIHPJG = FAGMGGJEEDO.CPPJCIIHPJG;
				JCBGFDPAJJD = ((FAGMGGJEEDO.JCBGFDPAJJD != null) ? FAGMGGJEEDO.JCBGFDPAJJD.Clone() : null);
				CFGFDNAHKLL = FAGMGGJEEDO.CFGFDNAHKLL;
				GOFKNNGAPKF = FAGMGGJEEDO.GOFKNNGAPKF;
				HGICMAMILGO = FAGMGGJEEDO.HGICMAMILGO.Clone();
				OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
				LENDHMENFJJ = FAGMGGJEEDO.LENDHMENFJJ;
				LMCOJPCKJIA = FAGMGGJEEDO.LMCOJPCKJIA.Clone();
				KBPAMHHGJAB kBPAMHHGJAB = FAGMGGJEEDO.OCBKOKIHDOB;
				if (kBPAMHHGJAB == KBPAMHHGJAB.CounterExtraForStage)
				{
					CPPCOJEFPOK = FAGMGGJEEDO.CPPCOJEFPOK.Clone();
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = KBPAMHHGJAB.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DHLBHGAAFHK FAGMGGJEEDO)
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
				if (KJDGLCJMJHM != FAGMGGJEEDO.KJDGLCJMJHM)
				{
					return false;
				}
				if (!object.Equals(DLNMMODBIIJ, FAGMGGJEEDO.DLNMMODBIIJ))
				{
					return false;
				}
				if (FDJHIJBHCCF != FAGMGGJEEDO.FDJHIJBHCCF)
				{
					return false;
				}
				if (FIGLFOALIOO != FAGMGGJEEDO.FIGLFOALIOO)
				{
					return false;
				}
				if (!HGICMAMILGO.Equals(FAGMGGJEEDO.HGICMAMILGO))
				{
					return false;
				}
				if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
				{
					return false;
				}
				if (LDBEPODLKMG != FAGMGGJEEDO.LDBEPODLKMG)
				{
					return false;
				}
				if (!LMCOJPCKJIA.Equals(FAGMGGJEEDO.LMCOJPCKJIA))
				{
					return false;
				}
				if (!object.Equals(CPPCOJEFPOK, FAGMGGJEEDO.CPPCOJEFPOK))
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DHLBHGAAFHK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.KJDGLCJMJHM != CCEBFJLCPEC.CounterResetNone)
				{
					KJDGLCJMJHM = FAGMGGJEEDO.KJDGLCJMJHM;
				}
				if (FAGMGGJEEDO.JCBGFDPAJJD != null)
				{
					if (JCBGFDPAJJD == null)
					{
						DLNMMODBIIJ = new ANIBOMOMAHP();
					}
					DLNMMODBIIJ.MergeFrom(FAGMGGJEEDO.DLNMMODBIIJ);
				}
				if (FAGMGGJEEDO.FDJHIJBHCCF != 0L)
				{
					FDJHIJBHCCF = FAGMGGJEEDO.FDJHIJBHCCF;
				}
				if (FAGMGGJEEDO.FIGLFOALIOO)
				{
					FIGLFOALIOO = FAGMGGJEEDO.FIGLFOALIOO;
				}
				HGICMAMILGO.Add(FAGMGGJEEDO.HGICMAMILGO);
				if (FAGMGGJEEDO.OLHCEDOOEKK != 0)
				{
					OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
				}
				if (FAGMGGJEEDO.LDBEPODLKMG != 0)
				{
					LDBEPODLKMG = FAGMGGJEEDO.LDBEPODLKMG;
				}
				LMCOJPCKJIA.Add(FAGMGGJEEDO.LMCOJPCKJIA);
				KBPAMHHGJAB kBPAMHHGJAB = FAGMGGJEEDO.OCBKOKIHDOB;
				if (kBPAMHHGJAB == KBPAMHHGJAB.CounterExtraForStage)
				{
					if (CPPCOJEFPOK == null)
					{
						CPPCOJEFPOK = new ENHAFPKFBIC();
					}
					CPPCOJEFPOK.MergeFrom(FAGMGGJEEDO.CPPCOJEFPOK);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DHLBHGAAFHK Clone()
			{
				return new DHLBHGAAFHK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DHLBHGAAFHK()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
				}
				if (KJDGLCJMJHM != CCEBFJLCPEC.CounterResetNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KJDGLCJMJHM);
				}
				if (JCBGFDPAJJD != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DLNMMODBIIJ);
				}
				if (FDJHIJBHCCF != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(FDJHIJBHCCF);
				}
				if (FIGLFOALIOO)
				{
					num += 2;
				}
				num += HGICMAMILGO.CalculateSize(NPLJMBNEOIG);
				if (OLHCEDOOEKK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OLHCEDOOEKK);
				}
				if (LDBEPODLKMG != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(LDBEPODLKMG);
				}
				num += LMCOJPCKJIA.CalculateSize(KIBPPPKJHNP);
				if (FMJKOJJGBMA == KBPAMHHGJAB.CounterExtraForStage)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CPPCOJEFPOK);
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
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				if (KJDGLCJMJHM != CCEBFJLCPEC.CounterResetNone)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)KJDGLCJMJHM);
				}
				if (JCBGFDPAJJD != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(DLNMMODBIIJ);
				}
				if (FDJHIJBHCCF != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt64(FDJHIJBHCCF);
				}
				if (FIGLFOALIOO)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteBool(FIGLFOALIOO);
				}
				HGICMAMILGO.WriteTo(ref PIDKCNDGKEF, NPLJMBNEOIG);
				if (OLHCEDOOEKK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(OLHCEDOOEKK);
				}
				if (LDBEPODLKMG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteInt32(LDBEPODLKMG);
				}
				LMCOJPCKJIA.WriteTo(ref PIDKCNDGKEF, KIBPPPKJHNP);
				if (FMJKOJJGBMA == KBPAMHHGJAB.CounterExtraForStage)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(CPPCOJEFPOK);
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
				if (BJHIGAPDGBP != 0L)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (KJDGLCJMJHM != CCEBFJLCPEC.CounterResetNone)
				{
					num ^= KJDGLCJMJHM.GetHashCode();
				}
				if (JCBGFDPAJJD != null)
				{
					num ^= DLNMMODBIIJ.GetHashCode();
				}
				if (FDJHIJBHCCF != 0L)
				{
					num ^= FDJHIJBHCCF.GetHashCode();
				}
				if (FIGLFOALIOO)
				{
					num ^= FIGLFOALIOO.GetHashCode();
				}
				num ^= HGICMAMILGO.GetHashCode();
				if (OLHCEDOOEKK != 0)
				{
					num ^= OLHCEDOOEKK.GetHashCode();
				}
				if (LDBEPODLKMG != 0)
				{
					num ^= LDBEPODLKMG.GetHashCode();
				}
				num ^= LMCOJPCKJIA.GetHashCode();
				if (FMJKOJJGBMA == KBPAMHHGJAB.CounterExtraForStage)
				{
					num ^= CPPCOJEFPOK.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
						break;
					case 16u:
						KJDGLCJMJHM = (CCEBFJLCPEC)NJLELAOLJLP.ReadEnum();
						break;
					case 26u:
						if (JCBGFDPAJJD == null)
						{
							DLNMMODBIIJ = new ANIBOMOMAHP();
						}
						NJLELAOLJLP.ReadMessage(DLNMMODBIIJ);
						break;
					case 32u:
						FDJHIJBHCCF = NJLELAOLJLP.ReadUInt64();
						break;
					case 40u:
						FIGLFOALIOO = NJLELAOLJLP.ReadBool();
						break;
					case 48u:
					case 50u:
						HGICMAMILGO.AddEntriesFrom(ref NJLELAOLJLP, NPLJMBNEOIG);
						break;
					case 56u:
						OLHCEDOOEKK = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						LDBEPODLKMG = NJLELAOLJLP.ReadInt32();
						break;
					case 74u:
						LMCOJPCKJIA.AddEntriesFrom(ref NJLELAOLJLP, KIBPPPKJHNP);
						break;
					case 82u:
					{
						ENHAFPKFBIC eNHAFPKFBIC = new ENHAFPKFBIC();
						if (FMJKOJJGBMA == KBPAMHHGJAB.CounterExtraForStage)
						{
							eNHAFPKFBIC.MergeFrom(CPPCOJEFPOK);
						}
						NJLELAOLJLP.ReadMessage(eNHAFPKFBIC);
						CPPCOJEFPOK = eNHAFPKFBIC;
						break;
					}
					}
				}
			}
		}

		public sealed class ENHAFPKFBIC : IMessage<ENHAFPKFBIC>, IMessage, IEquatable<ENHAFPKFBIC>, IDeepCloneable<ENHAFPKFBIC>, IBufferMessage
		{
			private static readonly MessageParser<ENHAFPKFBIC> MMNJJHHIGGP = new MessageParser<ENHAFPKFBIC>(() => new ENHAFPKFBIC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LKJEALDLNJN = 1;

			private static readonly FieldCodec<uint> JIHGJHDAHIG = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> LAFLBAKGJAE = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ENHAFPKFBIC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => BHFNFDCHJAA.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MEKILAIFELI => LAFLBAKGJAE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ENHAFPKFBIC Clone()
			{
				return new ENHAFPKFBIC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ENHAFPKFBIC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					LAFLBAKGJAE.Add(FAGMGGJEEDO.LAFLBAKGJAE);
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LAFLBAKGJAE.GetHashCode();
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
				return Equals(FAGMGGJEEDO as ENHAFPKFBIC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENHAFPKFBIC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ENHAFPKFBIC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LAFLBAKGJAE.Equals(FAGMGGJEEDO.LAFLBAKGJAE))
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
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						LAFLBAKGJAE.AddEntriesFrom(ref NJLELAOLJLP, JIHGJHDAHIG);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += LAFLBAKGJAE.CalculateSize(JIHGJHDAHIG);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENHAFPKFBIC(ENHAFPKFBIC FAGMGGJEEDO)
				: this()
			{
				LAFLBAKGJAE = FAGMGGJEEDO.LAFLBAKGJAE.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				LAFLBAKGJAE.WriteTo(ref PIDKCNDGKEF, JIHGJHDAHIG);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class ANIBOMOMAHP : IMessage<ANIBOMOMAHP>, IMessage, IEquatable<ANIBOMOMAHP>, IDeepCloneable<ANIBOMOMAHP>, IBufferMessage
		{
			public enum EAEHMGMLPGI
			{
				None,
				Continuous,
				Summary,
				Max
			}

			private static readonly MessageParser<ANIBOMOMAHP> MMNJJHHIGGP = new MessageParser<ANIBOMOMAHP>(() => new ANIBOMOMAHP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BDKDJLCIPKA = 1;

			public const int KEKKGEEIOMN = 2;

			public const int EAOCPIOAAIL = 3;

			private object AADOIBGMNHK;

			private EAEHMGMLPGI OCFNDDJEJFE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ANIBOMOMAHP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => BHFNFDCHJAA.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LEGEIGPMPAO
			{
				get
				{
					if (OCFNDDJEJFE != EAEHMGMLPGI.Continuous)
					{
						return 0u;
					}
					return (uint)AADOIBGMNHK;
				}
				set
				{
					AADOIBGMNHK = value;
					OCFNDDJEJFE = EAEHMGMLPGI.Continuous;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DJFLDIGDAMB
			{
				get
				{
					if (OCFNDDJEJFE != EAEHMGMLPGI.Summary)
					{
						return 0u;
					}
					return (uint)AADOIBGMNHK;
				}
				set
				{
					AADOIBGMNHK = value;
					OCFNDDJEJFE = EAEHMGMLPGI.Summary;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ECFJNJHLJDG
			{
				get
				{
					if (OCFNDDJEJFE != EAEHMGMLPGI.Max)
					{
						return 0u;
					}
					return (uint)AADOIBGMNHK;
				}
				set
				{
					AADOIBGMNHK = value;
					OCFNDDJEJFE = EAEHMGMLPGI.Max;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EAEHMGMLPGI IBIIBPHPJPB => OCFNDDJEJFE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void CAAENNAIEPL()
			{
				OCFNDDJEJFE = EAEHMGMLPGI.None;
				AADOIBGMNHK = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OCFNDDJEJFE == EAEHMGMLPGI.Continuous)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LEGEIGPMPAO);
				}
				if (OCFNDDJEJFE == EAEHMGMLPGI.Summary)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DJFLDIGDAMB);
				}
				if (OCFNDDJEJFE == EAEHMGMLPGI.Max)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ANIBOMOMAHP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LEGEIGPMPAO != FAGMGGJEEDO.LEGEIGPMPAO)
				{
					return false;
				}
				if (DJFLDIGDAMB != FAGMGGJEEDO.DJFLDIGDAMB)
				{
					return false;
				}
				if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
				{
					return false;
				}
				if (IBIIBPHPJPB != FAGMGGJEEDO.IBIIBPHPJPB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (OCFNDDJEJFE == EAEHMGMLPGI.Continuous)
				{
					num ^= LEGEIGPMPAO.GetHashCode();
				}
				if (OCFNDDJEJFE == EAEHMGMLPGI.Summary)
				{
					num ^= DJFLDIGDAMB.GetHashCode();
				}
				if (OCFNDDJEJFE == EAEHMGMLPGI.Max)
				{
					num ^= ECFJNJHLJDG.GetHashCode();
				}
				num ^= (int)OCFNDDJEJFE;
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
						LEGEIGPMPAO = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DJFLDIGDAMB = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ANIBOMOMAHP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ANIBOMOMAHP()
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ANIBOMOMAHP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					switch (FAGMGGJEEDO.IBIIBPHPJPB)
					{
					case EAEHMGMLPGI.Continuous:
						LEGEIGPMPAO = FAGMGGJEEDO.LEGEIGPMPAO;
						break;
					case EAEHMGMLPGI.Summary:
						DJFLDIGDAMB = FAGMGGJEEDO.DJFLDIGDAMB;
						break;
					case EAEHMGMLPGI.Max:
						ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
						break;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (OCFNDDJEJFE == EAEHMGMLPGI.Continuous)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LEGEIGPMPAO);
				}
				if (OCFNDDJEJFE == EAEHMGMLPGI.Summary)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DJFLDIGDAMB);
				}
				if (OCFNDDJEJFE == EAEHMGMLPGI.Max)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
				}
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ANIBOMOMAHP(ANIBOMOMAHP FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.IBIIBPHPJPB)
				{
				case EAEHMGMLPGI.Continuous:
					LEGEIGPMPAO = FAGMGGJEEDO.LEGEIGPMPAO;
					break;
				case EAEHMGMLPGI.Summary:
					DJFLDIGDAMB = FAGMGGJEEDO.DJFLDIGDAMB;
					break;
				case EAEHMGMLPGI.Max:
					ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ANIBOMOMAHP Clone()
			{
				return new ANIBOMOMAHP(this);
			}
		}

		public sealed class JGHCLIGKDCJ : IMessage<JGHCLIGKDCJ>, IMessage, IEquatable<JGHCLIGKDCJ>, IDeepCloneable<JGHCLIGKDCJ>, IBufferMessage
		{
			private static readonly MessageParser<JGHCLIGKDCJ> MMNJJHHIGGP = new MessageParser<JGHCLIGKDCJ>(() => new JGHCLIGKDCJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EIOEEPJIAOI = 1;

			private DHBLIJOFKJI HPLLEPEKMHB;

			public const int CCAGHMFNJHP = 2;

			private uint FEMBJDFMEPH;

			public const int BDBMMCGOGDA = 3;

			private bool FGFBEEPOEIE;

			public const int EFBLOENOLOF = 4;

			private uint OPGMBLHOPHL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JGHCLIGKDCJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => BHFNFDCHJAA.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DHBLIJOFKJI DMIOBCMDCGG
			{
				get
				{
					return HPLLEPEKMHB;
				}
				set
				{
					HPLLEPEKMHB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HCJPPENCLFB
			{
				get
				{
					return FEMBJDFMEPH;
				}
				set
				{
					FEMBJDFMEPH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool IGBJDLFMBOM
			{
				get
				{
					return FGFBEEPOEIE;
				}
				set
				{
					FGFBEEPOEIE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EEIHHPDOLBF
			{
				get
				{
					return OPGMBLHOPHL;
				}
				set
				{
					OPGMBLHOPHL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JGHCLIGKDCJ()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (DMIOBCMDCGG != DHBLIJOFKJI.CounterSystemNone)
				{
					num ^= DMIOBCMDCGG.GetHashCode();
				}
				if (HCJPPENCLFB != 0)
				{
					num ^= HCJPPENCLFB.GetHashCode();
				}
				if (IGBJDLFMBOM)
				{
					num ^= IGBJDLFMBOM.GetHashCode();
				}
				if (EEIHHPDOLBF != 0)
				{
					num ^= EEIHHPDOLBF.GetHashCode();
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
				if (DMIOBCMDCGG != DHBLIJOFKJI.CounterSystemNone)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)DMIOBCMDCGG);
				}
				if (HCJPPENCLFB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HCJPPENCLFB);
				}
				if (IGBJDLFMBOM)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(IGBJDLFMBOM);
				}
				if (EEIHHPDOLBF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(EEIHHPDOLBF);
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
						DMIOBCMDCGG = (DHBLIJOFKJI)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						HCJPPENCLFB = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						IGBJDLFMBOM = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
						EEIHHPDOLBF = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JGHCLIGKDCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DMIOBCMDCGG != DHBLIJOFKJI.CounterSystemNone)
					{
						DMIOBCMDCGG = FAGMGGJEEDO.DMIOBCMDCGG;
					}
					if (FAGMGGJEEDO.HCJPPENCLFB != 0)
					{
						HCJPPENCLFB = FAGMGGJEEDO.HCJPPENCLFB;
					}
					if (FAGMGGJEEDO.IGBJDLFMBOM)
					{
						IGBJDLFMBOM = FAGMGGJEEDO.IGBJDLFMBOM;
					}
					if (FAGMGGJEEDO.EEIHHPDOLBF != 0)
					{
						EEIHHPDOLBF = FAGMGGJEEDO.EEIHHPDOLBF;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JGHCLIGKDCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DMIOBCMDCGG != FAGMGGJEEDO.DMIOBCMDCGG)
				{
					return false;
				}
				if (HCJPPENCLFB != FAGMGGJEEDO.HCJPPENCLFB)
				{
					return false;
				}
				if (IGBJDLFMBOM != FAGMGGJEEDO.IGBJDLFMBOM)
				{
					return false;
				}
				if (EEIHHPDOLBF != FAGMGGJEEDO.EEIHHPDOLBF)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (DMIOBCMDCGG != DHBLIJOFKJI.CounterSystemNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)DMIOBCMDCGG);
				}
				if (HCJPPENCLFB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HCJPPENCLFB);
				}
				if (IGBJDLFMBOM)
				{
					num += 2;
				}
				if (EEIHHPDOLBF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EEIHHPDOLBF);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JGHCLIGKDCJ(JGHCLIGKDCJ FAGMGGJEEDO)
				: this()
			{
				HPLLEPEKMHB = FAGMGGJEEDO.HPLLEPEKMHB;
				FEMBJDFMEPH = FAGMGGJEEDO.FEMBJDFMEPH;
				FGFBEEPOEIE = FAGMGGJEEDO.FGFBEEPOEIE;
				OPGMBLHOPHL = FAGMGGJEEDO.OPGMBLHOPHL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JGHCLIGKDCJ);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JGHCLIGKDCJ Clone()
			{
				return new JGHCLIGKDCJ(this);
			}
		}

		public sealed class ANMKJIGNBPJ : IMessage<ANMKJIGNBPJ>, IMessage, IEquatable<ANMKJIGNBPJ>, IDeepCloneable<ANMKJIGNBPJ>, IBufferMessage
		{
			private static readonly MessageParser<ANMKJIGNBPJ> MMNJJHHIGGP = new MessageParser<ANMKJIGNBPJ>(() => new ANMKJIGNBPJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KPKNHBOFNKJ = 1;

			private static readonly FieldCodec<int> MDGGMFNOPBC = FieldCodec.ForInt32(10u);

			private readonly RepeatedField<int> ICBMAKDANBF = new RepeatedField<int>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ANMKJIGNBPJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => BHFNFDCHJAA.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<int> JJJJFNFNCAI => ICBMAKDANBF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ANMKJIGNBPJ Clone()
			{
				return new ANMKJIGNBPJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						ICBMAKDANBF.AddEntriesFrom(ref NJLELAOLJLP, MDGGMFNOPBC);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= ICBMAKDANBF.GetHashCode();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				ICBMAKDANBF.WriteTo(ref PIDKCNDGKEF, MDGGMFNOPBC);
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
			public ANMKJIGNBPJ(ANMKJIGNBPJ FAGMGGJEEDO)
				: this()
			{
				ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public ANMKJIGNBPJ()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ANMKJIGNBPJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ANMKJIGNBPJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ANMKJIGNBPJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<BHFNFDCHJAA> MMNJJHHIGGP = new MessageParser<BHFNFDCHJAA>(() => new BHFNFDCHJAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int DODCLBJHNDI = 2;

	private static readonly FieldCodec<GKKCNDOIEDH.JGHCLIGKDCJ> HCPBLDGDIGE = FieldCodec.ForMessage(18u, GKKCNDOIEDH.JGHCLIGKDCJ.IDHIIDONIOL);

	private readonly RepeatedField<GKKCNDOIEDH.JGHCLIGKDCJ> BFEMMOFCGCK = new RepeatedField<GKKCNDOIEDH.JGHCLIGKDCJ>();

	public const int BAMMLPEEBMM = 3;

	private GKKCNDOIEDH.DHLBHGAAFHK IPGBDGGIDJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BHFNFDCHJAA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BJHIGAPDGBP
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
	public RepeatedField<GKKCNDOIEDH.JGHCLIGKDCJ> JHOGGGKIDGI => BFEMMOFCGCK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GKKCNDOIEDH.DHLBHGAAFHK JHMIBOOBGDB
	{
		get
		{
			return IPGBDGGIDJP;
		}
		set
		{
			IPGBDGGIDJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		num += BFEMMOFCGCK.CalculateSize(HCPBLDGDIGE);
		if (IPGBDGGIDJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHMIBOOBGDB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHFNFDCHJAA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		BFEMMOFCGCK.WriteTo(ref PIDKCNDGKEF, HCPBLDGDIGE);
		if (IPGBDGGIDJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JHMIBOOBGDB);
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
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHFNFDCHJAA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHFNFDCHJAA Clone()
	{
		return new BHFNFDCHJAA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BHFNFDCHJAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		BFEMMOFCGCK.Add(FAGMGGJEEDO.BFEMMOFCGCK);
		if (FAGMGGJEEDO.IPGBDGGIDJP != null)
		{
			if (IPGBDGGIDJP == null)
			{
				JHMIBOOBGDB = new GKKCNDOIEDH.DHLBHGAAFHK();
			}
			JHMIBOOBGDB.MergeFrom(FAGMGGJEEDO.JHMIBOOBGDB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHFNFDCHJAA(BHFNFDCHJAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFEMMOFCGCK = FAGMGGJEEDO.BFEMMOFCGCK.Clone();
		IPGBDGGIDJP = ((FAGMGGJEEDO.IPGBDGGIDJP != null) ? FAGMGGJEEDO.IPGBDGGIDJP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= BFEMMOFCGCK.GetHashCode();
		if (IPGBDGGIDJP != null)
		{
			num ^= JHMIBOOBGDB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BHFNFDCHJAA FAGMGGJEEDO)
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
		if (!BFEMMOFCGCK.Equals(FAGMGGJEEDO.BFEMMOFCGCK))
		{
			return false;
		}
		if (!object.Equals(JHMIBOOBGDB, FAGMGGJEEDO.JHMIBOOBGDB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				BFEMMOFCGCK.AddEntriesFrom(ref NJLELAOLJLP, HCPBLDGDIGE);
				break;
			case 26u:
				if (IPGBDGGIDJP == null)
				{
					JHMIBOOBGDB = new GKKCNDOIEDH.DHLBHGAAFHK();
				}
				NJLELAOLJLP.ReadMessage(JHMIBOOBGDB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
