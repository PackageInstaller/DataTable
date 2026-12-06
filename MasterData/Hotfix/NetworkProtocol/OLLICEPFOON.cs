using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OLLICEPFOON : IMessage<OLLICEPFOON>, IMessage, IEquatable<OLLICEPFOON>, IDeepCloneable<OLLICEPFOON>, IBufferMessage
{
	private static readonly MessageParser<OLLICEPFOON> MMNJJHHIGGP = new MessageParser<OLLICEPFOON>(() => new OLLICEPFOON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BBILDPNJPAO = 1;

	private uint GLHKGOMDKGG;

	public const int PIFCBFDNDIG = 2;

	private static readonly MapField<uint, KOPKHHGFMKM>.Codec EKMMFPBADHH = new MapField<uint, KOPKHHGFMKM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOPKHHGFMKM.IDHIIDONIOL), 18u);

	private readonly MapField<uint, KOPKHHGFMKM> IAAJKNHICDF = new MapField<uint, KOPKHHGFMKM>();

	public const int HKCKPKKHDLE = 3;

	private static readonly FieldCodec<uint> CDOBCEJHKNK = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LPAFGMKPMCF = new RepeatedField<uint>();

	public const int KFLLLIECANJ = 4;

	private static readonly MapField<uint, bool>.Codec AHCNBJBHMLH = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> BBKGGACLNCL = new MapField<uint, bool>();

	public const int MKFAKCHKCGL = 5;

	private static readonly MapField<uint, bool>.Codec FJLOAIDNCLC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> FLKENKENKKI = new MapField<uint, bool>();

	public const int HAFCLMPJMHM = 6;

	private static readonly FieldCodec<uint> NPLCDAIPFHN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> GGDPFAKGBMC = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OLLICEPFOON> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(45);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HBOMHICAAFK
	{
		get
		{
			return GLHKGOMDKGG;
		}
		set
		{
			GLHKGOMDKGG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public MapField<uint, KOPKHHGFMKM> NJJMCLDJPOB => IAAJKNHICDF;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AKAJAJADOPP => LPAFGMKPMCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> JKFBANODKOO => BBKGGACLNCL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> IGNKLCHJPIE => FLKENKENKKI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MNNEPFCOGNC => GGDPFAKGBMC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLLICEPFOON(OLLICEPFOON FAGMGGJEEDO)
		: this()
	{
		GLHKGOMDKGG = FAGMGGJEEDO.GLHKGOMDKGG;
		IAAJKNHICDF = FAGMGGJEEDO.IAAJKNHICDF.Clone();
		LPAFGMKPMCF = FAGMGGJEEDO.LPAFGMKPMCF.Clone();
		BBKGGACLNCL = FAGMGGJEEDO.BBKGGACLNCL.Clone();
		FLKENKENKKI = FAGMGGJEEDO.FLKENKENKKI.Clone();
		GGDPFAKGBMC = FAGMGGJEEDO.GGDPFAKGBMC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OLLICEPFOON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HBOMHICAAFK != 0)
			{
				HBOMHICAAFK = FAGMGGJEEDO.HBOMHICAAFK;
			}
			IAAJKNHICDF.Add(FAGMGGJEEDO.IAAJKNHICDF);
			LPAFGMKPMCF.Add(FAGMGGJEEDO.LPAFGMKPMCF);
			BBKGGACLNCL.Add(FAGMGGJEEDO.BBKGGACLNCL);
			FLKENKENKKI.Add(FAGMGGJEEDO.FLKENKENKKI);
			GGDPFAKGBMC.Add(FAGMGGJEEDO.GGDPFAKGBMC);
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
				HBOMHICAAFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IAAJKNHICDF.AddEntriesFrom(ref NJLELAOLJLP, EKMMFPBADHH);
				break;
			case 24u:
			case 26u:
				LPAFGMKPMCF.AddEntriesFrom(ref NJLELAOLJLP, CDOBCEJHKNK);
				break;
			case 34u:
				BBKGGACLNCL.AddEntriesFrom(ref NJLELAOLJLP, AHCNBJBHMLH);
				break;
			case 42u:
				FLKENKENKKI.AddEntriesFrom(ref NJLELAOLJLP, FJLOAIDNCLC);
				break;
			case 48u:
			case 50u:
				GGDPFAKGBMC.AddEntriesFrom(ref NJLELAOLJLP, NPLCDAIPFHN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HBOMHICAAFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBOMHICAAFK);
		}
		num += IAAJKNHICDF.CalculateSize(EKMMFPBADHH);
		num += LPAFGMKPMCF.CalculateSize(CDOBCEJHKNK);
		num += BBKGGACLNCL.CalculateSize(AHCNBJBHMLH);
		num += FLKENKENKKI.CalculateSize(FJLOAIDNCLC);
		num += GGDPFAKGBMC.CalculateSize(NPLCDAIPFHN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OLLICEPFOON Clone()
	{
		return new OLLICEPFOON(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBOMHICAAFK != 0)
		{
			num ^= HBOMHICAAFK.GetHashCode();
		}
		num ^= NJJMCLDJPOB.GetHashCode();
		num ^= LPAFGMKPMCF.GetHashCode();
		num ^= JKFBANODKOO.GetHashCode();
		num ^= IGNKLCHJPIE.GetHashCode();
		num ^= GGDPFAKGBMC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLLICEPFOON()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HBOMHICAAFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HBOMHICAAFK);
		}
		IAAJKNHICDF.WriteTo(ref PIDKCNDGKEF, EKMMFPBADHH);
		LPAFGMKPMCF.WriteTo(ref PIDKCNDGKEF, CDOBCEJHKNK);
		BBKGGACLNCL.WriteTo(ref PIDKCNDGKEF, AHCNBJBHMLH);
		FLKENKENKKI.WriteTo(ref PIDKCNDGKEF, FJLOAIDNCLC);
		GGDPFAKGBMC.WriteTo(ref PIDKCNDGKEF, NPLCDAIPFHN);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLLICEPFOON);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OLLICEPFOON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HBOMHICAAFK != FAGMGGJEEDO.HBOMHICAAFK)
		{
			return false;
		}
		if (!NJJMCLDJPOB.Equals(FAGMGGJEEDO.NJJMCLDJPOB))
		{
			return false;
		}
		if (!LPAFGMKPMCF.Equals(FAGMGGJEEDO.LPAFGMKPMCF))
		{
			return false;
		}
		if (!JKFBANODKOO.Equals(FAGMGGJEEDO.JKFBANODKOO))
		{
			return false;
		}
		if (!IGNKLCHJPIE.Equals(FAGMGGJEEDO.IGNKLCHJPIE))
		{
			return false;
		}
		if (!GGDPFAKGBMC.Equals(FAGMGGJEEDO.GGDPFAKGBMC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
