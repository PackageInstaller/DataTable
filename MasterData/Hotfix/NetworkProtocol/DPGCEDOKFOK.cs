using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DPGCEDOKFOK : IMessage<DPGCEDOKFOK>, IMessage, IEquatable<DPGCEDOKFOK>, IDeepCloneable<DPGCEDOKFOK>, IBufferMessage
{
	private static readonly MessageParser<DPGCEDOKFOK> MMNJJHHIGGP = new MessageParser<DPGCEDOKFOK>(() => new DPGCEDOKFOK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FIDMBNOIMHC = 1;

	private long IINDFOOCILK;

	public const int CBAJKBNLJGH = 2;

	private long GOAJGHEMLFI;

	public const int OHDLDDKACKN = 3;

	private ILCAFMFFHAN OHEKKFEFIIN;

	public const int KIHOMEJMIHI = 4;

	private bool PCEHOGGKNGB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DPGCEDOKFOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LMFLKLGDPKG
	{
		get
		{
			return IINDFOOCILK;
		}
		set
		{
			IINDFOOCILK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILCAFMFFHAN KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PLKAJAAHIKJ
	{
		get
		{
			return PCEHOGGKNGB;
		}
		set
		{
			PCEHOGGKNGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPGCEDOKFOK()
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
		return Equals(FAGMGGJEEDO as DPGCEDOKFOK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DPGCEDOKFOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMFLKLGDPKG != FAGMGGJEEDO.LMFLKLGDPKG)
		{
			return false;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (!object.Equals(KMJFHKHIHJC, FAGMGGJEEDO.KMJFHKHIHJC))
		{
			return false;
		}
		if (PLKAJAAHIKJ != FAGMGGJEEDO.PLKAJAAHIKJ)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DPGCEDOKFOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMFLKLGDPKG != 0L)
		{
			LMFLKLGDPKG = FAGMGGJEEDO.LMFLKLGDPKG;
		}
		if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
		{
			GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
		}
		if (FAGMGGJEEDO.OHEKKFEFIIN != null)
		{
			if (OHEKKFEFIIN == null)
			{
				KMJFHKHIHJC = new ILCAFMFFHAN();
			}
			KMJFHKHIHJC.MergeFrom(FAGMGGJEEDO.KMJFHKHIHJC);
		}
		if (FAGMGGJEEDO.PLKAJAAHIKJ)
		{
			PLKAJAAHIKJ = FAGMGGJEEDO.PLKAJAAHIKJ;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				LMFLKLGDPKG = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				if (OHEKKFEFIIN == null)
				{
					KMJFHKHIHJC = new ILCAFMFFHAN();
				}
				NJLELAOLJLP.ReadMessage(KMJFHKHIHJC);
				break;
			case 32u:
				PLKAJAAHIKJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMFLKLGDPKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(LMFLKLGDPKG);
		}
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (OHEKKFEFIIN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KMJFHKHIHJC);
		}
		if (PLKAJAAHIKJ)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(PLKAJAAHIKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMFLKLGDPKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LMFLKLGDPKG);
		}
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (OHEKKFEFIIN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMJFHKHIHJC);
		}
		if (PLKAJAAHIKJ)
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
		if (LMFLKLGDPKG != 0L)
		{
			num ^= LMFLKLGDPKG.GetHashCode();
		}
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (OHEKKFEFIIN != null)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (PLKAJAAHIKJ)
		{
			num ^= PLKAJAAHIKJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPGCEDOKFOK Clone()
	{
		return new DPGCEDOKFOK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPGCEDOKFOK(DPGCEDOKFOK FAGMGGJEEDO)
		: this()
	{
		IINDFOOCILK = FAGMGGJEEDO.IINDFOOCILK;
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		OHEKKFEFIIN = ((FAGMGGJEEDO.OHEKKFEFIIN != null) ? FAGMGGJEEDO.OHEKKFEFIIN.Clone() : null);
		PCEHOGGKNGB = FAGMGGJEEDO.PCEHOGGKNGB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
