using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PKGAMGGALAG : IMessage<PKGAMGGALAG>, IMessage, IEquatable<PKGAMGGALAG>, IDeepCloneable<PKGAMGGALAG>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JANPAGKLBHA
	{
		public sealed class NDCMEGHDMLL : IMessage<NDCMEGHDMLL>, IMessage, IEquatable<NDCMEGHDMLL>, IDeepCloneable<NDCMEGHDMLL>, IBufferMessage
		{
			private static readonly MessageParser<NDCMEGHDMLL> MMNJJHHIGGP = new MessageParser<NDCMEGHDMLL>(() => new NDCMEGHDMLL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PAIMCPPOHAI = 1;

			private ulong BCMPLBCHPBF;

			public const int GGOECJMOCLC = 2;

			private string BIEBIKNGKIC = "";

			public const int HOKBCGJMFMC = 3;

			private uint FDEDHAHMGNB;

			public const int NFLKMCACCLK = 4;

			private uint FDEFIHDMAPD;

			public const int KDJIAMMAAFP = 5;

			private LIPACBGJBON FAFJCOCPCBE;

			public const int MFOCKEJGLFC = 6;

			private CKAPHICAFCE KPEDFJNNPMP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NDCMEGHDMLL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong EEKPIJAHOFK
			{
				get
				{
					return BCMPLBCHPBF;
				}
				set
				{
					BCMPLBCHPBF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GDCAAELMKBE
			{
				get
				{
					return FDEDHAHMGNB;
				}
				set
				{
					FDEDHAHMGNB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KAPPEHLAOFG
			{
				get
				{
					return FDEFIHDMAPD;
				}
				set
				{
					FDEFIHDMAPD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LIPACBGJBON HBFLEKOEGFH
			{
				get
				{
					return FAFJCOCPCBE;
				}
				set
				{
					FAFJCOCPCBE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CKAPHICAFCE FNECFFMCLPM
			{
				get
				{
					return KPEDFJNNPMP;
				}
				set
				{
					KPEDFJNNPMP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NDCMEGHDMLL(NDCMEGHDMLL FAGMGGJEEDO)
				: this()
			{
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				FDEDHAHMGNB = FAGMGGJEEDO.FDEDHAHMGNB;
				FDEFIHDMAPD = FAGMGGJEEDO.FDEFIHDMAPD;
				FAFJCOCPCBE = FAGMGGJEEDO.FAFJCOCPCBE;
				KPEDFJNNPMP = FAGMGGJEEDO.KPEDFJNNPMP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NDCMEGHDMLL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
					{
						EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
					}
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					if (FAGMGGJEEDO.GDCAAELMKBE != 0)
					{
						GDCAAELMKBE = FAGMGGJEEDO.GDCAAELMKBE;
					}
					if (FAGMGGJEEDO.KAPPEHLAOFG != 0)
					{
						KAPPEHLAOFG = FAGMGGJEEDO.KAPPEHLAOFG;
					}
					if (FAGMGGJEEDO.HBFLEKOEGFH != LIPACBGJBON.JobNone)
					{
						HBFLEKOEGFH = FAGMGGJEEDO.HBFLEKOEGFH;
					}
					if (FAGMGGJEEDO.FNECFFMCLPM != CKAPHICAFCE.Male)
					{
						FNECFFMCLPM = FAGMGGJEEDO.FNECFFMCLPM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (EEKPIJAHOFK != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
				}
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				if (GDCAAELMKBE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GDCAAELMKBE);
				}
				if (KAPPEHLAOFG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KAPPEHLAOFG);
				}
				if (HBFLEKOEGFH != LIPACBGJBON.JobNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)HBFLEKOEGFH);
				}
				if (FNECFFMCLPM != CKAPHICAFCE.Male)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FNECFFMCLPM);
				}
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 24u:
						GDCAAELMKBE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						KAPPEHLAOFG = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						HBFLEKOEGFH = (LIPACBGJBON)NJLELAOLJLP.ReadEnum();
						break;
					case 48u:
						FNECFFMCLPM = (CKAPHICAFCE)NJLELAOLJLP.ReadEnum();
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
			public override int GetHashCode()
			{
				int num = 1;
				if (EEKPIJAHOFK != 0L)
				{
					num ^= EEKPIJAHOFK.GetHashCode();
				}
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				if (GDCAAELMKBE != 0)
				{
					num ^= GDCAAELMKBE.GetHashCode();
				}
				if (KAPPEHLAOFG != 0)
				{
					num ^= KAPPEHLAOFG.GetHashCode();
				}
				if (HBFLEKOEGFH != LIPACBGJBON.JobNone)
				{
					num ^= HBFLEKOEGFH.GetHashCode();
				}
				if (FNECFFMCLPM != CKAPHICAFCE.Male)
				{
					num ^= FNECFFMCLPM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NDCMEGHDMLL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
				{
					return false;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (GDCAAELMKBE != FAGMGGJEEDO.GDCAAELMKBE)
				{
					return false;
				}
				if (KAPPEHLAOFG != FAGMGGJEEDO.KAPPEHLAOFG)
				{
					return false;
				}
				if (HBFLEKOEGFH != FAGMGGJEEDO.HBFLEKOEGFH)
				{
					return false;
				}
				if (FNECFFMCLPM != FAGMGGJEEDO.FNECFFMCLPM)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EEKPIJAHOFK != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
				}
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				if (GDCAAELMKBE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GDCAAELMKBE);
				}
				if (KAPPEHLAOFG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(KAPPEHLAOFG);
				}
				if (HBFLEKOEGFH != LIPACBGJBON.JobNone)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteEnum((int)HBFLEKOEGFH);
				}
				if (FNECFFMCLPM != CKAPHICAFCE.Male)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteEnum((int)FNECFFMCLPM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NDCMEGHDMLL Clone()
			{
				return new NDCMEGHDMLL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NDCMEGHDMLL()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NDCMEGHDMLL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class IFHDBOKGCLB : IMessage<IFHDBOKGCLB>, IMessage, IEquatable<IFHDBOKGCLB>, IDeepCloneable<IFHDBOKGCLB>, IBufferMessage
		{
			private static readonly MessageParser<IFHDBOKGCLB> MMNJJHHIGGP = new MessageParser<IFHDBOKGCLB>(() => new IFHDBOKGCLB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int IJCMNFHNIKP = 2;

			private static readonly FieldCodec<CEAEFDODDFO> NIJMLJELMAK = FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL);

			private readonly RepeatedField<CEAEFDODDFO> MAAOHANENIJ = new RepeatedField<CEAEFDODDFO>();

			public const int AGKACFFOMEG = 4;

			private uint INNCKILGHPN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IFHDBOKGCLB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<CEAEFDODDFO> AFALBEJNOGK => MAAOHANENIJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOFNDDFNGMD
			{
				get
				{
					return INNCKILGHPN;
				}
				set
				{
					INNCKILGHPN = value;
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
			public bool Equals(IFHDBOKGCLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (!MAAOHANENIJ.Equals(FAGMGGJEEDO.MAAOHANENIJ))
				{
					return false;
				}
				if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IFHDBOKGCLB Clone()
			{
				return new IFHDBOKGCLB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IFHDBOKGCLB);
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
					case 10u:
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 18u:
						MAAOHANENIJ.AddEntriesFrom(ref NJLELAOLJLP, NIJMLJELMAK);
						break;
					case 32u:
						BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				MAAOHANENIJ.WriteTo(ref PIDKCNDGKEF, NIJMLJELMAK);
				if (BOFNDDFNGMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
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
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				num += MAAOHANENIJ.CalculateSize(NIJMLJELMAK);
				if (BOFNDDFNGMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IFHDBOKGCLB()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				num ^= MAAOHANENIJ.GetHashCode();
				if (BOFNDDFNGMD != 0)
				{
					num ^= BOFNDDFNGMD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IFHDBOKGCLB(IFHDBOKGCLB FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				MAAOHANENIJ = FAGMGGJEEDO.MAAOHANENIJ.Clone();
				INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IFHDBOKGCLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					MAAOHANENIJ.Add(FAGMGGJEEDO.MAAOHANENIJ);
					if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
					{
						BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class KDPBHCMJKII : IMessage<KDPBHCMJKII>, IMessage, IEquatable<KDPBHCMJKII>, IDeepCloneable<KDPBHCMJKII>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class FBALJDBFJBJ
			{
				public sealed class BIMILKBPHFE : IMessage<BIMILKBPHFE>, IMessage, IEquatable<BIMILKBPHFE>, IDeepCloneable<BIMILKBPHFE>, IBufferMessage
				{
					private static readonly MessageParser<BIMILKBPHFE> MMNJJHHIGGP = new MessageParser<BIMILKBPHFE>(() => new BIMILKBPHFE());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LPDMKABEHLJ = 1;

					private uint PPEKMLDDNND;

					public const int MMJIGHEBBJM = 2;

					private uint GHLPFFMGECG;

					public const int GGKFBHKANLA = 3;

					private uint ANIGEPFCIAD;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<BIMILKBPHFE> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => KDPBHCMJKII.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint OMPKIALFHKL
					{
						get
						{
							return PPEKMLDDNND;
						}
						set
						{
							PPEKMLDDNND = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint LMDNLBCMGBO
					{
						get
						{
							return GHLPFFMGECG;
						}
						set
						{
							GHLPFFMGECG = value;
						}
					}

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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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
								OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BIMILKBPHFE(BIMILKBPHFE FAGMGGJEEDO)
						: this()
					{
						PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
						GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
						ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BIMILKBPHFE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
						{
							return false;
						}
						if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
						{
							return false;
						}
						if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BIMILKBPHFE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.OMPKIALFHKL != 0)
							{
								OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
							}
							if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
							{
								LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
							}
							if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
							{
								CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BIMILKBPHFE Clone()
					{
						return new BIMILKBPHFE(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BIMILKBPHFE);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (OMPKIALFHKL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
						}
						if (LMDNLBCMGBO != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
						}
						if (CBLHHMLLKCE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BIMILKBPHFE()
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
					public int CalculateSize()
					{
						int num = 0;
						if (OMPKIALFHKL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
						}
						if (LMDNLBCMGBO != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
						}
						if (CBLHHMLLKCE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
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
						if (OMPKIALFHKL != 0)
						{
							num ^= OMPKIALFHKL.GetHashCode();
						}
						if (LMDNLBCMGBO != 0)
						{
							num ^= LMDNLBCMGBO.GetHashCode();
						}
						if (CBLHHMLLKCE != 0)
						{
							num ^= CBLHHMLLKCE.GetHashCode();
						}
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
				}
			}

			private static readonly MessageParser<KDPBHCMJKII> MMNJJHHIGGP = new MessageParser<KDPBHCMJKII>(() => new KDPBHCMJKII());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int LGLPELLNDGJ = 3;

			private static readonly FieldCodec<FBALJDBFJBJ.BIMILKBPHFE> GDKKBJLECHB = FieldCodec.ForMessage(26u, FBALJDBFJBJ.BIMILKBPHFE.IDHIIDONIOL);

			private readonly RepeatedField<FBALJDBFJBJ.BIMILKBPHFE> OEGHKDGCJMO = new RepeatedField<FBALJDBFJBJ.BIMILKBPHFE>();

			public const int AGKACFFOMEG = 4;

			private uint INNCKILGHPN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KDPBHCMJKII> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<FBALJDBFJBJ.BIMILKBPHFE> MJIDBHHPOLN => OEGHKDGCJMO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BOFNDDFNGMD
			{
				get
				{
					return INNCKILGHPN;
				}
				set
				{
					INNCKILGHPN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				OEGHKDGCJMO.WriteTo(ref PIDKCNDGKEF, GDKKBJLECHB);
				if (BOFNDDFNGMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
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
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				num += OEGHKDGCJMO.CalculateSize(GDKKBJLECHB);
				if (BOFNDDFNGMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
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
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				num ^= OEGHKDGCJMO.GetHashCode();
				if (BOFNDDFNGMD != 0)
				{
					num ^= BOFNDDFNGMD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KDPBHCMJKII);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KDPBHCMJKII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					OEGHKDGCJMO.Add(FAGMGGJEEDO.OEGHKDGCJMO);
					if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
					{
						BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KDPBHCMJKII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (!OEGHKDGCJMO.Equals(FAGMGGJEEDO.OEGHKDGCJMO))
				{
					return false;
				}
				if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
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
			public KDPBHCMJKII(KDPBHCMJKII FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				OEGHKDGCJMO = FAGMGGJEEDO.OEGHKDGCJMO.Clone();
				INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDPBHCMJKII()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDPBHCMJKII Clone()
			{
				return new KDPBHCMJKII(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 26u:
						OEGHKDGCJMO.AddEntriesFrom(ref NJLELAOLJLP, GDKKBJLECHB);
						break;
					case 32u:
						BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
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
		}

		public sealed class EJOFFDPNHFP : IMessage<EJOFFDPNHFP>, IMessage, IEquatable<EJOFFDPNHFP>, IDeepCloneable<EJOFFDPNHFP>, IBufferMessage
		{
			private static readonly MessageParser<EJOFFDPNHFP> MMNJJHHIGGP = new MessageParser<EJOFFDPNHFP>(() => new EJOFFDPNHFP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DGCNODDKNON = 1;

			private LOONMDDEMOG MGCHHMGFAOC;

			public const int FPHOAPANIHC = 2;

			private uint POPDACDONAC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EJOFFDPNHFP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LOONMDDEMOG AIOKFMEHHLI
			{
				get
				{
					return MGCHHMGFAOC;
				}
				set
				{
					MGCHHMGFAOC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EIJHCFIFEOE
			{
				get
				{
					return POPDACDONAC;
				}
				set
				{
					POPDACDONAC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MGCHHMGFAOC != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(AIOKFMEHHLI);
				}
				if (EIJHCFIFEOE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EIJHCFIFEOE);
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
				return Equals(FAGMGGJEEDO as EJOFFDPNHFP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (MGCHHMGFAOC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AIOKFMEHHLI);
				}
				if (EIJHCFIFEOE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EIJHCFIFEOE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EJOFFDPNHFP()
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
			public bool Equals(EJOFFDPNHFP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(AIOKFMEHHLI, FAGMGGJEEDO.AIOKFMEHHLI))
				{
					return false;
				}
				if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MGCHHMGFAOC != null)
				{
					num ^= AIOKFMEHHLI.GetHashCode();
				}
				if (EIJHCFIFEOE != 0)
				{
					num ^= EIJHCFIFEOE.GetHashCode();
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EJOFFDPNHFP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.MGCHHMGFAOC != null)
				{
					if (MGCHHMGFAOC == null)
					{
						AIOKFMEHHLI = new LOONMDDEMOG();
					}
					AIOKFMEHHLI.MergeFrom(FAGMGGJEEDO.AIOKFMEHHLI);
				}
				if (FAGMGGJEEDO.EIJHCFIFEOE != 0)
				{
					EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EJOFFDPNHFP(EJOFFDPNHFP FAGMGGJEEDO)
				: this()
			{
				MGCHHMGFAOC = ((FAGMGGJEEDO.MGCHHMGFAOC != null) ? FAGMGGJEEDO.MGCHHMGFAOC.Clone() : null);
				POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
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
					case 10u:
						if (MGCHHMGFAOC == null)
						{
							AIOKFMEHHLI = new LOONMDDEMOG();
						}
						NJLELAOLJLP.ReadMessage(AIOKFMEHHLI);
						break;
					case 16u:
						EIJHCFIFEOE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EJOFFDPNHFP Clone()
			{
				return new EJOFFDPNHFP(this);
			}
		}

		public sealed class JPCMANLEGNF : IMessage<JPCMANLEGNF>, IMessage, IEquatable<JPCMANLEGNF>, IDeepCloneable<JPCMANLEGNF>, IBufferMessage
		{
			private static readonly MessageParser<JPCMANLEGNF> MMNJJHHIGGP = new MessageParser<JPCMANLEGNF>(() => new JPCMANLEGNF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AGNPGPHKLIE = 1;

			private static readonly FieldCodec<uint> KOHFONKEJBK = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> IMBJECEMFPI = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JPCMANLEGNF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> OLDCFFCHHMK => IMBJECEMFPI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JPCMANLEGNF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPCMANLEGNF Clone()
			{
				return new JPCMANLEGNF(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= IMBJECEMFPI.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JPCMANLEGNF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
						IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPCMANLEGNF()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPCMANLEGNF(JPCMANLEGNF FAGMGGJEEDO)
				: this()
			{
				IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JPCMANLEGNF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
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
		}

		public sealed class MCHFILDBNME : IMessage<MCHFILDBNME>, IMessage, IEquatable<MCHFILDBNME>, IDeepCloneable<MCHFILDBNME>, IBufferMessage
		{
			private static readonly MessageParser<MCHFILDBNME> MMNJJHHIGGP = new MessageParser<MCHFILDBNME>(() => new MCHFILDBNME());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int COOKKKPMHJI = 2;

			private uint CNMAALPKHEF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MCHFILDBNME> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OMPKIALFHKL
			{
				get
				{
					return PPEKMLDDNND;
				}
				set
				{
					PPEKMLDDNND = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EEFPHMEGNJB
			{
				get
				{
					return CNMAALPKHEF;
				}
				set
				{
					CNMAALPKHEF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MCHFILDBNME FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
				{
					return false;
				}
				if (EEFPHMEGNJB != FAGMGGJEEDO.EEFPHMEGNJB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCHFILDBNME()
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
			public MCHFILDBNME Clone()
			{
				return new MCHFILDBNME(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				if (EEFPHMEGNJB != 0)
				{
					num ^= EEFPHMEGNJB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MCHFILDBNME FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					if (FAGMGGJEEDO.EEFPHMEGNJB != 0)
					{
						EEFPHMEGNJB = FAGMGGJEEDO.EEFPHMEGNJB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EEFPHMEGNJB);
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
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EEFPHMEGNJB);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MCHFILDBNME);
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EEFPHMEGNJB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MCHFILDBNME(MCHFILDBNME FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				CNMAALPKHEF = FAGMGGJEEDO.CNMAALPKHEF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class LANEFICEJEO : IMessage<LANEFICEJEO>, IMessage, IEquatable<LANEFICEJEO>, IDeepCloneable<LANEFICEJEO>, IBufferMessage
		{
			private static readonly MessageParser<LANEFICEJEO> MMNJJHHIGGP = new MessageParser<LANEFICEJEO>(() => new LANEFICEJEO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int KNPLGCJIAMO = 2;

			private uint FNBDIEJNGMI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LANEFICEJEO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IDCDOBMGOKG
			{
				get
				{
					return FNBDIEJNGMI;
				}
				set
				{
					FNBDIEJNGMI = value;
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
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 16u:
						IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LANEFICEJEO Clone()
			{
				return new LANEFICEJEO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LANEFICEJEO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				if (IDCDOBMGOKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LANEFICEJEO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LANEFICEJEO(LANEFICEJEO FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(LANEFICEJEO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
					{
						IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				if (IDCDOBMGOKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LANEFICEJEO()
			{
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
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				if (IDCDOBMGOKG != 0)
				{
					num ^= IDCDOBMGOKG.GetHashCode();
				}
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
		}

		public sealed class MHIAABPKNJI : IMessage<MHIAABPKNJI>, IMessage, IEquatable<MHIAABPKNJI>, IDeepCloneable<MHIAABPKNJI>, IBufferMessage
		{
			private static readonly MessageParser<MHIAABPKNJI> MMNJJHHIGGP = new MessageParser<MHIAABPKNJI>(() => new MHIAABPKNJI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			public const int FEAPLEEHGGN = 2;

			private ByteString EMEMEMEEJEO = ByteString.Empty;

			public const int KNPLGCJIAMO = 3;

			private uint FNBDIEJNGMI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MHIAABPKNJI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ByteString ICGDDBANGMJ
			{
				get
				{
					return EMEMEMEEJEO;
				}
				set
				{
					EMEMEMEEJEO = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IDCDOBMGOKG
			{
				get
				{
					return FNBDIEJNGMI;
				}
				set
				{
					FNBDIEJNGMI = value;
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				if (ICGDDBANGMJ.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteBytes(ICGDDBANGMJ);
				}
				if (IDCDOBMGOKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MHIAABPKNJI()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				if (ICGDDBANGMJ.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(ICGDDBANGMJ);
				}
				if (IDCDOBMGOKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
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
					case 10u:
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 18u:
						ICGDDBANGMJ = NJLELAOLJLP.ReadBytes();
						break;
					case 24u:
						IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				if (ICGDDBANGMJ.Length != 0)
				{
					num ^= ICGDDBANGMJ.GetHashCode();
				}
				if (IDCDOBMGOKG != 0)
				{
					num ^= IDCDOBMGOKG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MHIAABPKNJI(MHIAABPKNJI FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				EMEMEMEEJEO = FAGMGGJEEDO.EMEMEMEEJEO;
				FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MHIAABPKNJI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (ICGDDBANGMJ != FAGMGGJEEDO.ICGDDBANGMJ)
				{
					return false;
				}
				if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MHIAABPKNJI Clone()
			{
				return new MHIAABPKNJI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MHIAABPKNJI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					if (FAGMGGJEEDO.ICGDDBANGMJ.Length != 0)
					{
						ICGDDBANGMJ = FAGMGGJEEDO.ICGDDBANGMJ;
					}
					if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
					{
						IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MHIAABPKNJI);
			}
		}

		public sealed class ENCPOFFNACO : IMessage<ENCPOFFNACO>, IMessage, IEquatable<ENCPOFFNACO>, IDeepCloneable<ENCPOFFNACO>, IBufferMessage
		{
			private static readonly MessageParser<ENCPOFFNACO> MMNJJHHIGGP = new MessageParser<ENCPOFFNACO>(() => new ENCPOFFNACO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int COOKKKPMHJI = 2;

			private uint CNMAALPKHEF;

			public const int GDIACEGALLF = 3;

			private static readonly FieldCodec<uint> CCKCLDDCCHG = FieldCodec.ForUInt32(26u);

			private readonly RepeatedField<uint> GLDIBILNKCF = new RepeatedField<uint>();

			public const int BONHJDPNIKA = 4;

			private static readonly FieldCodec<uint> NGCEDCMHJPG = FieldCodec.ForUInt32(34u);

			private readonly RepeatedField<uint> MGABIHMJNCP = new RepeatedField<uint>();

			public const int HFCGNIMOIFC = 5;

			private IICHMKNFKGC CDCGHPMLMNA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ENCPOFFNACO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OMPKIALFHKL
			{
				get
				{
					return PPEKMLDDNND;
				}
				set
				{
					PPEKMLDDNND = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EEFPHMEGNJB
			{
				get
				{
					return CNMAALPKHEF;
				}
				set
				{
					CNMAALPKHEF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> LHLENCIEOID => GLDIBILNKCF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> BLJGKJMFDLC => MGABIHMJNCP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IICHMKNFKGC CPBDPOOOANG
			{
				get
				{
					return CDCGHPMLMNA;
				}
				set
				{
					CDCGHPMLMNA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENCPOFFNACO(ENCPOFFNACO FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				CNMAALPKHEF = FAGMGGJEEDO.CNMAALPKHEF;
				GLDIBILNKCF = FAGMGGJEEDO.GLDIBILNKCF.Clone();
				MGABIHMJNCP = FAGMGGJEEDO.MGABIHMJNCP.Clone();
				CDCGHPMLMNA = ((FAGMGGJEEDO.CDCGHPMLMNA != null) ? FAGMGGJEEDO.CDCGHPMLMNA.Clone() : null);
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
			public ENCPOFFNACO Clone()
			{
				return new ENCPOFFNACO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				if (EEFPHMEGNJB != 0)
				{
					num ^= EEFPHMEGNJB.GetHashCode();
				}
				num ^= GLDIBILNKCF.GetHashCode();
				num ^= MGABIHMJNCP.GetHashCode();
				if (CDCGHPMLMNA != null)
				{
					num ^= CPBDPOOOANG.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ENCPOFFNACO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ENCPOFFNACO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
				{
					return false;
				}
				if (EEFPHMEGNJB != FAGMGGJEEDO.EEFPHMEGNJB)
				{
					return false;
				}
				if (!GLDIBILNKCF.Equals(FAGMGGJEEDO.GLDIBILNKCF))
				{
					return false;
				}
				if (!MGABIHMJNCP.Equals(FAGMGGJEEDO.MGABIHMJNCP))
				{
					return false;
				}
				if (!object.Equals(CPBDPOOOANG, FAGMGGJEEDO.CPBDPOOOANG))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENCPOFFNACO()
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EEFPHMEGNJB = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
					case 26u:
						GLDIBILNKCF.AddEntriesFrom(ref NJLELAOLJLP, CCKCLDDCCHG);
						break;
					case 32u:
					case 34u:
						MGABIHMJNCP.AddEntriesFrom(ref NJLELAOLJLP, NGCEDCMHJPG);
						break;
					case 42u:
						if (CDCGHPMLMNA == null)
						{
							CPBDPOOOANG = new IICHMKNFKGC();
						}
						NJLELAOLJLP.ReadMessage(CPBDPOOOANG);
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
			public int CalculateSize()
			{
				int num = 0;
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EEFPHMEGNJB);
				}
				num += GLDIBILNKCF.CalculateSize(CCKCLDDCCHG);
				num += MGABIHMJNCP.CalculateSize(NGCEDCMHJPG);
				if (CDCGHPMLMNA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CPBDPOOOANG);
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
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (EEFPHMEGNJB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EEFPHMEGNJB);
				}
				GLDIBILNKCF.WriteTo(ref PIDKCNDGKEF, CCKCLDDCCHG);
				MGABIHMJNCP.WriteTo(ref PIDKCNDGKEF, NGCEDCMHJPG);
				if (CDCGHPMLMNA != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(CPBDPOOOANG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ENCPOFFNACO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.OMPKIALFHKL != 0)
				{
					OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
				}
				if (FAGMGGJEEDO.EEFPHMEGNJB != 0)
				{
					EEFPHMEGNJB = FAGMGGJEEDO.EEFPHMEGNJB;
				}
				GLDIBILNKCF.Add(FAGMGGJEEDO.GLDIBILNKCF);
				MGABIHMJNCP.Add(FAGMGGJEEDO.MGABIHMJNCP);
				if (FAGMGGJEEDO.CDCGHPMLMNA != null)
				{
					if (CDCGHPMLMNA == null)
					{
						CPBDPOOOANG = new IICHMKNFKGC();
					}
					CPBDPOOOANG.MergeFrom(FAGMGGJEEDO.CPBDPOOOANG);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class PLMJECOCADC : IMessage<PLMJECOCADC>, IMessage, IEquatable<PLMJECOCADC>, IDeepCloneable<PLMJECOCADC>, IBufferMessage
		{
			private static readonly MessageParser<PLMJECOCADC> MMNJJHHIGGP = new MessageParser<PLMJECOCADC>(() => new PLMJECOCADC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PGDICCPJIMO = 1;

			private uint LEEGEFDPOFE;

			public const int ODMLBHBOFEG = 2;

			private uint OBLBBPAPCMM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PLMJECOCADC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint AKNKPAIBMKE
			{
				get
				{
					return OBLBBPAPCMM;
				}
				set
				{
					OBLBBPAPCMM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PLMJECOCADC()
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
			public bool Equals(PLMJECOCADC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
				{
					return false;
				}
				if (AKNKPAIBMKE != FAGMGGJEEDO.AKNKPAIBMKE)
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
				if (KPHCPDGPJBC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
				}
				if (AKNKPAIBMKE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AKNKPAIBMKE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PLMJECOCADC(PLMJECOCADC FAGMGGJEEDO)
				: this()
			{
				LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
				OBLBBPAPCMM = FAGMGGJEEDO.OBLBBPAPCMM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KPHCPDGPJBC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
				}
				if (AKNKPAIBMKE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(AKNKPAIBMKE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(PLMJECOCADC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
					{
						KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
					}
					if (FAGMGGJEEDO.AKNKPAIBMKE != 0)
					{
						AKNKPAIBMKE = FAGMGGJEEDO.AKNKPAIBMKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (KPHCPDGPJBC != 0)
				{
					num ^= KPHCPDGPJBC.GetHashCode();
				}
				if (AKNKPAIBMKE != 0)
				{
					num ^= AKNKPAIBMKE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PLMJECOCADC Clone()
			{
				return new PLMJECOCADC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
						KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						AKNKPAIBMKE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PLMJECOCADC);
			}
		}

		public sealed class KEJIOLGOBGO : IMessage<KEJIOLGOBGO>, IMessage, IEquatable<KEJIOLGOBGO>, IDeepCloneable<KEJIOLGOBGO>, IBufferMessage
		{
			public enum MBKDCAKKDAC
			{
				None = 0,
				Emoji = 1,
				Contents = 2,
				LotteryInfo = 4,
				FormationInfo = 5,
				DamageInfo = 6,
				LotteryShareInfo = 7,
				FormationInfoBrief = 8,
				BattleAiPreset = 9,
				BattleAiPresetBrief = 10,
				LobbyShareCodeInfoBrief = 11,
				LobbyShareCodeInfo = 12,
				EndlessTowerInfo = 13
			}

			private static readonly MessageParser<KEJIOLGOBGO> MMNJJHHIGGP = new MessageParser<KEJIOLGOBGO>(() => new KEJIOLGOBGO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LOIKNKPJAOG = 1;

			public const int BGEHPHNIPIF = 2;

			public const int DDLCGMLPAPG = 4;

			public const int GMIIGIJDAAH = 5;

			public const int OKJOPEEACHD = 6;

			public const int IPOPOJJAGLP = 7;

			public const int IECJHDKCDGC = 8;

			public const int AHKFCPIALFF = 9;

			public const int GACFEBHNAIO = 10;

			public const int CAIMFFADELN = 11;

			public const int NPLPKCGPJGP = 12;

			public const int KDCBJJMGIFF = 13;

			private object KHMINLMGADB;

			private MBKDCAKKDAC GAJJHLKONNN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KEJIOLGOBGO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PKGAMGGALAG.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DLAFENEMMBH
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.Emoji)
					{
						return 0u;
					}
					return (uint)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = MBKDCAKKDAC.Emoji;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string LDNFMPIJLOE
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.Contents)
					{
						return "";
					}
					return (string)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = ProtoPreconditions.CheckNotNull(value, "value");
					GAJJHLKONNN = MBKDCAKKDAC.Contents;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPCMANLEGNF OEOFFJPDNKO
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.LotteryInfo)
					{
						return null;
					}
					return (JPCMANLEGNF)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.LotteryInfo : MBKDCAKKDAC.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IFHDBOKGCLB JICKNHBFFIB
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.FormationInfo)
					{
						return null;
					}
					return (IFHDBOKGCLB)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.FormationInfo : MBKDCAKKDAC.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EJOFFDPNHFP JNLPOGCOFOC
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.DamageInfo)
					{
						return null;
					}
					return (EJOFFDPNHFP)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.DamageInfo : MBKDCAKKDAC.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPCMANLEGNF CJIGNNNFAGM
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.LotteryShareInfo)
					{
						return null;
					}
					return (JPCMANLEGNF)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.LotteryShareInfo : MBKDCAKKDAC.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDPBHCMJKII NEDMDBLCNPM
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.FormationInfoBrief)
					{
						return null;
					}
					return (KDPBHCMJKII)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.FormationInfoBrief : MBKDCAKKDAC.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ENCPOFFNACO GCIOIBPMONH
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.BattleAiPreset)
					{
						return null;
					}
					return (ENCPOFFNACO)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.BattleAiPreset : MBKDCAKKDAC.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MCHFILDBNME CPKLCOGNLAD
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.BattleAiPresetBrief)
					{
						return null;
					}
					return (MCHFILDBNME)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.BattleAiPresetBrief : MBKDCAKKDAC.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LANEFICEJEO BOKHANNLLNA
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.LobbyShareCodeInfoBrief)
					{
						return null;
					}
					return (LANEFICEJEO)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.LobbyShareCodeInfoBrief : MBKDCAKKDAC.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MHIAABPKNJI ELBMMBGAEAN
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.LobbyShareCodeInfo)
					{
						return null;
					}
					return (MHIAABPKNJI)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.LobbyShareCodeInfo : MBKDCAKKDAC.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PLMJECOCADC FOLAHKCCLIB
			{
				get
				{
					if (GAJJHLKONNN != MBKDCAKKDAC.EndlessTowerInfo)
					{
						return null;
					}
					return (PLMJECOCADC)KHMINLMGADB;
				}
				set
				{
					KHMINLMGADB = value;
					GAJJHLKONNN = ((value != null) ? MBKDCAKKDAC.EndlessTowerInfo : MBKDCAKKDAC.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MBKDCAKKDAC MFOLHIOLPDO => GAJJHLKONNN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KEJIOLGOBGO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DLAFENEMMBH != FAGMGGJEEDO.DLAFENEMMBH)
				{
					return false;
				}
				if (LDNFMPIJLOE != FAGMGGJEEDO.LDNFMPIJLOE)
				{
					return false;
				}
				if (!object.Equals(OEOFFJPDNKO, FAGMGGJEEDO.OEOFFJPDNKO))
				{
					return false;
				}
				if (!object.Equals(JICKNHBFFIB, FAGMGGJEEDO.JICKNHBFFIB))
				{
					return false;
				}
				if (!object.Equals(JNLPOGCOFOC, FAGMGGJEEDO.JNLPOGCOFOC))
				{
					return false;
				}
				if (!object.Equals(CJIGNNNFAGM, FAGMGGJEEDO.CJIGNNNFAGM))
				{
					return false;
				}
				if (!object.Equals(NEDMDBLCNPM, FAGMGGJEEDO.NEDMDBLCNPM))
				{
					return false;
				}
				if (!object.Equals(GCIOIBPMONH, FAGMGGJEEDO.GCIOIBPMONH))
				{
					return false;
				}
				if (!object.Equals(CPKLCOGNLAD, FAGMGGJEEDO.CPKLCOGNLAD))
				{
					return false;
				}
				if (!object.Equals(BOKHANNLLNA, FAGMGGJEEDO.BOKHANNLLNA))
				{
					return false;
				}
				if (!object.Equals(ELBMMBGAEAN, FAGMGGJEEDO.ELBMMBGAEAN))
				{
					return false;
				}
				if (!object.Equals(FOLAHKCCLIB, FAGMGGJEEDO.FOLAHKCCLIB))
				{
					return false;
				}
				if (MFOLHIOLPDO != FAGMGGJEEDO.MFOLHIOLPDO)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (GAJJHLKONNN == MBKDCAKKDAC.Emoji)
				{
					num ^= DLAFENEMMBH.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.Contents)
				{
					num ^= LDNFMPIJLOE.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LotteryInfo)
				{
					num ^= OEOFFJPDNKO.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfo)
				{
					num ^= JICKNHBFFIB.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.DamageInfo)
				{
					num ^= JNLPOGCOFOC.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LotteryShareInfo)
				{
					num ^= CJIGNNNFAGM.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfoBrief)
				{
					num ^= NEDMDBLCNPM.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPreset)
				{
					num ^= GCIOIBPMONH.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPresetBrief)
				{
					num ^= CPKLCOGNLAD.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfoBrief)
				{
					num ^= BOKHANNLLNA.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfo)
				{
					num ^= ELBMMBGAEAN.GetHashCode();
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.EndlessTowerInfo)
				{
					num ^= FOLAHKCCLIB.GetHashCode();
				}
				num ^= (int)GAJJHLKONNN;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KEJIOLGOBGO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KEJIOLGOBGO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.MFOLHIOLPDO)
				{
				case MBKDCAKKDAC.Emoji:
					DLAFENEMMBH = FAGMGGJEEDO.DLAFENEMMBH;
					break;
				case MBKDCAKKDAC.Contents:
					LDNFMPIJLOE = FAGMGGJEEDO.LDNFMPIJLOE;
					break;
				case MBKDCAKKDAC.LotteryInfo:
					if (OEOFFJPDNKO == null)
					{
						OEOFFJPDNKO = new JPCMANLEGNF();
					}
					OEOFFJPDNKO.MergeFrom(FAGMGGJEEDO.OEOFFJPDNKO);
					break;
				case MBKDCAKKDAC.FormationInfo:
					if (JICKNHBFFIB == null)
					{
						JICKNHBFFIB = new IFHDBOKGCLB();
					}
					JICKNHBFFIB.MergeFrom(FAGMGGJEEDO.JICKNHBFFIB);
					break;
				case MBKDCAKKDAC.DamageInfo:
					if (JNLPOGCOFOC == null)
					{
						JNLPOGCOFOC = new EJOFFDPNHFP();
					}
					JNLPOGCOFOC.MergeFrom(FAGMGGJEEDO.JNLPOGCOFOC);
					break;
				case MBKDCAKKDAC.LotteryShareInfo:
					if (CJIGNNNFAGM == null)
					{
						CJIGNNNFAGM = new JPCMANLEGNF();
					}
					CJIGNNNFAGM.MergeFrom(FAGMGGJEEDO.CJIGNNNFAGM);
					break;
				case MBKDCAKKDAC.FormationInfoBrief:
					if (NEDMDBLCNPM == null)
					{
						NEDMDBLCNPM = new KDPBHCMJKII();
					}
					NEDMDBLCNPM.MergeFrom(FAGMGGJEEDO.NEDMDBLCNPM);
					break;
				case MBKDCAKKDAC.BattleAiPreset:
					if (GCIOIBPMONH == null)
					{
						GCIOIBPMONH = new ENCPOFFNACO();
					}
					GCIOIBPMONH.MergeFrom(FAGMGGJEEDO.GCIOIBPMONH);
					break;
				case MBKDCAKKDAC.BattleAiPresetBrief:
					if (CPKLCOGNLAD == null)
					{
						CPKLCOGNLAD = new MCHFILDBNME();
					}
					CPKLCOGNLAD.MergeFrom(FAGMGGJEEDO.CPKLCOGNLAD);
					break;
				case MBKDCAKKDAC.LobbyShareCodeInfoBrief:
					if (BOKHANNLLNA == null)
					{
						BOKHANNLLNA = new LANEFICEJEO();
					}
					BOKHANNLLNA.MergeFrom(FAGMGGJEEDO.BOKHANNLLNA);
					break;
				case MBKDCAKKDAC.LobbyShareCodeInfo:
					if (ELBMMBGAEAN == null)
					{
						ELBMMBGAEAN = new MHIAABPKNJI();
					}
					ELBMMBGAEAN.MergeFrom(FAGMGGJEEDO.ELBMMBGAEAN);
					break;
				case MBKDCAKKDAC.EndlessTowerInfo:
					if (FOLAHKCCLIB == null)
					{
						FOLAHKCCLIB = new PLMJECOCADC();
					}
					FOLAHKCCLIB.MergeFrom(FAGMGGJEEDO.FOLAHKCCLIB);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void LNKNIBDGMOK()
			{
				GAJJHLKONNN = MBKDCAKKDAC.None;
				KHMINLMGADB = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GAJJHLKONNN == MBKDCAKKDAC.Emoji)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLAFENEMMBH);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.Contents)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(LDNFMPIJLOE);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LotteryInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OEOFFJPDNKO);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JICKNHBFFIB);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.DamageInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JNLPOGCOFOC);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LotteryShareInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CJIGNNNFAGM);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfoBrief)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NEDMDBLCNPM);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPreset)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GCIOIBPMONH);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPresetBrief)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CPKLCOGNLAD);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfoBrief)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BOKHANNLLNA);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ELBMMBGAEAN);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.EndlessTowerInfo)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FOLAHKCCLIB);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GAJJHLKONNN == MBKDCAKKDAC.Emoji)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DLAFENEMMBH);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.Contents)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteString(LDNFMPIJLOE);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LotteryInfo)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(OEOFFJPDNKO);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfo)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(JICKNHBFFIB);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.DamageInfo)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(JNLPOGCOFOC);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LotteryShareInfo)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(CJIGNNNFAGM);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfoBrief)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(NEDMDBLCNPM);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPreset)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(GCIOIBPMONH);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPresetBrief)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(CPKLCOGNLAD);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfoBrief)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(BOKHANNLLNA);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfo)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(ELBMMBGAEAN);
				}
				if (GAJJHLKONNN == MBKDCAKKDAC.EndlessTowerInfo)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(FOLAHKCCLIB);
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
						DLAFENEMMBH = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						LDNFMPIJLOE = NJLELAOLJLP.ReadString();
						break;
					case 34u:
					{
						JPCMANLEGNF jPCMANLEGNF2 = new JPCMANLEGNF();
						if (GAJJHLKONNN == MBKDCAKKDAC.LotteryInfo)
						{
							jPCMANLEGNF2.MergeFrom(OEOFFJPDNKO);
						}
						NJLELAOLJLP.ReadMessage(jPCMANLEGNF2);
						OEOFFJPDNKO = jPCMANLEGNF2;
						break;
					}
					case 42u:
					{
						IFHDBOKGCLB iFHDBOKGCLB = new IFHDBOKGCLB();
						if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfo)
						{
							iFHDBOKGCLB.MergeFrom(JICKNHBFFIB);
						}
						NJLELAOLJLP.ReadMessage(iFHDBOKGCLB);
						JICKNHBFFIB = iFHDBOKGCLB;
						break;
					}
					case 50u:
					{
						EJOFFDPNHFP eJOFFDPNHFP = new EJOFFDPNHFP();
						if (GAJJHLKONNN == MBKDCAKKDAC.DamageInfo)
						{
							eJOFFDPNHFP.MergeFrom(JNLPOGCOFOC);
						}
						NJLELAOLJLP.ReadMessage(eJOFFDPNHFP);
						JNLPOGCOFOC = eJOFFDPNHFP;
						break;
					}
					case 58u:
					{
						JPCMANLEGNF jPCMANLEGNF = new JPCMANLEGNF();
						if (GAJJHLKONNN == MBKDCAKKDAC.LotteryShareInfo)
						{
							jPCMANLEGNF.MergeFrom(CJIGNNNFAGM);
						}
						NJLELAOLJLP.ReadMessage(jPCMANLEGNF);
						CJIGNNNFAGM = jPCMANLEGNF;
						break;
					}
					case 66u:
					{
						KDPBHCMJKII kDPBHCMJKII = new KDPBHCMJKII();
						if (GAJJHLKONNN == MBKDCAKKDAC.FormationInfoBrief)
						{
							kDPBHCMJKII.MergeFrom(NEDMDBLCNPM);
						}
						NJLELAOLJLP.ReadMessage(kDPBHCMJKII);
						NEDMDBLCNPM = kDPBHCMJKII;
						break;
					}
					case 74u:
					{
						ENCPOFFNACO eNCPOFFNACO = new ENCPOFFNACO();
						if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPreset)
						{
							eNCPOFFNACO.MergeFrom(GCIOIBPMONH);
						}
						NJLELAOLJLP.ReadMessage(eNCPOFFNACO);
						GCIOIBPMONH = eNCPOFFNACO;
						break;
					}
					case 82u:
					{
						MCHFILDBNME mCHFILDBNME = new MCHFILDBNME();
						if (GAJJHLKONNN == MBKDCAKKDAC.BattleAiPresetBrief)
						{
							mCHFILDBNME.MergeFrom(CPKLCOGNLAD);
						}
						NJLELAOLJLP.ReadMessage(mCHFILDBNME);
						CPKLCOGNLAD = mCHFILDBNME;
						break;
					}
					case 90u:
					{
						LANEFICEJEO lANEFICEJEO = new LANEFICEJEO();
						if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfoBrief)
						{
							lANEFICEJEO.MergeFrom(BOKHANNLLNA);
						}
						NJLELAOLJLP.ReadMessage(lANEFICEJEO);
						BOKHANNLLNA = lANEFICEJEO;
						break;
					}
					case 98u:
					{
						MHIAABPKNJI mHIAABPKNJI = new MHIAABPKNJI();
						if (GAJJHLKONNN == MBKDCAKKDAC.LobbyShareCodeInfo)
						{
							mHIAABPKNJI.MergeFrom(ELBMMBGAEAN);
						}
						NJLELAOLJLP.ReadMessage(mHIAABPKNJI);
						ELBMMBGAEAN = mHIAABPKNJI;
						break;
					}
					case 106u:
					{
						PLMJECOCADC pLMJECOCADC = new PLMJECOCADC();
						if (GAJJHLKONNN == MBKDCAKKDAC.EndlessTowerInfo)
						{
							pLMJECOCADC.MergeFrom(FOLAHKCCLIB);
						}
						NJLELAOLJLP.ReadMessage(pLMJECOCADC);
						FOLAHKCCLIB = pLMJECOCADC;
						break;
					}
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KEJIOLGOBGO Clone()
			{
				return new KEJIOLGOBGO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEJIOLGOBGO(KEJIOLGOBGO FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.MFOLHIOLPDO)
				{
				case MBKDCAKKDAC.Emoji:
					DLAFENEMMBH = FAGMGGJEEDO.DLAFENEMMBH;
					break;
				case MBKDCAKKDAC.Contents:
					LDNFMPIJLOE = FAGMGGJEEDO.LDNFMPIJLOE;
					break;
				case MBKDCAKKDAC.LotteryInfo:
					OEOFFJPDNKO = FAGMGGJEEDO.OEOFFJPDNKO.Clone();
					break;
				case MBKDCAKKDAC.FormationInfo:
					JICKNHBFFIB = FAGMGGJEEDO.JICKNHBFFIB.Clone();
					break;
				case MBKDCAKKDAC.DamageInfo:
					JNLPOGCOFOC = FAGMGGJEEDO.JNLPOGCOFOC.Clone();
					break;
				case MBKDCAKKDAC.LotteryShareInfo:
					CJIGNNNFAGM = FAGMGGJEEDO.CJIGNNNFAGM.Clone();
					break;
				case MBKDCAKKDAC.FormationInfoBrief:
					NEDMDBLCNPM = FAGMGGJEEDO.NEDMDBLCNPM.Clone();
					break;
				case MBKDCAKKDAC.BattleAiPreset:
					GCIOIBPMONH = FAGMGGJEEDO.GCIOIBPMONH.Clone();
					break;
				case MBKDCAKKDAC.BattleAiPresetBrief:
					CPKLCOGNLAD = FAGMGGJEEDO.CPKLCOGNLAD.Clone();
					break;
				case MBKDCAKKDAC.LobbyShareCodeInfoBrief:
					BOKHANNLLNA = FAGMGGJEEDO.BOKHANNLLNA.Clone();
					break;
				case MBKDCAKKDAC.LobbyShareCodeInfo:
					ELBMMBGAEAN = FAGMGGJEEDO.ELBMMBGAEAN.Clone();
					break;
				case MBKDCAKKDAC.EndlessTowerInfo:
					FOLAHKCCLIB = FAGMGGJEEDO.FOLAHKCCLIB.Clone();
					break;
				}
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
			public KEJIOLGOBGO()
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
		}
	}

	private static readonly MessageParser<PKGAMGGALAG> MMNJJHHIGGP = new MessageParser<PKGAMGGALAG>(() => new PKGAMGGALAG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int INCDJICBNBK = 1;

	private ulong DJCMAMKCPPM;

	public const int POEHEIADFKL = 2;

	private JANPAGKLBHA.NDCMEGHDMLL EAOJMAAMDBI;

	public const int HLBAODPAFKL = 3;

	private long BKCOGPJPJMM;

	public const int OELOJMBEAOP = 4;

	private JANPAGKLBHA.KEJIOLGOBGO OAEALIJCKOI;

	public const int IAKOEGDLMHP = 5;

	private static readonly FieldCodec<ulong> DJGNNJDFMDI = FieldCodec.ForUInt64(42u);

	private readonly RepeatedField<ulong> CEDMCLBOINE = new RepeatedField<ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PKGAMGGALAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChannelMessageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong OEEJMMKLOLE
	{
		get
		{
			return DJCMAMKCPPM;
		}
		set
		{
			DJCMAMKCPPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JANPAGKLBHA.NDCMEGHDMLL JIGEFNHJBBE
	{
		get
		{
			return EAOJMAAMDBI;
		}
		set
		{
			EAOJMAAMDBI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JANPAGKLBHA.KEJIOLGOBGO KHFNKFFHFAL
	{
		get
		{
			return OAEALIJCKOI;
		}
		set
		{
			OAEALIJCKOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> IFFBGMOJJLA => CEDMCLBOINE;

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
				OEEJMMKLOLE = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (EAOJMAAMDBI == null)
				{
					JIGEFNHJBBE = new JANPAGKLBHA.NDCMEGHDMLL();
				}
				NJLELAOLJLP.ReadMessage(JIGEFNHJBBE);
				break;
			case 24u:
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				if (OAEALIJCKOI == null)
				{
					KHFNKFFHFAL = new JANPAGKLBHA.KEJIOLGOBGO();
				}
				NJLELAOLJLP.ReadMessage(KHFNKFFHFAL);
				break;
			case 40u:
			case 42u:
				CEDMCLBOINE.AddEntriesFrom(ref NJLELAOLJLP, DJGNNJDFMDI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKGAMGGALAG Clone()
	{
		return new PKGAMGGALAG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PKGAMGGALAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OEEJMMKLOLE != 0L)
		{
			OEEJMMKLOLE = FAGMGGJEEDO.OEEJMMKLOLE;
		}
		if (FAGMGGJEEDO.EAOJMAAMDBI != null)
		{
			if (EAOJMAAMDBI == null)
			{
				JIGEFNHJBBE = new JANPAGKLBHA.NDCMEGHDMLL();
			}
			JIGEFNHJBBE.MergeFrom(FAGMGGJEEDO.JIGEFNHJBBE);
		}
		if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
		{
			PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
		}
		if (FAGMGGJEEDO.OAEALIJCKOI != null)
		{
			if (OAEALIJCKOI == null)
			{
				KHFNKFFHFAL = new JANPAGKLBHA.KEJIOLGOBGO();
			}
			KHFNKFFHFAL.MergeFrom(FAGMGGJEEDO.KHFNKFFHFAL);
		}
		CEDMCLBOINE.Add(FAGMGGJEEDO.CEDMCLBOINE);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PKGAMGGALAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OEEJMMKLOLE != FAGMGGJEEDO.OEEJMMKLOLE)
		{
			return false;
		}
		if (!object.Equals(JIGEFNHJBBE, FAGMGGJEEDO.JIGEFNHJBBE))
		{
			return false;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (!object.Equals(KHFNKFFHFAL, FAGMGGJEEDO.KHFNKFFHFAL))
		{
			return false;
		}
		if (!CEDMCLBOINE.Equals(FAGMGGJEEDO.CEDMCLBOINE))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKGAMGGALAG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKGAMGGALAG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKGAMGGALAG(PKGAMGGALAG FAGMGGJEEDO)
		: this()
	{
		DJCMAMKCPPM = FAGMGGJEEDO.DJCMAMKCPPM;
		EAOJMAAMDBI = ((FAGMGGJEEDO.EAOJMAAMDBI != null) ? FAGMGGJEEDO.EAOJMAAMDBI.Clone() : null);
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		OAEALIJCKOI = ((FAGMGGJEEDO.OAEALIJCKOI != null) ? FAGMGGJEEDO.OAEALIJCKOI.Clone() : null);
		CEDMCLBOINE = FAGMGGJEEDO.CEDMCLBOINE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OEEJMMKLOLE != 0L)
		{
			num ^= OEEJMMKLOLE.GetHashCode();
		}
		if (EAOJMAAMDBI != null)
		{
			num ^= JIGEFNHJBBE.GetHashCode();
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (OAEALIJCKOI != null)
		{
			num ^= KHFNKFFHFAL.GetHashCode();
		}
		num ^= CEDMCLBOINE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OEEJMMKLOLE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(OEEJMMKLOLE);
		}
		if (EAOJMAAMDBI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JIGEFNHJBBE);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (OAEALIJCKOI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KHFNKFFHFAL);
		}
		CEDMCLBOINE.WriteTo(ref PIDKCNDGKEF, DJGNNJDFMDI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OEEJMMKLOLE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(OEEJMMKLOLE);
		}
		if (EAOJMAAMDBI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JIGEFNHJBBE);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (OAEALIJCKOI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHFNKFFHFAL);
		}
		num += CEDMCLBOINE.CalculateSize(DJGNNJDFMDI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
