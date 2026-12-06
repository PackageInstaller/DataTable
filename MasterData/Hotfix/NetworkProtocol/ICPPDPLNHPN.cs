using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ICPPDPLNHPN : IMessage<ICPPDPLNHPN>, IMessage, IEquatable<ICPPDPLNHPN>, IDeepCloneable<ICPPDPLNHPN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ICPPDPLNHPN> MMNJJHHIGGP = new MessageParser<ICPPDPLNHPN>(() => new ICPPDPLNHPN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANACKJICPCA = 1;

	private CGKPJLJNBHK DFBJCKDIBJI;

	public const int FJNGLDIDGDO = 2;

	private static readonly MapField<uint, DFBPLMGDDAN>.Codec ECAMCADPAJC = new MapField<uint, DFBPLMGDDAN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DFBPLMGDDAN.IDHIIDONIOL), 18u);

	private readonly MapField<uint, DFBPLMGDDAN> IKDHPLHOPJL = new MapField<uint, DFBPLMGDDAN>();

	public const int LGGHMEGCALN = 3;

	private uint MJLALMLBKDN;

	public const int EGOHLHCAFLK = 4;

	private static readonly FieldCodec<uint> KFIHOAAAJIL = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PHENDBCKANE = new RepeatedField<uint>();

	public const int NICDHGDHEMB = 5;

	private static readonly MapField<uint, uint>.Codec LONNEMIKFJF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> DKNCILNIILM = new MapField<uint, uint>();

	public const int AGEOBGDKLPA = 6;

	private static readonly FieldCodec<CKNBAEMJBAB> KKELLODPENC = FieldCodec.ForMessage(50u, CKNBAEMJBAB.IDHIIDONIOL);

	private readonly RepeatedField<CKNBAEMJBAB> POONGLEDIDD = new RepeatedField<CKNBAEMJBAB>();

	public const int LLLJPIKJAPN = 7;

	private static readonly MapField<uint, CGKPJLJNBHK>.Codec IFEHCLBJFOL = new MapField<uint, CGKPJLJNBHK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CGKPJLJNBHK.IDHIIDONIOL), 58u);

	private readonly MapField<uint, CGKPJLJNBHK> PGNJGJFNECM = new MapField<uint, CGKPJLJNBHK>();

	public const int HOGCPLMGNEF = 8;

	private static readonly MapField<uint, uint>.Codec IDBMMHDCODC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> PABBFPMCJMC = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ICPPDPLNHPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGKPJLJNBHK JBNDEGIEHME
	{
		get
		{
			return DFBJCKDIBJI;
		}
		set
		{
			DFBJCKDIBJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DFBPLMGDDAN> IECJNDKOMGI => IKDHPLHOPJL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DMDLFEDPPDD => PHENDBCKANE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> IAGACIPGBOG => DKNCILNIILM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CKNBAEMJBAB> PEBPKMBEJLF => POONGLEDIDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CGKPJLJNBHK> NAFMLNDGLNP => PGNJGJFNECM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DBKKDPODKMB => PABBFPMCJMC;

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
		return Equals(FAGMGGJEEDO as ICPPDPLNHPN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ICPPDPLNHPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DFBJCKDIBJI != null)
		{
			if (DFBJCKDIBJI == null)
			{
				JBNDEGIEHME = new CGKPJLJNBHK();
			}
			JBNDEGIEHME.MergeFrom(FAGMGGJEEDO.JBNDEGIEHME);
		}
		IKDHPLHOPJL.Add(FAGMGGJEEDO.IKDHPLHOPJL);
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		PHENDBCKANE.Add(FAGMGGJEEDO.PHENDBCKANE);
		DKNCILNIILM.Add(FAGMGGJEEDO.DKNCILNIILM);
		POONGLEDIDD.Add(FAGMGGJEEDO.POONGLEDIDD);
		PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
		PABBFPMCJMC.Add(FAGMGGJEEDO.PABBFPMCJMC);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DFBJCKDIBJI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBNDEGIEHME);
		}
		num += IKDHPLHOPJL.CalculateSize(ECAMCADPAJC);
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += PHENDBCKANE.CalculateSize(KFIHOAAAJIL);
		num += DKNCILNIILM.CalculateSize(LONNEMIKFJF);
		num += POONGLEDIDD.CalculateSize(KKELLODPENC);
		num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
		num += PABBFPMCJMC.CalculateSize(IDBMMHDCODC);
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
		if (DFBJCKDIBJI != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JBNDEGIEHME);
		}
		IKDHPLHOPJL.WriteTo(ref PIDKCNDGKEF, ECAMCADPAJC);
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		PHENDBCKANE.WriteTo(ref PIDKCNDGKEF, KFIHOAAAJIL);
		DKNCILNIILM.WriteTo(ref PIDKCNDGKEF, LONNEMIKFJF);
		POONGLEDIDD.WriteTo(ref PIDKCNDGKEF, KKELLODPENC);
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
		PABBFPMCJMC.WriteTo(ref PIDKCNDGKEF, IDBMMHDCODC);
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
		if (DFBJCKDIBJI != null)
		{
			num ^= JBNDEGIEHME.GetHashCode();
		}
		num ^= IECJNDKOMGI.GetHashCode();
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= PHENDBCKANE.GetHashCode();
		num ^= IAGACIPGBOG.GetHashCode();
		num ^= POONGLEDIDD.GetHashCode();
		num ^= NAFMLNDGLNP.GetHashCode();
		num ^= DBKKDPODKMB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICPPDPLNHPN(ICPPDPLNHPN FAGMGGJEEDO)
		: this()
	{
		DFBJCKDIBJI = ((FAGMGGJEEDO.DFBJCKDIBJI != null) ? FAGMGGJEEDO.DFBJCKDIBJI.Clone() : null);
		IKDHPLHOPJL = FAGMGGJEEDO.IKDHPLHOPJL.Clone();
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		PHENDBCKANE = FAGMGGJEEDO.PHENDBCKANE.Clone();
		DKNCILNIILM = FAGMGGJEEDO.DKNCILNIILM.Clone();
		POONGLEDIDD = FAGMGGJEEDO.POONGLEDIDD.Clone();
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		PABBFPMCJMC = FAGMGGJEEDO.PABBFPMCJMC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12409u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICPPDPLNHPN Clone()
	{
		return new ICPPDPLNHPN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICPPDPLNHPN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ICPPDPLNHPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JBNDEGIEHME, FAGMGGJEEDO.JBNDEGIEHME))
		{
			return false;
		}
		if (!IECJNDKOMGI.Equals(FAGMGGJEEDO.IECJNDKOMGI))
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!PHENDBCKANE.Equals(FAGMGGJEEDO.PHENDBCKANE))
		{
			return false;
		}
		if (!IAGACIPGBOG.Equals(FAGMGGJEEDO.IAGACIPGBOG))
		{
			return false;
		}
		if (!POONGLEDIDD.Equals(FAGMGGJEEDO.POONGLEDIDD))
		{
			return false;
		}
		if (!NAFMLNDGLNP.Equals(FAGMGGJEEDO.NAFMLNDGLNP))
		{
			return false;
		}
		if (!DBKKDPODKMB.Equals(FAGMGGJEEDO.DBKKDPODKMB))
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
				if (DFBJCKDIBJI == null)
				{
					JBNDEGIEHME = new CGKPJLJNBHK();
				}
				NJLELAOLJLP.ReadMessage(JBNDEGIEHME);
				break;
			case 18u:
				IKDHPLHOPJL.AddEntriesFrom(ref NJLELAOLJLP, ECAMCADPAJC);
				break;
			case 24u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				PHENDBCKANE.AddEntriesFrom(ref NJLELAOLJLP, KFIHOAAAJIL);
				break;
			case 42u:
				DKNCILNIILM.AddEntriesFrom(ref NJLELAOLJLP, LONNEMIKFJF);
				break;
			case 50u:
				POONGLEDIDD.AddEntriesFrom(ref NJLELAOLJLP, KKELLODPENC);
				break;
			case 58u:
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
				break;
			case 66u:
				PABBFPMCJMC.AddEntriesFrom(ref NJLELAOLJLP, IDBMMHDCODC);
				break;
			}
		}
	}
}
