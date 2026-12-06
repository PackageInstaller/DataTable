using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AHDIPMKNOAD : IMessage<AHDIPMKNOAD>, IMessage, IEquatable<AHDIPMKNOAD>, IDeepCloneable<AHDIPMKNOAD>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BAMMCFFHDPO
	{
		public sealed class MPDEMJGPPLB : IMessage<MPDEMJGPPLB>, IMessage, IEquatable<MPDEMJGPPLB>, IDeepCloneable<MPDEMJGPPLB>, IBufferMessage
		{
			private static readonly MessageParser<MPDEMJGPPLB> MMNJJHHIGGP = new MessageParser<MPDEMJGPPLB>(() => new MPDEMJGPPLB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GHIFMDKICNB = 1;

			private uint NEBEOEIEGAI;

			public const int PFIAECPBHFG = 2;

			private bool GGICBJAGEEA;

			public const int FIALDIGDJJO = 3;

			private long FDCFHNFBHNE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MPDEMJGPPLB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AHDIPMKNOAD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool KBGLJBKGIBB
			{
				get
				{
					return GGICBJAGEEA;
				}
				set
				{
					GGICBJAGEEA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long LCBBKGPGDGG
			{
				get
				{
					return FDCFHNFBHNE;
				}
				set
				{
					FDCFHNFBHNE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MPDEMJGPPLB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
					{
						FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
					}
					if (FAGMGGJEEDO.KBGLJBKGIBB)
					{
						KBGLJBKGIBB = FAGMGGJEEDO.KBGLJBKGIBB;
					}
					if (FAGMGGJEEDO.LCBBKGPGDGG != 0L)
					{
						LCBBKGPGDGG = FAGMGGJEEDO.LCBBKGPGDGG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MPDEMJGPPLB Clone()
			{
				return new MPDEMJGPPLB(this);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FHIJJKLFAHG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
				}
				if (KBGLJBKGIBB)
				{
					num += 2;
				}
				if (LCBBKGPGDGG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(LCBBKGPGDGG);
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
				if (FHIJJKLFAHG != 0)
				{
					num ^= FHIJJKLFAHG.GetHashCode();
				}
				if (KBGLJBKGIBB)
				{
					num ^= KBGLJBKGIBB.GetHashCode();
				}
				if (LCBBKGPGDGG != 0L)
				{
					num ^= LCBBKGPGDGG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MPDEMJGPPLB()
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						KBGLJBKGIBB = NJLELAOLJLP.ReadBool();
						break;
					case 24u:
						LCBBKGPGDGG = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MPDEMJGPPLB FAGMGGJEEDO)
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
				if (KBGLJBKGIBB != FAGMGGJEEDO.KBGLJBKGIBB)
				{
					return false;
				}
				if (LCBBKGPGDGG != FAGMGGJEEDO.LCBBKGPGDGG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MPDEMJGPPLB(MPDEMJGPPLB FAGMGGJEEDO)
				: this()
			{
				NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
				GGICBJAGEEA = FAGMGGJEEDO.GGICBJAGEEA;
				FDCFHNFBHNE = FAGMGGJEEDO.FDCFHNFBHNE;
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FHIJJKLFAHG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
				}
				if (KBGLJBKGIBB)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(KBGLJBKGIBB);
				}
				if (LCBBKGPGDGG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(LCBBKGPGDGG);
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
				return Equals(FAGMGGJEEDO as MPDEMJGPPLB);
			}
		}
	}

	private static readonly MessageParser<AHDIPMKNOAD> MMNJJHHIGGP = new MessageParser<AHDIPMKNOAD>(() => new AHDIPMKNOAD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LMMFILGOLDM = 1;

	private static readonly MapField<uint, BAMMCFFHDPO.MPDEMJGPPLB>.Codec HPDMALOMMGI = new MapField<uint, BAMMCFFHDPO.MPDEMJGPPLB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BAMMCFFHDPO.MPDEMJGPPLB.IDHIIDONIOL), 10u);

	private readonly MapField<uint, BAMMCFFHDPO.MPDEMJGPPLB> CAMONABJOCO = new MapField<uint, BAMMCFFHDPO.MPDEMJGPPLB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AHDIPMKNOAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ExDungeonsReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, BAMMCFFHDPO.MPDEMJGPPLB> HLMKDOJFEGM => CAMONABJOCO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AHDIPMKNOAD(AHDIPMKNOAD FAGMGGJEEDO)
		: this()
	{
		CAMONABJOCO = FAGMGGJEEDO.CAMONABJOCO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AHDIPMKNOAD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CAMONABJOCO.WriteTo(ref PIDKCNDGKEF, HPDMALOMMGI);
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
	public AHDIPMKNOAD Clone()
	{
		return new AHDIPMKNOAD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HLMKDOJFEGM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AHDIPMKNOAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HLMKDOJFEGM.Equals(FAGMGGJEEDO.HLMKDOJFEGM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHDIPMKNOAD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AHDIPMKNOAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CAMONABJOCO.Add(FAGMGGJEEDO.CAMONABJOCO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CAMONABJOCO.CalculateSize(HPDMALOMMGI);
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
				CAMONABJOCO.AddEntriesFrom(ref NJLELAOLJLP, HPDMALOMMGI);
			}
		}
	}
}
