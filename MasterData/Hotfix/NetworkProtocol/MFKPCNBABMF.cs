using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MFKPCNBABMF : IMessage<MFKPCNBABMF>, IMessage, IEquatable<MFKPCNBABMF>, IDeepCloneable<MFKPCNBABMF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MFKPCNBABMF> MMNJJHHIGGP = new MessageParser<MFKPCNBABMF>(() => new MFKPCNBABMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int LDFIIGCIDEO = 2;

	private static readonly MapField<uint, PBDLLBOKHMJ>.Codec DECFMFKKGKF = new MapField<uint, PBDLLBOKHMJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PBDLLBOKHMJ.IDHIIDONIOL), 18u);

	private readonly MapField<uint, PBDLLBOKHMJ> HKECDHCGELD = new MapField<uint, PBDLLBOKHMJ>();

	public const int JEOOLOGJFFE = 3;

	private static readonly MapField<uint, CEIFHFJPLJE>.Codec IAMLLFKDDKF = new MapField<uint, CEIFHFJPLJE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEIFHFJPLJE.IDHIIDONIOL), 26u);

	private readonly MapField<uint, CEIFHFJPLJE> ANMFMBJAFBA = new MapField<uint, CEIFHFJPLJE>();

	public const int LHIFNNNOGNE = 4;

	private static readonly MapField<uint, uint>.Codec AGJPMDCEOCG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> PLNLFFCOFFC = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MFKPCNBABMF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PBDLLBOKHMJ> LBBACHGDOPE => HKECDHCGELD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CEIFHFJPLJE> FACMIBLKGMI => ANMFMBJAFBA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		num ^= LBBACHGDOPE.GetHashCode();
		num ^= FACMIBLKGMI.GetHashCode();
		num ^= FNBBNBMIJLN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += HKECDHCGELD.CalculateSize(DECFMFKKGKF);
		num += ANMFMBJAFBA.CalculateSize(IAMLLFKDDKF);
		num += PLNLFFCOFFC.CalculateSize(AGJPMDCEOCG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFKPCNBABMF);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				HKECDHCGELD.AddEntriesFrom(ref NJLELAOLJLP, DECFMFKKGKF);
				break;
			case 26u:
				ANMFMBJAFBA.AddEntriesFrom(ref NJLELAOLJLP, IAMLLFKDDKF);
				break;
			case 34u:
				PLNLFFCOFFC.AddEntriesFrom(ref NJLELAOLJLP, AGJPMDCEOCG);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21979u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		HKECDHCGELD.WriteTo(ref PIDKCNDGKEF, DECFMFKKGKF);
		ANMFMBJAFBA.WriteTo(ref PIDKCNDGKEF, IAMLLFKDDKF);
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, AGJPMDCEOCG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFKPCNBABMF(MFKPCNBABMF FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		HKECDHCGELD = FAGMGGJEEDO.HKECDHCGELD.Clone();
		ANMFMBJAFBA = FAGMGGJEEDO.ANMFMBJAFBA.Clone();
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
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
	public bool Equals(MFKPCNBABMF FAGMGGJEEDO)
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
		if (!LBBACHGDOPE.Equals(FAGMGGJEEDO.LBBACHGDOPE))
		{
			return false;
		}
		if (!FACMIBLKGMI.Equals(FAGMGGJEEDO.FACMIBLKGMI))
		{
			return false;
		}
		if (!FNBBNBMIJLN.Equals(FAGMGGJEEDO.FNBBNBMIJLN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFKPCNBABMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			HKECDHCGELD.Add(FAGMGGJEEDO.HKECDHCGELD);
			ANMFMBJAFBA.Add(FAGMGGJEEDO.ANMFMBJAFBA);
			PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFKPCNBABMF Clone()
	{
		return new MFKPCNBABMF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFKPCNBABMF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
