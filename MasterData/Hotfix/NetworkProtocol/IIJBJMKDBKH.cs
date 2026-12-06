using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IIJBJMKDBKH : IMessage<IIJBJMKDBKH>, IMessage, IEquatable<IIJBJMKDBKH>, IDeepCloneable<IIJBJMKDBKH>, IBufferMessage
{
	private static readonly MessageParser<IIJBJMKDBKH> MMNJJHHIGGP = new MessageParser<IIJBJMKDBKH>(() => new IIJBJMKDBKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LNKLLAMDGNJ = 2;

	private uint IEAEEGCFCMC;

	public const int AFIAPOFLPNI = 3;

	private uint BBIDEPOHFAH;

	public const int EOLOEHNOPHL = 4;

	private static readonly MapField<uint, uint>.Codec PIKFCAFJOLJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> GPLAODACCLK = new MapField<uint, uint>();

	public const int GAOPAHECPGJ = 5;

	private uint POAJBEJCMAE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IIJBJMKDBKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint CCGCECJICAJ
	{
		get
		{
			return IEAEEGCFCMC;
		}
		set
		{
			IEAEEGCFCMC = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKNIIODJOCM
	{
		get
		{
			return BBIDEPOHFAH;
		}
		set
		{
			BBIDEPOHFAH = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OALACEPGGEC => GPLAODACCLK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HEBKDIINMEG
	{
		get
		{
			return POAJBEJCMAE;
		}
		set
		{
			POAJBEJCMAE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IIJBJMKDBKH FAGMGGJEEDO)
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
		if (CCGCECJICAJ != FAGMGGJEEDO.CCGCECJICAJ)
		{
			return false;
		}
		if (LKNIIODJOCM != FAGMGGJEEDO.LKNIIODJOCM)
		{
			return false;
		}
		if (!OALACEPGGEC.Equals(FAGMGGJEEDO.OALACEPGGEC))
		{
			return false;
		}
		if (HEBKDIINMEG != FAGMGGJEEDO.HEBKDIINMEG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IIJBJMKDBKH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IIJBJMKDBKH Clone()
	{
		return new IIJBJMKDBKH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CCGCECJICAJ != 0)
		{
			num ^= CCGCECJICAJ.GetHashCode();
		}
		if (LKNIIODJOCM != 0)
		{
			num ^= LKNIIODJOCM.GetHashCode();
		}
		num ^= OALACEPGGEC.GetHashCode();
		if (HEBKDIINMEG != 0)
		{
			num ^= HEBKDIINMEG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IIJBJMKDBKH(IIJBJMKDBKH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IEAEEGCFCMC = FAGMGGJEEDO.IEAEEGCFCMC;
		BBIDEPOHFAH = FAGMGGJEEDO.BBIDEPOHFAH;
		GPLAODACCLK = FAGMGGJEEDO.GPLAODACCLK.Clone();
		POAJBEJCMAE = FAGMGGJEEDO.POAJBEJCMAE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CCGCECJICAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCGCECJICAJ);
		}
		if (LKNIIODJOCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKNIIODJOCM);
		}
		num += GPLAODACCLK.CalculateSize(PIKFCAFJOLJ);
		if (HEBKDIINMEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEBKDIINMEG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IIJBJMKDBKH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CCGCECJICAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CCGCECJICAJ);
		}
		if (LKNIIODJOCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LKNIIODJOCM);
		}
		GPLAODACCLK.WriteTo(ref PIDKCNDGKEF, PIKFCAFJOLJ);
		if (HEBKDIINMEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HEBKDIINMEG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IIJBJMKDBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CCGCECJICAJ != 0)
			{
				CCGCECJICAJ = FAGMGGJEEDO.CCGCECJICAJ;
			}
			if (FAGMGGJEEDO.LKNIIODJOCM != 0)
			{
				LKNIIODJOCM = FAGMGGJEEDO.LKNIIODJOCM;
			}
			GPLAODACCLK.Add(FAGMGGJEEDO.GPLAODACCLK);
			if (FAGMGGJEEDO.HEBKDIINMEG != 0)
			{
				HEBKDIINMEG = FAGMGGJEEDO.HEBKDIINMEG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				CCGCECJICAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LKNIIODJOCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GPLAODACCLK.AddEntriesFrom(ref NJLELAOLJLP, PIKFCAFJOLJ);
				break;
			case 40u:
				HEBKDIINMEG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
