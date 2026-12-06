using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GFBMOEAPICE : IMessage<GFBMOEAPICE>, IMessage, IEquatable<GFBMOEAPICE>, IDeepCloneable<GFBMOEAPICE>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class MCIKDKGAHPM
	{
		public sealed class EONHDCEJMOJ : IMessage<EONHDCEJMOJ>, IMessage, IEquatable<EONHDCEJMOJ>, IDeepCloneable<EONHDCEJMOJ>, IBufferMessage
		{
			private static readonly MessageParser<EONHDCEJMOJ> MMNJJHHIGGP = new MessageParser<EONHDCEJMOJ>(() => new EONHDCEJMOJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IKDJKIMLHFK = 1;

			private uint IJLCNFMGBLD;

			public const int OKMLHDAHKMB = 2;

			private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

			public const int BCIGEIMIDEG = 3;

			private bool OABKDBCHNIG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EONHDCEJMOJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GFBMOEAPICE.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KJFMCPPHGKL
			{
				get
				{
					return IJLCNFMGBLD;
				}
				set
				{
					IJLCNFMGBLD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool HHNLCPGAEGH
			{
				get
				{
					return OABKDBCHNIG;
				}
				set
				{
					OABKDBCHNIG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KJFMCPPHGKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KJFMCPPHGKL);
				}
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
				if (HHNLCPGAEGH)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(HHNLCPGAEGH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(EONHDCEJMOJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KJFMCPPHGKL != 0)
					{
						KJFMCPPHGKL = FAGMGGJEEDO.KJFMCPPHGKL;
					}
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
					if (FAGMGGJEEDO.HHNLCPGAEGH)
					{
						HHNLCPGAEGH = FAGMGGJEEDO.HHNLCPGAEGH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EONHDCEJMOJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EONHDCEJMOJ()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EONHDCEJMOJ Clone()
			{
				return new EONHDCEJMOJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KJFMCPPHGKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KJFMCPPHGKL);
				}
				num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
				if (HHNLCPGAEGH)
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
			public EONHDCEJMOJ(EONHDCEJMOJ FAGMGGJEEDO)
				: this()
			{
				IJLCNFMGBLD = FAGMGGJEEDO.IJLCNFMGBLD;
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				OABKDBCHNIG = FAGMGGJEEDO.OABKDBCHNIG;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (KJFMCPPHGKL != 0)
				{
					num ^= KJFMCPPHGKL.GetHashCode();
				}
				num ^= CDLGLPAMBLK.GetHashCode();
				if (HHNLCPGAEGH)
				{
					num ^= HHNLCPGAEGH.GetHashCode();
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
						KJFMCPPHGKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
						break;
					case 24u:
						HHNLCPGAEGH = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EONHDCEJMOJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KJFMCPPHGKL != FAGMGGJEEDO.KJFMCPPHGKL)
				{
					return false;
				}
				if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
				{
					return false;
				}
				if (HHNLCPGAEGH != FAGMGGJEEDO.HHNLCPGAEGH)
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
		}

		public sealed class AKFOLKCHNMI : IMessage<AKFOLKCHNMI>, IMessage, IEquatable<AKFOLKCHNMI>, IDeepCloneable<AKFOLKCHNMI>, IBufferMessage
		{
			private static readonly MessageParser<AKFOLKCHNMI> MMNJJHHIGGP = new MessageParser<AKFOLKCHNMI>(() => new AKFOLKCHNMI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KHHHCIMKIPK = 1;

			private static readonly FieldCodec<EONHDCEJMOJ> JOFCNOJKEAA = FieldCodec.ForMessage(10u, EONHDCEJMOJ.IDHIIDONIOL);

			private readonly RepeatedField<EONHDCEJMOJ> IDAMHKKEFOJ = new RepeatedField<EONHDCEJMOJ>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AKFOLKCHNMI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GFBMOEAPICE.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<EONHDCEJMOJ> OEODGACFJPM => IDAMHKKEFOJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += IDAMHKKEFOJ.CalculateSize(JOFCNOJKEAA);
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
				num ^= IDAMHKKEFOJ.GetHashCode();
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
				IDAMHKKEFOJ.WriteTo(ref PIDKCNDGKEF, JOFCNOJKEAA);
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
			public bool Equals(AKFOLKCHNMI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!IDAMHKKEFOJ.Equals(FAGMGGJEEDO.IDAMHKKEFOJ))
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
						IDAMHKKEFOJ.AddEntriesFrom(ref NJLELAOLJLP, JOFCNOJKEAA);
					}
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
			public AKFOLKCHNMI(AKFOLKCHNMI FAGMGGJEEDO)
				: this()
			{
				IDAMHKKEFOJ = FAGMGGJEEDO.IDAMHKKEFOJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKFOLKCHNMI()
			{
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
				return Equals(FAGMGGJEEDO as AKFOLKCHNMI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AKFOLKCHNMI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IDAMHKKEFOJ.Add(FAGMGGJEEDO.IDAMHKKEFOJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKFOLKCHNMI Clone()
			{
				return new AKFOLKCHNMI(this);
			}
		}
	}

	private static readonly MessageParser<GFBMOEAPICE> MMNJJHHIGGP = new MessageParser<GFBMOEAPICE>(() => new GFBMOEAPICE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NNMDMJADAKH = 1;

	private uint EDEOCJLMOCE;

	public const int MDBHGMJDMGA = 2;

	private bool FKEFPIAJPDI;

	public const int LHBPAEGLLKL = 3;

	private static readonly FieldCodec<MCIKDKGAHPM.AKFOLKCHNMI> KHPEEABBNAL = FieldCodec.ForMessage(26u, MCIKDKGAHPM.AKFOLKCHNMI.IDHIIDONIOL);

	private readonly RepeatedField<MCIKDKGAHPM.AKFOLKCHNMI> LGCLAAGFCJI = new RepeatedField<MCIKDKGAHPM.AKFOLKCHNMI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GFBMOEAPICE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLJAOABPEEF
	{
		get
		{
			return EDEOCJLMOCE;
		}
		set
		{
			EDEOCJLMOCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NAKOOJHAIBA
	{
		get
		{
			return FKEFPIAJPDI;
		}
		set
		{
			FKEFPIAJPDI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MCIKDKGAHPM.AKFOLKCHNMI> GNDLPDGPEAF => LGCLAAGFCJI;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BLJAOABPEEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLJAOABPEEF);
		}
		if (NAKOOJHAIBA)
		{
			num += 2;
		}
		num += LGCLAAGFCJI.CalculateSize(KHPEEABBNAL);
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFBMOEAPICE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GFBMOEAPICE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BLJAOABPEEF != FAGMGGJEEDO.BLJAOABPEEF)
		{
			return false;
		}
		if (NAKOOJHAIBA != FAGMGGJEEDO.NAKOOJHAIBA)
		{
			return false;
		}
		if (!LGCLAAGFCJI.Equals(FAGMGGJEEDO.LGCLAAGFCJI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFBMOEAPICE(GFBMOEAPICE FAGMGGJEEDO)
		: this()
	{
		EDEOCJLMOCE = FAGMGGJEEDO.EDEOCJLMOCE;
		FKEFPIAJPDI = FAGMGGJEEDO.FKEFPIAJPDI;
		LGCLAAGFCJI = FAGMGGJEEDO.LGCLAAGFCJI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFBMOEAPICE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GFBMOEAPICE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BLJAOABPEEF != 0)
			{
				BLJAOABPEEF = FAGMGGJEEDO.BLJAOABPEEF;
			}
			if (FAGMGGJEEDO.NAKOOJHAIBA)
			{
				NAKOOJHAIBA = FAGMGGJEEDO.NAKOOJHAIBA;
			}
			LGCLAAGFCJI.Add(FAGMGGJEEDO.LGCLAAGFCJI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFBMOEAPICE Clone()
	{
		return new GFBMOEAPICE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BLJAOABPEEF != 0)
		{
			num ^= BLJAOABPEEF.GetHashCode();
		}
		if (NAKOOJHAIBA)
		{
			num ^= NAKOOJHAIBA.GetHashCode();
		}
		num ^= LGCLAAGFCJI.GetHashCode();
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
				BLJAOABPEEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NAKOOJHAIBA = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				LGCLAAGFCJI.AddEntriesFrom(ref NJLELAOLJLP, KHPEEABBNAL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BLJAOABPEEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLJAOABPEEF);
		}
		if (NAKOOJHAIBA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(NAKOOJHAIBA);
		}
		LGCLAAGFCJI.WriteTo(ref PIDKCNDGKEF, KHPEEABBNAL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
