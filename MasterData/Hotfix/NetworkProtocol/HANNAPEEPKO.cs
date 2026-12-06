using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HANNAPEEPKO : IMessage<HANNAPEEPKO>, IMessage, IEquatable<HANNAPEEPKO>, IDeepCloneable<HANNAPEEPKO>, IBufferMessage
{
	private static readonly MessageParser<HANNAPEEPKO> MMNJJHHIGGP = new MessageParser<HANNAPEEPKO>(() => new HANNAPEEPKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JENBOFJIONL = 1;

	private uint IKEBFHGMFPH;

	public const int OHMBDNMNMBD = 2;

	private uint FEKEKIMEKPG;

	public const int OJKNKEKNJKI = 3;

	private KIBHIIEOPFP DIJIKCGHMOO;

	public const int FPCDOKIJNJG = 4;

	private KIBHIIEOPFP HHAJDPPFGIK;

	public const int EDJIIDLPEFF = 5;

	private static readonly FieldCodec<MECEKLKGAAF> EJKBGIOFCHC = FieldCodec.ForMessage(42u, MECEKLKGAAF.IDHIIDONIOL);

	private readonly RepeatedField<MECEKLKGAAF> FGKLLGCLIBI = new RepeatedField<MECEKLKGAAF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HANNAPEEPKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(59);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CGFGGEJIMMH
	{
		get
		{
			return IKEBFHGMFPH;
		}
		set
		{
			IKEBFHGMFPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PPDNHDBFLLD
	{
		get
		{
			return FEKEKIMEKPG;
		}
		set
		{
			FEKEKIMEKPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIBHIIEOPFP ONFLCNCFPGG
	{
		get
		{
			return DIJIKCGHMOO;
		}
		set
		{
			DIJIKCGHMOO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIBHIIEOPFP HODIKFGFDMM
	{
		get
		{
			return HHAJDPPFGIK;
		}
		set
		{
			HHAJDPPFGIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MECEKLKGAAF> HIMOEDFLLIN => FGKLLGCLIBI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CGFGGEJIMMH != 0)
		{
			num ^= CGFGGEJIMMH.GetHashCode();
		}
		if (PPDNHDBFLLD != 0)
		{
			num ^= PPDNHDBFLLD.GetHashCode();
		}
		if (DIJIKCGHMOO != null)
		{
			num ^= ONFLCNCFPGG.GetHashCode();
		}
		if (HHAJDPPFGIK != null)
		{
			num ^= HODIKFGFDMM.GetHashCode();
		}
		num ^= FGKLLGCLIBI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CGFGGEJIMMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CGFGGEJIMMH);
		}
		if (PPDNHDBFLLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPDNHDBFLLD);
		}
		if (DIJIKCGHMOO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ONFLCNCFPGG);
		}
		if (HHAJDPPFGIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HODIKFGFDMM);
		}
		FGKLLGCLIBI.WriteTo(ref PIDKCNDGKEF, EJKBGIOFCHC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HANNAPEEPKO Clone()
	{
		return new HANNAPEEPKO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HANNAPEEPKO()
	{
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
				CGFGGEJIMMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PPDNHDBFLLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (DIJIKCGHMOO == null)
				{
					ONFLCNCFPGG = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(ONFLCNCFPGG);
				break;
			case 34u:
				if (HHAJDPPFGIK == null)
				{
					HODIKFGFDMM = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(HODIKFGFDMM);
				break;
			case 42u:
				FGKLLGCLIBI.AddEntriesFrom(ref NJLELAOLJLP, EJKBGIOFCHC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HANNAPEEPKO(HANNAPEEPKO FAGMGGJEEDO)
		: this()
	{
		IKEBFHGMFPH = FAGMGGJEEDO.IKEBFHGMFPH;
		FEKEKIMEKPG = FAGMGGJEEDO.FEKEKIMEKPG;
		DIJIKCGHMOO = ((FAGMGGJEEDO.DIJIKCGHMOO != null) ? FAGMGGJEEDO.DIJIKCGHMOO.Clone() : null);
		HHAJDPPFGIK = ((FAGMGGJEEDO.HHAJDPPFGIK != null) ? FAGMGGJEEDO.HHAJDPPFGIK.Clone() : null);
		FGKLLGCLIBI = FAGMGGJEEDO.FGKLLGCLIBI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as HANNAPEEPKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HANNAPEEPKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CGFGGEJIMMH != 0)
		{
			CGFGGEJIMMH = FAGMGGJEEDO.CGFGGEJIMMH;
		}
		if (FAGMGGJEEDO.PPDNHDBFLLD != 0)
		{
			PPDNHDBFLLD = FAGMGGJEEDO.PPDNHDBFLLD;
		}
		if (FAGMGGJEEDO.DIJIKCGHMOO != null)
		{
			if (DIJIKCGHMOO == null)
			{
				ONFLCNCFPGG = new KIBHIIEOPFP();
			}
			ONFLCNCFPGG.MergeFrom(FAGMGGJEEDO.ONFLCNCFPGG);
		}
		if (FAGMGGJEEDO.HHAJDPPFGIK != null)
		{
			if (HHAJDPPFGIK == null)
			{
				HODIKFGFDMM = new KIBHIIEOPFP();
			}
			HODIKFGFDMM.MergeFrom(FAGMGGJEEDO.HODIKFGFDMM);
		}
		FGKLLGCLIBI.Add(FAGMGGJEEDO.FGKLLGCLIBI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CGFGGEJIMMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGFGGEJIMMH);
		}
		if (PPDNHDBFLLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPDNHDBFLLD);
		}
		if (DIJIKCGHMOO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONFLCNCFPGG);
		}
		if (HHAJDPPFGIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HODIKFGFDMM);
		}
		num += FGKLLGCLIBI.CalculateSize(EJKBGIOFCHC);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HANNAPEEPKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CGFGGEJIMMH != FAGMGGJEEDO.CGFGGEJIMMH)
		{
			return false;
		}
		if (PPDNHDBFLLD != FAGMGGJEEDO.PPDNHDBFLLD)
		{
			return false;
		}
		if (!object.Equals(ONFLCNCFPGG, FAGMGGJEEDO.ONFLCNCFPGG))
		{
			return false;
		}
		if (!object.Equals(HODIKFGFDMM, FAGMGGJEEDO.HODIKFGFDMM))
		{
			return false;
		}
		if (!FGKLLGCLIBI.Equals(FAGMGGJEEDO.FGKLLGCLIBI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
