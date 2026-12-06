using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IMONBLFLMAB : IMessage<IMONBLFLMAB>, IMessage, IEquatable<IMONBLFLMAB>, IDeepCloneable<IMONBLFLMAB>, IBufferMessage
{
	private static readonly MessageParser<IMONBLFLMAB> MMNJJHHIGGP = new MessageParser<IMONBLFLMAB>(() => new IMONBLFLMAB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOPHDPGKELC = 1;

	private DGILLMKHKMP NEOAFFKAGNG;

	public const int OBIJNEEFBCA = 2;

	private long JOOMKMPGJND;

	public const int IBJFOJOJCPA = 3;

	private NDICICOELBD HNPCIJCPDIB;

	public const int OCPLLMECJHK = 4;

	private static readonly MapField<uint, OLADCEFKDHF>.Codec HHIEDPEPDLB = new MapField<uint, OLADCEFKDHF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OLADCEFKDHF.IDHIIDONIOL), 34u);

	private readonly MapField<uint, OLADCEFKDHF> DMKMFFNDKJA = new MapField<uint, OLADCEFKDHF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IMONBLFLMAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGILLMKHKMP GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDICICOELBD ONGIJBPKOLF
	{
		get
		{
			return HNPCIJCPDIB;
		}
		set
		{
			HNPCIJCPDIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, OLADCEFKDHF> JHBJIBCCILG => DMKMFFNDKJA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		if (HNPCIJCPDIB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ONGIJBPKOLF);
		}
		DMKMFFNDKJA.WriteTo(ref PIDKCNDGKEF, HHIEDPEPDLB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMONBLFLMAB Clone()
	{
		return new IMONBLFLMAB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMONBLFLMAB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		if (HNPCIJCPDIB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONGIJBPKOLF);
		}
		num += DMKMFFNDKJA.CalculateSize(HHIEDPEPDLB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMONBLFLMAB(IMONBLFLMAB FAGMGGJEEDO)
		: this()
	{
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		HNPCIJCPDIB = ((FAGMGGJEEDO.HNPCIJCPDIB != null) ? FAGMGGJEEDO.HNPCIJCPDIB.Clone() : null);
		DMKMFFNDKJA = FAGMGGJEEDO.DMKMFFNDKJA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IMONBLFLMAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (!object.Equals(ONGIJBPKOLF, FAGMGGJEEDO.ONGIJBPKOLF))
		{
			return false;
		}
		if (!JHBJIBCCILG.Equals(FAGMGGJEEDO.JHBJIBCCILG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IMONBLFLMAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new DGILLMKHKMP();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.HNPCIJCPDIB != null)
		{
			if (HNPCIJCPDIB == null)
			{
				ONGIJBPKOLF = new NDICICOELBD();
			}
			ONGIJBPKOLF.MergeFrom(FAGMGGJEEDO.ONGIJBPKOLF);
		}
		DMKMFFNDKJA.Add(FAGMGGJEEDO.DMKMFFNDKJA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new DGILLMKHKMP();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			case 16u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				if (HNPCIJCPDIB == null)
				{
					ONGIJBPKOLF = new NDICICOELBD();
				}
				NJLELAOLJLP.ReadMessage(ONGIJBPKOLF);
				break;
			case 34u:
				DMKMFFNDKJA.AddEntriesFrom(ref NJLELAOLJLP, HHIEDPEPDLB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMONBLFLMAB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (HNPCIJCPDIB != null)
		{
			num ^= ONGIJBPKOLF.GetHashCode();
		}
		num ^= JHBJIBCCILG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
