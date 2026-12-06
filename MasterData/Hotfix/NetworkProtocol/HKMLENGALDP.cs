using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HKMLENGALDP : IMessage<HKMLENGALDP>, IMessage, IEquatable<HKMLENGALDP>, IDeepCloneable<HKMLENGALDP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class OINPHNMNGOH
	{
		public enum IKOGIEFPMCI
		{
			[OriginalName("None")]
			None,
			[OriginalName("Doing")]
			Doing,
			[OriginalName("Finished")]
			Finished
		}
	}

	private static readonly MessageParser<HKMLENGALDP> MMNJJHHIGGP = new MessageParser<HKMLENGALDP>(() => new HKMLENGALDP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NBDINLGFEGC = 2;

	private static readonly FieldCodec<uint> CNEGJIOIPAO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JLNHAOKHDDE = new RepeatedField<uint>();

	public const int PNOFBLHLOIM = 3;

	private OINPHNMNGOH.IKOGIEFPMCI ENGLNJNNAOJ;

	public const int BBNDEJANCFO = 4;

	private uint HDDKFCLKJNM;

	public const int BAMMLPEEBMM = 5;

	private static readonly MapField<uint, uint>.Codec MAAAMEECOJD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> IPGBDGGIDJP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HKMLENGALDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LKHIJCMEGFG => JLNHAOKHDDE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OINPHNMNGOH.IKOGIEFPMCI OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IHBGFLCFFBE
	{
		get
		{
			return HDDKFCLKJNM;
		}
		set
		{
			HDDKFCLKJNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JHMIBOOBGDB => IPGBDGGIDJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		JLNHAOKHDDE.WriteTo(ref PIDKCNDGKEF, CNEGJIOIPAO);
		if (OFCHBADIANN != OINPHNMNGOH.IKOGIEFPMCI.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (IHBGFLCFFBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IHBGFLCFFBE);
		}
		IPGBDGGIDJP.WriteTo(ref PIDKCNDGKEF, MAAAMEECOJD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += JLNHAOKHDDE.CalculateSize(CNEGJIOIPAO);
		if (OFCHBADIANN != OINPHNMNGOH.IKOGIEFPMCI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (IHBGFLCFFBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHBGFLCFFBE);
		}
		num += IPGBDGGIDJP.CalculateSize(MAAAMEECOJD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HKMLENGALDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!JLNHAOKHDDE.Equals(FAGMGGJEEDO.JLNHAOKHDDE))
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (IHBGFLCFFBE != FAGMGGJEEDO.IHBGFLCFFBE)
		{
			return false;
		}
		if (!JHMIBOOBGDB.Equals(FAGMGGJEEDO.JHMIBOOBGDB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKMLENGALDP);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JLNHAOKHDDE.AddEntriesFrom(ref NJLELAOLJLP, CNEGJIOIPAO);
				break;
			case 24u:
				OFCHBADIANN = (OINPHNMNGOH.IKOGIEFPMCI)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				IHBGFLCFFBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				IPGBDGGIDJP.AddEntriesFrom(ref NJLELAOLJLP, MAAAMEECOJD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= JLNHAOKHDDE.GetHashCode();
		if (OFCHBADIANN != OINPHNMNGOH.IKOGIEFPMCI.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (IHBGFLCFFBE != 0)
		{
			num ^= IHBGFLCFFBE.GetHashCode();
		}
		num ^= JHMIBOOBGDB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(HKMLENGALDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JLNHAOKHDDE.Add(FAGMGGJEEDO.JLNHAOKHDDE);
			if (FAGMGGJEEDO.OFCHBADIANN != OINPHNMNGOH.IKOGIEFPMCI.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.IHBGFLCFFBE != 0)
			{
				IHBGFLCFFBE = FAGMGGJEEDO.IHBGFLCFFBE;
			}
			IPGBDGGIDJP.Add(FAGMGGJEEDO.IPGBDGGIDJP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKMLENGALDP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKMLENGALDP(HKMLENGALDP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JLNHAOKHDDE = FAGMGGJEEDO.JLNHAOKHDDE.Clone();
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		HDDKFCLKJNM = FAGMGGJEEDO.HDDKFCLKJNM;
		IPGBDGGIDJP = FAGMGGJEEDO.IPGBDGGIDJP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKMLENGALDP Clone()
	{
		return new HKMLENGALDP(this);
	}
}
