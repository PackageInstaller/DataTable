using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DNNCGBAAKHH : IMessage<DNNCGBAAKHH>, IMessage, IEquatable<DNNCGBAAKHH>, IDeepCloneable<DNNCGBAAKHH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DNNCGBAAKHH> MMNJJHHIGGP = new MessageParser<DNNCGBAAKHH>(() => new DNNCGBAAKHH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGJGEALGIBK = 1;

	private uint JCGGNJMJEHE;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int JCPFIHABGJF = 3;

	private uint EBCFFIJJPBG;

	public const int LCNCKFHCOIG = 4;

	private static readonly FieldCodec<LBCDPFMNCFJ> DMNIHCJJAAG = FieldCodec.ForMessage(34u, LBCDPFMNCFJ.IDHIIDONIOL);

	private readonly RepeatedField<LBCDPFMNCFJ> DAHAIKFLCFL = new RepeatedField<LBCDPFMNCFJ>();

	public const int HOACFIIJANL = 5;

	private DCPAHHKALGJ IFDIDKAAOJG;

	public const int CEDIMMNDGGL = 6;

	private long GOMBFELMDKJ;

	public const int EBPKCGOHPKD = 7;

	private uint ADIGBNCLOPB;

	public const int PINEPELENGG = 8;

	private bool ALLDDOLBENG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DNNCGBAAKHH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LBCDPFMNCFJ> DNJMDDOGDJP => DAHAIKFLCFL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCPAHHKALGJ MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long CMNNJACMAFI
	{
		get
		{
			return GOMBFELMDKJ;
		}
		set
		{
			GOMBFELMDKJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool MJCGKGBIFDH
	{
		get
		{
			return ALLDDOLBENG;
		}
		set
		{
			ALLDDOLBENG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DNNCGBAAKHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			DAHAIKFLCFL.Add(FAGMGGJEEDO.DAHAIKFLCFL);
			if (FAGMGGJEEDO.MAAHNFPPCKM != DCPAHHKALGJ.RougeFinishOptionNone)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.CMNNJACMAFI != 0L)
			{
				CMNNJACMAFI = FAGMGGJEEDO.CMNNJACMAFI;
			}
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.MJCGKGBIFDH)
			{
				MJCGKGBIFDH = FAGMGGJEEDO.MJCGKGBIFDH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		DAHAIKFLCFL.WriteTo(ref PIDKCNDGKEF, DMNIHCJJAAG);
		if (MAAHNFPPCKM != DCPAHHKALGJ.RougeFinishOptionNone)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (CMNNJACMAFI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(CMNNJACMAFI);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (MJCGKGBIFDH)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(MJCGKGBIFDH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= DAHAIKFLCFL.GetHashCode();
		if (MAAHNFPPCKM != DCPAHHKALGJ.RougeFinishOptionNone)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (CMNNJACMAFI != 0L)
		{
			num ^= CMNNJACMAFI.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (MJCGKGBIFDH)
		{
			num ^= MJCGKGBIFDH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNNCGBAAKHH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DNNCGBAAKHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!DAHAIKFLCFL.Equals(FAGMGGJEEDO.DAHAIKFLCFL))
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (CMNNJACMAFI != FAGMGGJEEDO.CMNNJACMAFI)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (MJCGKGBIFDH != FAGMGGJEEDO.MJCGKGBIFDH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNNCGBAAKHH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNNCGBAAKHH(DNNCGBAAKHH FAGMGGJEEDO)
		: this()
	{
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		DAHAIKFLCFL = FAGMGGJEEDO.DAHAIKFLCFL.Clone();
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		GOMBFELMDKJ = FAGMGGJEEDO.GOMBFELMDKJ;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		ALLDDOLBENG = FAGMGGJEEDO.ALLDDOLBENG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNNCGBAAKHH Clone()
	{
		return new DNNCGBAAKHH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += DAHAIKFLCFL.CalculateSize(DMNIHCJJAAG);
		if (MAAHNFPPCKM != DCPAHHKALGJ.RougeFinishOptionNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (CMNNJACMAFI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CMNNJACMAFI);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (MJCGKGBIFDH)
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
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				DAHAIKFLCFL.AddEntriesFrom(ref NJLELAOLJLP, DMNIHCJJAAG);
				break;
			case 40u:
				MAAHNFPPCKM = (DCPAHHKALGJ)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				CMNNJACMAFI = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MJCGKGBIFDH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23118u;
	}
}
