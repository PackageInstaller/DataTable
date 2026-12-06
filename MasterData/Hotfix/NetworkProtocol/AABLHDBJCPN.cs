using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AABLHDBJCPN : IMessage<AABLHDBJCPN>, IMessage, IEquatable<AABLHDBJCPN>, IDeepCloneable<AABLHDBJCPN>, IBufferMessage
{
	private static readonly MessageParser<AABLHDBJCPN> MMNJJHHIGGP = new MessageParser<AABLHDBJCPN>(() => new AABLHDBJCPN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFMOJEEKDNC = 2;

	private int MJODKFCBKAG;

	public const int JJBBIOJPBBK = 3;

	private int OPDHKOFNCHP;

	public const int NBKMHPJBLOF = 4;

	private ulong PLCOAIDPKGI;

	public const int PGFAOLNHKJL = 5;

	private int OMDLGFGPKAF;

	public const int GENMJGHJEEM = 6;

	private bool NOGPINEGIGC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AABLHDBJCPN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int LCIMGPJCHCH
	{
		get
		{
			return OMDLGFGPKAF;
		}
		set
		{
			OMDLGFGPKAF = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AABLHDBJCPN FAGMGGJEEDO)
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
		if (LCIMGPJCHCH != FAGMGGJEEDO.LCIMGPJCHCH)
		{
			return false;
		}
		if (MAJCJPFOAEL != FAGMGGJEEDO.MAJCJPFOAEL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				LCIMGPJCHCH = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MAJCJPFOAEL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AABLHDBJCPN FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.LCIMGPJCHCH != 0)
			{
				LCIMGPJCHCH = FAGMGGJEEDO.LCIMGPJCHCH;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AABLHDBJCPN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AABLHDBJCPN Clone()
	{
		return new AABLHDBJCPN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (LCIMGPJCHCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LCIMGPJCHCH);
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
		if (LCIMGPJCHCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(LCIMGPJCHCH);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AABLHDBJCPN()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (LCIMGPJCHCH != 0)
		{
			num ^= LCIMGPJCHCH.GetHashCode();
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
	public AABLHDBJCPN(AABLHDBJCPN FAGMGGJEEDO)
		: this()
	{
		MJODKFCBKAG = FAGMGGJEEDO.MJODKFCBKAG;
		OPDHKOFNCHP = FAGMGGJEEDO.OPDHKOFNCHP;
		PLCOAIDPKGI = FAGMGGJEEDO.PLCOAIDPKGI;
		OMDLGFGPKAF = FAGMGGJEEDO.OMDLGFGPKAF;
		NOGPINEGIGC = FAGMGGJEEDO.NOGPINEGIGC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
