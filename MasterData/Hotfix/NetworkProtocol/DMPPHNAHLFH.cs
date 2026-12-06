using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DMPPHNAHLFH : IMessage<DMPPHNAHLFH>, IMessage, IEquatable<DMPPHNAHLFH>, IDeepCloneable<DMPPHNAHLFH>, IBufferMessage, DJNHOCIIBMF
{
	public enum NKMLLCGAHCO
	{
		None = 0,
		GunAddtion = 2,
		GunUpdate = 3,
		GunDelete = 4,
		GunFreeze = 5,
		ChipAddition = 6,
		ChipDelete = 7,
		PreciousAddition = 8,
		PreciousDelete = 9,
		NodeFinish = 10,
		BuffAddition = 11,
		SectPointUpdate = 12,
		ShopCoin = 13,
		GradePoint = 14,
		TalentPoint = 15,
		CollectionUpdate = 16,
		LevelExp = 17,
		BuffDelete = 18,
		SlgBuffAddition = 19,
		SlgBuffDelete = 20,
		EventOption = 21,
		BuffCountUpdate = 22,
		SlgBuffCountUpdate = 23
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class HDBFMOBHKCN
	{
		public sealed class IAANKJHMPON : IMessage<IAANKJHMPON>, IMessage, IEquatable<IAANKJHMPON>, IDeepCloneable<IAANKJHMPON>, IBufferMessage
		{
			private static readonly MessageParser<IAANKJHMPON> MMNJJHHIGGP = new MessageParser<IAANKJHMPON>(() => new IAANKJHMPON());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PNMCJNAFGCM = 1;

			private uint NLKGJLCCJJF;

			public const int AAFMGEIHBII = 2;

			private uint IGEOMKOHAIJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IAANKJHMPON> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DMPPHNAHLFH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HHOGJINJJFJ
			{
				get
				{
					return NLKGJLCCJJF;
				}
				set
				{
					NLKGJLCCJJF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KGNEAEKCBLM
			{
				get
				{
					return IGEOMKOHAIJ;
				}
				set
				{
					IGEOMKOHAIJ = value;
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
			public void MergeFrom(IAANKJHMPON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HHOGJINJJFJ != 0)
					{
						HHOGJINJJFJ = FAGMGGJEEDO.HHOGJINJJFJ;
					}
					if (FAGMGGJEEDO.KGNEAEKCBLM != 0)
					{
						KGNEAEKCBLM = FAGMGGJEEDO.KGNEAEKCBLM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IAANKJHMPON Clone()
			{
				return new IAANKJHMPON(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IAANKJHMPON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HHOGJINJJFJ != FAGMGGJEEDO.HHOGJINJJFJ)
				{
					return false;
				}
				if (KGNEAEKCBLM != FAGMGGJEEDO.KGNEAEKCBLM)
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
				if (HHOGJINJJFJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HHOGJINJJFJ);
				}
				if (KGNEAEKCBLM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KGNEAEKCBLM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IAANKJHMPON()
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
						HHOGJINJJFJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						KGNEAEKCBLM = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IAANKJHMPON(IAANKJHMPON FAGMGGJEEDO)
				: this()
			{
				NLKGJLCCJJF = FAGMGGJEEDO.NLKGJLCCJJF;
				IGEOMKOHAIJ = FAGMGGJEEDO.IGEOMKOHAIJ;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HHOGJINJJFJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HHOGJINJJFJ);
				}
				if (KGNEAEKCBLM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(KGNEAEKCBLM);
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
				if (HHOGJINJJFJ != 0)
				{
					num ^= HHOGJINJJFJ.GetHashCode();
				}
				if (KGNEAEKCBLM != 0)
				{
					num ^= KGNEAEKCBLM.GetHashCode();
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
				return Equals(FAGMGGJEEDO as IAANKJHMPON);
			}
		}

		public sealed class HEAJDBLDBOH : IMessage<HEAJDBLDBOH>, IMessage, IEquatable<HEAJDBLDBOH>, IDeepCloneable<HEAJDBLDBOH>, IBufferMessage
		{
			private static readonly MessageParser<HEAJDBLDBOH> MMNJJHHIGGP = new MessageParser<HEAJDBLDBOH>(() => new HEAJDBLDBOH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGKFBHKANLA = 1;

			private uint ANIGEPFCIAD;

			public const int MGOBGABJPAH = 2;

			private uint ECDFHGINCPC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HEAJDBLDBOH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DMPPHNAHLFH.AJBGJDMNCDO.NestedTypes.get_Item(1);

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public HEAJDBLDBOH()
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
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (LDGIGHCJCIM != 0)
				{
					num ^= LDGIGHCJCIM.GetHashCode();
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
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (LDGIGHCJCIM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HEAJDBLDBOH(HEAJDBLDBOH FAGMGGJEEDO)
				: this()
			{
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (LDGIGHCJCIM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HEAJDBLDBOH Clone()
			{
				return new HEAJDBLDBOH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HEAJDBLDBOH FAGMGGJEEDO)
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
				if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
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
					case 16u:
						LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HEAJDBLDBOH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
					}
					if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
					{
						LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HEAJDBLDBOH);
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
		}

		public sealed class LAKMJAJJEMB : IMessage<LAKMJAJJEMB>, IMessage, IEquatable<LAKMJAJJEMB>, IDeepCloneable<LAKMJAJJEMB>, IBufferMessage
		{
			private static readonly MessageParser<LAKMJAJJEMB> MMNJJHHIGGP = new MessageParser<LAKMJAJJEMB>(() => new LAKMJAJJEMB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GBMPNJEKFEA = 1;

			private uint NPGHHNKHHAA;

			public const int NPLOJGLIMPJ = 2;

			private uint BPBFDECJNGD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LAKMJAJJEMB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DMPPHNAHLFH.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CGIENHDBKFE
			{
				get
				{
					return NPGHHNKHHAA;
				}
				set
				{
					NPGHHNKHHAA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HILHMKMPPIO
			{
				get
				{
					return BPBFDECJNGD;
				}
				set
				{
					BPBFDECJNGD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LAKMJAJJEMB()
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
				if (CGIENHDBKFE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CGIENHDBKFE);
				}
				if (HILHMKMPPIO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HILHMKMPPIO);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LAKMJAJJEMB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CGIENHDBKFE != 0)
					{
						CGIENHDBKFE = FAGMGGJEEDO.CGIENHDBKFE;
					}
					if (FAGMGGJEEDO.HILHMKMPPIO != 0)
					{
						HILHMKMPPIO = FAGMGGJEEDO.HILHMKMPPIO;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LAKMJAJJEMB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CGIENHDBKFE != FAGMGGJEEDO.CGIENHDBKFE)
				{
					return false;
				}
				if (HILHMKMPPIO != FAGMGGJEEDO.HILHMKMPPIO)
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
						CGIENHDBKFE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						HILHMKMPPIO = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CGIENHDBKFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(CGIENHDBKFE);
				}
				if (HILHMKMPPIO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HILHMKMPPIO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LAKMJAJJEMB Clone()
			{
				return new LAKMJAJJEMB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LAKMJAJJEMB(LAKMJAJJEMB FAGMGGJEEDO)
				: this()
			{
				NPGHHNKHHAA = FAGMGGJEEDO.NPGHHNKHHAA;
				BPBFDECJNGD = FAGMGGJEEDO.BPBFDECJNGD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				return Equals(FAGMGGJEEDO as LAKMJAJJEMB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (CGIENHDBKFE != 0)
				{
					num ^= CGIENHDBKFE.GetHashCode();
				}
				if (HILHMKMPPIO != 0)
				{
					num ^= HILHMKMPPIO.GetHashCode();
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
		}

		public sealed class DKIHKNAFIMM : IMessage<DKIHKNAFIMM>, IMessage, IEquatable<DKIHKNAFIMM>, IDeepCloneable<DKIHKNAFIMM>, IBufferMessage
		{
			private static readonly MessageParser<DKIHKNAFIMM> MMNJJHHIGGP = new MessageParser<DKIHKNAFIMM>(() => new DKIHKNAFIMM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FKLKIJGCJOL = 1;

			private uint HODGPJMHFCG;

			public const int LJIPBDDHBKI = 2;

			private uint DGLCAPLJLKA;

			public const int FBMELGGHDHA = 3;

			private uint FLFOEKPLICD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DKIHKNAFIMM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DMPPHNAHLFH.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BDLBLCAEKGM
			{
				get
				{
					return HODGPJMHFCG;
				}
				set
				{
					HODGPJMHFCG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FLEJAHLLJLE
			{
				get
				{
					return DGLCAPLJLKA;
				}
				set
				{
					DGLCAPLJLKA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
				if (BDLBLCAEKGM != 0)
				{
					num ^= BDLBLCAEKGM.GetHashCode();
				}
				if (FLEJAHLLJLE != 0)
				{
					num ^= FLEJAHLLJLE.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DKIHKNAFIMM(DKIHKNAFIMM FAGMGGJEEDO)
				: this()
			{
				HODGPJMHFCG = FAGMGGJEEDO.HODGPJMHFCG;
				DGLCAPLJLKA = FAGMGGJEEDO.DGLCAPLJLKA;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BDLBLCAEKGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BDLBLCAEKGM);
				}
				if (FLEJAHLLJLE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FLEJAHLLJLE);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DKIHKNAFIMM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BDLBLCAEKGM != FAGMGGJEEDO.BDLBLCAEKGM)
				{
					return false;
				}
				if (FLEJAHLLJLE != FAGMGGJEEDO.FLEJAHLLJLE)
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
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
						BDLBLCAEKGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						FLEJAHLLJLE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKIHKNAFIMM()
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
			public DKIHKNAFIMM Clone()
			{
				return new DKIHKNAFIMM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BDLBLCAEKGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BDLBLCAEKGM);
				}
				if (FLEJAHLLJLE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(FLEJAHLLJLE);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DKIHKNAFIMM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BDLBLCAEKGM != 0)
					{
						BDLBLCAEKGM = FAGMGGJEEDO.BDLBLCAEKGM;
					}
					if (FAGMGGJEEDO.FLEJAHLLJLE != 0)
					{
						FLEJAHLLJLE = FAGMGGJEEDO.FLEJAHLLJLE;
					}
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DKIHKNAFIMM);
			}
		}

		public sealed class KIHNNAIHKGA : IMessage<KIHNNAIHKGA>, IMessage, IEquatable<KIHNNAIHKGA>, IDeepCloneable<KIHNNAIHKGA>, IBufferMessage
		{
			private static readonly MessageParser<KIHNNAIHKGA> MMNJJHHIGGP = new MessageParser<KIHNNAIHKGA>(() => new KIHNNAIHKGA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LJIPBDDHBKI = 1;

			private uint DGLCAPLJLKA;

			public const int FBMELGGHDHA = 2;

			private uint FLFOEKPLICD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KIHNNAIHKGA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DMPPHNAHLFH.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FLEJAHLLJLE
			{
				get
				{
					return DGLCAPLJLKA;
				}
				set
				{
					DGLCAPLJLKA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FLEJAHLLJLE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(FLEJAHLLJLE);
				}
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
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
				if (FLEJAHLLJLE != 0)
				{
					num ^= FLEJAHLLJLE.GetHashCode();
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
						FLEJAHLLJLE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FLEJAHLLJLE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FLEJAHLLJLE);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KIHNNAIHKGA Clone()
			{
				return new KIHNNAIHKGA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KIHNNAIHKGA()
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
			public KIHNNAIHKGA(KIHNNAIHKGA FAGMGGJEEDO)
				: this()
			{
				DGLCAPLJLKA = FAGMGGJEEDO.DGLCAPLJLKA;
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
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
			public bool Equals(KIHNNAIHKGA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (FLEJAHLLJLE != FAGMGGJEEDO.FLEJAHLLJLE)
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
			public void MergeFrom(KIHNNAIHKGA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.FLEJAHLLJLE != 0)
					{
						FLEJAHLLJLE = FAGMGGJEEDO.FLEJAHLLJLE;
					}
					if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
					{
						PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KIHNNAIHKGA);
			}
		}
	}

	private static readonly MessageParser<DMPPHNAHLFH> MMNJJHHIGGP = new MessageParser<DMPPHNAHLFH>(() => new DMPPHNAHLFH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int OOGDCGGCJLL = 2;

	public const int LBFHMDFCBFH = 3;

	public const int FALHFHGEKBF = 4;

	public const int MKACHLNDKLD = 5;

	public const int FLKFANLKLJL = 6;

	public const int AJFPBGPJCLD = 7;

	public const int AHGGCNIDPEE = 8;

	public const int JEBHCLNILKD = 9;

	public const int BFNELIJLBLA = 10;

	public const int NHIFEJGHOEE = 11;

	public const int FJOKCFDAJBP = 12;

	public const int ILABFOIFMNB = 13;

	public const int ANMFHBBNCNJ = 14;

	public const int IGDFNKPADKF = 15;

	public const int CJAMHMOLBBL = 16;

	public const int JBBPGBEBLBJ = 17;

	public const int NALIFLNBEPI = 18;

	public const int NKHFGEIDHGP = 19;

	public const int JHFGDOCLAAK = 20;

	public const int PIAHPHCHDKL = 21;

	public const int IKKNFOCNMJO = 22;

	public const int LCFJJDJKFPE = 23;

	private object OHEKKFEFIIN;

	private NKMLLCGAHCO CBKHAPFFPEH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DMPPHNAHLFH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBGCLIOMHED NKJDJDPEPGN
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.GunAddtion)
			{
				return null;
			}
			return (FBGCLIOMHED)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.GunAddtion : NKMLLCGAHCO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBGCLIOMHED LEFJEEBIIHG
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.GunUpdate)
			{
				return null;
			}
			return (FBGCLIOMHED)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.GunUpdate : NKMLLCGAHCO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DEODEHKONPL
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.GunDelete)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.GunDelete;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OHIDDLCEKMB
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.GunFreeze)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.GunFreeze;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EFIJHMOMONL
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.ChipAddition)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.ChipAddition;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOAADKGNCEO
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.ChipDelete)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.ChipDelete;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KIDDEPCNOOP
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.PreciousAddition)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.PreciousAddition;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NOIFKODBNDO
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.PreciousDelete)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.PreciousDelete;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DGNMHEOLOGJ
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.NodeFinish)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.NodeFinish;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFBDLPIDKCB CENEPLBPAEH
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.BuffAddition)
			{
				return null;
			}
			return (MFBDLPIDKCB)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.BuffAddition : NKMLLCGAHCO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDBFMOBHKCN.IAANKJHMPON LMJFJELDJJE
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.SectPointUpdate)
			{
				return null;
			}
			return (HDBFMOBHKCN.IAANKJHMPON)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.SectPointUpdate : NKMLLCGAHCO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OGBKNMDCBFK
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.ShopCoin)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.ShopCoin;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LJOIKMOOJBD
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.GradePoint)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.GradePoint;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LOHGMHOMCDJ
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.TalentPoint)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.TalentPoint;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGBJBFGGLFA DBPMGDNNENN
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.CollectionUpdate)
			{
				return null;
			}
			return (FGBJBFGGLFA)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.CollectionUpdate : NKMLLCGAHCO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDBFMOBHKCN.HEAJDBLDBOH EAFLHNKIABL
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.LevelExp)
			{
				return null;
			}
			return (HDBFMOBHKCN.HEAJDBLDBOH)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.LevelExp : NKMLLCGAHCO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFBDLPIDKCB JDHODBNNNJO
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.BuffDelete)
			{
				return null;
			}
			return (MFBDLPIDKCB)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.BuffDelete : NKMLLCGAHCO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DKOIKGFNEDE
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.SlgBuffAddition)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.SlgBuffAddition;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DMGOKMKDMGG
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.SlgBuffDelete)
			{
				return 0u;
			}
			return (uint)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = NKMLLCGAHCO.SlgBuffDelete;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDBFMOBHKCN.LAKMJAJJEMB ANFGIBPFCHI
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.EventOption)
			{
				return null;
			}
			return (HDBFMOBHKCN.LAKMJAJJEMB)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.EventOption : NKMLLCGAHCO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDBFMOBHKCN.DKIHKNAFIMM JMAGOKPACPF
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.BuffCountUpdate)
			{
				return null;
			}
			return (HDBFMOBHKCN.DKIHKNAFIMM)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.BuffCountUpdate : NKMLLCGAHCO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDBFMOBHKCN.KIHNNAIHKGA JKHPKBDADBN
	{
		get
		{
			if (CBKHAPFFPEH != NKMLLCGAHCO.SlgBuffCountUpdate)
			{
				return null;
			}
			return (HDBFMOBHKCN.KIHNNAIHKGA)OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
			CBKHAPFFPEH = ((value != null) ? NKMLLCGAHCO.SlgBuffCountUpdate : NKMLLCGAHCO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKMLLCGAHCO BPIKNFFNDBC => CBKHAPFFPEH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunAddtion)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NKJDJDPEPGN);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LEFJEEBIIHG);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunDelete)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DEODEHKONPL);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunFreeze)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OHIDDLCEKMB);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ChipAddition)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EFIJHMOMONL);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ChipDelete)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HOAADKGNCEO);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.PreciousAddition)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KIDDEPCNOOP);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.PreciousDelete)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NOIFKODBNDO);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.NodeFinish)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DGNMHEOLOGJ);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffAddition)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(CENEPLBPAEH);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SectPointUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(LMJFJELDJJE);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ShopCoin)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OGBKNMDCBFK);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GradePoint)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(LJOIKMOOJBD);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.TalentPoint)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(LOHGMHOMCDJ);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.CollectionUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(DBPMGDNNENN);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.LevelExp)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(EAFLHNKIABL);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffDelete)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(JDHODBNNNJO);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffAddition)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(DKOIKGFNEDE);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffDelete)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(DMGOKMKDMGG);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.EventOption)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(ANFGIBPFCHI);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffCountUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(JMAGOKPACPF);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffCountUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(JKHPKBDADBN);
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
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 24112u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMPPHNAHLFH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunAddtion)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NKJDJDPEPGN);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunUpdate)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LEFJEEBIIHG);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunDelete)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEODEHKONPL);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunFreeze)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHIDDLCEKMB);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ChipAddition)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFIJHMOMONL);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ChipDelete)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOAADKGNCEO);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.PreciousAddition)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIDDEPCNOOP);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.PreciousDelete)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOIFKODBNDO);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.NodeFinish)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGNMHEOLOGJ);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffAddition)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CENEPLBPAEH);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SectPointUpdate)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LMJFJELDJJE);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ShopCoin)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBKNMDCBFK);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GradePoint)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJOIKMOOJBD);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.TalentPoint)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOHGMHOMCDJ);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.CollectionUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DBPMGDNNENN);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.LevelExp)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EAFLHNKIABL);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffDelete)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JDHODBNNNJO);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffAddition)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DKOIKGFNEDE);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffDelete)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DMGOKMKDMGG);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.EventOption)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ANFGIBPFCHI);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffCountUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JMAGOKPACPF);
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffCountUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JKHPKBDADBN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DMPPHNAHLFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		switch (FAGMGGJEEDO.BPIKNFFNDBC)
		{
		case NKMLLCGAHCO.GunAddtion:
			if (NKJDJDPEPGN == null)
			{
				NKJDJDPEPGN = new FBGCLIOMHED();
			}
			NKJDJDPEPGN.MergeFrom(FAGMGGJEEDO.NKJDJDPEPGN);
			break;
		case NKMLLCGAHCO.GunUpdate:
			if (LEFJEEBIIHG == null)
			{
				LEFJEEBIIHG = new FBGCLIOMHED();
			}
			LEFJEEBIIHG.MergeFrom(FAGMGGJEEDO.LEFJEEBIIHG);
			break;
		case NKMLLCGAHCO.GunDelete:
			DEODEHKONPL = FAGMGGJEEDO.DEODEHKONPL;
			break;
		case NKMLLCGAHCO.GunFreeze:
			OHIDDLCEKMB = FAGMGGJEEDO.OHIDDLCEKMB;
			break;
		case NKMLLCGAHCO.ChipAddition:
			EFIJHMOMONL = FAGMGGJEEDO.EFIJHMOMONL;
			break;
		case NKMLLCGAHCO.ChipDelete:
			HOAADKGNCEO = FAGMGGJEEDO.HOAADKGNCEO;
			break;
		case NKMLLCGAHCO.PreciousAddition:
			KIDDEPCNOOP = FAGMGGJEEDO.KIDDEPCNOOP;
			break;
		case NKMLLCGAHCO.PreciousDelete:
			NOIFKODBNDO = FAGMGGJEEDO.NOIFKODBNDO;
			break;
		case NKMLLCGAHCO.NodeFinish:
			DGNMHEOLOGJ = FAGMGGJEEDO.DGNMHEOLOGJ;
			break;
		case NKMLLCGAHCO.BuffAddition:
			if (CENEPLBPAEH == null)
			{
				CENEPLBPAEH = new MFBDLPIDKCB();
			}
			CENEPLBPAEH.MergeFrom(FAGMGGJEEDO.CENEPLBPAEH);
			break;
		case NKMLLCGAHCO.SectPointUpdate:
			if (LMJFJELDJJE == null)
			{
				LMJFJELDJJE = new HDBFMOBHKCN.IAANKJHMPON();
			}
			LMJFJELDJJE.MergeFrom(FAGMGGJEEDO.LMJFJELDJJE);
			break;
		case NKMLLCGAHCO.ShopCoin:
			OGBKNMDCBFK = FAGMGGJEEDO.OGBKNMDCBFK;
			break;
		case NKMLLCGAHCO.GradePoint:
			LJOIKMOOJBD = FAGMGGJEEDO.LJOIKMOOJBD;
			break;
		case NKMLLCGAHCO.TalentPoint:
			LOHGMHOMCDJ = FAGMGGJEEDO.LOHGMHOMCDJ;
			break;
		case NKMLLCGAHCO.CollectionUpdate:
			if (DBPMGDNNENN == null)
			{
				DBPMGDNNENN = new FGBJBFGGLFA();
			}
			DBPMGDNNENN.MergeFrom(FAGMGGJEEDO.DBPMGDNNENN);
			break;
		case NKMLLCGAHCO.LevelExp:
			if (EAFLHNKIABL == null)
			{
				EAFLHNKIABL = new HDBFMOBHKCN.HEAJDBLDBOH();
			}
			EAFLHNKIABL.MergeFrom(FAGMGGJEEDO.EAFLHNKIABL);
			break;
		case NKMLLCGAHCO.BuffDelete:
			if (JDHODBNNNJO == null)
			{
				JDHODBNNNJO = new MFBDLPIDKCB();
			}
			JDHODBNNNJO.MergeFrom(FAGMGGJEEDO.JDHODBNNNJO);
			break;
		case NKMLLCGAHCO.SlgBuffAddition:
			DKOIKGFNEDE = FAGMGGJEEDO.DKOIKGFNEDE;
			break;
		case NKMLLCGAHCO.SlgBuffDelete:
			DMGOKMKDMGG = FAGMGGJEEDO.DMGOKMKDMGG;
			break;
		case NKMLLCGAHCO.EventOption:
			if (ANFGIBPFCHI == null)
			{
				ANFGIBPFCHI = new HDBFMOBHKCN.LAKMJAJJEMB();
			}
			ANFGIBPFCHI.MergeFrom(FAGMGGJEEDO.ANFGIBPFCHI);
			break;
		case NKMLLCGAHCO.BuffCountUpdate:
			if (JMAGOKPACPF == null)
			{
				JMAGOKPACPF = new HDBFMOBHKCN.DKIHKNAFIMM();
			}
			JMAGOKPACPF.MergeFrom(FAGMGGJEEDO.JMAGOKPACPF);
			break;
		case NKMLLCGAHCO.SlgBuffCountUpdate:
			if (JKHPKBDADBN == null)
			{
				JKHPKBDADBN = new HDBFMOBHKCN.KIHNNAIHKGA();
			}
			JKHPKBDADBN.MergeFrom(FAGMGGJEEDO.JKHPKBDADBN);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DMPPHNAHLFH(DMPPHNAHLFH FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		switch (FAGMGGJEEDO.BPIKNFFNDBC)
		{
		case NKMLLCGAHCO.GunAddtion:
			NKJDJDPEPGN = FAGMGGJEEDO.NKJDJDPEPGN.Clone();
			break;
		case NKMLLCGAHCO.GunUpdate:
			LEFJEEBIIHG = FAGMGGJEEDO.LEFJEEBIIHG.Clone();
			break;
		case NKMLLCGAHCO.GunDelete:
			DEODEHKONPL = FAGMGGJEEDO.DEODEHKONPL;
			break;
		case NKMLLCGAHCO.GunFreeze:
			OHIDDLCEKMB = FAGMGGJEEDO.OHIDDLCEKMB;
			break;
		case NKMLLCGAHCO.ChipAddition:
			EFIJHMOMONL = FAGMGGJEEDO.EFIJHMOMONL;
			break;
		case NKMLLCGAHCO.ChipDelete:
			HOAADKGNCEO = FAGMGGJEEDO.HOAADKGNCEO;
			break;
		case NKMLLCGAHCO.PreciousAddition:
			KIDDEPCNOOP = FAGMGGJEEDO.KIDDEPCNOOP;
			break;
		case NKMLLCGAHCO.PreciousDelete:
			NOIFKODBNDO = FAGMGGJEEDO.NOIFKODBNDO;
			break;
		case NKMLLCGAHCO.NodeFinish:
			DGNMHEOLOGJ = FAGMGGJEEDO.DGNMHEOLOGJ;
			break;
		case NKMLLCGAHCO.BuffAddition:
			CENEPLBPAEH = FAGMGGJEEDO.CENEPLBPAEH.Clone();
			break;
		case NKMLLCGAHCO.SectPointUpdate:
			LMJFJELDJJE = FAGMGGJEEDO.LMJFJELDJJE.Clone();
			break;
		case NKMLLCGAHCO.ShopCoin:
			OGBKNMDCBFK = FAGMGGJEEDO.OGBKNMDCBFK;
			break;
		case NKMLLCGAHCO.GradePoint:
			LJOIKMOOJBD = FAGMGGJEEDO.LJOIKMOOJBD;
			break;
		case NKMLLCGAHCO.TalentPoint:
			LOHGMHOMCDJ = FAGMGGJEEDO.LOHGMHOMCDJ;
			break;
		case NKMLLCGAHCO.CollectionUpdate:
			DBPMGDNNENN = FAGMGGJEEDO.DBPMGDNNENN.Clone();
			break;
		case NKMLLCGAHCO.LevelExp:
			EAFLHNKIABL = FAGMGGJEEDO.EAFLHNKIABL.Clone();
			break;
		case NKMLLCGAHCO.BuffDelete:
			JDHODBNNNJO = FAGMGGJEEDO.JDHODBNNNJO.Clone();
			break;
		case NKMLLCGAHCO.SlgBuffAddition:
			DKOIKGFNEDE = FAGMGGJEEDO.DKOIKGFNEDE;
			break;
		case NKMLLCGAHCO.SlgBuffDelete:
			DMGOKMKDMGG = FAGMGGJEEDO.DMGOKMKDMGG;
			break;
		case NKMLLCGAHCO.EventOption:
			ANFGIBPFCHI = FAGMGGJEEDO.ANFGIBPFCHI.Clone();
			break;
		case NKMLLCGAHCO.BuffCountUpdate:
			JMAGOKPACPF = FAGMGGJEEDO.JMAGOKPACPF.Clone();
			break;
		case NKMLLCGAHCO.SlgBuffCountUpdate:
			JKHPKBDADBN = FAGMGGJEEDO.JKHPKBDADBN.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMPPHNAHLFH()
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
	public void IMGFBGHGOIP()
	{
		CBKHAPFFPEH = NKMLLCGAHCO.None;
		OHEKKFEFIIN = null;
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				FBGCLIOMHED fBGCLIOMHED2 = new FBGCLIOMHED();
				if (CBKHAPFFPEH == NKMLLCGAHCO.GunAddtion)
				{
					fBGCLIOMHED2.MergeFrom(NKJDJDPEPGN);
				}
				NJLELAOLJLP.ReadMessage(fBGCLIOMHED2);
				NKJDJDPEPGN = fBGCLIOMHED2;
				break;
			}
			case 26u:
			{
				FBGCLIOMHED fBGCLIOMHED = new FBGCLIOMHED();
				if (CBKHAPFFPEH == NKMLLCGAHCO.GunUpdate)
				{
					fBGCLIOMHED.MergeFrom(LEFJEEBIIHG);
				}
				NJLELAOLJLP.ReadMessage(fBGCLIOMHED);
				LEFJEEBIIHG = fBGCLIOMHED;
				break;
			}
			case 32u:
				DEODEHKONPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OHIDDLCEKMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				EFIJHMOMONL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HOAADKGNCEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KIDDEPCNOOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NOIFKODBNDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DGNMHEOLOGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
			{
				MFBDLPIDKCB mFBDLPIDKCB = new MFBDLPIDKCB();
				if (CBKHAPFFPEH == NKMLLCGAHCO.BuffAddition)
				{
					mFBDLPIDKCB.MergeFrom(CENEPLBPAEH);
				}
				NJLELAOLJLP.ReadMessage(mFBDLPIDKCB);
				CENEPLBPAEH = mFBDLPIDKCB;
				break;
			}
			case 98u:
			{
				HDBFMOBHKCN.IAANKJHMPON iAANKJHMPON = new HDBFMOBHKCN.IAANKJHMPON();
				if (CBKHAPFFPEH == NKMLLCGAHCO.SectPointUpdate)
				{
					iAANKJHMPON.MergeFrom(LMJFJELDJJE);
				}
				NJLELAOLJLP.ReadMessage(iAANKJHMPON);
				LMJFJELDJJE = iAANKJHMPON;
				break;
			}
			case 104u:
				OGBKNMDCBFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				LJOIKMOOJBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				LOHGMHOMCDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
			{
				FGBJBFGGLFA fGBJBFGGLFA = new FGBJBFGGLFA();
				if (CBKHAPFFPEH == NKMLLCGAHCO.CollectionUpdate)
				{
					fGBJBFGGLFA.MergeFrom(DBPMGDNNENN);
				}
				NJLELAOLJLP.ReadMessage(fGBJBFGGLFA);
				DBPMGDNNENN = fGBJBFGGLFA;
				break;
			}
			case 138u:
			{
				HDBFMOBHKCN.HEAJDBLDBOH hEAJDBLDBOH = new HDBFMOBHKCN.HEAJDBLDBOH();
				if (CBKHAPFFPEH == NKMLLCGAHCO.LevelExp)
				{
					hEAJDBLDBOH.MergeFrom(EAFLHNKIABL);
				}
				NJLELAOLJLP.ReadMessage(hEAJDBLDBOH);
				EAFLHNKIABL = hEAJDBLDBOH;
				break;
			}
			case 146u:
			{
				MFBDLPIDKCB mFBDLPIDKCB2 = new MFBDLPIDKCB();
				if (CBKHAPFFPEH == NKMLLCGAHCO.BuffDelete)
				{
					mFBDLPIDKCB2.MergeFrom(JDHODBNNNJO);
				}
				NJLELAOLJLP.ReadMessage(mFBDLPIDKCB2);
				JDHODBNNNJO = mFBDLPIDKCB2;
				break;
			}
			case 152u:
				DKOIKGFNEDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				DMGOKMKDMGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 170u:
			{
				HDBFMOBHKCN.LAKMJAJJEMB lAKMJAJJEMB = new HDBFMOBHKCN.LAKMJAJJEMB();
				if (CBKHAPFFPEH == NKMLLCGAHCO.EventOption)
				{
					lAKMJAJJEMB.MergeFrom(ANFGIBPFCHI);
				}
				NJLELAOLJLP.ReadMessage(lAKMJAJJEMB);
				ANFGIBPFCHI = lAKMJAJJEMB;
				break;
			}
			case 178u:
			{
				HDBFMOBHKCN.DKIHKNAFIMM dKIHKNAFIMM = new HDBFMOBHKCN.DKIHKNAFIMM();
				if (CBKHAPFFPEH == NKMLLCGAHCO.BuffCountUpdate)
				{
					dKIHKNAFIMM.MergeFrom(JMAGOKPACPF);
				}
				NJLELAOLJLP.ReadMessage(dKIHKNAFIMM);
				JMAGOKPACPF = dKIHKNAFIMM;
				break;
			}
			case 186u:
			{
				HDBFMOBHKCN.KIHNNAIHKGA kIHNNAIHKGA = new HDBFMOBHKCN.KIHNNAIHKGA();
				if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffCountUpdate)
				{
					kIHNNAIHKGA.MergeFrom(JKHPKBDADBN);
				}
				NJLELAOLJLP.ReadMessage(kIHNNAIHKGA);
				JKHPKBDADBN = kIHNNAIHKGA;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DMPPHNAHLFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!object.Equals(NKJDJDPEPGN, FAGMGGJEEDO.NKJDJDPEPGN))
		{
			return false;
		}
		if (!object.Equals(LEFJEEBIIHG, FAGMGGJEEDO.LEFJEEBIIHG))
		{
			return false;
		}
		if (DEODEHKONPL != FAGMGGJEEDO.DEODEHKONPL)
		{
			return false;
		}
		if (OHIDDLCEKMB != FAGMGGJEEDO.OHIDDLCEKMB)
		{
			return false;
		}
		if (EFIJHMOMONL != FAGMGGJEEDO.EFIJHMOMONL)
		{
			return false;
		}
		if (HOAADKGNCEO != FAGMGGJEEDO.HOAADKGNCEO)
		{
			return false;
		}
		if (KIDDEPCNOOP != FAGMGGJEEDO.KIDDEPCNOOP)
		{
			return false;
		}
		if (NOIFKODBNDO != FAGMGGJEEDO.NOIFKODBNDO)
		{
			return false;
		}
		if (DGNMHEOLOGJ != FAGMGGJEEDO.DGNMHEOLOGJ)
		{
			return false;
		}
		if (!object.Equals(CENEPLBPAEH, FAGMGGJEEDO.CENEPLBPAEH))
		{
			return false;
		}
		if (!object.Equals(LMJFJELDJJE, FAGMGGJEEDO.LMJFJELDJJE))
		{
			return false;
		}
		if (OGBKNMDCBFK != FAGMGGJEEDO.OGBKNMDCBFK)
		{
			return false;
		}
		if (LJOIKMOOJBD != FAGMGGJEEDO.LJOIKMOOJBD)
		{
			return false;
		}
		if (LOHGMHOMCDJ != FAGMGGJEEDO.LOHGMHOMCDJ)
		{
			return false;
		}
		if (!object.Equals(DBPMGDNNENN, FAGMGGJEEDO.DBPMGDNNENN))
		{
			return false;
		}
		if (!object.Equals(EAFLHNKIABL, FAGMGGJEEDO.EAFLHNKIABL))
		{
			return false;
		}
		if (!object.Equals(JDHODBNNNJO, FAGMGGJEEDO.JDHODBNNNJO))
		{
			return false;
		}
		if (DKOIKGFNEDE != FAGMGGJEEDO.DKOIKGFNEDE)
		{
			return false;
		}
		if (DMGOKMKDMGG != FAGMGGJEEDO.DMGOKMKDMGG)
		{
			return false;
		}
		if (!object.Equals(ANFGIBPFCHI, FAGMGGJEEDO.ANFGIBPFCHI))
		{
			return false;
		}
		if (!object.Equals(JMAGOKPACPF, FAGMGGJEEDO.JMAGOKPACPF))
		{
			return false;
		}
		if (!object.Equals(JKHPKBDADBN, FAGMGGJEEDO.JKHPKBDADBN))
		{
			return false;
		}
		if (BPIKNFFNDBC != FAGMGGJEEDO.BPIKNFFNDBC)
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
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunAddtion)
		{
			num ^= NKJDJDPEPGN.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunUpdate)
		{
			num ^= LEFJEEBIIHG.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunDelete)
		{
			num ^= DEODEHKONPL.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GunFreeze)
		{
			num ^= OHIDDLCEKMB.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ChipAddition)
		{
			num ^= EFIJHMOMONL.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ChipDelete)
		{
			num ^= HOAADKGNCEO.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.PreciousAddition)
		{
			num ^= KIDDEPCNOOP.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.PreciousDelete)
		{
			num ^= NOIFKODBNDO.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.NodeFinish)
		{
			num ^= DGNMHEOLOGJ.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffAddition)
		{
			num ^= CENEPLBPAEH.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SectPointUpdate)
		{
			num ^= LMJFJELDJJE.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.ShopCoin)
		{
			num ^= OGBKNMDCBFK.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.GradePoint)
		{
			num ^= LJOIKMOOJBD.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.TalentPoint)
		{
			num ^= LOHGMHOMCDJ.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.CollectionUpdate)
		{
			num ^= DBPMGDNNENN.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.LevelExp)
		{
			num ^= EAFLHNKIABL.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffDelete)
		{
			num ^= JDHODBNNNJO.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffAddition)
		{
			num ^= DKOIKGFNEDE.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffDelete)
		{
			num ^= DMGOKMKDMGG.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.EventOption)
		{
			num ^= ANFGIBPFCHI.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.BuffCountUpdate)
		{
			num ^= JMAGOKPACPF.GetHashCode();
		}
		if (CBKHAPFFPEH == NKMLLCGAHCO.SlgBuffCountUpdate)
		{
			num ^= JKHPKBDADBN.GetHashCode();
		}
		num ^= (int)CBKHAPFFPEH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMPPHNAHLFH Clone()
	{
		return new DMPPHNAHLFH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
