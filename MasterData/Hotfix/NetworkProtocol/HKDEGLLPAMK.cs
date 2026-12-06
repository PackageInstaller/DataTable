using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class HKDEGLLPAMK : IMessage<HKDEGLLPAMK>, IMessage, IEquatable<HKDEGLLPAMK>, IDeepCloneable<HKDEGLLPAMK>, IBufferMessage
{
	private static readonly MessageParser<HKDEGLLPAMK> MMNJJHHIGGP = new MessageParser<HKDEGLLPAMK>(() => new HKDEGLLPAMK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NHHODFNMDPI = 2;

	private static readonly FieldCodec<IEEIMKJJCDG> CBIGNJJADLD = FieldCodec.ForMessage(18u, IEEIMKJJCDG.IDHIIDONIOL);

	private readonly RepeatedField<IEEIMKJJCDG> MOGOBOFNLAN = new RepeatedField<IEEIMKJJCDG>();

	public const int ABEOPJPGCCA = 3;

	private bool MCAPKBKGIOI;

	public const int HMMJBFNKLAB = 4;

	private uint GLDJNBPDJPG;

	public const int NCINFPFKICI = 5;

	private JPMFOGDJNNI JIOBJNKOKNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HKDEGLLPAMK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<IEEIMKJJCDG> KNNLEEGHJAI => MOGOBOFNLAN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IHFPCLKLNDO
	{
		get
		{
			return MCAPKBKGIOI;
		}
		set
		{
			MCAPKBKGIOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OLIGGOLKMLO
	{
		get
		{
			return GLDJNBPDJPG;
		}
		set
		{
			GLDJNBPDJPG = value;
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public JPMFOGDJNNI BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKDEGLLPAMK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKDEGLLPAMK Clone()
	{
		return new HKDEGLLPAMK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		MOGOBOFNLAN.WriteTo(ref PIDKCNDGKEF, CBIGNJJADLD);
		if (IHFPCLKLNDO)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IHFPCLKLNDO);
		}
		if (OLIGGOLKMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OLIGGOLKMLO);
		}
		if (JIOBJNKOKNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKDEGLLPAMK(HKDEGLLPAMK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN.Clone();
		MCAPKBKGIOI = FAGMGGJEEDO.MCAPKBKGIOI;
		GLDJNBPDJPG = FAGMGGJEEDO.GLDJNBPDJPG;
		JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKDEGLLPAMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		MOGOBOFNLAN.Add(FAGMGGJEEDO.MOGOBOFNLAN);
		if (FAGMGGJEEDO.IHFPCLKLNDO)
		{
			IHFPCLKLNDO = FAGMGGJEEDO.IHFPCLKLNDO;
		}
		if (FAGMGGJEEDO.OLIGGOLKMLO != 0)
		{
			OLIGGOLKMLO = FAGMGGJEEDO.OLIGGOLKMLO;
		}
		if (FAGMGGJEEDO.JIOBJNKOKNA != null)
		{
			if (JIOBJNKOKNA == null)
			{
				BMPKMJAHGJB = new JPMFOGDJNNI();
			}
			BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HKDEGLLPAMK FAGMGGJEEDO)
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
		if (!MOGOBOFNLAN.Equals(FAGMGGJEEDO.MOGOBOFNLAN))
		{
			return false;
		}
		if (IHFPCLKLNDO != FAGMGGJEEDO.IHFPCLKLNDO)
		{
			return false;
		}
		if (OLIGGOLKMLO != FAGMGGJEEDO.OLIGGOLKMLO)
		{
			return false;
		}
		if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKDEGLLPAMK()
	{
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
			case 18u:
				MOGOBOFNLAN.AddEntriesFrom(ref NJLELAOLJLP, CBIGNJJADLD);
				break;
			case 24u:
				IHFPCLKLNDO = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				OLIGGOLKMLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (JIOBJNKOKNA == null)
				{
					BMPKMJAHGJB = new JPMFOGDJNNI();
				}
				NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		num += MOGOBOFNLAN.CalculateSize(CBIGNJJADLD);
		if (IHFPCLKLNDO)
		{
			num += 2;
		}
		if (OLIGGOLKMLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLIGGOLKMLO);
		}
		if (JIOBJNKOKNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= MOGOBOFNLAN.GetHashCode();
		if (IHFPCLKLNDO)
		{
			num ^= IHFPCLKLNDO.GetHashCode();
		}
		if (OLIGGOLKMLO != 0)
		{
			num ^= OLIGGOLKMLO.GetHashCode();
		}
		if (JIOBJNKOKNA != null)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
