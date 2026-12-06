using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DFLEHOOHNLI : IMessage<DFLEHOOHNLI>, IMessage, IEquatable<DFLEHOOHNLI>, IDeepCloneable<DFLEHOOHNLI>, IBufferMessage
{
	private static readonly MessageParser<DFLEHOOHNLI> MMNJJHHIGGP = new MessageParser<DFLEHOOHNLI>(() => new DFLEHOOHNLI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FMHMCJBHDFE = 1;

	private uint LOCEMOIDIOG;

	public const int BMHEMPABHFJ = 2;

	private static readonly MapField<uint, uint>.Codec CAMJPBHONIC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> JJEMOLPEHOO = new MapField<uint, uint>();

	public const int EOEDNLPKEPN = 3;

	private BAHNHGBCAIB GDIMJDDPNKK;

	public const int JGLKPIFFIBA = 4;

	private int JAMKAHGINCO;

	public const int AOLGBCNAMHP = 5;

	private uint CAIOGOLKOPP;

	public const int ENADHBKKCJA = 6;

	private uint OBKICMKAGOO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFLEHOOHNLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> MFLEBDMJPEF => JJEMOLPEHOO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BAHNHGBCAIB OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CLBBNOIAHFH
	{
		get
		{
			return JAMKAHGINCO;
		}
		set
		{
			JAMKAHGINCO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KIFFAGOIPOF
	{
		get
		{
			return CAIOGOLKOPP;
		}
		set
		{
			CAIOGOLKOPP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JGHDPPCJBFI
	{
		get
		{
			return OBKICMKAGOO;
		}
		set
		{
			OBKICMKAGOO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFLEHOOHNLI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		num ^= MFLEBDMJPEF.GetHashCode();
		if (OBCNKHDDCMM != BAHNHGBCAIB.FirstRead)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (CLBBNOIAHFH != 0)
		{
			num ^= CLBBNOIAHFH.GetHashCode();
		}
		if (KIFFAGOIPOF != 0)
		{
			num ^= KIFFAGOIPOF.GetHashCode();
		}
		if (JGHDPPCJBFI != 0)
		{
			num ^= JGHDPPCJBFI.GetHashCode();
		}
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
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		num += JJEMOLPEHOO.CalculateSize(CAMJPBHONIC);
		if (OBCNKHDDCMM != BAHNHGBCAIB.FirstRead)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OBCNKHDDCMM);
		}
		if (CLBBNOIAHFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CLBBNOIAHFH);
		}
		if (KIFFAGOIPOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIFFAGOIPOF);
		}
		if (JGHDPPCJBFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGHDPPCJBFI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
		JJEMOLPEHOO.WriteTo(ref PIDKCNDGKEF, CAMJPBHONIC);
		if (OBCNKHDDCMM != BAHNHGBCAIB.FirstRead)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OBCNKHDDCMM);
		}
		if (CLBBNOIAHFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(CLBBNOIAHFH);
		}
		if (KIFFAGOIPOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KIFFAGOIPOF);
		}
		if (JGHDPPCJBFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JGHDPPCJBFI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFLEHOOHNLI Clone()
	{
		return new DFLEHOOHNLI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFLEHOOHNLI(DFLEHOOHNLI FAGMGGJEEDO)
		: this()
	{
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
		JJEMOLPEHOO = FAGMGGJEEDO.JJEMOLPEHOO.Clone();
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		JAMKAHGINCO = FAGMGGJEEDO.JAMKAHGINCO;
		CAIOGOLKOPP = FAGMGGJEEDO.CAIOGOLKOPP;
		OBKICMKAGOO = FAGMGGJEEDO.OBKICMKAGOO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DFLEHOOHNLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
			{
				PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
			}
			JJEMOLPEHOO.Add(FAGMGGJEEDO.JJEMOLPEHOO);
			if (FAGMGGJEEDO.OBCNKHDDCMM != BAHNHGBCAIB.FirstRead)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.CLBBNOIAHFH != 0)
			{
				CLBBNOIAHFH = FAGMGGJEEDO.CLBBNOIAHFH;
			}
			if (FAGMGGJEEDO.KIFFAGOIPOF != 0)
			{
				KIFFAGOIPOF = FAGMGGJEEDO.KIFFAGOIPOF;
			}
			if (FAGMGGJEEDO.JGHDPPCJBFI != 0)
			{
				JGHDPPCJBFI = FAGMGGJEEDO.JGHDPPCJBFI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFLEHOOHNLI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JJEMOLPEHOO.AddEntriesFrom(ref NJLELAOLJLP, CAMJPBHONIC);
				break;
			case 24u:
				OBCNKHDDCMM = (BAHNHGBCAIB)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				CLBBNOIAHFH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				KIFFAGOIPOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JGHDPPCJBFI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DFLEHOOHNLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		if (!MFLEBDMJPEF.Equals(FAGMGGJEEDO.MFLEBDMJPEF))
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (CLBBNOIAHFH != FAGMGGJEEDO.CLBBNOIAHFH)
		{
			return false;
		}
		if (KIFFAGOIPOF != FAGMGGJEEDO.KIFFAGOIPOF)
		{
			return false;
		}
		if (JGHDPPCJBFI != FAGMGGJEEDO.JGHDPPCJBFI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
