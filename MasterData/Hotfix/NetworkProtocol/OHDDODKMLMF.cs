using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class OHDDODKMLMF : IMessage<OHDDODKMLMF>, IMessage, IEquatable<OHDDODKMLMF>, IDeepCloneable<OHDDODKMLMF>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class HAICCPHCJMB
	{
		public enum GCLHOBHBELG
		{
			[OriginalName("Normal")]
			Normal = 0,
			[OriginalName("Finish")]
			Finish = 2
		}

		public enum IANLGBLPAHO
		{
			[OriginalName("Enter")]
			Enter,
			[OriginalName("Leave")]
			Leave,
			[OriginalName("Stay")]
			Stay
		}

		public sealed class HFKNBHAJBDC : IMessage<HFKNBHAJBDC>, IMessage, IEquatable<HFKNBHAJBDC>, IDeepCloneable<HFKNBHAJBDC>, IBufferMessage
		{
			private static readonly MessageParser<HFKNBHAJBDC> MMNJJHHIGGP = new MessageParser<HFKNBHAJBDC>(() => new HFKNBHAJBDC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			public const int DDHAGAJKEMK = 2;

			private uint EEHKGPCDJJP;

			public const int PFDHLFDHLNN = 3;

			private IANLGBLPAHO JJJJAPDLEMG;

			public const int GAONLKEMEMH = 4;

			private Timestamp AJDCDDPNLNL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HFKNBHAJBDC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OHDDODKMLMF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ACIBPBNJPFD
			{
				get
				{
					return MEOKILPIJBK;
				}
				set
				{
					MEOKILPIJBK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NKADKGAMLLJ
			{
				get
				{
					return EEHKGPCDJJP;
				}
				set
				{
					EEHKGPCDJJP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IANLGBLPAHO PKAIELFFAEA
			{
				get
				{
					return JJJJAPDLEMG;
				}
				set
				{
					JJJJAPDLEMG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp GDFGOLLMMHI
			{
				get
				{
					return AJDCDDPNLNL;
				}
				set
				{
					AJDCDDPNLNL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HFKNBHAJBDC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HFKNBHAJBDC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
				{
					return false;
				}
				if (NKADKGAMLLJ != FAGMGGJEEDO.NKADKGAMLLJ)
				{
					return false;
				}
				if (PKAIELFFAEA != FAGMGGJEEDO.PKAIELFFAEA)
				{
					return false;
				}
				if (!object.Equals(GDFGOLLMMHI, FAGMGGJEEDO.GDFGOLLMMHI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HFKNBHAJBDC()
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
			public HFKNBHAJBDC(HFKNBHAJBDC FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				EEHKGPCDJJP = FAGMGGJEEDO.EEHKGPCDJJP;
				JJJJAPDLEMG = FAGMGGJEEDO.JJJJAPDLEMG;
				AJDCDDPNLNL = ((FAGMGGJEEDO.AJDCDDPNLNL != null) ? FAGMGGJEEDO.AJDCDDPNLNL.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (NKADKGAMLLJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NKADKGAMLLJ);
				}
				if (PKAIELFFAEA != IANLGBLPAHO.Enter)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)PKAIELFFAEA);
				}
				if (AJDCDDPNLNL != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GDFGOLLMMHI);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HFKNBHAJBDC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
				{
					ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
				}
				if (FAGMGGJEEDO.NKADKGAMLLJ != 0)
				{
					NKADKGAMLLJ = FAGMGGJEEDO.NKADKGAMLLJ;
				}
				if (FAGMGGJEEDO.PKAIELFFAEA != IANLGBLPAHO.Enter)
				{
					PKAIELFFAEA = FAGMGGJEEDO.PKAIELFFAEA;
				}
				if (FAGMGGJEEDO.AJDCDDPNLNL != null)
				{
					if (AJDCDDPNLNL == null)
					{
						GDFGOLLMMHI = new Timestamp();
					}
					GDFGOLLMMHI.MergeFrom(FAGMGGJEEDO.GDFGOLLMMHI);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HFKNBHAJBDC Clone()
			{
				return new HFKNBHAJBDC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				if (NKADKGAMLLJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NKADKGAMLLJ);
				}
				if (PKAIELFFAEA != IANLGBLPAHO.Enter)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)PKAIELFFAEA);
				}
				if (AJDCDDPNLNL != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(GDFGOLLMMHI);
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
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NKADKGAMLLJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						PKAIELFFAEA = (IANLGBLPAHO)NJLELAOLJLP.ReadEnum();
						break;
					case 34u:
						if (AJDCDDPNLNL == null)
						{
							GDFGOLLMMHI = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(GDFGOLLMMHI);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				if (NKADKGAMLLJ != 0)
				{
					num ^= NKADKGAMLLJ.GetHashCode();
				}
				if (PKAIELFFAEA != IANLGBLPAHO.Enter)
				{
					num ^= PKAIELFFAEA.GetHashCode();
				}
				if (AJDCDDPNLNL != null)
				{
					num ^= GDFGOLLMMHI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class HDPEPJHBNCD : IMessage<HDPEPJHBNCD>, IMessage, IEquatable<HDPEPJHBNCD>, IDeepCloneable<HDPEPJHBNCD>, IBufferMessage
		{
			private static readonly MessageParser<HDPEPJHBNCD> MMNJJHHIGGP = new MessageParser<HDPEPJHBNCD>(() => new HDPEPJHBNCD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			public const int OIOIAIJKDPD = 2;

			private uint PBIAOLFIJOP;

			public const int GMIJBHMMJPH = 3;

			private uint JCBGFDPAJJD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HDPEPJHBNCD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => OHDDODKMLMF.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ACIBPBNJPFD
			{
				get
				{
					return MEOKILPIJBK;
				}
				set
				{
					MEOKILPIJBK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DLNMMODBIIJ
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
			public int CalculateSize()
			{
				int num = 0;
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (DLNMMODBIIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HDPEPJHBNCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
				{
					return false;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HDPEPJHBNCD Clone()
			{
				return new HDPEPJHBNCD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HDPEPJHBNCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
					{
						DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HDPEPJHBNCD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (DLNMMODBIIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HDPEPJHBNCD(HDPEPJHBNCD FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (DLNMMODBIIJ != 0)
				{
					num ^= DLNMMODBIIJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HDPEPJHBNCD()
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
		}

		public sealed class ONCPIBEGBJD : IMessage<ONCPIBEGBJD>, IMessage, IEquatable<ONCPIBEGBJD>, IDeepCloneable<ONCPIBEGBJD>, IBufferMessage
		{
			public enum FAOBKLGMJIB
			{
				None,
				Collision,
				Num,
				Item
			}

			private static readonly MessageParser<ONCPIBEGBJD> MMNJJHHIGGP = new MessageParser<ONCPIBEGBJD>(() => new ONCPIBEGBJD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PONPOOKKBLK = 1;

			public const int GMIJBHMMJPH = 2;

			public const int ADPDJHAPKEB = 3;

			private object ADCPJPLDBEE;

			private FAOBKLGMJIB FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ONCPIBEGBJD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OHDDODKMLMF.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HFKNBHAJBDC NIBNOIDMJOB
			{
				get
				{
					if (FMJKOJJGBMA != FAOBKLGMJIB.Collision)
					{
						return null;
					}
					return (HFKNBHAJBDC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? FAOBKLGMJIB.Collision : FAOBKLGMJIB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DLNMMODBIIJ
			{
				get
				{
					if (FMJKOJJGBMA != FAOBKLGMJIB.Num)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = FAOBKLGMJIB.Num;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HDPEPJHBNCD BBIPLPPPFFN
			{
				get
				{
					if (FMJKOJJGBMA != FAOBKLGMJIB.Item)
					{
						return null;
					}
					return (HDPEPJHBNCD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? FAOBKLGMJIB.Item : FAOBKLGMJIB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FAOBKLGMJIB OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ONCPIBEGBJD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case FAOBKLGMJIB.Collision:
					if (NIBNOIDMJOB == null)
					{
						NIBNOIDMJOB = new HFKNBHAJBDC();
					}
					NIBNOIDMJOB.MergeFrom(FAGMGGJEEDO.NIBNOIDMJOB);
					break;
				case FAOBKLGMJIB.Num:
					DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
					break;
				case FAOBKLGMJIB.Item:
					if (BBIPLPPPFFN == null)
					{
						BBIPLPPPFFN = new HDPEPJHBNCD();
					}
					BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == FAOBKLGMJIB.Collision)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NIBNOIDMJOB);
				}
				if (FMJKOJJGBMA == FAOBKLGMJIB.Num)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
				}
				if (FMJKOJJGBMA == FAOBKLGMJIB.Item)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ONCPIBEGBJD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(NIBNOIDMJOB, FAGMGGJEEDO.NIBNOIDMJOB))
				{
					return false;
				}
				if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
				{
					return false;
				}
				if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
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
					{
						HFKNBHAJBDC hFKNBHAJBDC = new HFKNBHAJBDC();
						if (FMJKOJJGBMA == FAOBKLGMJIB.Collision)
						{
							hFKNBHAJBDC.MergeFrom(NIBNOIDMJOB);
						}
						NJLELAOLJLP.ReadMessage(hFKNBHAJBDC);
						NIBNOIDMJOB = hFKNBHAJBDC;
						break;
					}
					case 16u:
						DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
					{
						HDPEPJHBNCD hDPEPJHBNCD = new HDPEPJHBNCD();
						if (FMJKOJJGBMA == FAOBKLGMJIB.Item)
						{
							hDPEPJHBNCD.MergeFrom(BBIPLPPPFFN);
						}
						NJLELAOLJLP.ReadMessage(hDPEPJHBNCD);
						BBIPLPPPFFN = hDPEPJHBNCD;
						break;
					}
					}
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == FAOBKLGMJIB.Collision)
				{
					num ^= NIBNOIDMJOB.GetHashCode();
				}
				if (FMJKOJJGBMA == FAOBKLGMJIB.Num)
				{
					num ^= DLNMMODBIIJ.GetHashCode();
				}
				if (FMJKOJJGBMA == FAOBKLGMJIB.Item)
				{
					num ^= BBIPLPPPFFN.GetHashCode();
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
			public ONCPIBEGBJD(ONCPIBEGBJD FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case FAOBKLGMJIB.Collision:
					NIBNOIDMJOB = FAGMGGJEEDO.NIBNOIDMJOB.Clone();
					break;
				case FAOBKLGMJIB.Num:
					DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
					break;
				case FAOBKLGMJIB.Item:
					BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ONCPIBEGBJD Clone()
			{
				return new ONCPIBEGBJD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ONCPIBEGBJD()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = FAOBKLGMJIB.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FMJKOJJGBMA == FAOBKLGMJIB.Collision)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(NIBNOIDMJOB);
				}
				if (FMJKOJJGBMA == FAOBKLGMJIB.Num)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
				}
				if (FMJKOJJGBMA == FAOBKLGMJIB.Item)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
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
				return Equals(FAGMGGJEEDO as ONCPIBEGBJD);
			}
		}

		public sealed class BNKNONKAMGH : IMessage<BNKNONKAMGH>, IMessage, IEquatable<BNKNONKAMGH>, IDeepCloneable<BNKNONKAMGH>, IBufferMessage
		{
			public enum MOMHHPACEEH
			{
				None = 0,
				State = 2,
				MaxTime = 3,
				IsActive = 4
			}

			private static readonly MessageParser<BNKNONKAMGH> MMNJJHHIGGP = new MessageParser<BNKNONKAMGH>(() => new BNKNONKAMGH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int LHJBCCHLLHB = 2;

			public const int PNEBMLOELFL = 3;

			public const int LJKNJMKEHAC = 4;

			private object ADCPJPLDBEE;

			private MOMHHPACEEH FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BNKNONKAMGH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OHDDODKMLMF.AJBGJDMNCDO.NestedTypes.get_Item(3);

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
			public int BFNMHCFDELN
			{
				get
				{
					if (FMJKOJJGBMA != MOMHHPACEEH.State)
					{
						return 0;
					}
					return (int)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MOMHHPACEEH.State;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LMBOLBLCHEE
			{
				get
				{
					if (FMJKOJJGBMA != MOMHHPACEEH.MaxTime)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MOMHHPACEEH.MaxTime;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool JMPMDLNJKKJ
			{
				get
				{
					if (FMJKOJJGBMA != MOMHHPACEEH.IsActive)
					{
						return false;
					}
					return (bool)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MOMHHPACEEH.IsActive;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MOMHHPACEEH OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BNKNONKAMGH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					switch (FAGMGGJEEDO.OCBKOKIHDOB)
					{
					case MOMHHPACEEH.State:
						BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
						break;
					case MOMHHPACEEH.MaxTime:
						LMBOLBLCHEE = FAGMGGJEEDO.LMBOLBLCHEE;
						break;
					case MOMHHPACEEH.IsActive:
						JMPMDLNJKKJ = FAGMGGJEEDO.JMPMDLNJKKJ;
						break;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BNKNONKAMGH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BNKNONKAMGH()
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.State)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.MaxTime)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(LMBOLBLCHEE);
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.IsActive)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(JMPMDLNJKKJ);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BNKNONKAMGH(BNKNONKAMGH FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MOMHHPACEEH.State:
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
					break;
				case MOMHHPACEEH.MaxTime:
					LMBOLBLCHEE = FAGMGGJEEDO.LMBOLBLCHEE;
					break;
				case MOMHHPACEEH.IsActive:
					JMPMDLNJKKJ = FAGMGGJEEDO.JMPMDLNJKKJ;
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (FMJKOJJGBMA == MOMHHPACEEH.State)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.MaxTime)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LMBOLBLCHEE);
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.IsActive)
				{
					num += 2;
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						LMBOLBLCHEE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						JMPMDLNJKKJ = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BNKNONKAMGH Clone()
			{
				return new BNKNONKAMGH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.State)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.MaxTime)
				{
					num ^= LMBOLBLCHEE.GetHashCode();
				}
				if (FMJKOJJGBMA == MOMHHPACEEH.IsActive)
				{
					num ^= JMPMDLNJKKJ.GetHashCode();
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
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = MOMHHPACEEH.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BNKNONKAMGH FAGMGGJEEDO)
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
				if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
				{
					return false;
				}
				if (LMBOLBLCHEE != FAGMGGJEEDO.LMBOLBLCHEE)
				{
					return false;
				}
				if (JMPMDLNJKKJ != FAGMGGJEEDO.JMPMDLNJKKJ)
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<OHDDODKMLMF> MMNJJHHIGGP = new MessageParser<OHDDODKMLMF>(() => new OHDDODKMLMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LHJBCCHLLHB = 4;

	private int OABFILPBLDD;

	public const int PNEBMLOELFL = 5;

	private uint IKFGENNCLIG;

	public const int LJKNJMKEHAC = 6;

	private bool HACNDGNAION;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OHDDODKMLMF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(29);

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
	public int BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMBOLBLCHEE
	{
		get
		{
			return IKFGENNCLIG;
		}
		set
		{
			IKFGENNCLIG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JMPMDLNJKKJ
	{
		get
		{
			return HACNDGNAION;
		}
		set
		{
			HACNDGNAION = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHDDODKMLMF(OHDDODKMLMF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		IKFGENNCLIG = FAGMGGJEEDO.IKFGENNCLIG;
		HACNDGNAION = FAGMGGJEEDO.HACNDGNAION;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
		}
		if (LMBOLBLCHEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMBOLBLCHEE);
		}
		if (JMPMDLNJKKJ)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OHDDODKMLMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.LMBOLBLCHEE != 0)
			{
				LMBOLBLCHEE = FAGMGGJEEDO.LMBOLBLCHEE;
			}
			if (FAGMGGJEEDO.JMPMDLNJKKJ)
			{
				JMPMDLNJKKJ = FAGMGGJEEDO.JMPMDLNJKKJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OHDDODKMLMF FAGMGGJEEDO)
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
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (LMBOLBLCHEE != FAGMGGJEEDO.LMBOLBLCHEE)
		{
			return false;
		}
		if (JMPMDLNJKKJ != FAGMGGJEEDO.JMPMDLNJKKJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHDDODKMLMF()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
		}
		if (LMBOLBLCHEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LMBOLBLCHEE);
		}
		if (JMPMDLNJKKJ)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(JMPMDLNJKKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (LMBOLBLCHEE != 0)
		{
			num ^= LMBOLBLCHEE.GetHashCode();
		}
		if (JMPMDLNJKKJ)
		{
			num ^= JMPMDLNJKKJ.GetHashCode();
		}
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
			case 32u:
				BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				LMBOLBLCHEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JMPMDLNJKKJ = NJLELAOLJLP.ReadBool();
				break;
			}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHDDODKMLMF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHDDODKMLMF Clone()
	{
		return new OHDDODKMLMF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
