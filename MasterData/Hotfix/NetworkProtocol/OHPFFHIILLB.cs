using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OHPFFHIILLB : IMessage<OHPFFHIILLB>, IMessage, IEquatable<OHPFFHIILLB>, IDeepCloneable<OHPFFHIILLB>, IBufferMessage
{
	public enum BNFIIHEMLPE
	{
		None = 0,
		VerticalLift = 100,
		FragileCover = 101,
		VariableConveyer = 102
	}

	private static readonly MessageParser<OHPFFHIILLB> MMNJJHHIGGP = new MessageParser<OHPFFHIILLB>(() => new OHPFFHIILLB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int CFGHCIIPFNJ = 2;

	private uint LHDAJFJDNGB;

	public const int NMMIEFMANCF = 100;

	public const int BADIHAAOIAL = 101;

	public const int IMCMCKMOAAG = 102;

	private object IFGEKNPHOLG;

	private BNFIIHEMLPE NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OHPFFHIILLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FDGBMNHFJAL
	{
		get
		{
			return LHDAJFJDNGB;
		}
		set
		{
			LHDAJFJDNGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMFIOHLCPDK DAPDIDEPEGI
	{
		get
		{
			if (NFMKFPDAPIK != BNFIIHEMLPE.VerticalLift)
			{
				return null;
			}
			return (LMFIOHLCPDK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BNFIIHEMLPE.VerticalLift : BNFIIHEMLPE.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIMAODHOHGO BENMJEMGGGM
	{
		get
		{
			if (NFMKFPDAPIK != BNFIIHEMLPE.FragileCover)
			{
				return null;
			}
			return (AIMAODHOHGO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BNFIIHEMLPE.FragileCover : BNFIIHEMLPE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAIDIKHBKGE OAGPDHAKNNM
	{
		get
		{
			if (NFMKFPDAPIK != BNFIIHEMLPE.VariableConveyer)
			{
				return null;
			}
			return (FAIDIKHBKGE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BNFIIHEMLPE.VariableConveyer : BNFIIHEMLPE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNFIIHEMLPE BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHPFFHIILLB Clone()
	{
		return new OHPFFHIILLB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (FDGBMNHFJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FDGBMNHFJAL);
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.VerticalLift)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(DAPDIDEPEGI);
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.FragileCover)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(BENMJEMGGGM);
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.VariableConveyer)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(OAGPDHAKNNM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (FDGBMNHFJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGBMNHFJAL);
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.VerticalLift)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DAPDIDEPEGI);
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.FragileCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BENMJEMGGGM);
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.VariableConveyer)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OAGPDHAKNNM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (FDGBMNHFJAL != 0)
		{
			num ^= FDGBMNHFJAL.GetHashCode();
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.VerticalLift)
		{
			num ^= DAPDIDEPEGI.GetHashCode();
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.FragileCover)
		{
			num ^= BENMJEMGGGM.GetHashCode();
		}
		if (NFMKFPDAPIK == BNFIIHEMLPE.VariableConveyer)
		{
			num ^= OAGPDHAKNNM.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OHPFFHIILLB FAGMGGJEEDO)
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
		if (FDGBMNHFJAL != FAGMGGJEEDO.FDGBMNHFJAL)
		{
			return false;
		}
		if (!object.Equals(DAPDIDEPEGI, FAGMGGJEEDO.DAPDIDEPEGI))
		{
			return false;
		}
		if (!object.Equals(BENMJEMGGGM, FAGMGGJEEDO.BENMJEMGGGM))
		{
			return false;
		}
		if (!object.Equals(OAGPDHAKNNM, FAGMGGJEEDO.OAGPDHAKNNM))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = BNFIIHEMLPE.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHPFFHIILLB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHPFFHIILLB(OHPFFHIILLB FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		LHDAJFJDNGB = FAGMGGJEEDO.LHDAJFJDNGB;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case BNFIIHEMLPE.VerticalLift:
			DAPDIDEPEGI = FAGMGGJEEDO.DAPDIDEPEGI.Clone();
			break;
		case BNFIIHEMLPE.FragileCover:
			BENMJEMGGGM = FAGMGGJEEDO.BENMJEMGGGM.Clone();
			break;
		case BNFIIHEMLPE.VariableConveyer:
			OAGPDHAKNNM = FAGMGGJEEDO.OAGPDHAKNNM.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				FDGBMNHFJAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 802u:
			{
				LMFIOHLCPDK lMFIOHLCPDK = new LMFIOHLCPDK();
				if (NFMKFPDAPIK == BNFIIHEMLPE.VerticalLift)
				{
					lMFIOHLCPDK.MergeFrom(DAPDIDEPEGI);
				}
				NJLELAOLJLP.ReadMessage(lMFIOHLCPDK);
				DAPDIDEPEGI = lMFIOHLCPDK;
				break;
			}
			case 810u:
			{
				AIMAODHOHGO aIMAODHOHGO = new AIMAODHOHGO();
				if (NFMKFPDAPIK == BNFIIHEMLPE.FragileCover)
				{
					aIMAODHOHGO.MergeFrom(BENMJEMGGGM);
				}
				NJLELAOLJLP.ReadMessage(aIMAODHOHGO);
				BENMJEMGGGM = aIMAODHOHGO;
				break;
			}
			case 818u:
			{
				FAIDIKHBKGE fAIDIKHBKGE = new FAIDIKHBKGE();
				if (NFMKFPDAPIK == BNFIIHEMLPE.VariableConveyer)
				{
					fAIDIKHBKGE.MergeFrom(OAGPDHAKNNM);
				}
				NJLELAOLJLP.ReadMessage(fAIDIKHBKGE);
				OAGPDHAKNNM = fAIDIKHBKGE;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OHPFFHIILLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.FDGBMNHFJAL != 0)
		{
			FDGBMNHFJAL = FAGMGGJEEDO.FDGBMNHFJAL;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case BNFIIHEMLPE.VerticalLift:
			if (DAPDIDEPEGI == null)
			{
				DAPDIDEPEGI = new LMFIOHLCPDK();
			}
			DAPDIDEPEGI.MergeFrom(FAGMGGJEEDO.DAPDIDEPEGI);
			break;
		case BNFIIHEMLPE.FragileCover:
			if (BENMJEMGGGM == null)
			{
				BENMJEMGGGM = new AIMAODHOHGO();
			}
			BENMJEMGGGM.MergeFrom(FAGMGGJEEDO.BENMJEMGGGM);
			break;
		case BNFIIHEMLPE.VariableConveyer:
			if (OAGPDHAKNNM == null)
			{
				OAGPDHAKNNM = new FAIDIKHBKGE();
			}
			OAGPDHAKNNM.MergeFrom(FAGMGGJEEDO.OAGPDHAKNNM);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHPFFHIILLB()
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
