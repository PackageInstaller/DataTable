using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DMJJIABFEMB : IMessage<DMJJIABFEMB>, IMessage, IEquatable<DMJJIABFEMB>, IDeepCloneable<DMJJIABFEMB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DMJJIABFEMB> MMNJJHHIGGP = new MessageParser<DMJJIABFEMB>(() => new DMJJIABFEMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ODJPJOIBBBB = 1;

	private PLAHKNKKOLD PCIAHIGBHBG;

	public const int LHJBCCHLLHB = 2;

	private BJADCFOKLJF OABFILPBLDD;

	public const int PEPPNLIHKBL = 3;

	private long CPGBPIGJFOE;

	public const int PAIMCPPOHAI = 4;

	private ulong BCMPLBCHPBF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DMJJIABFEMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLAHKNKKOLD LKENPCMGGMN
	{
		get
		{
			return PCIAHIGBHBG;
		}
		set
		{
			PCIAHIGBHBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJADCFOKLJF BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long NOBCGCNBKJE
	{
		get
		{
			return CPGBPIGJFOE;
		}
		set
		{
			CPGBPIGJFOE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMJJIABFEMB Clone()
	{
		return new DMJJIABFEMB(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12315u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DMJJIABFEMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PCIAHIGBHBG != null)
		{
			if (PCIAHIGBHBG == null)
			{
				LKENPCMGGMN = new PLAHKNKKOLD();
			}
			LKENPCMGGMN.MergeFrom(FAGMGGJEEDO.LKENPCMGGMN);
		}
		if (FAGMGGJEEDO.BFNMHCFDELN != BJADCFOKLJF.None)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.NOBCGCNBKJE != 0L)
		{
			NOBCGCNBKJE = FAGMGGJEEDO.NOBCGCNBKJE;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMJJIABFEMB(DMJJIABFEMB FAGMGGJEEDO)
		: this()
	{
		PCIAHIGBHBG = ((FAGMGGJEEDO.PCIAHIGBHBG != null) ? FAGMGGJEEDO.PCIAHIGBHBG.Clone() : null);
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		CPGBPIGJFOE = FAGMGGJEEDO.CPGBPIGJFOE;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PCIAHIGBHBG != null)
		{
			num ^= LKENPCMGGMN.GetHashCode();
		}
		if (BFNMHCFDELN != BJADCFOKLJF.None)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (NOBCGCNBKJE != 0L)
		{
			num ^= NOBCGCNBKJE.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMJJIABFEMB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PCIAHIGBHBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKENPCMGGMN);
		}
		if (BFNMHCFDELN != BJADCFOKLJF.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (NOBCGCNBKJE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NOBCGCNBKJE);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMJJIABFEMB()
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
	public bool Equals(DMJJIABFEMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LKENPCMGGMN, FAGMGGJEEDO.LKENPCMGGMN))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (NOBCGCNBKJE != FAGMGGJEEDO.NOBCGCNBKJE)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (PCIAHIGBHBG == null)
				{
					LKENPCMGGMN = new PLAHKNKKOLD();
				}
				NJLELAOLJLP.ReadMessage(LKENPCMGGMN);
				break;
			case 16u:
				BFNMHCFDELN = (BJADCFOKLJF)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				NOBCGCNBKJE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PCIAHIGBHBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LKENPCMGGMN);
		}
		if (BFNMHCFDELN != BJADCFOKLJF.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (NOBCGCNBKJE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(NOBCGCNBKJE);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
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
}
