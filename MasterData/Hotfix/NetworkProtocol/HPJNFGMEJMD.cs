using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HPJNFGMEJMD : IMessage<HPJNFGMEJMD>, IMessage, IEquatable<HPJNFGMEJMD>, IDeepCloneable<HPJNFGMEJMD>, IBufferMessage
{
	private static readonly MessageParser<HPJNFGMEJMD> MMNJJHHIGGP = new MessageParser<HPJNFGMEJMD>(() => new HPJNFGMEJMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIGMCAOFNBA = 1;

	private static readonly MapField<uint, CAGJJEPHEDN>.Codec LPKHIMFJFEP = new MapField<uint, CAGJJEPHEDN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CAGJJEPHEDN.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CAGJJEPHEDN> MHFCBHIJCMD = new MapField<uint, CAGJJEPHEDN>();

	public const int CJLKHMNIDDC = 2;

	private static readonly FieldCodec<uint> FJEFBAHJCDD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MMFPLBDGHHF = new RepeatedField<uint>();

	public const int DGKFGMBHAKN = 3;

	private uint NMODLCLKJMJ;

	public const int LKPBJFDBGIJ = 4;

	private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

	public const int PMNHIOOPOLA = 5;

	private static readonly MapField<uint, uint>.Codec OBMNFIABPEP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> FKPNJIDBMGE = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HPJNFGMEJMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CAGJJEPHEDN> MHAAEOLCGCK => MHFCBHIJCMD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DNDNKIGPCDN => MMFPLBDGHHF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPCLHAAFECG
	{
		get
		{
			return NMODLCLKJMJ;
		}
		set
		{
			NMODLCLKJMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> BEOOLDAGABE => FKPNJIDBMGE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPJNFGMEJMD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HPJNFGMEJMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MHAAEOLCGCK.Equals(FAGMGGJEEDO.MHAAEOLCGCK))
		{
			return false;
		}
		if (!MMFPLBDGHHF.Equals(FAGMGGJEEDO.MMFPLBDGHHF))
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!BEOOLDAGABE.Equals(FAGMGGJEEDO.BEOOLDAGABE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				MHFCBHIJCMD.AddEntriesFrom(ref NJLELAOLJLP, LPKHIMFJFEP);
				break;
			case 16u:
			case 18u:
				MMFPLBDGHHF.AddEntriesFrom(ref NJLELAOLJLP, FJEFBAHJCDD);
				break;
			case 24u:
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 42u:
				FKPNJIDBMGE.AddEntriesFrom(ref NJLELAOLJLP, OBMNFIABPEP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPJNFGMEJMD(HPJNFGMEJMD FAGMGGJEEDO)
		: this()
	{
		MHFCBHIJCMD = FAGMGGJEEDO.MHFCBHIJCMD.Clone();
		MMFPLBDGHHF = FAGMGGJEEDO.MMFPLBDGHHF.Clone();
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		FKPNJIDBMGE = FAGMGGJEEDO.FKPNJIDBMGE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPJNFGMEJMD Clone()
	{
		return new HPJNFGMEJMD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPJNFGMEJMD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MHFCBHIJCMD.WriteTo(ref PIDKCNDGKEF, LPKHIMFJFEP);
		MMFPLBDGHHF.WriteTo(ref PIDKCNDGKEF, FJEFBAHJCDD);
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		FKPNJIDBMGE.WriteTo(ref PIDKCNDGKEF, OBMNFIABPEP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HPJNFGMEJMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MHFCBHIJCMD.Add(FAGMGGJEEDO.MHFCBHIJCMD);
			MMFPLBDGHHF.Add(FAGMGGJEEDO.MMFPLBDGHHF);
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			FKPNJIDBMGE.Add(FAGMGGJEEDO.FKPNJIDBMGE);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MHAAEOLCGCK.GetHashCode();
		num ^= MMFPLBDGHHF.GetHashCode();
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= BEOOLDAGABE.GetHashCode();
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
		num += MHFCBHIJCMD.CalculateSize(LPKHIMFJFEP);
		num += MMFPLBDGHHF.CalculateSize(FJEFBAHJCDD);
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += FKPNJIDBMGE.CalculateSize(OBMNFIABPEP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
