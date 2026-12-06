using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IDHPNPALDKG : IMessage<IDHPNPALDKG>, IMessage, IEquatable<IDHPNPALDKG>, IDeepCloneable<IDHPNPALDKG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IDHPNPALDKG> MMNJJHHIGGP = new MessageParser<IDHPNPALDKG>(() => new IDHPNPALDKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int LKPBJFDBGIJ = 2;

	private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

	public const int BBBBKOCOPFN = 3;

	private EKOEKCAODMP MEOPLFMEKGE;

	public const int DLGLBLBPFNP = 4;

	private GDHPGCIBOGD HLOHLCDGMDN;

	public const int NGGDCFGJEBD = 5;

	private static readonly FieldCodec<uint> LODKJCBPMBO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> LFGLLIGKECP = new RepeatedField<uint>();

	public const int DJNFBKGLKAP = 6;

	private uint CLOMIOMNOFN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDHPNPALDKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKOEKCAODMP JEJCMIEDHAP
	{
		get
		{
			return MEOPLFMEKGE;
		}
		set
		{
			MEOPLFMEKGE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public GDHPGCIBOGD MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DCPIBFHOHJJ => LFGLLIGKECP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JCBJDOENKDJ
	{
		get
		{
			return CLOMIOMNOFN;
		}
		set
		{
			CLOMIOMNOFN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 24u:
				JEJCMIEDHAP = (EKOEKCAODMP)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				MMDABBJGEAC = (GDHPGCIBOGD)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
			case 42u:
				LFGLLIGKECP.AddEntriesFrom(ref NJLELAOLJLP, LODKJCBPMBO);
				break;
			case 48u:
				JCBJDOENKDJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDHPNPALDKG Clone()
	{
		return new IDHPNPALDKG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			num ^= JEJCMIEDHAP.GetHashCode();
		}
		if (MMDABBJGEAC != GDHPGCIBOGD.Normal)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= LFGLLIGKECP.GetHashCode();
		if (JCBJDOENKDJ != 0)
		{
			num ^= JCBJDOENKDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDHPNPALDKG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IDHPNPALDKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (JEJCMIEDHAP != FAGMGGJEEDO.JEJCMIEDHAP)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!LFGLLIGKECP.Equals(FAGMGGJEEDO.LFGLLIGKECP))
		{
			return false;
		}
		if (JCBJDOENKDJ != FAGMGGJEEDO.JCBJDOENKDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDHPNPALDKG(IDHPNPALDKG FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		MEOPLFMEKGE = FAGMGGJEEDO.MEOPLFMEKGE;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		LFGLLIGKECP = FAGMGGJEEDO.LFGLLIGKECP.Clone();
		CLOMIOMNOFN = FAGMGGJEEDO.CLOMIOMNOFN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IDHPNPALDKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			if (FAGMGGJEEDO.JEJCMIEDHAP != EKOEKCAODMP.None)
			{
				JEJCMIEDHAP = FAGMGGJEEDO.JEJCMIEDHAP;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != GDHPGCIBOGD.Normal)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			LFGLLIGKECP.Add(FAGMGGJEEDO.LFGLLIGKECP);
			if (FAGMGGJEEDO.JCBJDOENKDJ != 0)
			{
				JCBJDOENKDJ = FAGMGGJEEDO.JCBJDOENKDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)JEJCMIEDHAP);
		}
		if (MMDABBJGEAC != GDHPGCIBOGD.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)MMDABBJGEAC);
		}
		LFGLLIGKECP.WriteTo(ref PIDKCNDGKEF, LODKJCBPMBO);
		if (JCBJDOENKDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JCBJDOENKDJ);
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
		return Equals(FAGMGGJEEDO as IDHPNPALDKG);
	}

	public uint KGGCAEPMFHB()
	{
		return 26002u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JEJCMIEDHAP);
		}
		if (MMDABBJGEAC != GDHPGCIBOGD.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MMDABBJGEAC);
		}
		num += LFGLLIGKECP.CalculateSize(LODKJCBPMBO);
		if (JCBJDOENKDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCBJDOENKDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
