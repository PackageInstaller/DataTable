using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BOHCIPGCJKD : IMessage<BOHCIPGCJKD>, IMessage, IEquatable<BOHCIPGCJKD>, IDeepCloneable<BOHCIPGCJKD>, IBufferMessage
{
	private static readonly MessageParser<BOHCIPGCJKD> MMNJJHHIGGP = new MessageParser<BOHCIPGCJKD>(() => new BOHCIPGCJKD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFMOJEEKDNC = 2;

	private int MJODKFCBKAG;

	public const int JJBBIOJPBBK = 3;

	private int OPDHKOFNCHP;

	public const int NBKMHPJBLOF = 4;

	private ulong PLCOAIDPKGI;

	public const int EOAIFCKIHNJ = 5;

	private int INDPAPMNBIE;

	public const int GENMJGHJEEM = 6;

	private bool NOGPINEGIGC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BOHCIPGCJKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ODOFLNLEEJO
	{
		get
		{
			return MJODKFCBKAG;
		}
		set
		{
			MJODKFCBKAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CKANBPFNOLO
	{
		get
		{
			return OPDHKOFNCHP;
		}
		set
		{
			OPDHKOFNCHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GKEKLBEPFOE
	{
		get
		{
			return PLCOAIDPKGI;
		}
		set
		{
			PLCOAIDPKGI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FIILNHCNBKF
	{
		get
		{
			return INDPAPMNBIE;
		}
		set
		{
			INDPAPMNBIE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MAJCJPFOAEL
	{
		get
		{
			return NOGPINEGIGC;
		}
		set
		{
			NOGPINEGIGC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOHCIPGCJKD Clone()
	{
		return new BOHCIPGCJKD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ODOFLNLEEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ODOFLNLEEJO);
		}
		if (CKANBPFNOLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CKANBPFNOLO);
		}
		if (GKEKLBEPFOE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GKEKLBEPFOE);
		}
		if (FIILNHCNBKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FIILNHCNBKF);
		}
		if (MAJCJPFOAEL)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (ODOFLNLEEJO != 0)
		{
			num ^= ODOFLNLEEJO.GetHashCode();
		}
		if (CKANBPFNOLO != 0)
		{
			num ^= CKANBPFNOLO.GetHashCode();
		}
		if (GKEKLBEPFOE != 0L)
		{
			num ^= GKEKLBEPFOE.GetHashCode();
		}
		if (FIILNHCNBKF != 0)
		{
			num ^= FIILNHCNBKF.GetHashCode();
		}
		if (MAJCJPFOAEL)
		{
			num ^= MAJCJPFOAEL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOHCIPGCJKD()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOHCIPGCJKD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BOHCIPGCJKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ODOFLNLEEJO != FAGMGGJEEDO.ODOFLNLEEJO)
		{
			return false;
		}
		if (CKANBPFNOLO != FAGMGGJEEDO.CKANBPFNOLO)
		{
			return false;
		}
		if (GKEKLBEPFOE != FAGMGGJEEDO.GKEKLBEPFOE)
		{
			return false;
		}
		if (FIILNHCNBKF != FAGMGGJEEDO.FIILNHCNBKF)
		{
			return false;
		}
		if (MAJCJPFOAEL != FAGMGGJEEDO.MAJCJPFOAEL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ODOFLNLEEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ODOFLNLEEJO);
		}
		if (CKANBPFNOLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(CKANBPFNOLO);
		}
		if (GKEKLBEPFOE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(GKEKLBEPFOE);
		}
		if (FIILNHCNBKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(FIILNHCNBKF);
		}
		if (MAJCJPFOAEL)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(MAJCJPFOAEL);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BOHCIPGCJKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ODOFLNLEEJO != 0)
			{
				ODOFLNLEEJO = FAGMGGJEEDO.ODOFLNLEEJO;
			}
			if (FAGMGGJEEDO.CKANBPFNOLO != 0)
			{
				CKANBPFNOLO = FAGMGGJEEDO.CKANBPFNOLO;
			}
			if (FAGMGGJEEDO.GKEKLBEPFOE != 0L)
			{
				GKEKLBEPFOE = FAGMGGJEEDO.GKEKLBEPFOE;
			}
			if (FAGMGGJEEDO.FIILNHCNBKF != 0)
			{
				FIILNHCNBKF = FAGMGGJEEDO.FIILNHCNBKF;
			}
			if (FAGMGGJEEDO.MAJCJPFOAEL)
			{
				MAJCJPFOAEL = FAGMGGJEEDO.MAJCJPFOAEL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			case 16u:
				ODOFLNLEEJO = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				CKANBPFNOLO = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				GKEKLBEPFOE = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				FIILNHCNBKF = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MAJCJPFOAEL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOHCIPGCJKD(BOHCIPGCJKD FAGMGGJEEDO)
		: this()
	{
		MJODKFCBKAG = FAGMGGJEEDO.MJODKFCBKAG;
		OPDHKOFNCHP = FAGMGGJEEDO.OPDHKOFNCHP;
		PLCOAIDPKGI = FAGMGGJEEDO.PLCOAIDPKGI;
		INDPAPMNBIE = FAGMGGJEEDO.INDPAPMNBIE;
		NOGPINEGIGC = FAGMGGJEEDO.NOGPINEGIGC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
