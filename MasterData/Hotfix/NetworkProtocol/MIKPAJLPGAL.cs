using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MIKPAJLPGAL : IMessage<MIKPAJLPGAL>, IMessage, IEquatable<MIKPAJLPGAL>, IDeepCloneable<MIKPAJLPGAL>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NHBMOLLDOMK
	{
		public sealed class PAFGOMEODLO : IMessage<PAFGOMEODLO>, IMessage, IEquatable<PAFGOMEODLO>, IDeepCloneable<PAFGOMEODLO>, IBufferMessage
		{
			private static readonly MessageParser<PAFGOMEODLO> MMNJJHHIGGP = new MessageParser<PAFGOMEODLO>(() => new PAFGOMEODLO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANMHDHEOICH = 1;

			private uint LACDDELCCFI;

			public const int EAJAAJCJIPE = 2;

			private uint JAGCAKOHMGF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PAFGOMEODLO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MIKPAJLPGAL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BMEIDPOBFAE
			{
				get
				{
					return JAGCAKOHMGF;
				}
				set
				{
					JAGCAKOHMGF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PAFGOMEODLO FAGMGGJEEDO)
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
				if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PAFGOMEODLO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAFGOMEODLO()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (PHFCPKNENHD != 0)
				{
					num ^= PHFCPKNENHD.GetHashCode();
				}
				if (BMEIDPOBFAE != 0)
				{
					num ^= BMEIDPOBFAE.GetHashCode();
				}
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
				if (PHFCPKNENHD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
				}
				if (BMEIDPOBFAE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PAFGOMEODLO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PHFCPKNENHD != 0)
					{
						PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
					}
					if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
					{
						BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAFGOMEODLO Clone()
			{
				return new PAFGOMEODLO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAFGOMEODLO(PAFGOMEODLO FAGMGGJEEDO)
				: this()
			{
				LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (BMEIDPOBFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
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
						PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}

		public sealed class LENGICIPMAC : IMessage<LENGICIPMAC>, IMessage, IEquatable<LENGICIPMAC>, IDeepCloneable<LENGICIPMAC>, IBufferMessage
		{
			private static readonly MessageParser<LENGICIPMAC> MMNJJHHIGGP = new MessageParser<LENGICIPMAC>(() => new LENGICIPMAC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MGFBHAMEFGN = 1;

			private uint JFNCNLLOBAA;

			public const int NCHIDMJEGAF = 2;

			private static readonly FieldCodec<PAFGOMEODLO> CPBFNOLAJOJ = FieldCodec.ForMessage(18u, PAFGOMEODLO.IDHIIDONIOL);

			private readonly RepeatedField<PAFGOMEODLO> KBLNGEKOIEI = new RepeatedField<PAFGOMEODLO>();

			public const int EBPKCGOHPKD = 4;

			private uint ADIGBNCLOPB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LENGICIPMAC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MIKPAJLPGAL.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public RepeatedField<PAFGOMEODLO> DMBKKKNJHJG => KBLNGEKOIEI;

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LENGICIPMAC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LENGICIPMAC Clone()
			{
				return new LENGICIPMAC(this);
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
				if (LMCKFHOGJDO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
				}
				KBLNGEKOIEI.WriteTo(ref PIDKCNDGKEF, CPBFNOLAJOJ);
				if (PFINJNBFBFG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LENGICIPMAC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
					{
						LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
					}
					KBLNGEKOIEI.Add(FAGMGGJEEDO.KBLNGEKOIEI);
					if (FAGMGGJEEDO.PFINJNBFBFG != 0)
					{
						PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
					}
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
						LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						KBLNGEKOIEI.AddEntriesFrom(ref NJLELAOLJLP, CPBFNOLAJOJ);
						break;
					case 32u:
						PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (LMCKFHOGJDO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
				}
				num += KBLNGEKOIEI.CalculateSize(CPBFNOLAJOJ);
				if (PFINJNBFBFG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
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
			public bool Equals(LENGICIPMAC FAGMGGJEEDO)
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
				if (!KBLNGEKOIEI.Equals(FAGMGGJEEDO.KBLNGEKOIEI))
				{
					return false;
				}
				if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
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
				if (LMCKFHOGJDO != 0)
				{
					num ^= LMCKFHOGJDO.GetHashCode();
				}
				num ^= KBLNGEKOIEI.GetHashCode();
				if (PFINJNBFBFG != 0)
				{
					num ^= PFINJNBFBFG.GetHashCode();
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
				return Equals(FAGMGGJEEDO as LENGICIPMAC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LENGICIPMAC(LENGICIPMAC FAGMGGJEEDO)
				: this()
			{
				JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
				KBLNGEKOIEI = FAGMGGJEEDO.KBLNGEKOIEI.Clone();
				ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<MIKPAJLPGAL> MMNJJHHIGGP = new MessageParser<MIKPAJLPGAL>(() => new MIKPAJLPGAL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IPFLCKFIDLB = 1;

	private static readonly FieldCodec<NHBMOLLDOMK.LENGICIPMAC> CJPCPKFDEOF = FieldCodec.ForMessage(10u, NHBMOLLDOMK.LENGICIPMAC.IDHIIDONIOL);

	private readonly RepeatedField<NHBMOLLDOMK.LENGICIPMAC> BADEPGACCMI = new RepeatedField<NHBMOLLDOMK.LENGICIPMAC>();

	public const int JPLAGPJCONL = 2;

	private static readonly FieldCodec<NHBMOLLDOMK.LENGICIPMAC> KFAMKIHMLJN = FieldCodec.ForMessage(18u, NHBMOLLDOMK.LENGICIPMAC.IDHIIDONIOL);

	private readonly RepeatedField<NHBMOLLDOMK.LENGICIPMAC> FHDELOKIBFA = new RepeatedField<NHBMOLLDOMK.LENGICIPMAC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MIKPAJLPGAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NHBMOLLDOMK.LENGICIPMAC> CPBCCELOMJJ => BADEPGACCMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NHBMOLLDOMK.LENGICIPMAC> CLJCNHNCCEK => FHDELOKIBFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MIKPAJLPGAL(MIKPAJLPGAL FAGMGGJEEDO)
		: this()
	{
		BADEPGACCMI = FAGMGGJEEDO.BADEPGACCMI.Clone();
		FHDELOKIBFA = FAGMGGJEEDO.FHDELOKIBFA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MIKPAJLPGAL Clone()
	{
		return new MIKPAJLPGAL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BADEPGACCMI.WriteTo(ref PIDKCNDGKEF, CJPCPKFDEOF);
		FHDELOKIBFA.WriteTo(ref PIDKCNDGKEF, KFAMKIHMLJN);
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
		num += BADEPGACCMI.CalculateSize(CJPCPKFDEOF);
		num += FHDELOKIBFA.CalculateSize(KFAMKIHMLJN);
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
	public bool Equals(MIKPAJLPGAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BADEPGACCMI.Equals(FAGMGGJEEDO.BADEPGACCMI))
		{
			return false;
		}
		if (!FHDELOKIBFA.Equals(FAGMGGJEEDO.FHDELOKIBFA))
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
				BADEPGACCMI.AddEntriesFrom(ref NJLELAOLJLP, CJPCPKFDEOF);
				break;
			case 18u:
				FHDELOKIBFA.AddEntriesFrom(ref NJLELAOLJLP, KFAMKIHMLJN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BADEPGACCMI.GetHashCode();
		num ^= FHDELOKIBFA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIKPAJLPGAL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIKPAJLPGAL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MIKPAJLPGAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BADEPGACCMI.Add(FAGMGGJEEDO.BADEPGACCMI);
			FHDELOKIBFA.Add(FAGMGGJEEDO.FHDELOKIBFA);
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
