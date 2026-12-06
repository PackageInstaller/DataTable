using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AKCLPOGBPOE : IMessage<AKCLPOGBPOE>, IMessage, IEquatable<AKCLPOGBPOE>, IDeepCloneable<AKCLPOGBPOE>, IBufferMessage
{
	private static readonly MessageParser<AKCLPOGBPOE> MMNJJHHIGGP = new MessageParser<AKCLPOGBPOE>(() => new AKCLPOGBPOE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKPBJFDBGIJ = 2;

	private static readonly FieldCodec<GLHJJIHKCFG> CDJAKNNAJPL = FieldCodec.ForMessage(18u, GLHJJIHKCFG.IDHIIDONIOL);

	private readonly RepeatedField<GLHJJIHKCFG> BBNALJPIKLN = new RepeatedField<GLHJJIHKCFG>();

	public const int JMCJEGIBDFJ = 3;

	private FDBKJONNMOI ENNAGGKPKNC;

	public const int LDEDPMCNDGJ = 4;

	private BNDOBNBJFBP CKOGDKBLCGM;

	public const int JGGGFLKIDGM = 5;

	private uint PFILIFOKECD;

	public const int MGOBGABJPAH = 6;

	private uint ECDFHGINCPC;

	public const int NEJDAPNKDBB = 7;

	private uint AFGNKBAMKGA;

	public const int IPBLBPLHKOM = 8;

	private uint DAJNDGBGPIG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AKCLPOGBPOE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GLHJJIHKCFG> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDBKJONNMOI HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP BEGGJMADLDC
	{
		get
		{
			return CKOGDKBLCGM;
		}
		set
		{
			CKOGDKBLCGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GMGEDDECHJL
	{
		get
		{
			return PFILIFOKECD;
		}
		set
		{
			PFILIFOKECD = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAJFNHGFEDC
	{
		get
		{
			return AFGNKBAMKGA;
		}
		set
		{
			AFGNKBAMKGA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DFOPDBCGOLI
	{
		get
		{
			return DAJNDGBGPIG;
		}
		set
		{
			DAJNDGBGPIG = value;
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
		num ^= BBNALJPIKLN.GetHashCode();
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (CKOGDKBLCGM != null)
		{
			num ^= BEGGJMADLDC.GetHashCode();
		}
		if (GMGEDDECHJL != 0)
		{
			num ^= GMGEDDECHJL.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JAJFNHGFEDC != 0)
		{
			num ^= JAJFNHGFEDC.GetHashCode();
		}
		if (DFOPDBCGOLI != 0)
		{
			num ^= DFOPDBCGOLI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKCLPOGBPOE(AKCLPOGBPOE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
		PFILIFOKECD = FAGMGGJEEDO.PFILIFOKECD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		AFGNKBAMKGA = FAGMGGJEEDO.AFGNKBAMKGA;
		DAJNDGBGPIG = FAGMGGJEEDO.DAJNDGBGPIG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 26u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new FDBKJONNMOI();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 34u:
				if (CKOGDKBLCGM == null)
				{
					BEGGJMADLDC = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
				break;
			case 40u:
				GMGEDDECHJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JAJFNHGFEDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DFOPDBCGOLI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKCLPOGBPOE Clone()
	{
		return new AKCLPOGBPOE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AKCLPOGBPOE FAGMGGJEEDO)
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
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
		{
			return false;
		}
		if (GMGEDDECHJL != FAGMGGJEEDO.GMGEDDECHJL)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JAJFNHGFEDC != FAGMGGJEEDO.JAJFNHGFEDC)
		{
			return false;
		}
		if (DFOPDBCGOLI != FAGMGGJEEDO.DFOPDBCGOLI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (CKOGDKBLCGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
		}
		if (GMGEDDECHJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMGEDDECHJL);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (JAJFNHGFEDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAJFNHGFEDC);
		}
		if (DFOPDBCGOLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFOPDBCGOLI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (CKOGDKBLCGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
		}
		if (GMGEDDECHJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GMGEDDECHJL);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JAJFNHGFEDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JAJFNHGFEDC);
		}
		if (DFOPDBCGOLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DFOPDBCGOLI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKCLPOGBPOE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AKCLPOGBPOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new FDBKJONNMOI();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.CKOGDKBLCGM != null)
		{
			if (CKOGDKBLCGM == null)
			{
				BEGGJMADLDC = new BNDOBNBJFBP();
			}
			BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
		}
		if (FAGMGGJEEDO.GMGEDDECHJL != 0)
		{
			GMGEDDECHJL = FAGMGGJEEDO.GMGEDDECHJL;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.JAJFNHGFEDC != 0)
		{
			JAJFNHGFEDC = FAGMGGJEEDO.JAJFNHGFEDC;
		}
		if (FAGMGGJEEDO.DFOPDBCGOLI != 0)
		{
			DFOPDBCGOLI = FAGMGGJEEDO.DFOPDBCGOLI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKCLPOGBPOE);
	}
}
