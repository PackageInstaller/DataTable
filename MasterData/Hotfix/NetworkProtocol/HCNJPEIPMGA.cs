using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HCNJPEIPMGA : IMessage<HCNJPEIPMGA>, IMessage, IEquatable<HCNJPEIPMGA>, IDeepCloneable<HCNJPEIPMGA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HCNJPEIPMGA> MMNJJHHIGGP = new MessageParser<HCNJPEIPMGA>(() => new HCNJPEIPMGA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PIFCBFDNDIG = 1;

	private static readonly MapField<uint, KOPKHHGFMKM>.Codec EKMMFPBADHH = new MapField<uint, KOPKHHGFMKM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOPKHHGFMKM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KOPKHHGFMKM> IAAJKNHICDF = new MapField<uint, KOPKHHGFMKM>();

	public const int HKCKPKKHDLE = 2;

	private static readonly FieldCodec<uint> CDOBCEJHKNK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LPAFGMKPMCF = new RepeatedField<uint>();

	public const int JKGFACKKACP = 3;

	private uint HBKCMAECECF;

	public const int JLDFJDCMKPK = 4;

	private static readonly MapField<uint, HKMBKIBFCCF>.Codec NGIEAKMGFDC = new MapField<uint, HKMBKIBFCCF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HKMBKIBFCCF.IDHIIDONIOL), 34u);

	private readonly MapField<uint, HKMBKIBFCCF> FFHBMKAFPPD = new MapField<uint, HKMBKIBFCCF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HCNJPEIPMGA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(134);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<uint, KOPKHHGFMKM> NJJMCLDJPOB => IAAJKNHICDF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AKAJAJADOPP => LPAFGMKPMCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FEKLIJBAEAJ
	{
		get
		{
			return HBKCMAECECF;
		}
		set
		{
			HBKCMAECECF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HKMBKIBFCCF> FFJKLEIAECN => FFHBMKAFPPD;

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
			case 10u:
				IAAJKNHICDF.AddEntriesFrom(ref NJLELAOLJLP, EKMMFPBADHH);
				break;
			case 16u:
			case 18u:
				LPAFGMKPMCF.AddEntriesFrom(ref NJLELAOLJLP, CDOBCEJHKNK);
				break;
			case 24u:
				FEKLIJBAEAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FFHBMKAFPPD.AddEntriesFrom(ref NJLELAOLJLP, NGIEAKMGFDC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCNJPEIPMGA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HCNJPEIPMGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NJJMCLDJPOB.Equals(FAGMGGJEEDO.NJJMCLDJPOB))
		{
			return false;
		}
		if (!LPAFGMKPMCF.Equals(FAGMGGJEEDO.LPAFGMKPMCF))
		{
			return false;
		}
		if (FEKLIJBAEAJ != FAGMGGJEEDO.FEKLIJBAEAJ)
		{
			return false;
		}
		if (!FFJKLEIAECN.Equals(FAGMGGJEEDO.FFJKLEIAECN))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IAAJKNHICDF.WriteTo(ref PIDKCNDGKEF, EKMMFPBADHH);
		LPAFGMKPMCF.WriteTo(ref PIDKCNDGKEF, CDOBCEJHKNK);
		if (FEKLIJBAEAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FEKLIJBAEAJ);
		}
		FFHBMKAFPPD.WriteTo(ref PIDKCNDGKEF, NGIEAKMGFDC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCNJPEIPMGA(HCNJPEIPMGA FAGMGGJEEDO)
		: this()
	{
		IAAJKNHICDF = FAGMGGJEEDO.IAAJKNHICDF.Clone();
		LPAFGMKPMCF = FAGMGGJEEDO.LPAFGMKPMCF.Clone();
		HBKCMAECECF = FAGMGGJEEDO.HBKCMAECECF;
		FFHBMKAFPPD = FAGMGGJEEDO.FFHBMKAFPPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCNJPEIPMGA Clone()
	{
		return new HCNJPEIPMGA(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29145u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IAAJKNHICDF.CalculateSize(EKMMFPBADHH);
		num += LPAFGMKPMCF.CalculateSize(CDOBCEJHKNK);
		if (FEKLIJBAEAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEKLIJBAEAJ);
		}
		num += FFHBMKAFPPD.CalculateSize(NGIEAKMGFDC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NJJMCLDJPOB.GetHashCode();
		num ^= LPAFGMKPMCF.GetHashCode();
		if (FEKLIJBAEAJ != 0)
		{
			num ^= FEKLIJBAEAJ.GetHashCode();
		}
		num ^= FFJKLEIAECN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HCNJPEIPMGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IAAJKNHICDF.Add(FAGMGGJEEDO.IAAJKNHICDF);
			LPAFGMKPMCF.Add(FAGMGGJEEDO.LPAFGMKPMCF);
			if (FAGMGGJEEDO.FEKLIJBAEAJ != 0)
			{
				FEKLIJBAEAJ = FAGMGGJEEDO.FEKLIJBAEAJ;
			}
			FFHBMKAFPPD.Add(FAGMGGJEEDO.FFHBMKAFPPD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCNJPEIPMGA()
	{
	}
}
