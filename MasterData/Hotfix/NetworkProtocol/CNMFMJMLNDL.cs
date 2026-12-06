using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CNMFMJMLNDL : IMessage<CNMFMJMLNDL>, IMessage, IEquatable<CNMFMJMLNDL>, IDeepCloneable<CNMFMJMLNDL>, IBufferMessage
{
	private static readonly MessageParser<CNMFMJMLNDL> MMNJJHHIGGP = new MessageParser<CNMFMJMLNDL>(() => new CNMFMJMLNDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OEMNBEAJAHI = 1;

	private uint JIBDBINBDPO;

	public const int PMIFLPNHNAL = 2;

	private uint JHAGPLAPHHM;

	public const int GMIJBHMMJPH = 3;

	private uint JCBGFDPAJJD;

	public const int OIOIAIJKDPD = 4;

	private uint PBIAOLFIJOP;

	public const int DMBLANODMLL = 5;

	private uint AKOBLLEIPPI;

	public const int PMFPFGBGCBM = 6;

	private uint LEIINCODELB;

	public const int OLAPMHLNEPM = 7;

	private uint OJNNGBGBPGH;

	public const int EOEDNLPKEPN = 8;

	private uint GDIMJDDPNKK;

	public const int OGMOJNNENIC = 9;

	private uint FFBJOPNKOIH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CNMFMJMLNDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BCHKCJMBCJF
	{
		get
		{
			return JIBDBINBDPO;
		}
		set
		{
			JIBDBINBDPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KIMCHJMHHJP
	{
		get
		{
			return JHAGPLAPHHM;
		}
		set
		{
			JHAGPLAPHHM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CKBCDPFIMLH
	{
		get
		{
			return LEIINCODELB;
		}
		set
		{
			LEIINCODELB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CGLLOKAHGMG
	{
		get
		{
			return OJNNGBGBPGH;
		}
		set
		{
			OJNNGBGBPGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFLGAMGFFAL
	{
		get
		{
			return FFBJOPNKOIH;
		}
		set
		{
			FFBJOPNKOIH = value;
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
	public CNMFMJMLNDL()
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
	public int CalculateSize()
	{
		int num = 0;
		if (BCHKCJMBCJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCHKCJMBCJF);
		}
		if (KIMCHJMHHJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIMCHJMHHJP);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		if (CKBCDPFIMLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKBCDPFIMLH);
		}
		if (CGLLOKAHGMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGLLOKAHGMG);
		}
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (MFLGAMGFFAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLGAMGFFAL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				BCHKCJMBCJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KIMCHJMHHJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CKBCDPFIMLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CGLLOKAHGMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MFLGAMGFFAL = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BCHKCJMBCJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BCHKCJMBCJF);
		}
		if (KIMCHJMHHJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KIMCHJMHHJP);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		if (CKBCDPFIMLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CKBCDPFIMLH);
		}
		if (CGLLOKAHGMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CGLLOKAHGMG);
		}
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (MFLGAMGFFAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MFLGAMGFFAL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNMFMJMLNDL(CNMFMJMLNDL FAGMGGJEEDO)
		: this()
	{
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO;
		JHAGPLAPHHM = FAGMGGJEEDO.JHAGPLAPHHM;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		LEIINCODELB = FAGMGGJEEDO.LEIINCODELB;
		OJNNGBGBPGH = FAGMGGJEEDO.OJNNGBGBPGH;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		FFBJOPNKOIH = FAGMGGJEEDO.FFBJOPNKOIH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNMFMJMLNDL Clone()
	{
		return new CNMFMJMLNDL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNMFMJMLNDL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCHKCJMBCJF != 0)
		{
			num ^= BCHKCJMBCJF.GetHashCode();
		}
		if (KIMCHJMHHJP != 0)
		{
			num ^= KIMCHJMHHJP.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (CKBCDPFIMLH != 0)
		{
			num ^= CKBCDPFIMLH.GetHashCode();
		}
		if (CGLLOKAHGMG != 0)
		{
			num ^= CGLLOKAHGMG.GetHashCode();
		}
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (MFLGAMGFFAL != 0)
		{
			num ^= MFLGAMGFFAL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CNMFMJMLNDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCHKCJMBCJF != FAGMGGJEEDO.BCHKCJMBCJF)
		{
			return false;
		}
		if (KIMCHJMHHJP != FAGMGGJEEDO.KIMCHJMHHJP)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		if (CKBCDPFIMLH != FAGMGGJEEDO.CKBCDPFIMLH)
		{
			return false;
		}
		if (CGLLOKAHGMG != FAGMGGJEEDO.CGLLOKAHGMG)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (MFLGAMGFFAL != FAGMGGJEEDO.MFLGAMGFFAL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CNMFMJMLNDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BCHKCJMBCJF != 0)
			{
				BCHKCJMBCJF = FAGMGGJEEDO.BCHKCJMBCJF;
			}
			if (FAGMGGJEEDO.KIMCHJMHHJP != 0)
			{
				KIMCHJMHHJP = FAGMGGJEEDO.KIMCHJMHHJP;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.MBDABOECGJH != 0)
			{
				MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
			}
			if (FAGMGGJEEDO.CKBCDPFIMLH != 0)
			{
				CKBCDPFIMLH = FAGMGGJEEDO.CKBCDPFIMLH;
			}
			if (FAGMGGJEEDO.CGLLOKAHGMG != 0)
			{
				CGLLOKAHGMG = FAGMGGJEEDO.CGLLOKAHGMG;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.MFLGAMGFFAL != 0)
			{
				MFLGAMGFFAL = FAGMGGJEEDO.MFLGAMGFFAL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
