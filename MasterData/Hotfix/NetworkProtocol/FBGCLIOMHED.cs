using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FBGCLIOMHED : IMessage<FBGCLIOMHED>, IMessage, IEquatable<FBGCLIOMHED>, IDeepCloneable<FBGCLIOMHED>, IBufferMessage
{
	private static readonly MessageParser<FBGCLIOMHED> MMNJJHHIGGP = new MessageParser<FBGCLIOMHED>(() => new FBGCLIOMHED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int CGLPLFFFMMD = 2;

	private uint MIAINDEAOLF;

	public const int FONLCNPNFKO = 3;

	private uint MOBOGLPGJMH;

	public const int BDGGDCNFBAA = 4;

	private uint GJMCACDIKGO;

	public const int JPHJNGDADNM = 5;

	private uint IPJIHHJIIDB;

	public const int GMCLNDIHPGH = 6;

	private static readonly FieldCodec<uint> FFOKNLDAPEH = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OAJBLHOBPJI = new RepeatedField<uint>();

	public const int GNOIFOAIEDD = 7;

	private bool PJJAKHADEBP;

	public const int IIFPDPNPBDI = 8;

	private bool ILIPPOBBOGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FBGCLIOMHED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FFILLFGDAOE
	{
		get
		{
			return MIAINDEAOLF;
		}
		set
		{
			MIAINDEAOLF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OKKOOLHAJIJ
	{
		get
		{
			return MOBOGLPGJMH;
		}
		set
		{
			MOBOGLPGJMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJAMBANEMFE
	{
		get
		{
			return GJMCACDIKGO;
		}
		set
		{
			GJMCACDIKGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJBBGOFLBJE
	{
		get
		{
			return IPJIHHJIIDB;
		}
		set
		{
			IPJIHHJIIDB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BLKIFJEDFLL => OAJBLHOBPJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HEDLCLFGMIH
	{
		get
		{
			return PJJAKHADEBP;
		}
		set
		{
			PJJAKHADEBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PDEJHGJAKKO
	{
		get
		{
			return ILIPPOBBOGH;
		}
		set
		{
			ILIPPOBBOGH = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (FFILLFGDAOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFILLFGDAOE);
		}
		if (OKKOOLHAJIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKKOOLHAJIJ);
		}
		if (HJAMBANEMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJAMBANEMFE);
		}
		if (BJBBGOFLBJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJBBGOFLBJE);
		}
		num += OAJBLHOBPJI.CalculateSize(FFOKNLDAPEH);
		if (HEDLCLFGMIH)
		{
			num += 2;
		}
		if (PDEJHGJAKKO)
		{
			num += 2;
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
	public void MergeFrom(FBGCLIOMHED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.FFILLFGDAOE != 0)
			{
				FFILLFGDAOE = FAGMGGJEEDO.FFILLFGDAOE;
			}
			if (FAGMGGJEEDO.OKKOOLHAJIJ != 0)
			{
				OKKOOLHAJIJ = FAGMGGJEEDO.OKKOOLHAJIJ;
			}
			if (FAGMGGJEEDO.HJAMBANEMFE != 0)
			{
				HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
			}
			if (FAGMGGJEEDO.BJBBGOFLBJE != 0)
			{
				BJBBGOFLBJE = FAGMGGJEEDO.BJBBGOFLBJE;
			}
			OAJBLHOBPJI.Add(FAGMGGJEEDO.OAJBLHOBPJI);
			if (FAGMGGJEEDO.HEDLCLFGMIH)
			{
				HEDLCLFGMIH = FAGMGGJEEDO.HEDLCLFGMIH;
			}
			if (FAGMGGJEEDO.PDEJHGJAKKO)
			{
				PDEJHGJAKKO = FAGMGGJEEDO.PDEJHGJAKKO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (FFILLFGDAOE != 0)
		{
			num ^= FFILLFGDAOE.GetHashCode();
		}
		if (OKKOOLHAJIJ != 0)
		{
			num ^= OKKOOLHAJIJ.GetHashCode();
		}
		if (HJAMBANEMFE != 0)
		{
			num ^= HJAMBANEMFE.GetHashCode();
		}
		if (BJBBGOFLBJE != 0)
		{
			num ^= BJBBGOFLBJE.GetHashCode();
		}
		num ^= OAJBLHOBPJI.GetHashCode();
		if (HEDLCLFGMIH)
		{
			num ^= HEDLCLFGMIH.GetHashCode();
		}
		if (PDEJHGJAKKO)
		{
			num ^= PDEJHGJAKKO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBGCLIOMHED()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (FFILLFGDAOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFILLFGDAOE);
		}
		if (OKKOOLHAJIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
		}
		if (HJAMBANEMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HJAMBANEMFE);
		}
		if (BJBBGOFLBJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJBBGOFLBJE);
		}
		OAJBLHOBPJI.WriteTo(ref PIDKCNDGKEF, FFOKNLDAPEH);
		if (HEDLCLFGMIH)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(HEDLCLFGMIH);
		}
		if (PDEJHGJAKKO)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(PDEJHGJAKKO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBGCLIOMHED Clone()
	{
		return new FBGCLIOMHED(this);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FFILLFGDAOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BJBBGOFLBJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				OAJBLHOBPJI.AddEntriesFrom(ref NJLELAOLJLP, FFOKNLDAPEH);
				break;
			case 56u:
				HEDLCLFGMIH = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				PDEJHGJAKKO = NJLELAOLJLP.ReadBool();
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
	public FBGCLIOMHED(FBGCLIOMHED FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MIAINDEAOLF = FAGMGGJEEDO.MIAINDEAOLF;
		MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		IPJIHHJIIDB = FAGMGGJEEDO.IPJIHHJIIDB;
		OAJBLHOBPJI = FAGMGGJEEDO.OAJBLHOBPJI.Clone();
		PJJAKHADEBP = FAGMGGJEEDO.PJJAKHADEBP;
		ILIPPOBBOGH = FAGMGGJEEDO.ILIPPOBBOGH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FBGCLIOMHED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (FFILLFGDAOE != FAGMGGJEEDO.FFILLFGDAOE)
		{
			return false;
		}
		if (OKKOOLHAJIJ != FAGMGGJEEDO.OKKOOLHAJIJ)
		{
			return false;
		}
		if (HJAMBANEMFE != FAGMGGJEEDO.HJAMBANEMFE)
		{
			return false;
		}
		if (BJBBGOFLBJE != FAGMGGJEEDO.BJBBGOFLBJE)
		{
			return false;
		}
		if (!OAJBLHOBPJI.Equals(FAGMGGJEEDO.OAJBLHOBPJI))
		{
			return false;
		}
		if (HEDLCLFGMIH != FAGMGGJEEDO.HEDLCLFGMIH)
		{
			return false;
		}
		if (PDEJHGJAKKO != FAGMGGJEEDO.PDEJHGJAKKO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBGCLIOMHED);
	}
}
