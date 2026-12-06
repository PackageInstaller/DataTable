using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EKLADIPPMBF : IMessage<EKLADIPPMBF>, IMessage, IEquatable<EKLADIPPMBF>, IDeepCloneable<EKLADIPPMBF>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GHFDBJAHACI
	{
		public sealed class EHJLJKPNIHD : IMessage<EHJLJKPNIHD>, IMessage, IEquatable<EHJLJKPNIHD>, IDeepCloneable<EHJLJKPNIHD>, IBufferMessage
		{
			private static readonly MessageParser<EHJLJKPNIHD> MMNJJHHIGGP = new MessageParser<EHJLJKPNIHD>(() => new EHJLJKPNIHD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CENHIOECADO = 1;

			private static readonly FieldCodec<uint> OBNLKAEFGKB = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> MOPGFKLHCDD = new RepeatedField<uint>();

			public const int ALBLOAKGMAJ = 2;

			private static readonly FieldCodec<uint> JJDCLAHIEFI = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> GDLAINEBOOM = new RepeatedField<uint>();

			public const int MJLCDAEADMD = 3;

			private uint OKKGMDFAENL;

			public const int DOFLAIIDNPH = 4;

			private uint EMHDJOAKACI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EHJLJKPNIHD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EKLADIPPMBF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> ABMPPHLKAPF => MOPGFKLHCDD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> AHECBGOILFI => GDLAINEBOOM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OPLJIBBDCDE
			{
				get
				{
					return OKKGMDFAENL;
				}
				set
				{
					OKKGMDFAENL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MFBBLNDDNGC
			{
				get
				{
					return EMHDJOAKACI;
				}
				set
				{
					EMHDJOAKACI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EHJLJKPNIHD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MOPGFKLHCDD.Add(FAGMGGJEEDO.MOPGFKLHCDD);
					GDLAINEBOOM.Add(FAGMGGJEEDO.GDLAINEBOOM);
					if (FAGMGGJEEDO.OPLJIBBDCDE != 0)
					{
						OPLJIBBDCDE = FAGMGGJEEDO.OPLJIBBDCDE;
					}
					if (FAGMGGJEEDO.MFBBLNDDNGC != 0)
					{
						MFBBLNDDNGC = FAGMGGJEEDO.MFBBLNDDNGC;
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
			public int CalculateSize()
			{
				int num = 0;
				num += MOPGFKLHCDD.CalculateSize(OBNLKAEFGKB);
				num += GDLAINEBOOM.CalculateSize(JJDCLAHIEFI);
				if (OPLJIBBDCDE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OPLJIBBDCDE);
				}
				if (MFBBLNDDNGC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MFBBLNDDNGC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EHJLJKPNIHD(EHJLJKPNIHD FAGMGGJEEDO)
				: this()
			{
				MOPGFKLHCDD = FAGMGGJEEDO.MOPGFKLHCDD.Clone();
				GDLAINEBOOM = FAGMGGJEEDO.GDLAINEBOOM.Clone();
				OKKGMDFAENL = FAGMGGJEEDO.OKKGMDFAENL;
				EMHDJOAKACI = FAGMGGJEEDO.EMHDJOAKACI;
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
					case 10u:
						MOPGFKLHCDD.AddEntriesFrom(ref NJLELAOLJLP, OBNLKAEFGKB);
						break;
					case 16u:
					case 18u:
						GDLAINEBOOM.AddEntriesFrom(ref NJLELAOLJLP, JJDCLAHIEFI);
						break;
					case 24u:
						OPLJIBBDCDE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						MFBBLNDDNGC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EHJLJKPNIHD()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EHJLJKPNIHD Clone()
			{
				return new EHJLJKPNIHD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= MOPGFKLHCDD.GetHashCode();
				num ^= GDLAINEBOOM.GetHashCode();
				if (OPLJIBBDCDE != 0)
				{
					num ^= OPLJIBBDCDE.GetHashCode();
				}
				if (MFBBLNDDNGC != 0)
				{
					num ^= MFBBLNDDNGC.GetHashCode();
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
				return Equals(FAGMGGJEEDO as EHJLJKPNIHD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EHJLJKPNIHD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!MOPGFKLHCDD.Equals(FAGMGGJEEDO.MOPGFKLHCDD))
				{
					return false;
				}
				if (!GDLAINEBOOM.Equals(FAGMGGJEEDO.GDLAINEBOOM))
				{
					return false;
				}
				if (OPLJIBBDCDE != FAGMGGJEEDO.OPLJIBBDCDE)
				{
					return false;
				}
				if (MFBBLNDDNGC != FAGMGGJEEDO.MFBBLNDDNGC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				MOPGFKLHCDD.WriteTo(ref PIDKCNDGKEF, OBNLKAEFGKB);
				GDLAINEBOOM.WriteTo(ref PIDKCNDGKEF, JJDCLAHIEFI);
				if (OPLJIBBDCDE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(OPLJIBBDCDE);
				}
				if (MFBBLNDDNGC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(MFBBLNDDNGC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class NNMAKNHDBOA : IMessage<NNMAKNHDBOA>, IMessage, IEquatable<NNMAKNHDBOA>, IDeepCloneable<NNMAKNHDBOA>, IBufferMessage
		{
			private static readonly MessageParser<NNMAKNHDBOA> MMNJJHHIGGP = new MessageParser<NNMAKNHDBOA>(() => new NNMAKNHDBOA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NKIKFFBLKAA = 1;

			private static readonly FieldCodec<ulong> NHJNMPKPNDE = FieldCodec.ForUInt64(10u);

			private readonly RepeatedField<ulong> DHDFLHHFFCB = new RepeatedField<ulong>();

			public const int PJBPPLCEEKK = 2;

			private static readonly MapField<ulong, uint>.Codec BHNJPBJEHPL = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<ulong, uint> MKOIPHNHOHL = new MapField<ulong, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NNMAKNHDBOA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EKLADIPPMBF.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ulong> GOCKJDCIHMA => DHDFLHHFFCB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<ulong, uint> LOIGJGJHIAN => MKOIPHNHOHL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNMAKNHDBOA(NNMAKNHDBOA FAGMGGJEEDO)
				: this()
			{
				DHDFLHHFFCB = FAGMGGJEEDO.DHDFLHHFFCB.Clone();
				MKOIPHNHOHL = FAGMGGJEEDO.MKOIPHNHOHL.Clone();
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
			public NNMAKNHDBOA Clone()
			{
				return new NNMAKNHDBOA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NNMAKNHDBOA);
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
					case 8u:
					case 10u:
						DHDFLHHFFCB.AddEntriesFrom(ref NJLELAOLJLP, NHJNMPKPNDE);
						break;
					case 18u:
						MKOIPHNHOHL.AddEntriesFrom(ref NJLELAOLJLP, BHNJPBJEHPL);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				DHDFLHHFFCB.WriteTo(ref PIDKCNDGKEF, NHJNMPKPNDE);
				MKOIPHNHOHL.WriteTo(ref PIDKCNDGKEF, BHNJPBJEHPL);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= DHDFLHHFFCB.GetHashCode();
				num ^= LOIGJGJHIAN.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNMAKNHDBOA()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NNMAKNHDBOA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!DHDFLHHFFCB.Equals(FAGMGGJEEDO.DHDFLHHFFCB))
				{
					return false;
				}
				if (!LOIGJGJHIAN.Equals(FAGMGGJEEDO.LOIGJGJHIAN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NNMAKNHDBOA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					DHDFLHHFFCB.Add(FAGMGGJEEDO.DHDFLHHFFCB);
					MKOIPHNHOHL.Add(FAGMGGJEEDO.MKOIPHNHOHL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += DHDFLHHFFCB.CalculateSize(NHJNMPKPNDE);
				num += MKOIPHNHOHL.CalculateSize(BHNJPBJEHPL);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<EKLADIPPMBF> MMNJJHHIGGP = new MessageParser<EKLADIPPMBF>(() => new EKLADIPPMBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IHKMFDMHLIA = 1;

	private static readonly MapField<uint, GHFDBJAHACI.EHJLJKPNIHD>.Codec PBJIEBBICBE = new MapField<uint, GHFDBJAHACI.EHJLJKPNIHD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GHFDBJAHACI.EHJLJKPNIHD.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GHFDBJAHACI.EHJLJKPNIHD> LMPKJEEGFIB = new MapField<uint, GHFDBJAHACI.EHJLJKPNIHD>();

	public const int FBENKDMAANG = 2;

	private static readonly MapField<uint, GHFDBJAHACI.NNMAKNHDBOA>.Codec CBIJDKFEILG = new MapField<uint, GHFDBJAHACI.NNMAKNHDBOA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GHFDBJAHACI.NNMAKNHDBOA.IDHIIDONIOL), 18u);

	private readonly MapField<uint, GHFDBJAHACI.NNMAKNHDBOA> EGACDPMDBPO = new MapField<uint, GHFDBJAHACI.NNMAKNHDBOA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EKLADIPPMBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GHFDBJAHACI.EHJLJKPNIHD> PMFOKLJLHIE => LMPKJEEGFIB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GHFDBJAHACI.NNMAKNHDBOA> GGELGNPIKNO => EGACDPMDBPO;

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
				LMPKJEEGFIB.AddEntriesFrom(ref NJLELAOLJLP, PBJIEBBICBE);
				break;
			case 18u:
				EGACDPMDBPO.AddEntriesFrom(ref NJLELAOLJLP, CBIJDKFEILG);
				break;
			}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PMFOKLJLHIE.GetHashCode();
		num ^= GGELGNPIKNO.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKLADIPPMBF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LMPKJEEGFIB.CalculateSize(PBJIEBBICBE);
		num += EGACDPMDBPO.CalculateSize(CBIJDKFEILG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 22036u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKLADIPPMBF(EKLADIPPMBF FAGMGGJEEDO)
		: this()
	{
		LMPKJEEGFIB = FAGMGGJEEDO.LMPKJEEGFIB.Clone();
		EGACDPMDBPO = FAGMGGJEEDO.EGACDPMDBPO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LMPKJEEGFIB.WriteTo(ref PIDKCNDGKEF, PBJIEBBICBE);
		EGACDPMDBPO.WriteTo(ref PIDKCNDGKEF, CBIJDKFEILG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKLADIPPMBF Clone()
	{
		return new EKLADIPPMBF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKLADIPPMBF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EKLADIPPMBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LMPKJEEGFIB.Add(FAGMGGJEEDO.LMPKJEEGFIB);
			EGACDPMDBPO.Add(FAGMGGJEEDO.EGACDPMDBPO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EKLADIPPMBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PMFOKLJLHIE.Equals(FAGMGGJEEDO.PMFOKLJLHIE))
		{
			return false;
		}
		if (!GGELGNPIKNO.Equals(FAGMGGJEEDO.GGELGNPIKNO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
