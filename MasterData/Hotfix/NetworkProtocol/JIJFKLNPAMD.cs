using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JIJFKLNPAMD : IMessage<JIJFKLNPAMD>, IMessage, IEquatable<JIJFKLNPAMD>, IDeepCloneable<JIJFKLNPAMD>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IJBCEFFBMBI
	{
		public enum JDOGHIAONHI
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("Revive")]
			Revive,
			[OriginalName("RoomRefresh")]
			RoomRefresh
		}
	}

	private static readonly MessageParser<JIJFKLNPAMD> MMNJJHHIGGP = new MessageParser<JIJFKLNPAMD>(() => new JIJFKLNPAMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int FEODNFMCHIA = 3;

	private bool JOFONEHLCFH;

	public const int NOFOOCMELHL = 4;

	private GBDDENNDLIH GBGPLEHNEID;

	public const int HOACFIIJANL = 5;

	private IJBCEFFBMBI.JDOGHIAONHI IFDIDKAAOJG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JIJFKLNPAMD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(79);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AFKHCIODLJH
	{
		get
		{
			return JOFONEHLCFH;
		}
		set
		{
			JOFONEHLCFH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBDDENNDLIH NEPGIDBICHN
	{
		get
		{
			return GBGPLEHNEID;
		}
		set
		{
			GBGPLEHNEID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJBCEFFBMBI.JDOGHIAONHI MAAHNFPPCKM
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIJFKLNPAMD()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIJFKLNPAMD Clone()
	{
		return new JIJFKLNPAMD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 16u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AFKHCIODLJH = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (GBGPLEHNEID == null)
				{
					NEPGIDBICHN = new GBDDENNDLIH();
				}
				NJLELAOLJLP.ReadMessage(NEPGIDBICHN);
				break;
			case 40u:
				MAAHNFPPCKM = (IJBCEFFBMBI.JDOGHIAONHI)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (AFKHCIODLJH)
		{
			num ^= AFKHCIODLJH.GetHashCode();
		}
		if (GBGPLEHNEID != null)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		if (MAAHNFPPCKM != IJBCEFFBMBI.JDOGHIAONHI.Normal)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIJFKLNPAMD(JIJFKLNPAMD FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		JOFONEHLCFH = FAGMGGJEEDO.JOFONEHLCFH;
		GBGPLEHNEID = ((FAGMGGJEEDO.GBGPLEHNEID != null) ? FAGMGGJEEDO.GBGPLEHNEID.Clone() : null);
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12199u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JIJFKLNPAMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.AFKHCIODLJH)
		{
			AFKHCIODLJH = FAGMGGJEEDO.AFKHCIODLJH;
		}
		if (FAGMGGJEEDO.GBGPLEHNEID != null)
		{
			if (GBGPLEHNEID == null)
			{
				NEPGIDBICHN = new GBDDENNDLIH();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
		}
		if (FAGMGGJEEDO.MAAHNFPPCKM != IJBCEFFBMBI.JDOGHIAONHI.Normal)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIJFKLNPAMD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (AFKHCIODLJH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(AFKHCIODLJH);
		}
		if (GBGPLEHNEID != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		if (MAAHNFPPCKM != IJBCEFFBMBI.JDOGHIAONHI.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JIJFKLNPAMD FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (AFKHCIODLJH != FAGMGGJEEDO.AFKHCIODLJH)
		{
			return false;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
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
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (AFKHCIODLJH)
		{
			num += 2;
		}
		if (GBGPLEHNEID != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		if (MAAHNFPPCKM != IJBCEFFBMBI.JDOGHIAONHI.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
