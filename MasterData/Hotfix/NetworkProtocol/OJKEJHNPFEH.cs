using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJKEJHNPFEH : IMessage<OJKEJHNPFEH>, IMessage, IEquatable<OJKEJHNPFEH>, IDeepCloneable<OJKEJHNPFEH>, IBufferMessage
{
	private static readonly MessageParser<OJKEJHNPFEH> MMNJJHHIGGP = new MessageParser<OJKEJHNPFEH>(() => new OJKEJHNPFEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EEEFLCPMGCN = 1;

	private long FELEMODOOID;

	public const int PDCMFOGFFMG = 2;

	private long FCJGJEGHJEF;

	public const int PAIMCPPOHAI = 3;

	private ulong BCMPLBCHPBF;

	public const int KDFOIHFAAOO = 4;

	private uint NPLLNEFOLKK;

	public const int DOAPDJOJOFC = 5;

	private uint EODLEAEDNIM;

	public const int GLGCLADBGBO = 7;

	private bool LIPGOPCLONI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OJKEJHNPFEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(37);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HIBMFKMOFGD
	{
		get
		{
			return FELEMODOOID;
		}
		set
		{
			FELEMODOOID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KBHCBAHHAOO
	{
		get
		{
			return FCJGJEGHJEF;
		}
		set
		{
			FCJGJEGHJEF = value;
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
	public uint IFAGJBMDIEC
	{
		get
		{
			return NPLLNEFOLKK;
		}
		set
		{
			NPLLNEFOLKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKMLHPECNHI
	{
		get
		{
			return EODLEAEDNIM;
		}
		set
		{
			EODLEAEDNIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FHPOAECCNLK
	{
		get
		{
			return LIPGOPCLONI;
		}
		set
		{
			LIPGOPCLONI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJKEJHNPFEH()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HIBMFKMOFGD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(HIBMFKMOFGD);
		}
		if (KBHCBAHHAOO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (IFAGJBMDIEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
		}
		if (LKMLHPECNHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LKMLHPECNHI);
		}
		if (FHPOAECCNLK)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(FHPOAECCNLK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJKEJHNPFEH);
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
				HIBMFKMOFGD = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				KBHCBAHHAOO = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LKMLHPECNHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FHPOAECCNLK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJKEJHNPFEH Clone()
	{
		return new OJKEJHNPFEH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OJKEJHNPFEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HIBMFKMOFGD != FAGMGGJEEDO.HIBMFKMOFGD)
		{
			return false;
		}
		if (KBHCBAHHAOO != FAGMGGJEEDO.KBHCBAHHAOO)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
		{
			return false;
		}
		if (LKMLHPECNHI != FAGMGGJEEDO.LKMLHPECNHI)
		{
			return false;
		}
		if (FHPOAECCNLK != FAGMGGJEEDO.FHPOAECCNLK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJKEJHNPFEH(OJKEJHNPFEH FAGMGGJEEDO)
		: this()
	{
		FELEMODOOID = FAGMGGJEEDO.FELEMODOOID;
		FCJGJEGHJEF = FAGMGGJEEDO.FCJGJEGHJEF;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		NPLLNEFOLKK = FAGMGGJEEDO.NPLLNEFOLKK;
		EODLEAEDNIM = FAGMGGJEEDO.EODLEAEDNIM;
		LIPGOPCLONI = FAGMGGJEEDO.LIPGOPCLONI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OJKEJHNPFEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HIBMFKMOFGD != 0L)
			{
				HIBMFKMOFGD = FAGMGGJEEDO.HIBMFKMOFGD;
			}
			if (FAGMGGJEEDO.KBHCBAHHAOO != 0L)
			{
				KBHCBAHHAOO = FAGMGGJEEDO.KBHCBAHHAOO;
			}
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.IFAGJBMDIEC != 0)
			{
				IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
			}
			if (FAGMGGJEEDO.LKMLHPECNHI != 0)
			{
				LKMLHPECNHI = FAGMGGJEEDO.LKMLHPECNHI;
			}
			if (FAGMGGJEEDO.FHPOAECCNLK)
			{
				FHPOAECCNLK = FAGMGGJEEDO.FHPOAECCNLK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HIBMFKMOFGD != 0L)
		{
			num ^= HIBMFKMOFGD.GetHashCode();
		}
		if (KBHCBAHHAOO != 0L)
		{
			num ^= KBHCBAHHAOO.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (IFAGJBMDIEC != 0)
		{
			num ^= IFAGJBMDIEC.GetHashCode();
		}
		if (LKMLHPECNHI != 0)
		{
			num ^= LKMLHPECNHI.GetHashCode();
		}
		if (FHPOAECCNLK)
		{
			num ^= FHPOAECCNLK.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HIBMFKMOFGD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HIBMFKMOFGD);
		}
		if (KBHCBAHHAOO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (IFAGJBMDIEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
		}
		if (LKMLHPECNHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKMLHPECNHI);
		}
		if (FHPOAECCNLK)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
