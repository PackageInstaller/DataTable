using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGIAAFEAFKI : IMessage<GGIAAFEAFKI>, IMessage, IEquatable<GGIAAFEAFKI>, IDeepCloneable<GGIAAFEAFKI>, IBufferMessage
{
	private static readonly MessageParser<GGIAAFEAFKI> MMNJJHHIGGP = new MessageParser<GGIAAFEAFKI>(() => new GGIAAFEAFKI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int JLCLHPMNENB = 2;

	private JAJPAGIEILM NOMLBEOOCPB;

	public const int MPBLAKGMNIC = 3;

	private static readonly FieldCodec<JAJPAGIEILM> BGPEBPJHCKN = FieldCodec.ForMessage(26u, JAJPAGIEILM.IDHIIDONIOL);

	private readonly RepeatedField<JAJPAGIEILM> LOJNEBBCCLK = new RepeatedField<JAJPAGIEILM>();

	public const int KKBHDMDBEGC = 4;

	private JMIFFHFICEO FENJELAHCJH;

	public const int LCBEAFGMLMB = 5;

	private uint JINMKOBGNID;

	public const int OOGFDPKMBKE = 6;

	private uint PJEAACBPGHP;

	public const int DDIJFDKJOOE = 7;

	private uint OCCKIAPBNFJ;

	public const int CIOKBHKGLLL = 8;

	private uint OIJLGNMMBPO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GGIAAFEAFKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JAJPAGIEILM GADMABPMALH
	{
		get
		{
			return NOMLBEOOCPB;
		}
		set
		{
			NOMLBEOOCPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JAJPAGIEILM> ALBEAGNEHHG => LOJNEBBCCLK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMIFFHFICEO IKFMFCNICEE
	{
		get
		{
			return FENJELAHCJH;
		}
		set
		{
			FENJELAHCJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JNIJENPAJPO
	{
		get
		{
			return JINMKOBGNID;
		}
		set
		{
			JINMKOBGNID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IPLEFPBPOLB
	{
		get
		{
			return PJEAACBPGHP;
		}
		set
		{
			PJEAACBPGHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FJEGIIJKDDE
	{
		get
		{
			return OCCKIAPBNFJ;
		}
		set
		{
			OCCKIAPBNFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ADAMADEHEIE
	{
		get
		{
			return OIJLGNMMBPO;
		}
		set
		{
			OIJLGNMMBPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGIAAFEAFKI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (NOMLBEOOCPB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GADMABPMALH);
		}
		num += LOJNEBBCCLK.CalculateSize(BGPEBPJHCKN);
		if (FENJELAHCJH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IKFMFCNICEE);
		}
		if (JNIJENPAJPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNIJENPAJPO);
		}
		if (IPLEFPBPOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPLEFPBPOLB);
		}
		if (FJEGIIJKDDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJEGIIJKDDE);
		}
		if (ADAMADEHEIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADAMADEHEIE);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGIAAFEAFKI()
	{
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (NOMLBEOOCPB == null)
				{
					GADMABPMALH = new JAJPAGIEILM();
				}
				NJLELAOLJLP.ReadMessage(GADMABPMALH);
				break;
			case 26u:
				LOJNEBBCCLK.AddEntriesFrom(ref NJLELAOLJLP, BGPEBPJHCKN);
				break;
			case 34u:
				if (FENJELAHCJH == null)
				{
					IKFMFCNICEE = new JMIFFHFICEO();
				}
				NJLELAOLJLP.ReadMessage(IKFMFCNICEE);
				break;
			case 40u:
				JNIJENPAJPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IPLEFPBPOLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FJEGIIJKDDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				ADAMADEHEIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGIAAFEAFKI(GGIAAFEAFKI FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		NOMLBEOOCPB = ((FAGMGGJEEDO.NOMLBEOOCPB != null) ? FAGMGGJEEDO.NOMLBEOOCPB.Clone() : null);
		LOJNEBBCCLK = FAGMGGJEEDO.LOJNEBBCCLK.Clone();
		FENJELAHCJH = ((FAGMGGJEEDO.FENJELAHCJH != null) ? FAGMGGJEEDO.FENJELAHCJH.Clone() : null);
		JINMKOBGNID = FAGMGGJEEDO.JINMKOBGNID;
		PJEAACBPGHP = FAGMGGJEEDO.PJEAACBPGHP;
		OCCKIAPBNFJ = FAGMGGJEEDO.OCCKIAPBNFJ;
		OIJLGNMMBPO = FAGMGGJEEDO.OIJLGNMMBPO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (NOMLBEOOCPB != null)
		{
			num ^= GADMABPMALH.GetHashCode();
		}
		num ^= LOJNEBBCCLK.GetHashCode();
		if (FENJELAHCJH != null)
		{
			num ^= IKFMFCNICEE.GetHashCode();
		}
		if (JNIJENPAJPO != 0)
		{
			num ^= JNIJENPAJPO.GetHashCode();
		}
		if (IPLEFPBPOLB != 0)
		{
			num ^= IPLEFPBPOLB.GetHashCode();
		}
		if (FJEGIIJKDDE != 0)
		{
			num ^= FJEGIIJKDDE.GetHashCode();
		}
		if (ADAMADEHEIE != 0)
		{
			num ^= ADAMADEHEIE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (NOMLBEOOCPB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GADMABPMALH);
		}
		LOJNEBBCCLK.WriteTo(ref PIDKCNDGKEF, BGPEBPJHCKN);
		if (FENJELAHCJH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(IKFMFCNICEE);
		}
		if (JNIJENPAJPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JNIJENPAJPO);
		}
		if (IPLEFPBPOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IPLEFPBPOLB);
		}
		if (FJEGIIJKDDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FJEGIIJKDDE);
		}
		if (ADAMADEHEIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ADAMADEHEIE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GGIAAFEAFKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (!object.Equals(GADMABPMALH, FAGMGGJEEDO.GADMABPMALH))
		{
			return false;
		}
		if (!LOJNEBBCCLK.Equals(FAGMGGJEEDO.LOJNEBBCCLK))
		{
			return false;
		}
		if (!object.Equals(IKFMFCNICEE, FAGMGGJEEDO.IKFMFCNICEE))
		{
			return false;
		}
		if (JNIJENPAJPO != FAGMGGJEEDO.JNIJENPAJPO)
		{
			return false;
		}
		if (IPLEFPBPOLB != FAGMGGJEEDO.IPLEFPBPOLB)
		{
			return false;
		}
		if (FJEGIIJKDDE != FAGMGGJEEDO.FJEGIIJKDDE)
		{
			return false;
		}
		if (ADAMADEHEIE != FAGMGGJEEDO.ADAMADEHEIE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGIAAFEAFKI Clone()
	{
		return new GGIAAFEAFKI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GGIAAFEAFKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.NOMLBEOOCPB != null)
		{
			if (NOMLBEOOCPB == null)
			{
				GADMABPMALH = new JAJPAGIEILM();
			}
			GADMABPMALH.MergeFrom(FAGMGGJEEDO.GADMABPMALH);
		}
		LOJNEBBCCLK.Add(FAGMGGJEEDO.LOJNEBBCCLK);
		if (FAGMGGJEEDO.FENJELAHCJH != null)
		{
			if (FENJELAHCJH == null)
			{
				IKFMFCNICEE = new JMIFFHFICEO();
			}
			IKFMFCNICEE.MergeFrom(FAGMGGJEEDO.IKFMFCNICEE);
		}
		if (FAGMGGJEEDO.JNIJENPAJPO != 0)
		{
			JNIJENPAJPO = FAGMGGJEEDO.JNIJENPAJPO;
		}
		if (FAGMGGJEEDO.IPLEFPBPOLB != 0)
		{
			IPLEFPBPOLB = FAGMGGJEEDO.IPLEFPBPOLB;
		}
		if (FAGMGGJEEDO.FJEGIIJKDDE != 0)
		{
			FJEGIIJKDDE = FAGMGGJEEDO.FJEGIIJKDDE;
		}
		if (FAGMGGJEEDO.ADAMADEHEIE != 0)
		{
			ADAMADEHEIE = FAGMGGJEEDO.ADAMADEHEIE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
