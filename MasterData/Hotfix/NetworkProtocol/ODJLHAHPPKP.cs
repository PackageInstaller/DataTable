using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ODJLHAHPPKP : IMessage<ODJLHAHPPKP>, IMessage, IEquatable<ODJLHAHPPKP>, IDeepCloneable<ODJLHAHPPKP>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class AAKALODPNIB
	{
		public sealed class KKCCFJEJEIM : IMessage<KKCCFJEJEIM>, IMessage, IEquatable<KKCCFJEJEIM>, IDeepCloneable<KKCCFJEJEIM>, IBufferMessage
		{
			private static readonly MessageParser<KKCCFJEJEIM> MMNJJHHIGGP = new MessageParser<KKCCFJEJEIM>(() => new KKCCFJEJEIM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int FONLCNPNFKO = 2;

			private uint MOBOGLPGJMH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KKCCFJEJEIM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ODJLHAHPPKP.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
			[DebuggerNonUserCode]
			public uint OKKOOLHAJIJ
			{
				get
				{
					return MOBOGLPGJMH;
				}
				set
				{
					MOBOGLPGJMH = value;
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KKCCFJEJEIM(KKCCFJEJEIM FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KKCCFJEJEIM);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KKCCFJEJEIM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					if (FAGMGGJEEDO.OKKOOLHAJIJ != 0)
					{
						OKKOOLHAJIJ = FAGMGGJEEDO.OKKOOLHAJIJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (OKKOOLHAJIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKKOOLHAJIJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KKCCFJEJEIM FAGMGGJEEDO)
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
				if (OKKOOLHAJIJ != FAGMGGJEEDO.OKKOOLHAJIJ)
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (OKKOOLHAJIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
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
			public KKCCFJEJEIM Clone()
			{
				return new KKCCFJEJEIM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KKCCFJEJEIM()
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
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				if (OKKOOLHAJIJ != 0)
				{
					num ^= OKKOOLHAJIJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<ODJLHAHPPKP> MMNJJHHIGGP = new MessageParser<ODJLHAHPPKP>(() => new ODJLHAHPPKP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFLEHIOMHBP = 1;

	private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

	public const int OLGGIMJBFHK = 2;

	private static readonly FieldCodec<AAKALODPNIB.KKCCFJEJEIM> JILCFNNGFLG = FieldCodec.ForMessage(18u, AAKALODPNIB.KKCCFJEJEIM.IDHIIDONIOL);

	private readonly RepeatedField<AAKALODPNIB.KKCCFJEJEIM> GJBBNCBDEHG = new RepeatedField<AAKALODPNIB.KKCCFJEJEIM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ODJLHAHPPKP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AAKALODPNIB.KKCCFJEJEIM> IPKLACGDDNE => GJBBNCBDEHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODJLHAHPPKP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ODJLHAHPPKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
			GJBBNCBDEHG.Add(FAGMGGJEEDO.GJBBNCBDEHG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public ODJLHAHPPKP Clone()
	{
		return new ODJLHAHPPKP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
		num += GJBBNCBDEHG.CalculateSize(JILCFNNGFLG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ODJLHAHPPKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
		{
			return false;
		}
		if (!GJBBNCBDEHG.Equals(FAGMGGJEEDO.GJBBNCBDEHG))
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
	public ODJLHAHPPKP(ODJLHAHPPKP FAGMGGJEEDO)
		: this()
	{
		LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
		GJBBNCBDEHG = FAGMGGJEEDO.GJBBNCBDEHG.Clone();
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
			case 10u:
				LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
				break;
			case 18u:
				GJBBNCBDEHG.AddEntriesFrom(ref NJLELAOLJLP, JILCFNNGFLG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCHJDJJBNME.GetHashCode();
		num ^= GJBBNCBDEHG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODJLHAHPPKP()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 10426u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
		GJBBNCBDEHG.WriteTo(ref PIDKCNDGKEF, JILCFNNGFLG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
