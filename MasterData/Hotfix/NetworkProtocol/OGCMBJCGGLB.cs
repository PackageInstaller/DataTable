using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OGCMBJCGGLB : IMessage<OGCMBJCGGLB>, IMessage, IEquatable<OGCMBJCGGLB>, IDeepCloneable<OGCMBJCGGLB>, IBufferMessage
{
	private static readonly MessageParser<OGCMBJCGGLB> MMNJJHHIGGP = new MessageParser<OGCMBJCGGLB>(() => new OGCMBJCGGLB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANMHDHEOICH = 1;

	private uint LACDDELCCFI;

	public const int EOEDNLPKEPN = 2;

	private GFDICPBGGAM GDIMJDDPNKK;

	public const int HPNJOLFHJAM = 3;

	private uint COEEJINACAM;

	public const int LDPCLKPCFNJ = 4;

	private uint DEHOMECAGFL;

	public const int LDJOJJAMECP = 5;

	private uint PEMLGJIPIHP;

	public const int KNLMFONLAEP = 6;

	private uint HFDLPGPECIH;

	public const int CPBFNAIJHFF = 7;

	private FHHHEOJKJGE MBFEDCAHKAK;

	public const int IBAPCDIFCKA = 8;

	private uint IBMCJAINBEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OGCMBJCGGLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(75);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFDICPBGGAM OBCNKHDDCMM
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JEHCLFHJGLC
	{
		get
		{
			return COEEJINACAM;
		}
		set
		{
			COEEJINACAM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BBPNELMJDOM
	{
		get
		{
			return DEHOMECAGFL;
		}
		set
		{
			DEHOMECAGFL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJPGLDKDNPE
	{
		get
		{
			return PEMLGJIPIHP;
		}
		set
		{
			PEMLGJIPIHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JFMIHFOAEAF
	{
		get
		{
			return HFDLPGPECIH;
		}
		set
		{
			HFDLPGPECIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHHHEOJKJGE JBIJADAMFBJ
	{
		get
		{
			return MBFEDCAHKAK;
		}
		set
		{
			MBFEDCAHKAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MKMIAFLKDKP
	{
		get
		{
			return IBMCJAINBEL;
		}
		set
		{
			IBMCJAINBEL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (OBCNKHDDCMM != GFDICPBGGAM.DispatchLogOptNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OBCNKHDDCMM);
		}
		if (JEHCLFHJGLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEHCLFHJGLC);
		}
		if (BBPNELMJDOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBPNELMJDOM);
		}
		if (MJPGLDKDNPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJPGLDKDNPE);
		}
		if (JFMIHFOAEAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFMIHFOAEAF);
		}
		if (JBIJADAMFBJ != FHHHEOJKJGE.DispatchMissionNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JBIJADAMFBJ);
		}
		if (MKMIAFLKDKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKMIAFLKDKP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGCMBJCGGLB Clone()
	{
		return new OGCMBJCGGLB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGCMBJCGGLB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OGCMBJCGGLB(OGCMBJCGGLB FAGMGGJEEDO)
		: this()
	{
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		COEEJINACAM = FAGMGGJEEDO.COEEJINACAM;
		DEHOMECAGFL = FAGMGGJEEDO.DEHOMECAGFL;
		PEMLGJIPIHP = FAGMGGJEEDO.PEMLGJIPIHP;
		HFDLPGPECIH = FAGMGGJEEDO.HFDLPGPECIH;
		MBFEDCAHKAK = FAGMGGJEEDO.MBFEDCAHKAK;
		IBMCJAINBEL = FAGMGGJEEDO.IBMCJAINBEL;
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
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OBCNKHDDCMM = (GFDICPBGGAM)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				JEHCLFHJGLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BBPNELMJDOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MJPGLDKDNPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JFMIHFOAEAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JBIJADAMFBJ = (FHHHEOJKJGE)NJLELAOLJLP.ReadEnum();
				break;
			case 64u:
				MKMIAFLKDKP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (OBCNKHDDCMM != GFDICPBGGAM.DispatchLogOptNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)OBCNKHDDCMM);
		}
		if (JEHCLFHJGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JEHCLFHJGLC);
		}
		if (BBPNELMJDOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BBPNELMJDOM);
		}
		if (MJPGLDKDNPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MJPGLDKDNPE);
		}
		if (JFMIHFOAEAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JFMIHFOAEAF);
		}
		if (JBIJADAMFBJ != FHHHEOJKJGE.DispatchMissionNone)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteEnum((int)JBIJADAMFBJ);
		}
		if (MKMIAFLKDKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MKMIAFLKDKP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGCMBJCGGLB()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OGCMBJCGGLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != GFDICPBGGAM.DispatchLogOptNone)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.JEHCLFHJGLC != 0)
			{
				JEHCLFHJGLC = FAGMGGJEEDO.JEHCLFHJGLC;
			}
			if (FAGMGGJEEDO.BBPNELMJDOM != 0)
			{
				BBPNELMJDOM = FAGMGGJEEDO.BBPNELMJDOM;
			}
			if (FAGMGGJEEDO.MJPGLDKDNPE != 0)
			{
				MJPGLDKDNPE = FAGMGGJEEDO.MJPGLDKDNPE;
			}
			if (FAGMGGJEEDO.JFMIHFOAEAF != 0)
			{
				JFMIHFOAEAF = FAGMGGJEEDO.JFMIHFOAEAF;
			}
			if (FAGMGGJEEDO.JBIJADAMFBJ != FHHHEOJKJGE.DispatchMissionNone)
			{
				JBIJADAMFBJ = FAGMGGJEEDO.JBIJADAMFBJ;
			}
			if (FAGMGGJEEDO.MKMIAFLKDKP != 0)
			{
				MKMIAFLKDKP = FAGMGGJEEDO.MKMIAFLKDKP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (OBCNKHDDCMM != GFDICPBGGAM.DispatchLogOptNone)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (JEHCLFHJGLC != 0)
		{
			num ^= JEHCLFHJGLC.GetHashCode();
		}
		if (BBPNELMJDOM != 0)
		{
			num ^= BBPNELMJDOM.GetHashCode();
		}
		if (MJPGLDKDNPE != 0)
		{
			num ^= MJPGLDKDNPE.GetHashCode();
		}
		if (JFMIHFOAEAF != 0)
		{
			num ^= JFMIHFOAEAF.GetHashCode();
		}
		if (JBIJADAMFBJ != FHHHEOJKJGE.DispatchMissionNone)
		{
			num ^= JBIJADAMFBJ.GetHashCode();
		}
		if (MKMIAFLKDKP != 0)
		{
			num ^= MKMIAFLKDKP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OGCMBJCGGLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (JEHCLFHJGLC != FAGMGGJEEDO.JEHCLFHJGLC)
		{
			return false;
		}
		if (BBPNELMJDOM != FAGMGGJEEDO.BBPNELMJDOM)
		{
			return false;
		}
		if (MJPGLDKDNPE != FAGMGGJEEDO.MJPGLDKDNPE)
		{
			return false;
		}
		if (JFMIHFOAEAF != FAGMGGJEEDO.JFMIHFOAEAF)
		{
			return false;
		}
		if (JBIJADAMFBJ != FAGMGGJEEDO.JBIJADAMFBJ)
		{
			return false;
		}
		if (MKMIAFLKDKP != FAGMGGJEEDO.MKMIAFLKDKP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
