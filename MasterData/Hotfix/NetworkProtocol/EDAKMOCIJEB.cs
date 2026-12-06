using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EDAKMOCIJEB : IMessage<EDAKMOCIJEB>, IMessage, IEquatable<EDAKMOCIJEB>, IDeepCloneable<EDAKMOCIJEB>, IBufferMessage
{
	private static readonly MessageParser<EDAKMOCIJEB> MMNJJHHIGGP = new MessageParser<EDAKMOCIJEB>(() => new EDAKMOCIJEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMMPGMLPPBG = 1;

	private uint LLEAOKNJPKL;

	public const int CCMPKIJHKIE = 2;

	private uint FPAJDFOPAIF;

	public const int LKOGKOHIKOL = 3;

	private static readonly MapField<uint, uint>.Codec BJGOJHJDEDJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> AAMBJCCDHAK = new MapField<uint, uint>();

	public const int ICNMKCGMGLG = 4;

	private static readonly MapField<uint, bool>.Codec OMFJKMAGCPA = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> JPKFLNPBOKC = new MapField<uint, bool>();

	public const int LGNJFFCNPMD = 5;

	private uint AMPJINPPDKH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EDAKMOCIJEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NFFLFNBGKKK
	{
		get
		{
			return LLEAOKNJPKL;
		}
		set
		{
			LLEAOKNJPKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AOOBBHEKDOD
	{
		get
		{
			return FPAJDFOPAIF;
		}
		set
		{
			FPAJDFOPAIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> AHAJGMLIJFK => AAMBJCCDHAK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> ANLJJJONNAE => JPKFLNPBOKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AOBPJKFHAIG
	{
		get
		{
			return AMPJINPPDKH;
		}
		set
		{
			AMPJINPPDKH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NFFLFNBGKKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFLFNBGKKK);
		}
		if (AOOBBHEKDOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOOBBHEKDOD);
		}
		num += AAMBJCCDHAK.CalculateSize(BJGOJHJDEDJ);
		num += JPKFLNPBOKC.CalculateSize(OMFJKMAGCPA);
		if (AOBPJKFHAIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOBPJKFHAIG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EDAKMOCIJEB Clone()
	{
		return new EDAKMOCIJEB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFFLFNBGKKK != 0)
		{
			num ^= NFFLFNBGKKK.GetHashCode();
		}
		if (AOOBBHEKDOD != 0)
		{
			num ^= AOOBBHEKDOD.GetHashCode();
		}
		num ^= AHAJGMLIJFK.GetHashCode();
		num ^= ANLJJJONNAE.GetHashCode();
		if (AOBPJKFHAIG != 0)
		{
			num ^= AOBPJKFHAIG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				NFFLFNBGKKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AOOBBHEKDOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, BJGOJHJDEDJ);
				break;
			case 34u:
				JPKFLNPBOKC.AddEntriesFrom(ref NJLELAOLJLP, OMFJKMAGCPA);
				break;
			case 40u:
				AOBPJKFHAIG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDAKMOCIJEB(EDAKMOCIJEB FAGMGGJEEDO)
		: this()
	{
		LLEAOKNJPKL = FAGMGGJEEDO.LLEAOKNJPKL;
		FPAJDFOPAIF = FAGMGGJEEDO.FPAJDFOPAIF;
		AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
		JPKFLNPBOKC = FAGMGGJEEDO.JPKFLNPBOKC.Clone();
		AMPJINPPDKH = FAGMGGJEEDO.AMPJINPPDKH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFFLFNBGKKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NFFLFNBGKKK);
		}
		if (AOOBBHEKDOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AOOBBHEKDOD);
		}
		AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, BJGOJHJDEDJ);
		JPKFLNPBOKC.WriteTo(ref PIDKCNDGKEF, OMFJKMAGCPA);
		if (AOBPJKFHAIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AOBPJKFHAIG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDAKMOCIJEB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EDAKMOCIJEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NFFLFNBGKKK != FAGMGGJEEDO.NFFLFNBGKKK)
		{
			return false;
		}
		if (AOOBBHEKDOD != FAGMGGJEEDO.AOOBBHEKDOD)
		{
			return false;
		}
		if (!AHAJGMLIJFK.Equals(FAGMGGJEEDO.AHAJGMLIJFK))
		{
			return false;
		}
		if (!ANLJJJONNAE.Equals(FAGMGGJEEDO.ANLJJJONNAE))
		{
			return false;
		}
		if (AOBPJKFHAIG != FAGMGGJEEDO.AOBPJKFHAIG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EDAKMOCIJEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NFFLFNBGKKK != 0)
			{
				NFFLFNBGKKK = FAGMGGJEEDO.NFFLFNBGKKK;
			}
			if (FAGMGGJEEDO.AOOBBHEKDOD != 0)
			{
				AOOBBHEKDOD = FAGMGGJEEDO.AOOBBHEKDOD;
			}
			AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
			JPKFLNPBOKC.Add(FAGMGGJEEDO.JPKFLNPBOKC);
			if (FAGMGGJEEDO.AOBPJKFHAIG != 0)
			{
				AOBPJKFHAIG = FAGMGGJEEDO.AOBPJKFHAIG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public EDAKMOCIJEB()
	{
	}
}
