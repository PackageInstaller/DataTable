using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOPBKOGNFJI : IMessage<OOPBKOGNFJI>, IMessage, IEquatable<OOPBKOGNFJI>, IDeepCloneable<OOPBKOGNFJI>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class PAHEAONJDJP
	{
		public sealed class LFNKPPBHHHM : IMessage<LFNKPPBHHHM>, IMessage, IEquatable<LFNKPPBHHHM>, IDeepCloneable<LFNKPPBHHHM>, IBufferMessage
		{
			private static readonly MessageParser<LFNKPPBHHHM> MMNJJHHIGGP = new MessageParser<LFNKPPBHHHM>(() => new LFNKPPBHHHM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CPLJDPDEIIG = 1;

			private LGNFKOAIFEJ DCEMLABEFME;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LFNKPPBHHHM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LGNFKOAIFEJ KDNKOHIIHFB
			{
				get
				{
					return DCEMLABEFME;
				}
				set
				{
					DCEMLABEFME = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LFNKPPBHHHM()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LFNKPPBHHHM);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LFNKPPBHHHM Clone()
			{
				return new LFNKPPBHHHM(this);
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						KDNKOHIIHFB = (LGNFKOAIFEJ)NJLELAOLJLP.ReadEnum();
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
			public bool Equals(LFNKPPBHHHM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KDNKOHIIHFB != FAGMGGJEEDO.KDNKOHIIHFB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(LFNKPPBHHHM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KDNKOHIIHFB != LGNFKOAIFEJ.RoomStart)
					{
						KDNKOHIIHFB = FAGMGGJEEDO.KDNKOHIIHFB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KDNKOHIIHFB != LGNFKOAIFEJ.RoomStart)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)KDNKOHIIHFB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LFNKPPBHHHM(LFNKPPBHHHM FAGMGGJEEDO)
				: this()
			{
				DCEMLABEFME = FAGMGGJEEDO.DCEMLABEFME;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KDNKOHIIHFB != LGNFKOAIFEJ.RoomStart)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KDNKOHIIHFB);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (KDNKOHIIHFB != LGNFKOAIFEJ.RoomStart)
				{
					num ^= KDNKOHIIHFB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class NPHCDIPCGLG : IMessage<NPHCDIPCGLG>, IMessage, IEquatable<NPHCDIPCGLG>, IDeepCloneable<NPHCDIPCGLG>, IBufferMessage
		{
			private static readonly MessageParser<NPHCDIPCGLG> MMNJJHHIGGP = new MessageParser<NPHCDIPCGLG>(() => new NPHCDIPCGLG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AKIFFNPPAFG = 1;

			private uint NKIIGPDIHGH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NPHCDIPCGLG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EAANPPOHHHH
			{
				get
				{
					return NKIIGPDIHGH;
				}
				set
				{
					NKIIGPDIHGH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NPHCDIPCGLG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NPHCDIPCGLG Clone()
			{
				return new NPHCDIPCGLG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (EAANPPOHHHH != 0)
				{
					num ^= EAANPPOHHHH.GetHashCode();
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
				if (EAANPPOHHHH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EAANPPOHHHH);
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						EAANPPOHHHH = NJLELAOLJLP.ReadUInt32();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EAANPPOHHHH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(EAANPPOHHHH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NPHCDIPCGLG(NPHCDIPCGLG FAGMGGJEEDO)
				: this()
			{
				NKIIGPDIHGH = FAGMGGJEEDO.NKIIGPDIHGH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NPHCDIPCGLG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EAANPPOHHHH != FAGMGGJEEDO.EAANPPOHHHH)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NPHCDIPCGLG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.EAANPPOHHHH != 0)
					{
						EAANPPOHHHH = FAGMGGJEEDO.EAANPPOHHHH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NPHCDIPCGLG()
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

		public sealed class AOEAIOEBIGO : IMessage<AOEAIOEBIGO>, IMessage, IEquatable<AOEAIOEBIGO>, IDeepCloneable<AOEAIOEBIGO>, IBufferMessage
		{
			private static readonly MessageParser<AOEAIOEBIGO> MMNJJHHIGGP = new MessageParser<AOEAIOEBIGO>(() => new AOEAIOEBIGO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PONOKGEPKOG = 1;

			private uint ANKENFMPIKA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AOEAIOEBIGO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AOEAIOEBIGO()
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
			public AOEAIOEBIGO(AOEAIOEBIGO FAGMGGJEEDO)
				: this()
			{
				ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KKKCENBMFKI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AOEAIOEBIGO Clone()
			{
				return new AOEAIOEBIGO(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (KKKCENBMFKI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AOEAIOEBIGO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KKKCENBMFKI != 0)
					{
						KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(AOEAIOEBIGO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AOEAIOEBIGO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (KKKCENBMFKI != 0)
				{
					num ^= KKKCENBMFKI.GetHashCode();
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class JNOLFJNLGII : IMessage<JNOLFJNLGII>, IMessage, IEquatable<JNOLFJNLGII>, IDeepCloneable<JNOLFJNLGII>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class GFMDPNIMGHD
			{
				public enum LAIHBOFELLN
				{
					[OriginalName("HP")]
					Hp,
					[OriginalName("Defend")]
					Defend,
					[OriginalName("Attack")]
					Attack,
					[OriginalName("BuffAttr")]
					BuffAttr,
					[OriginalName("SupportAttr")]
					SupportAttr
				}
			}

			private static readonly MessageParser<JNOLFJNLGII> MMNJJHHIGGP = new MessageParser<JNOLFJNLGII>(() => new JNOLFJNLGII());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HPFJDBMKMJL = 1;

			private GFMDPNIMGHD.LAIHBOFELLN HAOLLHCHLLG;

			public const int GEEFBNHAMAE = 2;

			private uint OAADBNKJJGA;

			public const int JKNKJDBGCHN = 3;

			private EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH CNIAABIPPLO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JNOLFJNLGII> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GFMDPNIMGHD.LAIHBOFELLN HDCHGNJBKCA
			{
				get
				{
					return HAOLLHCHLLG;
				}
				set
				{
					HAOLLHCHLLG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GPHDMMAGAFF
			{
				get
				{
					return OAADBNKJJGA;
				}
				set
				{
					OAADBNKJJGA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH PDOLPJECFBP
			{
				get
				{
					return CNIAABIPPLO;
				}
				set
				{
					CNIAABIPPLO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JNOLFJNLGII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HDCHGNJBKCA != GFMDPNIMGHD.LAIHBOFELLN.Hp)
					{
						HDCHGNJBKCA = FAGMGGJEEDO.HDCHGNJBKCA;
					}
					if (FAGMGGJEEDO.GPHDMMAGAFF != 0)
					{
						GPHDMMAGAFF = FAGMGGJEEDO.GPHDMMAGAFF;
					}
					if (FAGMGGJEEDO.PDOLPJECFBP != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
					{
						PDOLPJECFBP = FAGMGGJEEDO.PDOLPJECFBP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JNOLFJNLGII Clone()
			{
				return new JNOLFJNLGII(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JNOLFJNLGII FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HDCHGNJBKCA != FAGMGGJEEDO.HDCHGNJBKCA)
				{
					return false;
				}
				if (GPHDMMAGAFF != FAGMGGJEEDO.GPHDMMAGAFF)
				{
					return false;
				}
				if (PDOLPJECFBP != FAGMGGJEEDO.PDOLPJECFBP)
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
				if (HDCHGNJBKCA != GFMDPNIMGHD.LAIHBOFELLN.Hp)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)HDCHGNJBKCA);
				}
				if (GPHDMMAGAFF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GPHDMMAGAFF);
				}
				if (PDOLPJECFBP != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)PDOLPJECFBP);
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
				if (HDCHGNJBKCA != GFMDPNIMGHD.LAIHBOFELLN.Hp)
				{
					num ^= HDCHGNJBKCA.GetHashCode();
				}
				if (GPHDMMAGAFF != 0)
				{
					num ^= GPHDMMAGAFF.GetHashCode();
				}
				if (PDOLPJECFBP != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
				{
					num ^= PDOLPJECFBP.GetHashCode();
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
						HDCHGNJBKCA = (GFMDPNIMGHD.LAIHBOFELLN)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						GPHDMMAGAFF = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						PDOLPJECFBP = (EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JNOLFJNLGII(JNOLFJNLGII FAGMGGJEEDO)
				: this()
			{
				HAOLLHCHLLG = FAGMGGJEEDO.HAOLLHCHLLG;
				OAADBNKJJGA = FAGMGGJEEDO.OAADBNKJJGA;
				CNIAABIPPLO = FAGMGGJEEDO.CNIAABIPPLO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JNOLFJNLGII()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HDCHGNJBKCA != GFMDPNIMGHD.LAIHBOFELLN.Hp)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)HDCHGNJBKCA);
				}
				if (GPHDMMAGAFF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(GPHDMMAGAFF);
				}
				if (PDOLPJECFBP != EOABJIMPKEG.BLBLHDMDEPF.FPBKGKIEMIH.Atk)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)PDOLPJECFBP);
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
				return Equals(FAGMGGJEEDO as JNOLFJNLGII);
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
		}

		public sealed class IOGMIEJCBJP : IMessage<IOGMIEJCBJP>, IMessage, IEquatable<IOGMIEJCBJP>, IDeepCloneable<IOGMIEJCBJP>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class JOIBHJNJEDK
			{
				public enum BNNPJGBEPHG
				{
					[OriginalName("fail")]
					Fail,
					[OriginalName("success")]
					Success
				}
			}

			private static readonly MessageParser<IOGMIEJCBJP> MMNJJHHIGGP = new MessageParser<IOGMIEJCBJP>(() => new IOGMIEJCBJP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JBEJHFCMLMN = 1;

			private long MJCDHJFGGIO;

			public const int MEAENEFMBJF = 2;

			private long OMBCKEHEBIA;

			public const int OHDLDDKACKN = 3;

			private JOIBHJNJEDK.BNNPJGBEPHG OHEKKFEFIIN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IOGMIEJCBJP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long MEGFONCMLPG
			{
				get
				{
					return MJCDHJFGGIO;
				}
				set
				{
					MJCDHJFGGIO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long KDLJJLLPCEH
			{
				get
				{
					return OMBCKEHEBIA;
				}
				set
				{
					OMBCKEHEBIA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JOIBHJNJEDK.BNNPJGBEPHG KMJFHKHIHJC
			{
				get
				{
					return OHEKKFEFIIN;
				}
				set
				{
					OHEKKFEFIIN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IOGMIEJCBJP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IOGMIEJCBJP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
				{
					return false;
				}
				if (KDLJJLLPCEH != FAGMGGJEEDO.KDLJJLLPCEH)
				{
					return false;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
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
						MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
						break;
					case 16u:
						KDLJJLLPCEH = NJLELAOLJLP.ReadInt64();
						break;
					case 24u:
						KMJFHKHIHJC = (JOIBHJNJEDK.BNNPJGBEPHG)NJLELAOLJLP.ReadEnum();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MEGFONCMLPG != 0L)
				{
					num ^= MEGFONCMLPG.GetHashCode();
				}
				if (KDLJJLLPCEH != 0L)
				{
					num ^= KDLJJLLPCEH.GetHashCode();
				}
				if (KMJFHKHIHJC != JOIBHJNJEDK.BNNPJGBEPHG.Fail)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IOGMIEJCBJP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
					{
						MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
					}
					if (FAGMGGJEEDO.KDLJJLLPCEH != 0L)
					{
						KDLJJLLPCEH = FAGMGGJEEDO.KDLJJLLPCEH;
					}
					if (FAGMGGJEEDO.KMJFHKHIHJC != JOIBHJNJEDK.BNNPJGBEPHG.Fail)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IOGMIEJCBJP()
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
				if (MEGFONCMLPG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
				}
				if (KDLJJLLPCEH != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(KDLJJLLPCEH);
				}
				if (KMJFHKHIHJC != JOIBHJNJEDK.BNNPJGBEPHG.Fail)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IOGMIEJCBJP(IOGMIEJCBJP FAGMGGJEEDO)
				: this()
			{
				MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
				OMBCKEHEBIA = FAGMGGJEEDO.OMBCKEHEBIA;
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IOGMIEJCBJP Clone()
			{
				return new IOGMIEJCBJP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MEGFONCMLPG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
				}
				if (KDLJJLLPCEH != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt64(KDLJJLLPCEH);
				}
				if (KMJFHKHIHJC != JOIBHJNJEDK.BNNPJGBEPHG.Fail)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
				}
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class BEOFMNADELM : IMessage<BEOFMNADELM>, IMessage, IEquatable<BEOFMNADELM>, IDeepCloneable<BEOFMNADELM>, IBufferMessage
		{
			public enum ENBIFHGDNKP
			{
				None = 0,
				State = 3,
				Property = 4,
				Buff = 5,
				Dead = 6,
				SkillUnlock = 7,
				NewUnit = 8
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class MKMKNHAIEIC
			{
				public sealed class NABCNMEOEMB : IMessage<NABCNMEOEMB>, IMessage, IEquatable<NABCNMEOEMB>, IDeepCloneable<NABCNMEOEMB>, IBufferMessage
				{
					private static readonly MessageParser<NABCNMEOEMB> MMNJJHHIGGP = new MessageParser<NABCNMEOEMB>(() => new NABCNMEOEMB());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LHJBCCHLLHB = 1;

					private DHJHMENFJOF OABFILPBLDD;

					public const int PMLCLDEGOLH = 2;

					private uint MPPPJKIKKHK;

					public const int OLLOBBHPNKM = 3;

					private uint CBOAIEEOBNM;

					public const int BJDGGEFLBFF = 4;

					private uint AMNPIGBKFCJ;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<NABCNMEOEMB> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => BEOFMNADELM.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public DHJHMENFJOF BFNMHCFDELN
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
					public uint GNJKGBELHGP
					{
						get
						{
							return MPPPJKIKKHK;
						}
						set
						{
							MPPPJKIKKHK = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint EOHFODJLHEL
					{
						get
						{
							return CBOAIEEOBNM;
						}
						set
						{
							CBOAIEEOBNM = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint BHHDFGNPJGE
					{
						get
						{
							return AMNPIGBKFCJ;
						}
						set
						{
							AMNPIGBKFCJ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NABCNMEOEMB(NABCNMEOEMB FAGMGGJEEDO)
						: this()
					{
						OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
						MPPPJKIKKHK = FAGMGGJEEDO.MPPPJKIKKHK;
						CBOAIEEOBNM = FAGMGGJEEDO.CBOAIEEOBNM;
						AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BFNMHCFDELN != DHJHMENFJOF.JustCalled)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
						}
						if (GNJKGBELHGP != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(GNJKGBELHGP);
						}
						if (EOHFODJLHEL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(EOHFODJLHEL);
						}
						if (BHHDFGNPJGE != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(NABCNMEOEMB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
						{
							return false;
						}
						if (GNJKGBELHGP != FAGMGGJEEDO.GNJKGBELHGP)
						{
							return false;
						}
						if (EOHFODJLHEL != FAGMGGJEEDO.EOHFODJLHEL)
						{
							return false;
						}
						if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public NABCNMEOEMB()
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as NABCNMEOEMB);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (BFNMHCFDELN != DHJHMENFJOF.JustCalled)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
						}
						if (GNJKGBELHGP != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(GNJKGBELHGP);
						}
						if (EOHFODJLHEL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(EOHFODJLHEL);
						}
						if (BHHDFGNPJGE != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NABCNMEOEMB Clone()
					{
						return new NABCNMEOEMB(this);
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
								BFNMHCFDELN = (DHJHMENFJOF)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								GNJKGBELHGP = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								EOHFODJLHEL = NJLELAOLJLP.ReadUInt32();
								break;
							case 32u:
								BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (BFNMHCFDELN != DHJHMENFJOF.JustCalled)
						{
							num ^= BFNMHCFDELN.GetHashCode();
						}
						if (GNJKGBELHGP != 0)
						{
							num ^= GNJKGBELHGP.GetHashCode();
						}
						if (EOHFODJLHEL != 0)
						{
							num ^= EOHFODJLHEL.GetHashCode();
						}
						if (BHHDFGNPJGE != 0)
						{
							num ^= BHHDFGNPJGE.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(NABCNMEOEMB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BFNMHCFDELN != DHJHMENFJOF.JustCalled)
							{
								BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
							}
							if (FAGMGGJEEDO.GNJKGBELHGP != 0)
							{
								GNJKGBELHGP = FAGMGGJEEDO.GNJKGBELHGP;
							}
							if (FAGMGGJEEDO.EOHFODJLHEL != 0)
							{
								EOHFODJLHEL = FAGMGGJEEDO.EOHFODJLHEL;
							}
							if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
							{
								BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}
				}

				public sealed class DEJJPONCKMF : IMessage<DEJJPONCKMF>, IMessage, IEquatable<DEJJPONCKMF>, IDeepCloneable<DEJJPONCKMF>, IBufferMessage
				{
					private static readonly MessageParser<DEJJPONCKMF> MMNJJHHIGGP = new MessageParser<DEJJPONCKMF>(() => new DEJJPONCKMF());

					private UnknownFieldSet KJKHBLOGOJI;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<DEJJPONCKMF> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => BEOFMNADELM.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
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
					public DEJJPONCKMF()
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
					void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
					{
						uint num;
						while ((num = NJLELAOLJLP.ReadTag()) != 0)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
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
					public DEJJPONCKMF(DEJJPONCKMF FAGMGGJEEDO)
						: this()
					{
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as DEJJPONCKMF);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(DEJJPONCKMF FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(DEJJPONCKMF FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public DEJJPONCKMF Clone()
					{
						return new DEJJPONCKMF(this);
					}
				}

				public sealed class HIOMNBAFEGG : IMessage<HIOMNBAFEGG>, IMessage, IEquatable<HIOMNBAFEGG>, IDeepCloneable<HIOMNBAFEGG>, IBufferMessage
				{
					private static readonly MessageParser<HIOMNBAFEGG> MMNJJHHIGGP = new MessageParser<HIOMNBAFEGG>(() => new HIOMNBAFEGG());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DLFFILOFFON = 1;

					private uint LIJGMACMOMD;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<HIOMNBAFEGG> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => BEOFMNADELM.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint MMLPFCPBHDF
					{
						get
						{
							return LIJGMACMOMD;
						}
						set
						{
							LIJGMACMOMD = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(HIOMNBAFEGG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.MMLPFCPBHDF != 0)
							{
								MMLPFCPBHDF = FAGMGGJEEDO.MMLPFCPBHDF;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public HIOMNBAFEGG(HIOMNBAFEGG FAGMGGJEEDO)
						: this()
					{
						LIJGMACMOMD = FAGMGGJEEDO.LIJGMACMOMD;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (MMLPFCPBHDF != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(MMLPFCPBHDF);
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as HIOMNBAFEGG);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (MMLPFCPBHDF != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(MMLPFCPBHDF);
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (MMLPFCPBHDF != 0)
						{
							num ^= MMLPFCPBHDF.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public HIOMNBAFEGG Clone()
					{
						return new HIOMNBAFEGG(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(HIOMNBAFEGG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (MMLPFCPBHDF != FAGMGGJEEDO.MMLPFCPBHDF)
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
							if (num != 8)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								MMLPFCPBHDF = NJLELAOLJLP.ReadUInt32();
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public HIOMNBAFEGG()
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

				public sealed class IGDDBPOCPAI : IMessage<IGDDBPOCPAI>, IMessage, IEquatable<IGDDBPOCPAI>, IDeepCloneable<IGDDBPOCPAI>, IBufferMessage
				{
					private static readonly MessageParser<IGDDBPOCPAI> MMNJJHHIGGP = new MessageParser<IGDDBPOCPAI>(() => new IGDDBPOCPAI());

					private UnknownFieldSet KJKHBLOGOJI;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<IGDDBPOCPAI> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => BEOFMNADELM.AJBGJDMNCDO.NestedTypes.get_Item(3);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
					{
						uint num;
						while ((num = NJLELAOLJLP.ReadTag()) != 0)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public IGDDBPOCPAI(IGDDBPOCPAI FAGMGGJEEDO)
						: this()
					{
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as IGDDBPOCPAI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public IGDDBPOCPAI()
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
					public bool Equals(IGDDBPOCPAI FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IGDDBPOCPAI Clone()
					{
						return new IGDDBPOCPAI(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(IGDDBPOCPAI FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}
				}
			}

			private static readonly MessageParser<BEOFMNADELM> MMNJJHHIGGP = new MessageParser<BEOFMNADELM>(() => new BEOFMNADELM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JBEJHFCMLMN = 1;

			private long MJCDHJFGGIO;

			public const int ANHEJGGPGEF = 2;

			private uint NJLOIHHEDON;

			public const int LHJBCCHLLHB = 3;

			public const int HKLELLBJJIJ = 4;

			public const int AFDLJKJACPF = 5;

			public const int HNOBNMPLFDL = 6;

			public const int FCJDELAKHDE = 7;

			public const int BGEGENGDIGK = 8;

			private object ADCPJPLDBEE;

			private ENBIFHGDNKP FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BEOFMNADELM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long MEGFONCMLPG
			{
				get
				{
					return MJCDHJFGGIO;
				}
				set
				{
					MJCDHJFGGIO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KPKKJEPOBKD
			{
				get
				{
					return NJLOIHHEDON;
				}
				set
				{
					NJLOIHHEDON = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MKMKNHAIEIC.NABCNMEOEMB BFNMHCFDELN
			{
				get
				{
					if (FMJKOJJGBMA != ENBIFHGDNKP.State)
					{
						return null;
					}
					return (MKMKNHAIEIC.NABCNMEOEMB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? ENBIFHGDNKP.State : ENBIFHGDNKP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JNOLFJNLGII OPPJLAANDMD
			{
				get
				{
					if (FMJKOJJGBMA != ENBIFHGDNKP.Property)
					{
						return null;
					}
					return (JNOLFJNLGII)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? ENBIFHGDNKP.Property : ENBIFHGDNKP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MKMKNHAIEIC.DEJJPONCKMF JECALPKCGAH
			{
				get
				{
					if (FMJKOJJGBMA != ENBIFHGDNKP.Buff)
					{
						return null;
					}
					return (MKMKNHAIEIC.DEJJPONCKMF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? ENBIFHGDNKP.Buff : ENBIFHGDNKP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MKMKNHAIEIC.HIOMNBAFEGG DHBMJMFFEKP
			{
				get
				{
					if (FMJKOJJGBMA != ENBIFHGDNKP.Dead)
					{
						return null;
					}
					return (MKMKNHAIEIC.HIOMNBAFEGG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? ENBIFHGDNKP.Dead : ENBIFHGDNKP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MKMKNHAIEIC.IGDDBPOCPAI OGMGGKHICJH
			{
				get
				{
					if (FMJKOJJGBMA != ENBIFHGDNKP.SkillUnlock)
					{
						return null;
					}
					return (MKMKNHAIEIC.IGDDBPOCPAI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? ENBIFHGDNKP.SkillUnlock : ENBIFHGDNKP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EOABJIMPKEG DDAEIICDPNN
			{
				get
				{
					if (FMJKOJJGBMA != ENBIFHGDNKP.NewUnit)
					{
						return null;
					}
					return (EOABJIMPKEG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? ENBIFHGDNKP.NewUnit : ENBIFHGDNKP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ENBIFHGDNKP OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BEOFMNADELM);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (MEGFONCMLPG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
				}
				if (KPKKJEPOBKD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.State)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Property)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OPPJLAANDMD);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Buff)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Dead)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DHBMJMFFEKP);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.SkillUnlock)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OGMGGKHICJH);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.NewUnit)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DDAEIICDPNN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BEOFMNADELM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
				{
					MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
				}
				if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
				{
					KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case ENBIFHGDNKP.State:
					if (BFNMHCFDELN == null)
					{
						BFNMHCFDELN = new MKMKNHAIEIC.NABCNMEOEMB();
					}
					BFNMHCFDELN.MergeFrom(FAGMGGJEEDO.BFNMHCFDELN);
					break;
				case ENBIFHGDNKP.Property:
					if (OPPJLAANDMD == null)
					{
						OPPJLAANDMD = new JNOLFJNLGII();
					}
					OPPJLAANDMD.MergeFrom(FAGMGGJEEDO.OPPJLAANDMD);
					break;
				case ENBIFHGDNKP.Buff:
					if (JECALPKCGAH == null)
					{
						JECALPKCGAH = new MKMKNHAIEIC.DEJJPONCKMF();
					}
					JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
					break;
				case ENBIFHGDNKP.Dead:
					if (DHBMJMFFEKP == null)
					{
						DHBMJMFFEKP = new MKMKNHAIEIC.HIOMNBAFEGG();
					}
					DHBMJMFFEKP.MergeFrom(FAGMGGJEEDO.DHBMJMFFEKP);
					break;
				case ENBIFHGDNKP.SkillUnlock:
					if (OGMGGKHICJH == null)
					{
						OGMGGKHICJH = new MKMKNHAIEIC.IGDDBPOCPAI();
					}
					OGMGGKHICJH.MergeFrom(FAGMGGJEEDO.OGMGGKHICJH);
					break;
				case ENBIFHGDNKP.NewUnit:
					if (DDAEIICDPNN == null)
					{
						DDAEIICDPNN = new EOABJIMPKEG();
					}
					DDAEIICDPNN.MergeFrom(FAGMGGJEEDO.DDAEIICDPNN);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (MEGFONCMLPG != 0L)
				{
					num ^= MEGFONCMLPG.GetHashCode();
				}
				if (KPKKJEPOBKD != 0)
				{
					num ^= KPKKJEPOBKD.GetHashCode();
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.State)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Property)
				{
					num ^= OPPJLAANDMD.GetHashCode();
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Buff)
				{
					num ^= JECALPKCGAH.GetHashCode();
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Dead)
				{
					num ^= DHBMJMFFEKP.GetHashCode();
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.SkillUnlock)
				{
					num ^= OGMGGKHICJH.GetHashCode();
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.NewUnit)
				{
					num ^= DDAEIICDPNN.GetHashCode();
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MEGFONCMLPG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
				}
				if (KPKKJEPOBKD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.State)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Property)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(OPPJLAANDMD);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Buff)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.Dead)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(DHBMJMFFEKP);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.SkillUnlock)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(OGMGGKHICJH);
				}
				if (FMJKOJJGBMA == ENBIFHGDNKP.NewUnit)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(DDAEIICDPNN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = ENBIFHGDNKP.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BEOFMNADELM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
				{
					return false;
				}
				if (KPKKJEPOBKD != FAGMGGJEEDO.KPKKJEPOBKD)
				{
					return false;
				}
				if (!object.Equals(BFNMHCFDELN, FAGMGGJEEDO.BFNMHCFDELN))
				{
					return false;
				}
				if (!object.Equals(OPPJLAANDMD, FAGMGGJEEDO.OPPJLAANDMD))
				{
					return false;
				}
				if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
				{
					return false;
				}
				if (!object.Equals(DHBMJMFFEKP, FAGMGGJEEDO.DHBMJMFFEKP))
				{
					return false;
				}
				if (!object.Equals(OGMGGKHICJH, FAGMGGJEEDO.OGMGGKHICJH))
				{
					return false;
				}
				if (!object.Equals(DDAEIICDPNN, FAGMGGJEEDO.DDAEIICDPNN))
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
			public BEOFMNADELM()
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
			public BEOFMNADELM(BEOFMNADELM FAGMGGJEEDO)
				: this()
			{
				MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
				NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case ENBIFHGDNKP.State:
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN.Clone();
					break;
				case ENBIFHGDNKP.Property:
					OPPJLAANDMD = FAGMGGJEEDO.OPPJLAANDMD.Clone();
					break;
				case ENBIFHGDNKP.Buff:
					JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
					break;
				case ENBIFHGDNKP.Dead:
					DHBMJMFFEKP = FAGMGGJEEDO.DHBMJMFFEKP.Clone();
					break;
				case ENBIFHGDNKP.SkillUnlock:
					OGMGGKHICJH = FAGMGGJEEDO.OGMGGKHICJH.Clone();
					break;
				case ENBIFHGDNKP.NewUnit:
					DDAEIICDPNN = FAGMGGJEEDO.DDAEIICDPNN.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
						break;
					case 16u:
						KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
					{
						MKMKNHAIEIC.NABCNMEOEMB nABCNMEOEMB = new MKMKNHAIEIC.NABCNMEOEMB();
						if (FMJKOJJGBMA == ENBIFHGDNKP.State)
						{
							nABCNMEOEMB.MergeFrom(BFNMHCFDELN);
						}
						NJLELAOLJLP.ReadMessage(nABCNMEOEMB);
						BFNMHCFDELN = nABCNMEOEMB;
						break;
					}
					case 34u:
					{
						JNOLFJNLGII jNOLFJNLGII = new JNOLFJNLGII();
						if (FMJKOJJGBMA == ENBIFHGDNKP.Property)
						{
							jNOLFJNLGII.MergeFrom(OPPJLAANDMD);
						}
						NJLELAOLJLP.ReadMessage(jNOLFJNLGII);
						OPPJLAANDMD = jNOLFJNLGII;
						break;
					}
					case 42u:
					{
						MKMKNHAIEIC.DEJJPONCKMF dEJJPONCKMF = new MKMKNHAIEIC.DEJJPONCKMF();
						if (FMJKOJJGBMA == ENBIFHGDNKP.Buff)
						{
							dEJJPONCKMF.MergeFrom(JECALPKCGAH);
						}
						NJLELAOLJLP.ReadMessage(dEJJPONCKMF);
						JECALPKCGAH = dEJJPONCKMF;
						break;
					}
					case 50u:
					{
						MKMKNHAIEIC.HIOMNBAFEGG hIOMNBAFEGG = new MKMKNHAIEIC.HIOMNBAFEGG();
						if (FMJKOJJGBMA == ENBIFHGDNKP.Dead)
						{
							hIOMNBAFEGG.MergeFrom(DHBMJMFFEKP);
						}
						NJLELAOLJLP.ReadMessage(hIOMNBAFEGG);
						DHBMJMFFEKP = hIOMNBAFEGG;
						break;
					}
					case 58u:
					{
						MKMKNHAIEIC.IGDDBPOCPAI iGDDBPOCPAI = new MKMKNHAIEIC.IGDDBPOCPAI();
						if (FMJKOJJGBMA == ENBIFHGDNKP.SkillUnlock)
						{
							iGDDBPOCPAI.MergeFrom(OGMGGKHICJH);
						}
						NJLELAOLJLP.ReadMessage(iGDDBPOCPAI);
						OGMGGKHICJH = iGDDBPOCPAI;
						break;
					}
					case 66u:
					{
						EOABJIMPKEG eOABJIMPKEG = new EOABJIMPKEG();
						if (FMJKOJJGBMA == ENBIFHGDNKP.NewUnit)
						{
							eOABJIMPKEG.MergeFrom(DDAEIICDPNN);
						}
						NJLELAOLJLP.ReadMessage(eOABJIMPKEG);
						DDAEIICDPNN = eOABJIMPKEG;
						break;
					}
					}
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEOFMNADELM Clone()
			{
				return new BEOFMNADELM(this);
			}
		}

		public sealed class COKIONCNPEI : IMessage<COKIONCNPEI>, IMessage, IEquatable<COKIONCNPEI>, IDeepCloneable<COKIONCNPEI>, IBufferMessage
		{
			public enum LHNFKLLANGE
			{
				None = 0,
				Energy = 2,
				Round = 3,
				Cemetery = 5,
				Tactical = 6,
				Property = 7,
				TaskPointCanSet = 8,
				TaskptStatusChg = 9,
				ExchangeCard = 10,
				ChgcardStatusChg = 11,
				UnitRevive = 12,
				DrawHandCard = 13,
				DrawTaskCard = 14
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class POPJJKAFDMF
			{
				public sealed class OIGNEJLFJHP : IMessage<OIGNEJLFJHP>, IMessage, IEquatable<OIGNEJLFJHP>, IDeepCloneable<OIGNEJLFJHP>, IBufferMessage
				{
					private static readonly MessageParser<OIGNEJLFJHP> MMNJJHHIGGP = new MessageParser<OIGNEJLFJHP>(() => new OIGNEJLFJHP());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MKGGCEPFDDA = 1;

					private GDLKHMMGMAF.OONAIACGBMD.BAKHNFDHEKH FHMIOBNNBNI;

					public const int GEEFBNHAMAE = 2;

					private uint OAADBNKJJGA;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<OIGNEJLFJHP> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public GDLKHMMGMAF.OONAIACGBMD.BAKHNFDHEKH BLOIKKNKODN
					{
						get
						{
							return FHMIOBNNBNI;
						}
						set
						{
							FHMIOBNNBNI = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint GPHDMMAGAFF
					{
						get
						{
							return OAADBNKJJGA;
						}
						set
						{
							OAADBNKJJGA = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OIGNEJLFJHP()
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
					public void MergeFrom(OIGNEJLFJHP FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BLOIKKNKODN != GDLKHMMGMAF.OONAIACGBMD.BAKHNFDHEKH.Normal)
							{
								BLOIKKNKODN = FAGMGGJEEDO.BLOIKKNKODN;
							}
							if (FAGMGGJEEDO.GPHDMMAGAFF != 0)
							{
								GPHDMMAGAFF = FAGMGGJEEDO.GPHDMMAGAFF;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(OIGNEJLFJHP FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BLOIKKNKODN != FAGMGGJEEDO.BLOIKKNKODN)
						{
							return false;
						}
						if (GPHDMMAGAFF != FAGMGGJEEDO.GPHDMMAGAFF)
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
						if (BLOIKKNKODN != GDLKHMMGMAF.OONAIACGBMD.BAKHNFDHEKH.Normal)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)BLOIKKNKODN);
						}
						if (GPHDMMAGAFF != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(GPHDMMAGAFF);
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
								BLOIKKNKODN = (GDLKHMMGMAF.OONAIACGBMD.BAKHNFDHEKH)NJLELAOLJLP.ReadEnum();
								break;
							case 16u:
								GPHDMMAGAFF = NJLELAOLJLP.ReadUInt32();
								break;
							}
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (BLOIKKNKODN != GDLKHMMGMAF.OONAIACGBMD.BAKHNFDHEKH.Normal)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)BLOIKKNKODN);
						}
						if (GPHDMMAGAFF != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(GPHDMMAGAFF);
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as OIGNEJLFJHP);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (BLOIKKNKODN != GDLKHMMGMAF.OONAIACGBMD.BAKHNFDHEKH.Normal)
						{
							num ^= BLOIKKNKODN.GetHashCode();
						}
						if (GPHDMMAGAFF != 0)
						{
							num ^= GPHDMMAGAFF.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OIGNEJLFJHP(OIGNEJLFJHP FAGMGGJEEDO)
						: this()
					{
						FHMIOBNNBNI = FAGMGGJEEDO.FHMIOBNNBNI;
						OAADBNKJJGA = FAGMGGJEEDO.OAADBNKJJGA;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OIGNEJLFJHP Clone()
					{
						return new OIGNEJLFJHP(this);
					}
				}

				public sealed class BBCALPDPNCB : IMessage<BBCALPDPNCB>, IMessage, IEquatable<BBCALPDPNCB>, IDeepCloneable<BBCALPDPNCB>, IBufferMessage
				{
					private static readonly MessageParser<BBCALPDPNCB> MMNJJHHIGGP = new MessageParser<BBCALPDPNCB>(() => new BBCALPDPNCB());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int PONOKGEPKOG = 1;

					private uint ANKENFMPIKA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BBCALPDPNCB> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BBCALPDPNCB);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BBCALPDPNCB(BBCALPDPNCB FAGMGGJEEDO)
						: this()
					{
						ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KKKCENBMFKI != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(BBCALPDPNCB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.KKKCENBMFKI != 0)
							{
								KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BBCALPDPNCB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BBCALPDPNCB Clone()
					{
						return new BBCALPDPNCB(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BBCALPDPNCB()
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
					public int CalculateSize()
					{
						int num = 0;
						if (KKKCENBMFKI != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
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
						if (KKKCENBMFKI != 0)
						{
							num ^= KKKCENBMFKI.GetHashCode();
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
							if (num != 8)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
							}
						}
					}
				}

				public sealed class LMGKNNKMCPJ : IMessage<LMGKNNKMCPJ>, IMessage, IEquatable<LMGKNNKMCPJ>, IDeepCloneable<LMGKNNKMCPJ>, IBufferMessage
				{
					private static readonly MessageParser<LMGKNNKMCPJ> MMNJJHHIGGP = new MessageParser<LMGKNNKMCPJ>(() => new LMGKNNKMCPJ());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int CBDKANIEJJC = 1;

					private static readonly MapField<uint, uint>.Codec LIIINDMBGHI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

					private readonly MapField<uint, uint> LDJBBOBCAPM = new MapField<uint, uint>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<LMGKNNKMCPJ> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MapField<uint, uint> MCACIJBFFEH => LDJBBOBCAPM;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as LMGKNNKMCPJ);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						LDJBBOBCAPM.WriteTo(ref PIDKCNDGKEF, LIIINDMBGHI);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LMGKNNKMCPJ()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= MCACIJBFFEH.GetHashCode();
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(LMGKNNKMCPJ FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							LDJBBOBCAPM.Add(FAGMGGJEEDO.LDJBBOBCAPM);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						num += LDJBBOBCAPM.CalculateSize(LIIINDMBGHI);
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
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(LMGKNNKMCPJ FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!MCACIJBFFEH.Equals(FAGMGGJEEDO.MCACIJBFFEH))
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
							if (num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								LDJBBOBCAPM.AddEntriesFrom(ref NJLELAOLJLP, LIIINDMBGHI);
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LMGKNNKMCPJ Clone()
					{
						return new LMGKNNKMCPJ(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LMGKNNKMCPJ(LMGKNNKMCPJ FAGMGGJEEDO)
						: this()
					{
						LDJBBOBCAPM = FAGMGGJEEDO.LDJBBOBCAPM.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class BKAALAPDAOL : IMessage<BKAALAPDAOL>, IMessage, IEquatable<BKAALAPDAOL>, IDeepCloneable<BKAALAPDAOL>, IBufferMessage
				{
					private static readonly MessageParser<BKAALAPDAOL> MMNJJHHIGGP = new MessageParser<BKAALAPDAOL>(() => new BKAALAPDAOL());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int ANHEJGGPGEF = 1;

					private uint NJLOIHHEDON;

					public const int JBEJHFCMLMN = 2;

					private long MJCDHJFGGIO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<BKAALAPDAOL> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(3);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[Obsolete]
					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint KPKKJEPOBKD
					{
						get
						{
							return NJLOIHHEDON;
						}
						set
						{
							NJLOIHHEDON = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public long MEGFONCMLPG
					{
						get
						{
							return MJCDHJFGGIO;
						}
						set
						{
							MJCDHJFGGIO = value;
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
						if (KPKKJEPOBKD != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
						}
						if (MEGFONCMLPG != 0L)
						{
							num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BKAALAPDAOL FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
							{
								KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
							}
							if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
							{
								MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BKAALAPDAOL);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BKAALAPDAOL Clone()
					{
						return new BKAALAPDAOL(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (KPKKJEPOBKD != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
						}
						if (MEGFONCMLPG != 0L)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
					public BKAALAPDAOL()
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
						if (KPKKJEPOBKD != 0)
						{
							num ^= KPKKJEPOBKD.GetHashCode();
						}
						if (MEGFONCMLPG != 0L)
						{
							num ^= MEGFONCMLPG.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(BKAALAPDAOL FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (KPKKJEPOBKD != FAGMGGJEEDO.KPKKJEPOBKD)
						{
							return false;
						}
						if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BKAALAPDAOL(BKAALAPDAOL FAGMGGJEEDO)
						: this()
					{
						NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
						MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
								KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
								break;
							}
						}
					}
				}

				public sealed class IHLMHLFKPNH : IMessage<IHLMHLFKPNH>, IMessage, IEquatable<IHLMHLFKPNH>, IDeepCloneable<IHLMHLFKPNH>, IBufferMessage
				{
					private static readonly MessageParser<IHLMHLFKPNH> MMNJJHHIGGP = new MessageParser<IHLMHLFKPNH>(() => new IHLMHLFKPNH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GFPNAFAMGMI = 1;

					private bool AMHHIOAINKN;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<IHLMHLFKPNH> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(4);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool OIFMFNLBGJA
					{
						get
						{
							return AMHHIOAINKN;
						}
						set
						{
							AMHHIOAINKN = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (OIFMFNLBGJA)
						{
							num ^= OIFMFNLBGJA.GetHashCode();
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
						if (OIFMFNLBGJA)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteBool(OIFMFNLBGJA);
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
						return Equals(FAGMGGJEEDO as IHLMHLFKPNH);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IHLMHLFKPNH()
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
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IHLMHLFKPNH Clone()
					{
						return new IHLMHLFKPNH(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(IHLMHLFKPNH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.OIFMFNLBGJA)
							{
								OIFMFNLBGJA = FAGMGGJEEDO.OIFMFNLBGJA;
							}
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
							if (num != 8)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								OIFMFNLBGJA = NJLELAOLJLP.ReadBool();
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(IHLMHLFKPNH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (OIFMFNLBGJA != FAGMGGJEEDO.OIFMFNLBGJA)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public IHLMHLFKPNH(IHLMHLFKPNH FAGMGGJEEDO)
						: this()
					{
						AMHHIOAINKN = FAGMGGJEEDO.AMHHIOAINKN;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (OIFMFNLBGJA)
						{
							num += 2;
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}
				}

				public sealed class AONPJKHFOAD : IMessage<AONPJKHFOAD>, IMessage, IEquatable<AONPJKHFOAD>, IDeepCloneable<AONPJKHFOAD>, IBufferMessage
				{
					private static readonly MessageParser<AONPJKHFOAD> MMNJJHHIGGP = new MessageParser<AONPJKHFOAD>(() => new AONPJKHFOAD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LPCCANIMBCO = 1;

					private static readonly MapField<uint, uint>.Codec LIFALDDGAPP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

					private readonly MapField<uint, uint> CICCIIPFKHJ = new MapField<uint, uint>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<AONPJKHFOAD> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(5);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public MapField<uint, uint> LCPFFGDHCPG => CICCIIPFKHJ;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AONPJKHFOAD(AONPJKHFOAD FAGMGGJEEDO)
						: this()
					{
						CICCIIPFKHJ = FAGMGGJEEDO.CICCIIPFKHJ.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as AONPJKHFOAD);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public AONPJKHFOAD Clone()
					{
						return new AONPJKHFOAD(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(AONPJKHFOAD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							CICCIIPFKHJ.Add(FAGMGGJEEDO.CICCIIPFKHJ);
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
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += CICCIIPFKHJ.CalculateSize(LIFALDDGAPP);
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						CICCIIPFKHJ.WriteTo(ref PIDKCNDGKEF, LIFALDDGAPP);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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
								CICCIIPFKHJ.AddEntriesFrom(ref NJLELAOLJLP, LIFALDDGAPP);
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(AONPJKHFOAD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!LCPFFGDHCPG.Equals(FAGMGGJEEDO.LCPFFGDHCPG))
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
						num ^= LCPFFGDHCPG.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AONPJKHFOAD()
					{
					}
				}

				public sealed class ABGFAJEKMDK : IMessage<ABGFAJEKMDK>, IMessage, IEquatable<ABGFAJEKMDK>, IDeepCloneable<ABGFAJEKMDK>, IBufferMessage
				{
					private static readonly MessageParser<ABGFAJEKMDK> MMNJJHHIGGP = new MessageParser<ABGFAJEKMDK>(() => new ABGFAJEKMDK());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GOIMIOBPBIJ = 1;

					private bool GMGKFOOLEOJ;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<ABGFAJEKMDK> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(6);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool BHJDAHJBDJC
					{
						get
						{
							return GMGKFOOLEOJ;
						}
						set
						{
							GMGKFOOLEOJ = value;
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
					public ABGFAJEKMDK(ABGFAJEKMDK FAGMGGJEEDO)
						: this()
					{
						GMGKFOOLEOJ = FAGMGGJEEDO.GMGKFOOLEOJ;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
					{
						uint num;
						while ((num = NJLELAOLJLP.ReadTag()) != 0)
						{
							if (num != 8)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								BHJDAHJBDJC = NJLELAOLJLP.ReadBool();
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(ABGFAJEKMDK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (BHJDAHJBDJC != FAGMGGJEEDO.BHJDAHJBDJC)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public ABGFAJEKMDK()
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
					public ABGFAJEKMDK Clone()
					{
						return new ABGFAJEKMDK(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(ABGFAJEKMDK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BHJDAHJBDJC)
							{
								BHJDAHJBDJC = FAGMGGJEEDO.BHJDAHJBDJC;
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (BHJDAHJBDJC)
						{
							num += 2;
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
						return Equals(FAGMGGJEEDO as ABGFAJEKMDK);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (BHJDAHJBDJC)
						{
							num ^= BHJDAHJBDJC.GetHashCode();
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
						if (BHJDAHJBDJC)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteBool(BHJDAHJBDJC);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}
				}

				public sealed class OJBCOLGNPNB : IMessage<OJBCOLGNPNB>, IMessage, IEquatable<OJBCOLGNPNB>, IDeepCloneable<OJBCOLGNPNB>, IBufferMessage
				{
					private static readonly MessageParser<OJBCOLGNPNB> MMNJJHHIGGP = new MessageParser<OJBCOLGNPNB>(() => new OJBCOLGNPNB());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MILIKOJNICL = 1;

					private static readonly FieldCodec<uint> IANCNHHGBDC = FieldCodec.ForUInt32(10u);

					private readonly RepeatedField<uint> HJIAHIIKGCK = new RepeatedField<uint>();

					public const int JLJMJEKAAIO = 2;

					private static readonly FieldCodec<GNKHKCEOOLH> AHDDOBHLDNB = FieldCodec.ForMessage(18u, GNKHKCEOOLH.IDHIIDONIOL);

					private readonly RepeatedField<GNKHKCEOOLH> HJEEPAMIKNE = new RepeatedField<GNKHKCEOOLH>();

					public const int MNAIBFJOIDN = 3;

					private static readonly FieldCodec<long> FLHMJDGNOCA = FieldCodec.ForInt64(26u);

					private readonly RepeatedField<long> EJLAOCJKDNJ = new RepeatedField<long>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<OJBCOLGNPNB> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(7);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					[Obsolete]
					public RepeatedField<uint> LFEGDACFHAO => HJIAHIIKGCK;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public RepeatedField<GNKHKCEOOLH> MFGKLKBGCCD => HJEEPAMIKNE;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public RepeatedField<long> NKLJIPKCKPG => EJLAOCJKDNJ;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as OJBCOLGNPNB);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OJBCOLGNPNB()
					{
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
						HJIAHIIKGCK.WriteTo(ref PIDKCNDGKEF, IANCNHHGBDC);
						HJEEPAMIKNE.WriteTo(ref PIDKCNDGKEF, AHDDOBHLDNB);
						EJLAOCJKDNJ.WriteTo(ref PIDKCNDGKEF, FLHMJDGNOCA);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OJBCOLGNPNB(OJBCOLGNPNB FAGMGGJEEDO)
						: this()
					{
						HJIAHIIKGCK = FAGMGGJEEDO.HJIAHIIKGCK.Clone();
						HJEEPAMIKNE = FAGMGGJEEDO.HJEEPAMIKNE.Clone();
						EJLAOCJKDNJ = FAGMGGJEEDO.EJLAOCJKDNJ.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OJBCOLGNPNB Clone()
					{
						return new OJBCOLGNPNB(this);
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
							case 10u:
								HJIAHIIKGCK.AddEntriesFrom(ref NJLELAOLJLP, IANCNHHGBDC);
								break;
							case 18u:
								HJEEPAMIKNE.AddEntriesFrom(ref NJLELAOLJLP, AHDDOBHLDNB);
								break;
							case 24u:
							case 26u:
								EJLAOCJKDNJ.AddEntriesFrom(ref NJLELAOLJLP, FLHMJDGNOCA);
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += HJIAHIIKGCK.CalculateSize(IANCNHHGBDC);
						num += HJEEPAMIKNE.CalculateSize(AHDDOBHLDNB);
						num += EJLAOCJKDNJ.CalculateSize(FLHMJDGNOCA);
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
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(OJBCOLGNPNB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!HJIAHIIKGCK.Equals(FAGMGGJEEDO.HJIAHIIKGCK))
						{
							return false;
						}
						if (!HJEEPAMIKNE.Equals(FAGMGGJEEDO.HJEEPAMIKNE))
						{
							return false;
						}
						if (!EJLAOCJKDNJ.Equals(FAGMGGJEEDO.EJLAOCJKDNJ))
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
						num ^= HJIAHIIKGCK.GetHashCode();
						num ^= HJEEPAMIKNE.GetHashCode();
						num ^= EJLAOCJKDNJ.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(OJBCOLGNPNB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							HJIAHIIKGCK.Add(FAGMGGJEEDO.HJIAHIIKGCK);
							HJEEPAMIKNE.Add(FAGMGGJEEDO.HJEEPAMIKNE);
							EJLAOCJKDNJ.Add(FAGMGGJEEDO.EJLAOCJKDNJ);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}
				}

				public sealed class AEBANDAKPKP : IMessage<AEBANDAKPKP>, IMessage, IEquatable<AEBANDAKPKP>, IDeepCloneable<AEBANDAKPKP>, IBufferMessage
				{
					private static readonly MessageParser<AEBANDAKPKP> MMNJJHHIGGP = new MessageParser<AEBANDAKPKP>(() => new AEBANDAKPKP());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LLCOKIABKGI = 1;

					private static readonly FieldCodec<GNKHKCEOOLH> KJCNLAPOIGC = FieldCodec.ForMessage(10u, GNKHKCEOOLH.IDHIIDONIOL);

					private readonly RepeatedField<GNKHKCEOOLH> HGFJOGOGMKB = new RepeatedField<GNKHKCEOOLH>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<AEBANDAKPKP> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(8);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<GNKHKCEOOLH> NEJFFKHNOIK => HGFJOGOGMKB;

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
						HGFJOGOGMKB.WriteTo(ref PIDKCNDGKEF, KJCNLAPOIGC);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(AEBANDAKPKP FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!HGFJOGOGMKB.Equals(FAGMGGJEEDO.HGFJOGOGMKB))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public AEBANDAKPKP Clone()
					{
						return new AEBANDAKPKP(this);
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
							if (num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								HGFJOGOGMKB.AddEntriesFrom(ref NJLELAOLJLP, KJCNLAPOIGC);
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(AEBANDAKPKP FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							HGFJOGOGMKB.Add(FAGMGGJEEDO.HGFJOGOGMKB);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= HGFJOGOGMKB.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += HGFJOGOGMKB.CalculateSize(KJCNLAPOIGC);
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
					public AEBANDAKPKP(AEBANDAKPKP FAGMGGJEEDO)
						: this()
					{
						HGFJOGOGMKB = FAGMGGJEEDO.HGFJOGOGMKB.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public AEBANDAKPKP()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as AEBANDAKPKP);
					}
				}

				public sealed class KPLAMJOBNOF : IMessage<KPLAMJOBNOF>, IMessage, IEquatable<KPLAMJOBNOF>, IDeepCloneable<KPLAMJOBNOF>, IBufferMessage
				{
					private static readonly MessageParser<KPLAMJOBNOF> MMNJJHHIGGP = new MessageParser<KPLAMJOBNOF>(() => new KPLAMJOBNOF());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LLCOKIABKGI = 1;

					private static readonly FieldCodec<GNKHKCEOOLH> KJCNLAPOIGC = FieldCodec.ForMessage(10u, GNKHKCEOOLH.IDHIIDONIOL);

					private readonly RepeatedField<GNKHKCEOOLH> HGFJOGOGMKB = new RepeatedField<GNKHKCEOOLH>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<KPLAMJOBNOF> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(9);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<GNKHKCEOOLH> NEJFFKHNOIK => HGFJOGOGMKB;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KPLAMJOBNOF Clone()
					{
						return new KPLAMJOBNOF(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						num += HGFJOGOGMKB.CalculateSize(KJCNLAPOIGC);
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
								HGFJOGOGMKB.AddEntriesFrom(ref NJLELAOLJLP, KJCNLAPOIGC);
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= HGFJOGOGMKB.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(KPLAMJOBNOF FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							HGFJOGOGMKB.Add(FAGMGGJEEDO.HGFJOGOGMKB);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					public bool Equals(KPLAMJOBNOF FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!HGFJOGOGMKB.Equals(FAGMGGJEEDO.HGFJOGOGMKB))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						HGFJOGOGMKB.WriteTo(ref PIDKCNDGKEF, KJCNLAPOIGC);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public KPLAMJOBNOF(KPLAMJOBNOF FAGMGGJEEDO)
						: this()
					{
						HGFJOGOGMKB = FAGMGGJEEDO.HGFJOGOGMKB.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public KPLAMJOBNOF()
					{
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as KPLAMJOBNOF);
					}
				}

				public sealed class MKGIDAJBHGD : IMessage<MKGIDAJBHGD>, IMessage, IEquatable<MKGIDAJBHGD>, IDeepCloneable<MKGIDAJBHGD>, IBufferMessage
				{
					private static readonly MessageParser<MKGIDAJBHGD> MMNJJHHIGGP = new MessageParser<MKGIDAJBHGD>(() => new MKGIDAJBHGD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int ANHEJGGPGEF = 1;

					private static readonly FieldCodec<uint> LMFOAAEPIJH = FieldCodec.ForUInt32(10u);

					private readonly RepeatedField<uint> NJLOIHHEDON = new RepeatedField<uint>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<MKGIDAJBHGD> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => COKIONCNPEI.AJBGJDMNCDO.NestedTypes.get_Item(10);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<uint> KPKKJEPOBKD => NJLOIHHEDON;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						NJLOIHHEDON.WriteTo(ref PIDKCNDGKEF, LMFOAAEPIJH);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public MKGIDAJBHGD(MKGIDAJBHGD FAGMGGJEEDO)
						: this()
					{
						NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON.Clone();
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
					public MKGIDAJBHGD()
					{
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= NJLOIHHEDON.GetHashCode();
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
							if (num != 8 && num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								NJLOIHHEDON.AddEntriesFrom(ref NJLELAOLJLP, LMFOAAEPIJH);
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(MKGIDAJBHGD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							NJLOIHHEDON.Add(FAGMGGJEEDO.NJLOIHHEDON);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as MKGIDAJBHGD);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += NJLOIHHEDON.CalculateSize(LMFOAAEPIJH);
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(MKGIDAJBHGD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!NJLOIHHEDON.Equals(FAGMGGJEEDO.NJLOIHHEDON))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MKGIDAJBHGD Clone()
					{
						return new MKGIDAJBHGD(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}
				}
			}

			private static readonly MessageParser<COKIONCNPEI> MMNJJHHIGGP = new MessageParser<COKIONCNPEI>(() => new COKIONCNPEI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int JIIMONIKLDH = 2;

			public const int PONOKGEPKOG = 3;

			public const int BJAMMFKJJAI = 5;

			public const int OLANMKDGOPO = 6;

			public const int HKLELLBJJIJ = 7;

			public const int KDKDJMAGIAH = 8;

			public const int HOEPKLDCKNP = 9;

			public const int GPLNECCCOFI = 10;

			public const int CEMGCEKHLMF = 11;

			public const int LFFCCJCCAKL = 12;

			public const int OBDBEBLEALM = 13;

			public const int HICAMOPCBCE = 14;

			private object ADCPJPLDBEE;

			private LHNFKLLANGE FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<COKIONCNPEI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(6);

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
			public POPJJKAFDMF.OIGNEJLFJHP MMINIJCHMDB
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.Energy)
					{
						return null;
					}
					return (POPJJKAFDMF.OIGNEJLFJHP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.Energy : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			[Obsolete]
			public POPJJKAFDMF.BBCALPDPNCB KKKCENBMFKI
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.Round)
					{
						return null;
					}
					return (POPJJKAFDMF.BBCALPDPNCB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.Round : LHNFKLLANGE.None);
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public POPJJKAFDMF.LMGKNNKMCPJ EBNGAHABLPA
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.Cemetery)
					{
						return null;
					}
					return (POPJJKAFDMF.LMGKNNKMCPJ)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.Cemetery : LHNFKLLANGE.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public POPJJKAFDMF.BKAALAPDAOL OOOIJIJPMJB
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.Tactical)
					{
						return null;
					}
					return (POPJJKAFDMF.BKAALAPDAOL)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.Tactical : LHNFKLLANGE.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JNOLFJNLGII OPPJLAANDMD
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.Property)
					{
						return null;
					}
					return (JNOLFJNLGII)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.Property : LHNFKLLANGE.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public POPJJKAFDMF.AONPJKHFOAD CECPMODPPCL
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.TaskPointCanSet)
					{
						return null;
					}
					return (POPJJKAFDMF.AONPJKHFOAD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.TaskPointCanSet : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public POPJJKAFDMF.IHLMHLFKPNH HOABGEJCONM
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.TaskptStatusChg)
					{
						return null;
					}
					return (POPJJKAFDMF.IHLMHLFKPNH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.TaskptStatusChg : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public POPJJKAFDMF.OJBCOLGNPNB PIDMCFFCPMP
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.ExchangeCard)
					{
						return null;
					}
					return (POPJJKAFDMF.OJBCOLGNPNB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.ExchangeCard : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public POPJJKAFDMF.ABGFAJEKMDK JFFAJHMKOJH
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.ChgcardStatusChg)
					{
						return null;
					}
					return (POPJJKAFDMF.ABGFAJEKMDK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.ChgcardStatusChg : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public POPJJKAFDMF.AEBANDAKPKP OHJMFNHAMFO
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.UnitRevive)
					{
						return null;
					}
					return (POPJJKAFDMF.AEBANDAKPKP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.UnitRevive : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public POPJJKAFDMF.KPLAMJOBNOF MLNPPJHMDIO
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.DrawHandCard)
					{
						return null;
					}
					return (POPJJKAFDMF.KPLAMJOBNOF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.DrawHandCard : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public POPJJKAFDMF.MKGIDAJBHGD CPBMFKFKFFB
			{
				get
				{
					if (FMJKOJJGBMA != LHNFKLLANGE.DrawTaskCard)
					{
						return null;
					}
					return (POPJJKAFDMF.MKGIDAJBHGD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? LHNFKLLANGE.DrawTaskCard : LHNFKLLANGE.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LHNFKLLANGE OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(COKIONCNPEI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case LHNFKLLANGE.Energy:
					if (MMINIJCHMDB == null)
					{
						MMINIJCHMDB = new POPJJKAFDMF.OIGNEJLFJHP();
					}
					MMINIJCHMDB.MergeFrom(FAGMGGJEEDO.MMINIJCHMDB);
					break;
				case LHNFKLLANGE.Round:
					if (KKKCENBMFKI == null)
					{
						KKKCENBMFKI = new POPJJKAFDMF.BBCALPDPNCB();
					}
					KKKCENBMFKI.MergeFrom(FAGMGGJEEDO.KKKCENBMFKI);
					break;
				case LHNFKLLANGE.Cemetery:
					if (EBNGAHABLPA == null)
					{
						EBNGAHABLPA = new POPJJKAFDMF.LMGKNNKMCPJ();
					}
					EBNGAHABLPA.MergeFrom(FAGMGGJEEDO.EBNGAHABLPA);
					break;
				case LHNFKLLANGE.Tactical:
					if (OOOIJIJPMJB == null)
					{
						OOOIJIJPMJB = new POPJJKAFDMF.BKAALAPDAOL();
					}
					OOOIJIJPMJB.MergeFrom(FAGMGGJEEDO.OOOIJIJPMJB);
					break;
				case LHNFKLLANGE.Property:
					if (OPPJLAANDMD == null)
					{
						OPPJLAANDMD = new JNOLFJNLGII();
					}
					OPPJLAANDMD.MergeFrom(FAGMGGJEEDO.OPPJLAANDMD);
					break;
				case LHNFKLLANGE.TaskPointCanSet:
					if (CECPMODPPCL == null)
					{
						CECPMODPPCL = new POPJJKAFDMF.AONPJKHFOAD();
					}
					CECPMODPPCL.MergeFrom(FAGMGGJEEDO.CECPMODPPCL);
					break;
				case LHNFKLLANGE.TaskptStatusChg:
					if (HOABGEJCONM == null)
					{
						HOABGEJCONM = new POPJJKAFDMF.IHLMHLFKPNH();
					}
					HOABGEJCONM.MergeFrom(FAGMGGJEEDO.HOABGEJCONM);
					break;
				case LHNFKLLANGE.ExchangeCard:
					if (PIDMCFFCPMP == null)
					{
						PIDMCFFCPMP = new POPJJKAFDMF.OJBCOLGNPNB();
					}
					PIDMCFFCPMP.MergeFrom(FAGMGGJEEDO.PIDMCFFCPMP);
					break;
				case LHNFKLLANGE.ChgcardStatusChg:
					if (JFFAJHMKOJH == null)
					{
						JFFAJHMKOJH = new POPJJKAFDMF.ABGFAJEKMDK();
					}
					JFFAJHMKOJH.MergeFrom(FAGMGGJEEDO.JFFAJHMKOJH);
					break;
				case LHNFKLLANGE.UnitRevive:
					if (OHJMFNHAMFO == null)
					{
						OHJMFNHAMFO = new POPJJKAFDMF.AEBANDAKPKP();
					}
					OHJMFNHAMFO.MergeFrom(FAGMGGJEEDO.OHJMFNHAMFO);
					break;
				case LHNFKLLANGE.DrawHandCard:
					if (MLNPPJHMDIO == null)
					{
						MLNPPJHMDIO = new POPJJKAFDMF.KPLAMJOBNOF();
					}
					MLNPPJHMDIO.MergeFrom(FAGMGGJEEDO.MLNPPJHMDIO);
					break;
				case LHNFKLLANGE.DrawTaskCard:
					if (CPBMFKFKFFB == null)
					{
						CPBMFKFKFFB = new POPJJKAFDMF.MKGIDAJBHGD();
					}
					CPBMFKFKFFB.MergeFrom(FAGMGGJEEDO.CPBMFKFKFFB);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public COKIONCNPEI Clone()
			{
				return new COKIONCNPEI(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(COKIONCNPEI FAGMGGJEEDO)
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
				if (!object.Equals(MMINIJCHMDB, FAGMGGJEEDO.MMINIJCHMDB))
				{
					return false;
				}
				if (!object.Equals(KKKCENBMFKI, FAGMGGJEEDO.KKKCENBMFKI))
				{
					return false;
				}
				if (!object.Equals(EBNGAHABLPA, FAGMGGJEEDO.EBNGAHABLPA))
				{
					return false;
				}
				if (!object.Equals(OOOIJIJPMJB, FAGMGGJEEDO.OOOIJIJPMJB))
				{
					return false;
				}
				if (!object.Equals(OPPJLAANDMD, FAGMGGJEEDO.OPPJLAANDMD))
				{
					return false;
				}
				if (!object.Equals(CECPMODPPCL, FAGMGGJEEDO.CECPMODPPCL))
				{
					return false;
				}
				if (!object.Equals(HOABGEJCONM, FAGMGGJEEDO.HOABGEJCONM))
				{
					return false;
				}
				if (!object.Equals(PIDMCFFCPMP, FAGMGGJEEDO.PIDMCFFCPMP))
				{
					return false;
				}
				if (!object.Equals(JFFAJHMKOJH, FAGMGGJEEDO.JFFAJHMKOJH))
				{
					return false;
				}
				if (!object.Equals(OHJMFNHAMFO, FAGMGGJEEDO.OHJMFNHAMFO))
				{
					return false;
				}
				if (!object.Equals(MLNPPJHMDIO, FAGMGGJEEDO.MLNPPJHMDIO))
				{
					return false;
				}
				if (!object.Equals(CPBMFKFKFFB, FAGMGGJEEDO.CPBMFKFKFFB))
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
					{
						POPJJKAFDMF.OIGNEJLFJHP oIGNEJLFJHP = new POPJJKAFDMF.OIGNEJLFJHP();
						if (FMJKOJJGBMA == LHNFKLLANGE.Energy)
						{
							oIGNEJLFJHP.MergeFrom(MMINIJCHMDB);
						}
						NJLELAOLJLP.ReadMessage(oIGNEJLFJHP);
						MMINIJCHMDB = oIGNEJLFJHP;
						break;
					}
					case 26u:
					{
						POPJJKAFDMF.BBCALPDPNCB bBCALPDPNCB = new POPJJKAFDMF.BBCALPDPNCB();
						if (FMJKOJJGBMA == LHNFKLLANGE.Round)
						{
							bBCALPDPNCB.MergeFrom(KKKCENBMFKI);
						}
						NJLELAOLJLP.ReadMessage(bBCALPDPNCB);
						KKKCENBMFKI = bBCALPDPNCB;
						break;
					}
					case 42u:
					{
						POPJJKAFDMF.LMGKNNKMCPJ lMGKNNKMCPJ = new POPJJKAFDMF.LMGKNNKMCPJ();
						if (FMJKOJJGBMA == LHNFKLLANGE.Cemetery)
						{
							lMGKNNKMCPJ.MergeFrom(EBNGAHABLPA);
						}
						NJLELAOLJLP.ReadMessage(lMGKNNKMCPJ);
						EBNGAHABLPA = lMGKNNKMCPJ;
						break;
					}
					case 50u:
					{
						POPJJKAFDMF.BKAALAPDAOL bKAALAPDAOL = new POPJJKAFDMF.BKAALAPDAOL();
						if (FMJKOJJGBMA == LHNFKLLANGE.Tactical)
						{
							bKAALAPDAOL.MergeFrom(OOOIJIJPMJB);
						}
						NJLELAOLJLP.ReadMessage(bKAALAPDAOL);
						OOOIJIJPMJB = bKAALAPDAOL;
						break;
					}
					case 58u:
					{
						JNOLFJNLGII jNOLFJNLGII = new JNOLFJNLGII();
						if (FMJKOJJGBMA == LHNFKLLANGE.Property)
						{
							jNOLFJNLGII.MergeFrom(OPPJLAANDMD);
						}
						NJLELAOLJLP.ReadMessage(jNOLFJNLGII);
						OPPJLAANDMD = jNOLFJNLGII;
						break;
					}
					case 66u:
					{
						POPJJKAFDMF.AONPJKHFOAD aONPJKHFOAD = new POPJJKAFDMF.AONPJKHFOAD();
						if (FMJKOJJGBMA == LHNFKLLANGE.TaskPointCanSet)
						{
							aONPJKHFOAD.MergeFrom(CECPMODPPCL);
						}
						NJLELAOLJLP.ReadMessage(aONPJKHFOAD);
						CECPMODPPCL = aONPJKHFOAD;
						break;
					}
					case 74u:
					{
						POPJJKAFDMF.IHLMHLFKPNH iHLMHLFKPNH = new POPJJKAFDMF.IHLMHLFKPNH();
						if (FMJKOJJGBMA == LHNFKLLANGE.TaskptStatusChg)
						{
							iHLMHLFKPNH.MergeFrom(HOABGEJCONM);
						}
						NJLELAOLJLP.ReadMessage(iHLMHLFKPNH);
						HOABGEJCONM = iHLMHLFKPNH;
						break;
					}
					case 82u:
					{
						POPJJKAFDMF.OJBCOLGNPNB oJBCOLGNPNB = new POPJJKAFDMF.OJBCOLGNPNB();
						if (FMJKOJJGBMA == LHNFKLLANGE.ExchangeCard)
						{
							oJBCOLGNPNB.MergeFrom(PIDMCFFCPMP);
						}
						NJLELAOLJLP.ReadMessage(oJBCOLGNPNB);
						PIDMCFFCPMP = oJBCOLGNPNB;
						break;
					}
					case 90u:
					{
						POPJJKAFDMF.ABGFAJEKMDK aBGFAJEKMDK = new POPJJKAFDMF.ABGFAJEKMDK();
						if (FMJKOJJGBMA == LHNFKLLANGE.ChgcardStatusChg)
						{
							aBGFAJEKMDK.MergeFrom(JFFAJHMKOJH);
						}
						NJLELAOLJLP.ReadMessage(aBGFAJEKMDK);
						JFFAJHMKOJH = aBGFAJEKMDK;
						break;
					}
					case 98u:
					{
						POPJJKAFDMF.AEBANDAKPKP aEBANDAKPKP = new POPJJKAFDMF.AEBANDAKPKP();
						if (FMJKOJJGBMA == LHNFKLLANGE.UnitRevive)
						{
							aEBANDAKPKP.MergeFrom(OHJMFNHAMFO);
						}
						NJLELAOLJLP.ReadMessage(aEBANDAKPKP);
						OHJMFNHAMFO = aEBANDAKPKP;
						break;
					}
					case 106u:
					{
						POPJJKAFDMF.KPLAMJOBNOF kPLAMJOBNOF = new POPJJKAFDMF.KPLAMJOBNOF();
						if (FMJKOJJGBMA == LHNFKLLANGE.DrawHandCard)
						{
							kPLAMJOBNOF.MergeFrom(MLNPPJHMDIO);
						}
						NJLELAOLJLP.ReadMessage(kPLAMJOBNOF);
						MLNPPJHMDIO = kPLAMJOBNOF;
						break;
					}
					case 114u:
					{
						POPJJKAFDMF.MKGIDAJBHGD mKGIDAJBHGD = new POPJJKAFDMF.MKGIDAJBHGD();
						if (FMJKOJJGBMA == LHNFKLLANGE.DrawTaskCard)
						{
							mKGIDAJBHGD.MergeFrom(CPBMFKFKFFB);
						}
						NJLELAOLJLP.ReadMessage(mKGIDAJBHGD);
						CPBMFKFKFFB = mKGIDAJBHGD;
						break;
					}
					}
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as COKIONCNPEI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public COKIONCNPEI(COKIONCNPEI FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case LHNFKLLANGE.Energy:
					MMINIJCHMDB = FAGMGGJEEDO.MMINIJCHMDB.Clone();
					break;
				case LHNFKLLANGE.Round:
					KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI.Clone();
					break;
				case LHNFKLLANGE.Cemetery:
					EBNGAHABLPA = FAGMGGJEEDO.EBNGAHABLPA.Clone();
					break;
				case LHNFKLLANGE.Tactical:
					OOOIJIJPMJB = FAGMGGJEEDO.OOOIJIJPMJB.Clone();
					break;
				case LHNFKLLANGE.Property:
					OPPJLAANDMD = FAGMGGJEEDO.OPPJLAANDMD.Clone();
					break;
				case LHNFKLLANGE.TaskPointCanSet:
					CECPMODPPCL = FAGMGGJEEDO.CECPMODPPCL.Clone();
					break;
				case LHNFKLLANGE.TaskptStatusChg:
					HOABGEJCONM = FAGMGGJEEDO.HOABGEJCONM.Clone();
					break;
				case LHNFKLLANGE.ExchangeCard:
					PIDMCFFCPMP = FAGMGGJEEDO.PIDMCFFCPMP.Clone();
					break;
				case LHNFKLLANGE.ChgcardStatusChg:
					JFFAJHMKOJH = FAGMGGJEEDO.JFFAJHMKOJH.Clone();
					break;
				case LHNFKLLANGE.UnitRevive:
					OHJMFNHAMFO = FAGMGGJEEDO.OHJMFNHAMFO.Clone();
					break;
				case LHNFKLLANGE.DrawHandCard:
					MLNPPJHMDIO = FAGMGGJEEDO.MLNPPJHMDIO.Clone();
					break;
				case LHNFKLLANGE.DrawTaskCard:
					CPBMFKFKFFB = FAGMGGJEEDO.CPBMFKFKFFB.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (FMJKOJJGBMA == LHNFKLLANGE.Energy)
				{
					num ^= MMINIJCHMDB.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Round)
				{
					num ^= KKKCENBMFKI.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Cemetery)
				{
					num ^= EBNGAHABLPA.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Tactical)
				{
					num ^= OOOIJIJPMJB.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Property)
				{
					num ^= OPPJLAANDMD.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.TaskPointCanSet)
				{
					num ^= CECPMODPPCL.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.TaskptStatusChg)
				{
					num ^= HOABGEJCONM.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.ExchangeCard)
				{
					num ^= PIDMCFFCPMP.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.ChgcardStatusChg)
				{
					num ^= JFFAJHMKOJH.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.UnitRevive)
				{
					num ^= OHJMFNHAMFO.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.DrawHandCard)
				{
					num ^= MLNPPJHMDIO.GetHashCode();
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.DrawTaskCard)
				{
					num ^= CPBMFKFKFFB.GetHashCode();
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
			public COKIONCNPEI()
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Energy)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MMINIJCHMDB);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Round)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KKKCENBMFKI);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Cemetery)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EBNGAHABLPA);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Tactical)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OOOIJIJPMJB);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Property)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OPPJLAANDMD);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.TaskPointCanSet)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CECPMODPPCL);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.TaskptStatusChg)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HOABGEJCONM);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.ExchangeCard)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PIDMCFFCPMP);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.ChgcardStatusChg)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JFFAJHMKOJH);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.UnitRevive)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OHJMFNHAMFO);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.DrawHandCard)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MLNPPJHMDIO);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.DrawTaskCard)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CPBMFKFKFFB);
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
				if (FMJKOJJGBMA == LHNFKLLANGE.Energy)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(MMINIJCHMDB);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Round)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(KKKCENBMFKI);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Cemetery)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(EBNGAHABLPA);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Tactical)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(OOOIJIJPMJB);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.Property)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(OPPJLAANDMD);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.TaskPointCanSet)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(CECPMODPPCL);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.TaskptStatusChg)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(HOABGEJCONM);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.ExchangeCard)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(PIDMCFFCPMP);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.ChgcardStatusChg)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(JFFAJHMKOJH);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.UnitRevive)
				{
					PIDKCNDGKEF.WriteRawTag(98);
					PIDKCNDGKEF.WriteMessage(OHJMFNHAMFO);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.DrawHandCard)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(MLNPPJHMDIO);
				}
				if (FMJKOJJGBMA == LHNFKLLANGE.DrawTaskCard)
				{
					PIDKCNDGKEF.WriteRawTag(114);
					PIDKCNDGKEF.WriteMessage(CPBMFKFKFFB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = LHNFKLLANGE.None;
				ADCPJPLDBEE = null;
			}
		}

		public sealed class AJBFIJJOPCF : IMessage<AJBFIJJOPCF>, IMessage, IEquatable<AJBFIJJOPCF>, IDeepCloneable<AJBFIJJOPCF>, IBufferMessage
		{
			public enum HKMCPKOGJJB
			{
				None,
				CounterActive,
				CoounterUpdate,
				CounterComplete,
				CounterActiveBatch
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class EODLHDJJDLC
			{
				public sealed class OPPDECFMPCD : IMessage<OPPDECFMPCD>, IMessage, IEquatable<OPPDECFMPCD>, IDeepCloneable<OPPDECFMPCD>, IBufferMessage
				{
					private static readonly MessageParser<OPPDECFMPCD> MMNJJHHIGGP = new MessageParser<OPPDECFMPCD>(() => new OPPDECFMPCD());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DOFNAMADCBK = 1;

					private IDNLGCBHJKI HKMEPHIIBMP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<OPPDECFMPCD> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => AJBFIJJOPCF.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IDNLGCBHJKI MCGCMEBKNKJ
					{
						get
						{
							return HKMEPHIIBMP;
						}
						set
						{
							HKMEPHIIBMP = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (HKMEPHIIBMP != null)
						{
							num ^= MCGCMEBKNKJ.GetHashCode();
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OPPDECFMPCD Clone()
					{
						return new OPPDECFMPCD(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (HKMEPHIIBMP != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(MCGCMEBKNKJ);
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
						if (HKMEPHIIBMP != null)
						{
							PIDKCNDGKEF.WriteRawTag(10);
							PIDKCNDGKEF.WriteMessage(MCGCMEBKNKJ);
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
						return Equals(FAGMGGJEEDO as OPPDECFMPCD);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
					{
						uint num;
						while ((num = NJLELAOLJLP.ReadTag()) != 0)
						{
							if (num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
								continue;
							}
							if (HKMEPHIIBMP == null)
							{
								MCGCMEBKNKJ = new IDNLGCBHJKI();
							}
							NJLELAOLJLP.ReadMessage(MCGCMEBKNKJ);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OPPDECFMPCD(OPPDECFMPCD FAGMGGJEEDO)
						: this()
					{
						HKMEPHIIBMP = ((FAGMGGJEEDO.HKMEPHIIBMP != null) ? FAGMGGJEEDO.HKMEPHIIBMP.Clone() : null);
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(OPPDECFMPCD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!object.Equals(MCGCMEBKNKJ, FAGMGGJEEDO.MCGCMEBKNKJ))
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(OPPDECFMPCD FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.HKMEPHIIBMP != null)
						{
							if (HKMEPHIIBMP == null)
							{
								MCGCMEBKNKJ = new IDNLGCBHJKI();
							}
							MCGCMEBKNKJ.MergeFrom(FAGMGGJEEDO.MCGCMEBKNKJ);
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public OPPDECFMPCD()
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

				public sealed class GIINLAEBMJC : IMessage<GIINLAEBMJC>, IMessage, IEquatable<GIINLAEBMJC>, IDeepCloneable<GIINLAEBMJC>, IBufferMessage
				{
					private static readonly MessageParser<GIINLAEBMJC> MMNJJHHIGGP = new MessageParser<GIINLAEBMJC>(() => new GIINLAEBMJC());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int JBEJHFCMLMN = 1;

					private long MJCDHJFGGIO;

					public const int DAMKKIONBBA = 2;

					private uint MINODOCJIDG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<GIINLAEBMJC> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => AJBFIJJOPCF.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public long MEGFONCMLPG
					{
						get
						{
							return MJCDHJFGGIO;
						}
						set
						{
							MJCDHJFGGIO = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint EDJKLFHIFMB
					{
						get
						{
							return MINODOCJIDG;
						}
						set
						{
							MINODOCJIDG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (MEGFONCMLPG != 0L)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
						}
						if (EDJKLFHIFMB != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(EDJKLFHIFMB);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GIINLAEBMJC Clone()
					{
						return new GIINLAEBMJC(this);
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
						if (MEGFONCMLPG != 0L)
						{
							num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
						}
						if (EDJKLFHIFMB != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(EDJKLFHIFMB);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GIINLAEBMJC()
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(GIINLAEBMJC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
							{
								MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
							}
							if (FAGMGGJEEDO.EDJKLFHIFMB != 0)
							{
								EDJKLFHIFMB = FAGMGGJEEDO.EDJKLFHIFMB;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (MEGFONCMLPG != 0L)
						{
							num ^= MEGFONCMLPG.GetHashCode();
						}
						if (EDJKLFHIFMB != 0)
						{
							num ^= EDJKLFHIFMB.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(GIINLAEBMJC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
						{
							return false;
						}
						if (EDJKLFHIFMB != FAGMGGJEEDO.EDJKLFHIFMB)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as GIINLAEBMJC);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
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
								MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
								break;
							case 16u:
								EDJKLFHIFMB = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public GIINLAEBMJC(GIINLAEBMJC FAGMGGJEEDO)
						: this()
					{
						MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
						MINODOCJIDG = FAGMGGJEEDO.MINODOCJIDG;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}

				public sealed class NBABEGJDEHH : IMessage<NBABEGJDEHH>, IMessage, IEquatable<NBABEGJDEHH>, IDeepCloneable<NBABEGJDEHH>, IBufferMessage
				{
					private static readonly MessageParser<NBABEGJDEHH> MMNJJHHIGGP = new MessageParser<NBABEGJDEHH>(() => new NBABEGJDEHH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int JBEJHFCMLMN = 1;

					private static readonly FieldCodec<long> DBGIKCEDMOO = FieldCodec.ForInt64(10u);

					private readonly RepeatedField<long> MJCDHJFGGIO = new RepeatedField<long>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<NBABEGJDEHH> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => AJBFIJJOPCF.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<long> MEGFONCMLPG => MJCDHJFGGIO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= MJCDHJFGGIO.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public NBABEGJDEHH Clone()
					{
						return new NBABEGJDEHH(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(NBABEGJDEHH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							MJCDHJFGGIO.Add(FAGMGGJEEDO.MJCDHJFGGIO);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(NBABEGJDEHH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!MJCDHJFGGIO.Equals(FAGMGGJEEDO.MJCDHJFGGIO))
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
						num += MJCDHJFGGIO.CalculateSize(DBGIKCEDMOO);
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
						return Equals(FAGMGGJEEDO as NBABEGJDEHH);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public NBABEGJDEHH()
					{
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public NBABEGJDEHH(NBABEGJDEHH FAGMGGJEEDO)
						: this()
					{
						MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						MJCDHJFGGIO.WriteTo(ref PIDKCNDGKEF, DBGIKCEDMOO);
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
							if (num != 8 && num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								MJCDHJFGGIO.AddEntriesFrom(ref NJLELAOLJLP, DBGIKCEDMOO);
							}
						}
					}
				}

				public sealed class MNFKLBOAKLG : IMessage<MNFKLBOAKLG>, IMessage, IEquatable<MNFKLBOAKLG>, IDeepCloneable<MNFKLBOAKLG>, IBufferMessage
				{
					private static readonly MessageParser<MNFKLBOAKLG> MMNJJHHIGGP = new MessageParser<MNFKLBOAKLG>(() => new MNFKLBOAKLG());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DOFNAMADCBK = 1;

					private static readonly FieldCodec<IDNLGCBHJKI> KDGHJLOCHLI = FieldCodec.ForMessage(10u, IDNLGCBHJKI.IDHIIDONIOL);

					private readonly RepeatedField<IDNLGCBHJKI> HKMEPHIIBMP = new RepeatedField<IDNLGCBHJKI>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<MNFKLBOAKLG> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => AJBFIJJOPCF.AJBGJDMNCDO.NestedTypes.get_Item(3);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<IDNLGCBHJKI> MCGCMEBKNKJ => HKMEPHIIBMP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MNFKLBOAKLG Clone()
					{
						return new MNFKLBOAKLG(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(MNFKLBOAKLG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							HKMEPHIIBMP.Add(FAGMGGJEEDO.HKMEPHIIBMP);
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
					public override int GetHashCode()
					{
						int num = 1;
						num ^= HKMEPHIIBMP.GetHashCode();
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
							if (num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								HKMEPHIIBMP.AddEntriesFrom(ref NJLELAOLJLP, KDGHJLOCHLI);
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as MNFKLBOAKLG);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MNFKLBOAKLG(MNFKLBOAKLG FAGMGGJEEDO)
						: this()
					{
						HKMEPHIIBMP = FAGMGGJEEDO.HKMEPHIIBMP.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public MNFKLBOAKLG()
					{
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						num += HKMEPHIIBMP.CalculateSize(KDGHJLOCHLI);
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
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						HKMEPHIIBMP.WriteTo(ref PIDKCNDGKEF, KDGHJLOCHLI);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(MNFKLBOAKLG FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!HKMEPHIIBMP.Equals(FAGMGGJEEDO.HKMEPHIIBMP))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}
			}

			private static readonly MessageParser<AJBFIJJOPCF> MMNJJHHIGGP = new MessageParser<AJBFIJJOPCF>(() => new AJBFIJJOPCF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LKKDJKFNBHI = 1;

			public const int JCJAMOJIOAN = 2;

			public const int EJGMHNCMKGG = 3;

			public const int BLPFFMDCEKE = 4;

			private object ADCPJPLDBEE;

			private HKMCPKOGJJB FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AJBFIJJOPCF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EODLHDJJDLC.OPPDECFMPCD LJAIJBEOMGM
			{
				get
				{
					if (FMJKOJJGBMA != HKMCPKOGJJB.CounterActive)
					{
						return null;
					}
					return (EODLHDJJDLC.OPPDECFMPCD)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? HKMCPKOGJJB.CounterActive : HKMCPKOGJJB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EODLHDJJDLC.GIINLAEBMJC BNJPFBNOPMB
			{
				get
				{
					if (FMJKOJJGBMA != HKMCPKOGJJB.CoounterUpdate)
					{
						return null;
					}
					return (EODLHDJJDLC.GIINLAEBMJC)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? HKMCPKOGJJB.CoounterUpdate : HKMCPKOGJJB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EODLHDJJDLC.NBABEGJDEHH JCBOENENHJM
			{
				get
				{
					if (FMJKOJJGBMA != HKMCPKOGJJB.CounterComplete)
					{
						return null;
					}
					return (EODLHDJJDLC.NBABEGJDEHH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? HKMCPKOGJJB.CounterComplete : HKMCPKOGJJB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EODLHDJJDLC.MNFKLBOAKLG FICHPHNEMJK
			{
				get
				{
					if (FMJKOJJGBMA != HKMCPKOGJJB.CounterActiveBatch)
					{
						return null;
					}
					return (EODLHDJJDLC.MNFKLBOAKLG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? HKMCPKOGJJB.CounterActiveBatch : HKMCPKOGJJB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HKMCPKOGJJB OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActive)
				{
					num ^= LJAIJBEOMGM.GetHashCode();
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CoounterUpdate)
				{
					num ^= BNJPFBNOPMB.GetHashCode();
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterComplete)
				{
					num ^= JCBOENENHJM.GetHashCode();
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActiveBatch)
				{
					num ^= FICHPHNEMJK.GetHashCode();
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AJBFIJJOPCF);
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
					{
						EODLHDJJDLC.OPPDECFMPCD oPPDECFMPCD = new EODLHDJJDLC.OPPDECFMPCD();
						if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActive)
						{
							oPPDECFMPCD.MergeFrom(LJAIJBEOMGM);
						}
						NJLELAOLJLP.ReadMessage(oPPDECFMPCD);
						LJAIJBEOMGM = oPPDECFMPCD;
						break;
					}
					case 18u:
					{
						EODLHDJJDLC.GIINLAEBMJC gIINLAEBMJC = new EODLHDJJDLC.GIINLAEBMJC();
						if (FMJKOJJGBMA == HKMCPKOGJJB.CoounterUpdate)
						{
							gIINLAEBMJC.MergeFrom(BNJPFBNOPMB);
						}
						NJLELAOLJLP.ReadMessage(gIINLAEBMJC);
						BNJPFBNOPMB = gIINLAEBMJC;
						break;
					}
					case 26u:
					{
						EODLHDJJDLC.NBABEGJDEHH nBABEGJDEHH = new EODLHDJJDLC.NBABEGJDEHH();
						if (FMJKOJJGBMA == HKMCPKOGJJB.CounterComplete)
						{
							nBABEGJDEHH.MergeFrom(JCBOENENHJM);
						}
						NJLELAOLJLP.ReadMessage(nBABEGJDEHH);
						JCBOENENHJM = nBABEGJDEHH;
						break;
					}
					case 34u:
					{
						EODLHDJJDLC.MNFKLBOAKLG mNFKLBOAKLG = new EODLHDJJDLC.MNFKLBOAKLG();
						if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActiveBatch)
						{
							mNFKLBOAKLG.MergeFrom(FICHPHNEMJK);
						}
						NJLELAOLJLP.ReadMessage(mNFKLBOAKLG);
						FICHPHNEMJK = mNFKLBOAKLG;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActive)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LJAIJBEOMGM);
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CoounterUpdate)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BNJPFBNOPMB);
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterComplete)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JCBOENENHJM);
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActiveBatch)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FICHPHNEMJK);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AJBFIJJOPCF Clone()
			{
				return new AJBFIJJOPCF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AJBFIJJOPCF()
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
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = HKMCPKOGJJB.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AJBFIJJOPCF(AJBFIJJOPCF FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case HKMCPKOGJJB.CounterActive:
					LJAIJBEOMGM = FAGMGGJEEDO.LJAIJBEOMGM.Clone();
					break;
				case HKMCPKOGJJB.CoounterUpdate:
					BNJPFBNOPMB = FAGMGGJEEDO.BNJPFBNOPMB.Clone();
					break;
				case HKMCPKOGJJB.CounterComplete:
					JCBOENENHJM = FAGMGGJEEDO.JCBOENENHJM.Clone();
					break;
				case HKMCPKOGJJB.CounterActiveBatch:
					FICHPHNEMJK = FAGMGGJEEDO.FICHPHNEMJK.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(AJBFIJJOPCF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(LJAIJBEOMGM, FAGMGGJEEDO.LJAIJBEOMGM))
				{
					return false;
				}
				if (!object.Equals(BNJPFBNOPMB, FAGMGGJEEDO.BNJPFBNOPMB))
				{
					return false;
				}
				if (!object.Equals(JCBOENENHJM, FAGMGGJEEDO.JCBOENENHJM))
				{
					return false;
				}
				if (!object.Equals(FICHPHNEMJK, FAGMGGJEEDO.FICHPHNEMJK))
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AJBFIJJOPCF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case HKMCPKOGJJB.CounterActive:
					if (LJAIJBEOMGM == null)
					{
						LJAIJBEOMGM = new EODLHDJJDLC.OPPDECFMPCD();
					}
					LJAIJBEOMGM.MergeFrom(FAGMGGJEEDO.LJAIJBEOMGM);
					break;
				case HKMCPKOGJJB.CoounterUpdate:
					if (BNJPFBNOPMB == null)
					{
						BNJPFBNOPMB = new EODLHDJJDLC.GIINLAEBMJC();
					}
					BNJPFBNOPMB.MergeFrom(FAGMGGJEEDO.BNJPFBNOPMB);
					break;
				case HKMCPKOGJJB.CounterComplete:
					if (JCBOENENHJM == null)
					{
						JCBOENENHJM = new EODLHDJJDLC.NBABEGJDEHH();
					}
					JCBOENENHJM.MergeFrom(FAGMGGJEEDO.JCBOENENHJM);
					break;
				case HKMCPKOGJJB.CounterActiveBatch:
					if (FICHPHNEMJK == null)
					{
						FICHPHNEMJK = new EODLHDJJDLC.MNFKLBOAKLG();
					}
					FICHPHNEMJK.MergeFrom(FAGMGGJEEDO.FICHPHNEMJK);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActive)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(LJAIJBEOMGM);
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CoounterUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(BNJPFBNOPMB);
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterComplete)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(JCBOENENHJM);
				}
				if (FMJKOJJGBMA == HKMCPKOGJJB.CounterActiveBatch)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(FICHPHNEMJK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class IBGOAAIMKBK : IMessage<IBGOAAIMKBK>, IMessage, IEquatable<IBGOAAIMKBK>, IDeepCloneable<IBGOAAIMKBK>, IBufferMessage
		{
			private static readonly MessageParser<IBGOAAIMKBK> MMNJJHHIGGP = new MessageParser<IBGOAAIMKBK>(() => new IBGOAAIMKBK());

			private UnknownFieldSet KJKHBLOGOJI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IBGOAAIMKBK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IBGOAAIMKBK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IBGOAAIMKBK(IBGOAAIMKBK FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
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
				return Equals(FAGMGGJEEDO as IBGOAAIMKBK);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IBGOAAIMKBK Clone()
			{
				return new IBGOAAIMKBK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IBGOAAIMKBK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IBGOAAIMKBK()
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

		public sealed class AMOMCLAIPHI : IMessage<AMOMCLAIPHI>, IMessage, IEquatable<AMOMCLAIPHI>, IDeepCloneable<AMOMCLAIPHI>, IBufferMessage
		{
			public enum AOKOGCJKBCP
			{
				None = 0,
				StageExchange = 1,
				PlayerNtf = 4,
				CardUpdate = 5,
				Counter = 6,
				CurPlayerChg = 7,
				RoundChange = 8,
				UnitAttackResult = 9
			}

			private static readonly MessageParser<AMOMCLAIPHI> MMNJJHHIGGP = new MessageParser<AMOMCLAIPHI>(() => new AMOMCLAIPHI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CBHMKPHNOCN = 1;

			public const int LOMBDHBHCEL = 4;

			public const int NCKMNMMNLPA = 5;

			public const int BAMMLPEEBMM = 6;

			public const int GHLHKBGIIJD = 7;

			public const int GPEEDHPCJAJ = 8;

			public const int NOGGEDJIOKE = 9;

			private object ADCPJPLDBEE;

			private AOKOGCJKBCP FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AMOMCLAIPHI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OOPBKOGNFJI.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LFNKPPBHHHM EJBACGHNEJP
			{
				get
				{
					if (FMJKOJJGBMA != AOKOGCJKBCP.StageExchange)
					{
						return null;
					}
					return (LFNKPPBHHHM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? AOKOGCJKBCP.StageExchange : AOKOGCJKBCP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public COKIONCNPEI LOMKOOFPPOM
			{
				get
				{
					if (FMJKOJJGBMA != AOKOGCJKBCP.PlayerNtf)
					{
						return null;
					}
					return (COKIONCNPEI)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? AOKOGCJKBCP.PlayerNtf : AOKOGCJKBCP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BEOFMNADELM HHLCMAAOIEO
			{
				get
				{
					if (FMJKOJJGBMA != AOKOGCJKBCP.CardUpdate)
					{
						return null;
					}
					return (BEOFMNADELM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? AOKOGCJKBCP.CardUpdate : AOKOGCJKBCP.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AJBFIJJOPCF JHMIBOOBGDB
			{
				get
				{
					if (FMJKOJJGBMA != AOKOGCJKBCP.Counter)
					{
						return null;
					}
					return (AJBFIJJOPCF)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? AOKOGCJKBCP.Counter : AOKOGCJKBCP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NPHCDIPCGLG NENMPKOILLD
			{
				get
				{
					if (FMJKOJJGBMA != AOKOGCJKBCP.CurPlayerChg)
					{
						return null;
					}
					return (NPHCDIPCGLG)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? AOKOGCJKBCP.CurPlayerChg : AOKOGCJKBCP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AOEAIOEBIGO HJNPPKDKAPH
			{
				get
				{
					if (FMJKOJJGBMA != AOKOGCJKBCP.RoundChange)
					{
						return null;
					}
					return (AOEAIOEBIGO)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? AOKOGCJKBCP.RoundChange : AOKOGCJKBCP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IOGMIEJCBJP EKHNKFMECEI
			{
				get
				{
					if (FMJKOJJGBMA != AOKOGCJKBCP.UnitAttackResult)
					{
						return null;
					}
					return (IOGMIEJCBJP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? AOKOGCJKBCP.UnitAttackResult : AOKOGCJKBCP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AOKOGCJKBCP OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AMOMCLAIPHI Clone()
			{
				return new AMOMCLAIPHI(this);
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
						LFNKPPBHHHM lFNKPPBHHHM = new LFNKPPBHHHM();
						if (FMJKOJJGBMA == AOKOGCJKBCP.StageExchange)
						{
							lFNKPPBHHHM.MergeFrom(EJBACGHNEJP);
						}
						NJLELAOLJLP.ReadMessage(lFNKPPBHHHM);
						EJBACGHNEJP = lFNKPPBHHHM;
						break;
					}
					case 34u:
					{
						COKIONCNPEI cOKIONCNPEI = new COKIONCNPEI();
						if (FMJKOJJGBMA == AOKOGCJKBCP.PlayerNtf)
						{
							cOKIONCNPEI.MergeFrom(LOMKOOFPPOM);
						}
						NJLELAOLJLP.ReadMessage(cOKIONCNPEI);
						LOMKOOFPPOM = cOKIONCNPEI;
						break;
					}
					case 42u:
					{
						BEOFMNADELM bEOFMNADELM = new BEOFMNADELM();
						if (FMJKOJJGBMA == AOKOGCJKBCP.CardUpdate)
						{
							bEOFMNADELM.MergeFrom(HHLCMAAOIEO);
						}
						NJLELAOLJLP.ReadMessage(bEOFMNADELM);
						HHLCMAAOIEO = bEOFMNADELM;
						break;
					}
					case 50u:
					{
						AJBFIJJOPCF aJBFIJJOPCF = new AJBFIJJOPCF();
						if (FMJKOJJGBMA == AOKOGCJKBCP.Counter)
						{
							aJBFIJJOPCF.MergeFrom(JHMIBOOBGDB);
						}
						NJLELAOLJLP.ReadMessage(aJBFIJJOPCF);
						JHMIBOOBGDB = aJBFIJJOPCF;
						break;
					}
					case 58u:
					{
						NPHCDIPCGLG nPHCDIPCGLG = new NPHCDIPCGLG();
						if (FMJKOJJGBMA == AOKOGCJKBCP.CurPlayerChg)
						{
							nPHCDIPCGLG.MergeFrom(NENMPKOILLD);
						}
						NJLELAOLJLP.ReadMessage(nPHCDIPCGLG);
						NENMPKOILLD = nPHCDIPCGLG;
						break;
					}
					case 66u:
					{
						AOEAIOEBIGO aOEAIOEBIGO = new AOEAIOEBIGO();
						if (FMJKOJJGBMA == AOKOGCJKBCP.RoundChange)
						{
							aOEAIOEBIGO.MergeFrom(HJNPPKDKAPH);
						}
						NJLELAOLJLP.ReadMessage(aOEAIOEBIGO);
						HJNPPKDKAPH = aOEAIOEBIGO;
						break;
					}
					case 74u:
					{
						IOGMIEJCBJP iOGMIEJCBJP = new IOGMIEJCBJP();
						if (FMJKOJJGBMA == AOKOGCJKBCP.UnitAttackResult)
						{
							iOGMIEJCBJP.MergeFrom(EKHNKFMECEI);
						}
						NJLELAOLJLP.ReadMessage(iOGMIEJCBJP);
						EKHNKFMECEI = iOGMIEJCBJP;
						break;
					}
					}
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AMOMCLAIPHI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FMJKOJJGBMA == AOKOGCJKBCP.StageExchange)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(EJBACGHNEJP);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.PlayerNtf)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(LOMKOOFPPOM);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.CardUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(HHLCMAAOIEO);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.Counter)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(JHMIBOOBGDB);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.CurPlayerChg)
				{
					PIDKCNDGKEF.WriteRawTag(58);
					PIDKCNDGKEF.WriteMessage(NENMPKOILLD);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.RoundChange)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(HJNPPKDKAPH);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.UnitAttackResult)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(EKHNKFMECEI);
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
				if (FMJKOJJGBMA == AOKOGCJKBCP.StageExchange)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EJBACGHNEJP);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.PlayerNtf)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LOMKOOFPPOM);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.CardUpdate)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HHLCMAAOIEO);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.Counter)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JHMIBOOBGDB);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.CurPlayerChg)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NENMPKOILLD);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.RoundChange)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HJNPPKDKAPH);
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.UnitAttackResult)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EKHNKFMECEI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(AMOMCLAIPHI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(EJBACGHNEJP, FAGMGGJEEDO.EJBACGHNEJP))
				{
					return false;
				}
				if (!object.Equals(LOMKOOFPPOM, FAGMGGJEEDO.LOMKOOFPPOM))
				{
					return false;
				}
				if (!object.Equals(HHLCMAAOIEO, FAGMGGJEEDO.HHLCMAAOIEO))
				{
					return false;
				}
				if (!object.Equals(JHMIBOOBGDB, FAGMGGJEEDO.JHMIBOOBGDB))
				{
					return false;
				}
				if (!object.Equals(NENMPKOILLD, FAGMGGJEEDO.NENMPKOILLD))
				{
					return false;
				}
				if (!object.Equals(HJNPPKDKAPH, FAGMGGJEEDO.HJNPPKDKAPH))
				{
					return false;
				}
				if (!object.Equals(EKHNKFMECEI, FAGMGGJEEDO.EKHNKFMECEI))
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
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == AOKOGCJKBCP.StageExchange)
				{
					num ^= EJBACGHNEJP.GetHashCode();
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.PlayerNtf)
				{
					num ^= LOMKOOFPPOM.GetHashCode();
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.CardUpdate)
				{
					num ^= HHLCMAAOIEO.GetHashCode();
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.Counter)
				{
					num ^= JHMIBOOBGDB.GetHashCode();
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.CurPlayerChg)
				{
					num ^= NENMPKOILLD.GetHashCode();
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.RoundChange)
				{
					num ^= HJNPPKDKAPH.GetHashCode();
				}
				if (FMJKOJJGBMA == AOKOGCJKBCP.UnitAttackResult)
				{
					num ^= EKHNKFMECEI.GetHashCode();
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AMOMCLAIPHI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case AOKOGCJKBCP.StageExchange:
					if (EJBACGHNEJP == null)
					{
						EJBACGHNEJP = new LFNKPPBHHHM();
					}
					EJBACGHNEJP.MergeFrom(FAGMGGJEEDO.EJBACGHNEJP);
					break;
				case AOKOGCJKBCP.PlayerNtf:
					if (LOMKOOFPPOM == null)
					{
						LOMKOOFPPOM = new COKIONCNPEI();
					}
					LOMKOOFPPOM.MergeFrom(FAGMGGJEEDO.LOMKOOFPPOM);
					break;
				case AOKOGCJKBCP.CardUpdate:
					if (HHLCMAAOIEO == null)
					{
						HHLCMAAOIEO = new BEOFMNADELM();
					}
					HHLCMAAOIEO.MergeFrom(FAGMGGJEEDO.HHLCMAAOIEO);
					break;
				case AOKOGCJKBCP.Counter:
					if (JHMIBOOBGDB == null)
					{
						JHMIBOOBGDB = new AJBFIJJOPCF();
					}
					JHMIBOOBGDB.MergeFrom(FAGMGGJEEDO.JHMIBOOBGDB);
					break;
				case AOKOGCJKBCP.CurPlayerChg:
					if (NENMPKOILLD == null)
					{
						NENMPKOILLD = new NPHCDIPCGLG();
					}
					NENMPKOILLD.MergeFrom(FAGMGGJEEDO.NENMPKOILLD);
					break;
				case AOKOGCJKBCP.RoundChange:
					if (HJNPPKDKAPH == null)
					{
						HJNPPKDKAPH = new AOEAIOEBIGO();
					}
					HJNPPKDKAPH.MergeFrom(FAGMGGJEEDO.HJNPPKDKAPH);
					break;
				case AOKOGCJKBCP.UnitAttackResult:
					if (EKHNKFMECEI == null)
					{
						EKHNKFMECEI = new IOGMIEJCBJP();
					}
					EKHNKFMECEI.MergeFrom(FAGMGGJEEDO.EKHNKFMECEI);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AMOMCLAIPHI()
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
				FMJKOJJGBMA = AOKOGCJKBCP.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AMOMCLAIPHI(AMOMCLAIPHI FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case AOKOGCJKBCP.StageExchange:
					EJBACGHNEJP = FAGMGGJEEDO.EJBACGHNEJP.Clone();
					break;
				case AOKOGCJKBCP.PlayerNtf:
					LOMKOOFPPOM = FAGMGGJEEDO.LOMKOOFPPOM.Clone();
					break;
				case AOKOGCJKBCP.CardUpdate:
					HHLCMAAOIEO = FAGMGGJEEDO.HHLCMAAOIEO.Clone();
					break;
				case AOKOGCJKBCP.Counter:
					JHMIBOOBGDB = FAGMGGJEEDO.JHMIBOOBGDB.Clone();
					break;
				case AOKOGCJKBCP.CurPlayerChg:
					NENMPKOILLD = FAGMGGJEEDO.NENMPKOILLD.Clone();
					break;
				case AOKOGCJKBCP.RoundChange:
					HJNPPKDKAPH = FAGMGGJEEDO.HJNPPKDKAPH.Clone();
					break;
				case AOKOGCJKBCP.UnitAttackResult:
					EKHNKFMECEI = FAGMGGJEEDO.EKHNKFMECEI.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<OOPBKOGNFJI> MMNJJHHIGGP = new MessageParser<OOPBKOGNFJI>(() => new OOPBKOGNFJI());

	private UnknownFieldSet KJKHBLOGOJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OOPBKOGNFJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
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
	public OOPBKOGNFJI Clone()
	{
		return new OOPBKOGNFJI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOPBKOGNFJI(OOPBKOGNFJI FAGMGGJEEDO)
		: this()
	{
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OOPBKOGNFJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOPBKOGNFJI()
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
			KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOPBKOGNFJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OOPBKOGNFJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
