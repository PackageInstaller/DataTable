using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NKDKANJOEBP : IMessage<NKDKANJOEBP>, IMessage, IEquatable<NKDKANJOEBP>, IDeepCloneable<NKDKANJOEBP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class AJELJBIPHNN
	{
		public sealed class KAPCPMHJAIA : IMessage<KAPCPMHJAIA>, IMessage, IEquatable<KAPCPMHJAIA>, IDeepCloneable<KAPCPMHJAIA>, IBufferMessage
		{
			private static readonly MessageParser<KAPCPMHJAIA> MMNJJHHIGGP = new MessageParser<KAPCPMHJAIA>(() => new KAPCPMHJAIA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NIICIPKGEAF = 1;

			private long JPOBDFEJCDB;

			public const int GPABHIFAJLB = 2;

			private uint PBHGFMJGGIP;

			public const int GBNLFDFIKGD = 3;

			private uint HFEIIKIMAEA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KAPCPMHJAIA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NKDKANJOEBP.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long BCEIBHHLAJO
			{
				get
				{
					return JPOBDFEJCDB;
				}
				set
				{
					JPOBDFEJCDB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ELKDCKBJCMF
			{
				get
				{
					return PBHGFMJGGIP;
				}
				set
				{
					PBHGFMJGGIP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KJMDMNCAOHC
			{
				get
				{
					return HFEIIKIMAEA;
				}
				set
				{
					HFEIIKIMAEA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KAPCPMHJAIA Clone()
			{
				return new KAPCPMHJAIA(this);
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
						BCEIBHHLAJO = NJLELAOLJLP.ReadInt64();
						break;
					case 16u:
						ELKDCKBJCMF = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KJMDMNCAOHC = NJLELAOLJLP.ReadUInt32();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KAPCPMHJAIA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KAPCPMHJAIA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BCEIBHHLAJO != 0L)
					{
						BCEIBHHLAJO = FAGMGGJEEDO.BCEIBHHLAJO;
					}
					if (FAGMGGJEEDO.ELKDCKBJCMF != 0)
					{
						ELKDCKBJCMF = FAGMGGJEEDO.ELKDCKBJCMF;
					}
					if (FAGMGGJEEDO.KJMDMNCAOHC != 0)
					{
						KJMDMNCAOHC = FAGMGGJEEDO.KJMDMNCAOHC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KAPCPMHJAIA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BCEIBHHLAJO != FAGMGGJEEDO.BCEIBHHLAJO)
				{
					return false;
				}
				if (ELKDCKBJCMF != FAGMGGJEEDO.ELKDCKBJCMF)
				{
					return false;
				}
				if (KJMDMNCAOHC != FAGMGGJEEDO.KJMDMNCAOHC)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BCEIBHHLAJO != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(BCEIBHHLAJO);
				}
				if (ELKDCKBJCMF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ELKDCKBJCMF);
				}
				if (KJMDMNCAOHC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KJMDMNCAOHC);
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
				if (BCEIBHHLAJO != 0L)
				{
					num ^= BCEIBHHLAJO.GetHashCode();
				}
				if (ELKDCKBJCMF != 0)
				{
					num ^= ELKDCKBJCMF.GetHashCode();
				}
				if (KJMDMNCAOHC != 0)
				{
					num ^= KJMDMNCAOHC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KAPCPMHJAIA(KAPCPMHJAIA FAGMGGJEEDO)
				: this()
			{
				JPOBDFEJCDB = FAGMGGJEEDO.JPOBDFEJCDB;
				PBHGFMJGGIP = FAGMGGJEEDO.PBHGFMJGGIP;
				HFEIIKIMAEA = FAGMGGJEEDO.HFEIIKIMAEA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BCEIBHHLAJO != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(BCEIBHHLAJO);
				}
				if (ELKDCKBJCMF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(ELKDCKBJCMF);
				}
				if (KJMDMNCAOHC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(KJMDMNCAOHC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KAPCPMHJAIA()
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
	}

	private static readonly MessageParser<NKDKANJOEBP> MMNJJHHIGGP = new MessageParser<NKDKANJOEBP>(() => new NKDKANJOEBP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int DAFHBEMCFMG = 2;

	private static readonly MapField<ulong, LBIFKDHGCAC>.Codec FFKFFJODADF = new MapField<ulong, LBIFKDHGCAC>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, LBIFKDHGCAC.IDHIIDONIOL), 18u);

	private readonly MapField<ulong, LBIFKDHGCAC> GPDFIMFKKCF = new MapField<ulong, LBIFKDHGCAC>();

	public const int BABJJCBLCIL = 3;

	private uint IBCHEPKKIDD;

	public const int KDNDIOKOEIB = 5;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int FPLFFDGHMIM = 6;

	private static readonly FieldCodec<uint> NDPEAHLIDND = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> IDFMBAIGJMJ = new RepeatedField<uint>();

	public const int IJNLCHEHLPH = 7;

	private AJELJBIPHNN.KAPCPMHJAIA CIBFJPCEGCO;

	public const int GAOMKLFKFKK = 8;

	private static readonly FieldCodec<uint> JFHLCHLLCHI = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> JPHDDFPLIOG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKDKANJOEBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AssistantReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<ulong, LBIFKDHGCAC> EAIDKDPDABO => GPDFIMFKKCF;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MIHBFNAANKJ
	{
		get
		{
			return IBCHEPKKIDD;
		}
		set
		{
			IBCHEPKKIDD = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GPOCAKGFCPA => IDFMBAIGJMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AJELJBIPHNN.KAPCPMHJAIA ELEDADLHMLO
	{
		get
		{
			return CIBFJPCEGCO;
		}
		set
		{
			CIBFJPCEGCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CCPPKHNELGL => JPHDDFPLIOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKDKANJOEBP Clone()
	{
		return new NKDKANJOEBP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NKDKANJOEBP FAGMGGJEEDO)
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
		if (!EAIDKDPDABO.Equals(FAGMGGJEEDO.EAIDKDPDABO))
		{
			return false;
		}
		if (MIHBFNAANKJ != FAGMGGJEEDO.MIHBFNAANKJ)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!IDFMBAIGJMJ.Equals(FAGMGGJEEDO.IDFMBAIGJMJ))
		{
			return false;
		}
		if (!object.Equals(ELEDADLHMLO, FAGMGGJEEDO.ELEDADLHMLO))
		{
			return false;
		}
		if (!JPHDDFPLIOG.Equals(FAGMGGJEEDO.JPHDDFPLIOG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKDKANJOEBP()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		GPDFIMFKKCF.WriteTo(ref PIDKCNDGKEF, FFKFFJODADF);
		if (MIHBFNAANKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MIHBFNAANKJ);
		}
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		IDFMBAIGJMJ.WriteTo(ref PIDKCNDGKEF, NDPEAHLIDND);
		if (CIBFJPCEGCO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(ELEDADLHMLO);
		}
		JPHDDFPLIOG.WriteTo(ref PIDKCNDGKEF, JFHLCHLLCHI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKDKANJOEBP(NKDKANJOEBP FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		GPDFIMFKKCF = FAGMGGJEEDO.GPDFIMFKKCF.Clone();
		IBCHEPKKIDD = FAGMGGJEEDO.IBCHEPKKIDD;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		IDFMBAIGJMJ = FAGMGGJEEDO.IDFMBAIGJMJ.Clone();
		CIBFJPCEGCO = ((FAGMGGJEEDO.CIBFJPCEGCO != null) ? FAGMGGJEEDO.CIBFJPCEGCO.Clone() : null);
		JPHDDFPLIOG = FAGMGGJEEDO.JPHDDFPLIOG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		num ^= EAIDKDPDABO.GetHashCode();
		if (MIHBFNAANKJ != 0)
		{
			num ^= MIHBFNAANKJ.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		num ^= IDFMBAIGJMJ.GetHashCode();
		if (CIBFJPCEGCO != null)
		{
			num ^= ELEDADLHMLO.GetHashCode();
		}
		num ^= JPHDDFPLIOG.GetHashCode();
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += GPDFIMFKKCF.CalculateSize(FFKFFJODADF);
		if (MIHBFNAANKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIHBFNAANKJ);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		num += IDFMBAIGJMJ.CalculateSize(NDPEAHLIDND);
		if (CIBFJPCEGCO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELEDADLHMLO);
		}
		num += JPHDDFPLIOG.CalculateSize(JFHLCHLLCHI);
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
	public void MergeFrom(NKDKANJOEBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		GPDFIMFKKCF.Add(FAGMGGJEEDO.GPDFIMFKKCF);
		if (FAGMGGJEEDO.MIHBFNAANKJ != 0)
		{
			MIHBFNAANKJ = FAGMGGJEEDO.MIHBFNAANKJ;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		IDFMBAIGJMJ.Add(FAGMGGJEEDO.IDFMBAIGJMJ);
		if (FAGMGGJEEDO.CIBFJPCEGCO != null)
		{
			if (CIBFJPCEGCO == null)
			{
				ELEDADLHMLO = new AJELJBIPHNN.KAPCPMHJAIA();
			}
			ELEDADLHMLO.MergeFrom(FAGMGGJEEDO.ELEDADLHMLO);
		}
		JPHDDFPLIOG.Add(FAGMGGJEEDO.JPHDDFPLIOG);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 18u:
				GPDFIMFKKCF.AddEntriesFrom(ref NJLELAOLJLP, FFKFFJODADF);
				break;
			case 24u:
				MIHBFNAANKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 48u:
			case 50u:
				IDFMBAIGJMJ.AddEntriesFrom(ref NJLELAOLJLP, NDPEAHLIDND);
				break;
			case 58u:
				if (CIBFJPCEGCO == null)
				{
					ELEDADLHMLO = new AJELJBIPHNN.KAPCPMHJAIA();
				}
				NJLELAOLJLP.ReadMessage(ELEDADLHMLO);
				break;
			case 64u:
			case 66u:
				JPHDDFPLIOG.AddEntriesFrom(ref NJLELAOLJLP, JFHLCHLLCHI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKDKANJOEBP);
	}
}
