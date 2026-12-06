using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KFPFAEPCABK : IMessage<KFPFAEPCABK>, IMessage, IEquatable<KFPFAEPCABK>, IDeepCloneable<KFPFAEPCABK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KFPFAEPCABK> MMNJJHHIGGP = new MessageParser<KFPFAEPCABK>(() => new KFPFAEPCABK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HNBACMEKJNK = 1;

	private GDMJGFANEAM HEFJJNCLMCC;

	public const int HKDGDFGDDNP = 2;

	private KLEEELOBOAA NOGOFIHBMNO;

	public const int HKMJLLCBCMF = 3;

	private uint GCIKLJEAOFI;

	public const int PCKIHCJAGHO = 4;

	private GBOCGHBNNHK JLLPHFCILEE;

	public const int PGOHLPABFGK = 5;

	private long AOADLONPNIL;

	public const int BBBBKOCOPFN = 6;

	private EKOEKCAODMP MEOPLFMEKGE;

	public const int OHGAOKNMPMC = 7;

	private long AALPIFDHPAM;

	public const int FOOBMKANGLJ = 8;

	private uint EMDEAIBLKNC;

	public const int NGGDCFGJEBD = 9;

	private static readonly FieldCodec<uint> LODKJCBPMBO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> LFGLLIGKECP = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KFPFAEPCABK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDMJGFANEAM LKFDNAABKHC
	{
		get
		{
			return HEFJJNCLMCC;
		}
		set
		{
			HEFJJNCLMCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLEEELOBOAA ACDBIDFPPPC
	{
		get
		{
			return NOGOFIHBMNO;
		}
		set
		{
			NOGOFIHBMNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABHHMJGPKNF
	{
		get
		{
			return GCIKLJEAOFI;
		}
		set
		{
			GCIKLJEAOFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBOCGHBNNHK HHIHLEDDGOB
	{
		get
		{
			return JLLPHFCILEE;
		}
		set
		{
			JLLPHFCILEE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public long PIGJIAOKACG
	{
		get
		{
			return AOADLONPNIL;
		}
		set
		{
			AOADLONPNIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public long KIHDGBOJFAG
	{
		get
		{
			return AALPIFDHPAM;
		}
		set
		{
			AALPIFDHPAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ENIPBCKKFFB
	{
		get
		{
			return EMDEAIBLKNC;
		}
		set
		{
			EMDEAIBLKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DCPIBFHOHJJ => LFGLLIGKECP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFPFAEPCABK Clone()
	{
		return new KFPFAEPCABK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFPFAEPCABK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HEFJJNCLMCC != null)
		{
			num ^= LKFDNAABKHC.GetHashCode();
		}
		if (NOGOFIHBMNO != null)
		{
			num ^= ACDBIDFPPPC.GetHashCode();
		}
		if (ABHHMJGPKNF != 0)
		{
			num ^= ABHHMJGPKNF.GetHashCode();
		}
		if (HHIHLEDDGOB != GBOCGHBNNHK.Tcp)
		{
			num ^= HHIHLEDDGOB.GetHashCode();
		}
		if (PIGJIAOKACG != 0L)
		{
			num ^= PIGJIAOKACG.GetHashCode();
		}
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			num ^= JEJCMIEDHAP.GetHashCode();
		}
		if (KIHDGBOJFAG != 0L)
		{
			num ^= KIHDGBOJFAG.GetHashCode();
		}
		if (ENIPBCKKFFB != 0)
		{
			num ^= ENIPBCKKFFB.GetHashCode();
		}
		num ^= LFGLLIGKECP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 26003u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HEFJJNCLMCC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKFDNAABKHC);
		}
		if (NOGOFIHBMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACDBIDFPPPC);
		}
		if (ABHHMJGPKNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABHHMJGPKNF);
		}
		if (HHIHLEDDGOB != GBOCGHBNNHK.Tcp)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HHIHLEDDGOB);
		}
		if (PIGJIAOKACG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PIGJIAOKACG);
		}
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JEJCMIEDHAP);
		}
		if (KIHDGBOJFAG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KIHDGBOJFAG);
		}
		if (ENIPBCKKFFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENIPBCKKFFB);
		}
		num += LFGLLIGKECP.CalculateSize(LODKJCBPMBO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			case 10u:
				if (HEFJJNCLMCC == null)
				{
					LKFDNAABKHC = new GDMJGFANEAM();
				}
				NJLELAOLJLP.ReadMessage(LKFDNAABKHC);
				break;
			case 18u:
				if (NOGOFIHBMNO == null)
				{
					ACDBIDFPPPC = new KLEEELOBOAA();
				}
				NJLELAOLJLP.ReadMessage(ACDBIDFPPPC);
				break;
			case 24u:
				ABHHMJGPKNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HHIHLEDDGOB = (GBOCGHBNNHK)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				PIGJIAOKACG = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				JEJCMIEDHAP = (EKOEKCAODMP)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				KIHDGBOJFAG = NJLELAOLJLP.ReadInt64();
				break;
			case 64u:
				ENIPBCKKFFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				LFGLLIGKECP.AddEntriesFrom(ref NJLELAOLJLP, LODKJCBPMBO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFPFAEPCABK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KFPFAEPCABK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HEFJJNCLMCC != null)
		{
			if (HEFJJNCLMCC == null)
			{
				LKFDNAABKHC = new GDMJGFANEAM();
			}
			LKFDNAABKHC.MergeFrom(FAGMGGJEEDO.LKFDNAABKHC);
		}
		if (FAGMGGJEEDO.NOGOFIHBMNO != null)
		{
			if (NOGOFIHBMNO == null)
			{
				ACDBIDFPPPC = new KLEEELOBOAA();
			}
			ACDBIDFPPPC.MergeFrom(FAGMGGJEEDO.ACDBIDFPPPC);
		}
		if (FAGMGGJEEDO.ABHHMJGPKNF != 0)
		{
			ABHHMJGPKNF = FAGMGGJEEDO.ABHHMJGPKNF;
		}
		if (FAGMGGJEEDO.HHIHLEDDGOB != GBOCGHBNNHK.Tcp)
		{
			HHIHLEDDGOB = FAGMGGJEEDO.HHIHLEDDGOB;
		}
		if (FAGMGGJEEDO.PIGJIAOKACG != 0L)
		{
			PIGJIAOKACG = FAGMGGJEEDO.PIGJIAOKACG;
		}
		if (FAGMGGJEEDO.JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			JEJCMIEDHAP = FAGMGGJEEDO.JEJCMIEDHAP;
		}
		if (FAGMGGJEEDO.KIHDGBOJFAG != 0L)
		{
			KIHDGBOJFAG = FAGMGGJEEDO.KIHDGBOJFAG;
		}
		if (FAGMGGJEEDO.ENIPBCKKFFB != 0)
		{
			ENIPBCKKFFB = FAGMGGJEEDO.ENIPBCKKFFB;
		}
		LFGLLIGKECP.Add(FAGMGGJEEDO.LFGLLIGKECP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFPFAEPCABK(KFPFAEPCABK FAGMGGJEEDO)
		: this()
	{
		HEFJJNCLMCC = ((FAGMGGJEEDO.HEFJJNCLMCC != null) ? FAGMGGJEEDO.HEFJJNCLMCC.Clone() : null);
		NOGOFIHBMNO = ((FAGMGGJEEDO.NOGOFIHBMNO != null) ? FAGMGGJEEDO.NOGOFIHBMNO.Clone() : null);
		GCIKLJEAOFI = FAGMGGJEEDO.GCIKLJEAOFI;
		JLLPHFCILEE = FAGMGGJEEDO.JLLPHFCILEE;
		AOADLONPNIL = FAGMGGJEEDO.AOADLONPNIL;
		MEOPLFMEKGE = FAGMGGJEEDO.MEOPLFMEKGE;
		AALPIFDHPAM = FAGMGGJEEDO.AALPIFDHPAM;
		EMDEAIBLKNC = FAGMGGJEEDO.EMDEAIBLKNC;
		LFGLLIGKECP = FAGMGGJEEDO.LFGLLIGKECP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HEFJJNCLMCC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LKFDNAABKHC);
		}
		if (NOGOFIHBMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ACDBIDFPPPC);
		}
		if (ABHHMJGPKNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ABHHMJGPKNF);
		}
		if (HHIHLEDDGOB != GBOCGHBNNHK.Tcp)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)HHIHLEDDGOB);
		}
		if (PIGJIAOKACG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(PIGJIAOKACG);
		}
		if (JEJCMIEDHAP != EKOEKCAODMP.None)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)JEJCMIEDHAP);
		}
		if (KIHDGBOJFAG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(KIHDGBOJFAG);
		}
		if (ENIPBCKKFFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ENIPBCKKFFB);
		}
		LFGLLIGKECP.WriteTo(ref PIDKCNDGKEF, LODKJCBPMBO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KFPFAEPCABK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LKFDNAABKHC, FAGMGGJEEDO.LKFDNAABKHC))
		{
			return false;
		}
		if (!object.Equals(ACDBIDFPPPC, FAGMGGJEEDO.ACDBIDFPPPC))
		{
			return false;
		}
		if (ABHHMJGPKNF != FAGMGGJEEDO.ABHHMJGPKNF)
		{
			return false;
		}
		if (HHIHLEDDGOB != FAGMGGJEEDO.HHIHLEDDGOB)
		{
			return false;
		}
		if (PIGJIAOKACG != FAGMGGJEEDO.PIGJIAOKACG)
		{
			return false;
		}
		if (JEJCMIEDHAP != FAGMGGJEEDO.JEJCMIEDHAP)
		{
			return false;
		}
		if (KIHDGBOJFAG != FAGMGGJEEDO.KIHDGBOJFAG)
		{
			return false;
		}
		if (ENIPBCKKFFB != FAGMGGJEEDO.ENIPBCKKFFB)
		{
			return false;
		}
		if (!LFGLLIGKECP.Equals(FAGMGGJEEDO.LFGLLIGKECP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
