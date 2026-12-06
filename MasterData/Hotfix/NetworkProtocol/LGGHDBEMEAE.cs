using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LGGHDBEMEAE : IMessage<LGGHDBEMEAE>, IMessage, IEquatable<LGGHDBEMEAE>, IDeepCloneable<LGGHDBEMEAE>, IBufferMessage
{
	public enum AHGIANJLKLN
	{
		None = 0,
		AddGuideInfo = 100,
		SetGuideInfoState = 101,
		SetGuideInfoCount = 102
	}

	private static readonly MessageParser<LGGHDBEMEAE> MMNJJHHIGGP = new MessageParser<LGGHDBEMEAE>(() => new LGGHDBEMEAE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private uint OJBCMJOEKIJ;

	public const int BANKIPHALPF = 100;

	public const int ABCKDKEPIEK = 101;

	public const int MPAGGLEBHAF = 102;

	private object IFGEKNPHOLG;

	private AHGIANJLKLN NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LGGHDBEMEAE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(49);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GPNEDNDNELJ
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLHANDODOPL IKABELJPKGE
	{
		get
		{
			if (NFMKFPDAPIK != AHGIANJLKLN.AddGuideInfo)
			{
				return null;
			}
			return (KLHANDODOPL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? AHGIANJLKLN.AddGuideInfo : AHGIANJLKLN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIJFODMKGOI LAGCHGMLFEJ
	{
		get
		{
			if (NFMKFPDAPIK != AHGIANJLKLN.SetGuideInfoState)
			{
				return null;
			}
			return (HIJFODMKGOI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? AHGIANJLKLN.SetGuideInfoState : AHGIANJLKLN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PLHHCFMCNMG NKGINDIJOED
	{
		get
		{
			if (NFMKFPDAPIK != AHGIANJLKLN.SetGuideInfoCount)
			{
				return null;
			}
			return (PLHHCFMCNMG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? AHGIANJLKLN.SetGuideInfoCount : AHGIANJLKLN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHGIANJLKLN BMNIEEOHEIA => NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GPNEDNDNELJ);
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.AddGuideInfo)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(IKABELJPKGE);
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoState)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(LAGCHGMLFEJ);
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoCount)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(NKGINDIJOED);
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
		return Equals(FAGMGGJEEDO as LGGHDBEMEAE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPNEDNDNELJ);
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.AddGuideInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IKABELJPKGE);
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LAGCHGMLFEJ);
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoCount)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NKGINDIJOED);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.AddGuideInfo)
		{
			num ^= IKABELJPKGE.GetHashCode();
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoState)
		{
			num ^= LAGCHGMLFEJ.GetHashCode();
		}
		if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoCount)
		{
			num ^= NKGINDIJOED.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGGHDBEMEAE(LGGHDBEMEAE FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case AHGIANJLKLN.AddGuideInfo:
			IKABELJPKGE = FAGMGGJEEDO.IKABELJPKGE.Clone();
			break;
		case AHGIANJLKLN.SetGuideInfoState:
			LAGCHGMLFEJ = FAGMGGJEEDO.LAGCHGMLFEJ.Clone();
			break;
		case AHGIANJLKLN.SetGuideInfoCount:
			NKGINDIJOED = FAGMGGJEEDO.NKGINDIJOED.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 802u:
			{
				KLHANDODOPL kLHANDODOPL = new KLHANDODOPL();
				if (NFMKFPDAPIK == AHGIANJLKLN.AddGuideInfo)
				{
					kLHANDODOPL.MergeFrom(IKABELJPKGE);
				}
				NJLELAOLJLP.ReadMessage(kLHANDODOPL);
				IKABELJPKGE = kLHANDODOPL;
				break;
			}
			case 810u:
			{
				HIJFODMKGOI hIJFODMKGOI = new HIJFODMKGOI();
				if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoState)
				{
					hIJFODMKGOI.MergeFrom(LAGCHGMLFEJ);
				}
				NJLELAOLJLP.ReadMessage(hIJFODMKGOI);
				LAGCHGMLFEJ = hIJFODMKGOI;
				break;
			}
			case 818u:
			{
				PLHHCFMCNMG pLHHCFMCNMG = new PLHHCFMCNMG();
				if (NFMKFPDAPIK == AHGIANJLKLN.SetGuideInfoCount)
				{
					pLHHCFMCNMG.MergeFrom(NKGINDIJOED);
				}
				NJLELAOLJLP.ReadMessage(pLHHCFMCNMG);
				NKGINDIJOED = pLHHCFMCNMG;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LGGHDBEMEAE FAGMGGJEEDO)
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
		if (!object.Equals(IKABELJPKGE, FAGMGGJEEDO.IKABELJPKGE))
		{
			return false;
		}
		if (!object.Equals(LAGCHGMLFEJ, FAGMGGJEEDO.LAGCHGMLFEJ))
		{
			return false;
		}
		if (!object.Equals(NKGINDIJOED, FAGMGGJEEDO.NKGINDIJOED))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = AHGIANJLKLN.None;
		IFGEKNPHOLG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGGHDBEMEAE Clone()
	{
		return new LGGHDBEMEAE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LGGHDBEMEAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case AHGIANJLKLN.AddGuideInfo:
			if (IKABELJPKGE == null)
			{
				IKABELJPKGE = new KLHANDODOPL();
			}
			IKABELJPKGE.MergeFrom(FAGMGGJEEDO.IKABELJPKGE);
			break;
		case AHGIANJLKLN.SetGuideInfoState:
			if (LAGCHGMLFEJ == null)
			{
				LAGCHGMLFEJ = new HIJFODMKGOI();
			}
			LAGCHGMLFEJ.MergeFrom(FAGMGGJEEDO.LAGCHGMLFEJ);
			break;
		case AHGIANJLKLN.SetGuideInfoCount:
			if (NKGINDIJOED == null)
			{
				NKGINDIJOED = new PLHHCFMCNMG();
			}
			NKGINDIJOED.MergeFrom(FAGMGGJEEDO.NKGINDIJOED);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGGHDBEMEAE()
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
