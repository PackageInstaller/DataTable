using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HMICAEHAGIM : IMessage<HMICAEHAGIM>, IMessage, IEquatable<HMICAEHAGIM>, IDeepCloneable<HMICAEHAGIM>, IBufferMessage
{
	public enum OGENMILDHPA
	{
		None = 0,
		AddGuideInfo = 100,
		SetGuideInfoState = 101
	}

	private static readonly MessageParser<HMICAEHAGIM> MMNJJHHIGGP = new MessageParser<HMICAEHAGIM>(() => new HMICAEHAGIM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private uint OJBCMJOEKIJ;

	public const int BANKIPHALPF = 100;

	public const int ABCKDKEPIEK = 101;

	private object IFGEKNPHOLG;

	private OGENMILDHPA NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HMICAEHAGIM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(50);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			if (NFMKFPDAPIK != OGENMILDHPA.AddGuideInfo)
			{
				return null;
			}
			return (KLHANDODOPL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OGENMILDHPA.AddGuideInfo : OGENMILDHPA.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIJFODMKGOI LAGCHGMLFEJ
	{
		get
		{
			if (NFMKFPDAPIK != OGENMILDHPA.SetGuideInfoState)
			{
				return null;
			}
			return (HIJFODMKGOI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OGENMILDHPA.SetGuideInfoState : OGENMILDHPA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OGENMILDHPA BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMICAEHAGIM()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMICAEHAGIM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HMICAEHAGIM FAGMGGJEEDO)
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
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (NFMKFPDAPIK == OGENMILDHPA.AddGuideInfo)
		{
			num ^= IKABELJPKGE.GetHashCode();
		}
		if (NFMKFPDAPIK == OGENMILDHPA.SetGuideInfoState)
		{
			num ^= LAGCHGMLFEJ.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMICAEHAGIM Clone()
	{
		return new HMICAEHAGIM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (NFMKFPDAPIK == OGENMILDHPA.AddGuideInfo)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(IKABELJPKGE);
		}
		if (NFMKFPDAPIK == OGENMILDHPA.SetGuideInfoState)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(LAGCHGMLFEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = OGENMILDHPA.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMICAEHAGIM FAGMGGJEEDO)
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
		case OGENMILDHPA.AddGuideInfo:
			if (IKABELJPKGE == null)
			{
				IKABELJPKGE = new KLHANDODOPL();
			}
			IKABELJPKGE.MergeFrom(FAGMGGJEEDO.IKABELJPKGE);
			break;
		case OGENMILDHPA.SetGuideInfoState:
			if (LAGCHGMLFEJ == null)
			{
				LAGCHGMLFEJ = new HIJFODMKGOI();
			}
			LAGCHGMLFEJ.MergeFrom(FAGMGGJEEDO.LAGCHGMLFEJ);
			break;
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 802u:
			{
				KLHANDODOPL kLHANDODOPL = new KLHANDODOPL();
				if (NFMKFPDAPIK == OGENMILDHPA.AddGuideInfo)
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
				if (NFMKFPDAPIK == OGENMILDHPA.SetGuideInfoState)
				{
					hIJFODMKGOI.MergeFrom(LAGCHGMLFEJ);
				}
				NJLELAOLJLP.ReadMessage(hIJFODMKGOI);
				LAGCHGMLFEJ = hIJFODMKGOI;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPNEDNDNELJ);
		}
		if (NFMKFPDAPIK == OGENMILDHPA.AddGuideInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IKABELJPKGE);
		}
		if (NFMKFPDAPIK == OGENMILDHPA.SetGuideInfoState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LAGCHGMLFEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMICAEHAGIM(HMICAEHAGIM FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case OGENMILDHPA.AddGuideInfo:
			IKABELJPKGE = FAGMGGJEEDO.IKABELJPKGE.Clone();
			break;
		case OGENMILDHPA.SetGuideInfoState:
			LAGCHGMLFEJ = FAGMGGJEEDO.LAGCHGMLFEJ.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
