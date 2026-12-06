using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DOINJOFPEKI : IMessage<DOINJOFPEKI>, IMessage, IEquatable<DOINJOFPEKI>, IDeepCloneable<DOINJOFPEKI>, IBufferMessage
{
	private static readonly MessageParser<DOINJOFPEKI> MMNJJHHIGGP = new MessageParser<DOINJOFPEKI>(() => new DOINJOFPEKI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int HKDGDFGDDNP = 2;

	private KLEEELOBOAA NOGOFIHBMNO;

	public const int HKMJLLCBCMF = 3;

	private uint GCIKLJEAOFI;

	public const int PCKIHCJAGHO = 4;

	private GBOCGHBNNHK JLLPHFCILEE;

	public const int PGOHLPABFGK = 5;

	private long AOADLONPNIL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DOINJOFPEKI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	[DebuggerNonUserCode]
	[Obsolete]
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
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
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOINJOFPEKI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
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
	public void MergeFrom(DOINJOFPEKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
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
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DOINJOFPEKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOINJOFPEKI Clone()
	{
		return new DOINJOFPEKI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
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
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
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
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOINJOFPEKI(DOINJOFPEKI FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		NOGOFIHBMNO = ((FAGMGGJEEDO.NOGOFIHBMNO != null) ? FAGMGGJEEDO.NOGOFIHBMNO.Clone() : null);
		GCIKLJEAOFI = FAGMGGJEEDO.GCIKLJEAOFI;
		JLLPHFCILEE = FAGMGGJEEDO.JLLPHFCILEE;
		AOADLONPNIL = FAGMGGJEEDO.AOADLONPNIL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOINJOFPEKI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
