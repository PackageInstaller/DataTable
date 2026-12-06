using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LDIPIIIMMBJ : IMessage<LDIPIIIMMBJ>, IMessage, IEquatable<LDIPIIIMMBJ>, IDeepCloneable<LDIPIIIMMBJ>, IBufferMessage
{
	public enum IFDEMKNHOHE
	{
		None = 0,
		CenterCoverData = 100,
		EdgeCoverData = 101,
		FourCrossData = 102
	}

	private static readonly MessageParser<LDIPIIIMMBJ> MMNJJHHIGGP = new MessageParser<LDIPIIIMMBJ>(() => new LDIPIIIMMBJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int LCDAFGEHLKI = 2;

	private string IIOKKIIHJAL = "";

	public const int DCPNIIOJOCH = 3;

	private int APNMEOPBCKI;

	public const int LBLJPBLODFA = 4;

	private int BPPJACNPFIE;

	public const int KHBPNIOJLHB = 100;

	public const int ONHJMFFFBCC = 101;

	public const int GKAOOKDJJGJ = 102;

	private object IFGEKNPHOLG;

	private IFDEMKNHOHE NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LDIPIIIMMBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NNINJKGIHNM.AJBGJDMNCDO.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public string HLPJBHOJCFI
	{
		get
		{
			return IIOKKIIHJAL;
		}
		set
		{
			IIOKKIIHJAL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JBAADMBMJJE
	{
		get
		{
			return BPPJACNPFIE;
		}
		set
		{
			BPPJACNPFIE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDDGBICOFFF BFLHGFHMBDA
	{
		get
		{
			if (NFMKFPDAPIK != IFDEMKNHOHE.CenterCoverData)
			{
				return null;
			}
			return (IDDGBICOFFF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? IFDEMKNHOHE.CenterCoverData : IFDEMKNHOHE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPLAEPGOBMC DHDMMHGINNK
	{
		get
		{
			if (NFMKFPDAPIK != IFDEMKNHOHE.EdgeCoverData)
			{
				return null;
			}
			return (JPLAEPGOBMC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? IFDEMKNHOHE.EdgeCoverData : IFDEMKNHOHE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMCCBHMBKNL ANGAPIGHKME
	{
		get
		{
			if (NFMKFPDAPIK != IFDEMKNHOHE.FourCrossData)
			{
				return null;
			}
			return (FMCCBHMBKNL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? IFDEMKNHOHE.FourCrossData : IFDEMKNHOHE.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFDEMKNHOHE BMNIEEOHEIA => NFMKFPDAPIK;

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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				HLPJBHOJCFI = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JBAADMBMJJE = NJLELAOLJLP.ReadInt32();
				break;
			case 802u:
			{
				IDDGBICOFFF iDDGBICOFFF = new IDDGBICOFFF();
				if (NFMKFPDAPIK == IFDEMKNHOHE.CenterCoverData)
				{
					iDDGBICOFFF.MergeFrom(BFLHGFHMBDA);
				}
				NJLELAOLJLP.ReadMessage(iDDGBICOFFF);
				BFLHGFHMBDA = iDDGBICOFFF;
				break;
			}
			case 810u:
			{
				JPLAEPGOBMC jPLAEPGOBMC = new JPLAEPGOBMC();
				if (NFMKFPDAPIK == IFDEMKNHOHE.EdgeCoverData)
				{
					jPLAEPGOBMC.MergeFrom(DHDMMHGINNK);
				}
				NJLELAOLJLP.ReadMessage(jPLAEPGOBMC);
				DHDMMHGINNK = jPLAEPGOBMC;
				break;
			}
			case 818u:
			{
				FMCCBHMBKNL fMCCBHMBKNL = new FMCCBHMBKNL();
				if (NFMKFPDAPIK == IFDEMKNHOHE.FourCrossData)
				{
					fMCCBHMBKNL.MergeFrom(ANGAPIGHKME);
				}
				NJLELAOLJLP.ReadMessage(fMCCBHMBKNL);
				ANGAPIGHKME = fMCCBHMBKNL;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LDIPIIIMMBJ FAGMGGJEEDO)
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
		if (HLPJBHOJCFI != FAGMGGJEEDO.HLPJBHOJCFI)
		{
			return false;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (JBAADMBMJJE != FAGMGGJEEDO.JBAADMBMJJE)
		{
			return false;
		}
		if (!object.Equals(BFLHGFHMBDA, FAGMGGJEEDO.BFLHGFHMBDA))
		{
			return false;
		}
		if (!object.Equals(DHDMMHGINNK, FAGMGGJEEDO.DHDMMHGINNK))
		{
			return false;
		}
		if (!object.Equals(ANGAPIGHKME, FAGMGGJEEDO.ANGAPIGHKME))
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
	public LDIPIIIMMBJ()
	{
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
		if (HLPJBHOJCFI.Length != 0)
		{
			num ^= HLPJBHOJCFI.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (JBAADMBMJJE != 0)
		{
			num ^= JBAADMBMJJE.GetHashCode();
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.CenterCoverData)
		{
			num ^= BFLHGFHMBDA.GetHashCode();
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.EdgeCoverData)
		{
			num ^= DHDMMHGINNK.GetHashCode();
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.FourCrossData)
		{
			num ^= ANGAPIGHKME.GetHashCode();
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
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = IFDEMKNHOHE.None;
		IFGEKNPHOLG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LDIPIIIMMBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.HLPJBHOJCFI.Length != 0)
		{
			HLPJBHOJCFI = FAGMGGJEEDO.HLPJBHOJCFI;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.JBAADMBMJJE != 0)
		{
			JBAADMBMJJE = FAGMGGJEEDO.JBAADMBMJJE;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case IFDEMKNHOHE.CenterCoverData:
			if (BFLHGFHMBDA == null)
			{
				BFLHGFHMBDA = new IDDGBICOFFF();
			}
			BFLHGFHMBDA.MergeFrom(FAGMGGJEEDO.BFLHGFHMBDA);
			break;
		case IFDEMKNHOHE.EdgeCoverData:
			if (DHDMMHGINNK == null)
			{
				DHDMMHGINNK = new JPLAEPGOBMC();
			}
			DHDMMHGINNK.MergeFrom(FAGMGGJEEDO.DHDMMHGINNK);
			break;
		case IFDEMKNHOHE.FourCrossData:
			if (ANGAPIGHKME == null)
			{
				ANGAPIGHKME = new FMCCBHMBKNL();
			}
			ANGAPIGHKME.MergeFrom(FAGMGGJEEDO.ANGAPIGHKME);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDIPIIIMMBJ(LDIPIIIMMBJ FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		IIOKKIIHJAL = FAGMGGJEEDO.IIOKKIIHJAL;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		BPPJACNPFIE = FAGMGGJEEDO.BPPJACNPFIE;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case IFDEMKNHOHE.CenterCoverData:
			BFLHGFHMBDA = FAGMGGJEEDO.BFLHGFHMBDA.Clone();
			break;
		case IFDEMKNHOHE.EdgeCoverData:
			DHDMMHGINNK = FAGMGGJEEDO.DHDMMHGINNK.Clone();
			break;
		case IFDEMKNHOHE.FourCrossData:
			ANGAPIGHKME = FAGMGGJEEDO.ANGAPIGHKME.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (HLPJBHOJCFI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLPJBHOJCFI);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MCGAGLHLLPG);
		}
		if (JBAADMBMJJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JBAADMBMJJE);
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.CenterCoverData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BFLHGFHMBDA);
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.EdgeCoverData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DHDMMHGINNK);
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.FourCrossData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ANGAPIGHKME);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDIPIIIMMBJ Clone()
	{
		return new LDIPIIIMMBJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDIPIIIMMBJ);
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
		if (HLPJBHOJCFI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HLPJBHOJCFI);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MCGAGLHLLPG);
		}
		if (JBAADMBMJJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JBAADMBMJJE);
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.CenterCoverData)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(BFLHGFHMBDA);
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.EdgeCoverData)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(DHDMMHGINNK);
		}
		if (NFMKFPDAPIK == IFDEMKNHOHE.FourCrossData)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(ANGAPIGHKME);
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
}
