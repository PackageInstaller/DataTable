using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EEFHMLADKFK : IMessage<EEFHMLADKFK>, IMessage, IEquatable<EEFHMLADKFK>, IDeepCloneable<EEFHMLADKFK>, IBufferMessage
{
	private static readonly MessageParser<EEFHMLADKFK> MMNJJHHIGGP = new MessageParser<EEFHMLADKFK>(() => new EEFHMLADKFK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private int OJBCMJOEKIJ;

	public const int EPLJEFHPEGA = 2;

	private uint BIPMLFONNHA;

	public const int GMMIABJEPEP = 3;

	private int IBMAMGLLFIH;

	public const int HBFCONPDCNI = 4;

	private int JDBPEFKODDK;

	public const int IMKHJDLJJOA = 5;

	private uint AMHDGPMMEFH;

	public const int PFOABDGCICB = 6;

	private uint HDOLADPABEB;

	public const int NHIMNHHPIJO = 7;

	private long CLJONAMKMNM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EEFHMLADKFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GPNEDNDNELJ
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
	public uint MMPOODBFDHA
	{
		get
		{
			return BIPMLFONNHA;
		}
		set
		{
			BIPMLFONNHA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GPCMLNHJCJH
	{
		get
		{
			return IBMAMGLLFIH;
		}
		set
		{
			IBMAMGLLFIH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PHGBEILDNCE
	{
		get
		{
			return JDBPEFKODDK;
		}
		set
		{
			JDBPEFKODDK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JEPIDDBKLIN
	{
		get
		{
			return HDOLADPABEB;
		}
		set
		{
			HDOLADPABEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FDJLMEEHFKF
	{
		get
		{
			return CLJONAMKMNM;
		}
		set
		{
			CLJONAMKMNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GPNEDNDNELJ);
		}
		if (MMPOODBFDHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMPOODBFDHA);
		}
		if (GPCMLNHJCJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GPCMLNHJCJH);
		}
		if (PHGBEILDNCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PHGBEILDNCE);
		}
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPMLIOLJFFH);
		}
		if (JEPIDDBKLIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEPIDDBKLIN);
		}
		if (FDJLMEEHFKF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FDJLMEEHFKF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EEFHMLADKFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.MMPOODBFDHA != 0)
			{
				MMPOODBFDHA = FAGMGGJEEDO.MMPOODBFDHA;
			}
			if (FAGMGGJEEDO.GPCMLNHJCJH != 0)
			{
				GPCMLNHJCJH = FAGMGGJEEDO.GPCMLNHJCJH;
			}
			if (FAGMGGJEEDO.PHGBEILDNCE != 0)
			{
				PHGBEILDNCE = FAGMGGJEEDO.PHGBEILDNCE;
			}
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			if (FAGMGGJEEDO.JEPIDDBKLIN != 0)
			{
				JEPIDDBKLIN = FAGMGGJEEDO.JEPIDDBKLIN;
			}
			if (FAGMGGJEEDO.FDJLMEEHFKF != 0L)
			{
				FDJLMEEHFKF = FAGMGGJEEDO.FDJLMEEHFKF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EEFHMLADKFK(EEFHMLADKFK FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		BIPMLFONNHA = FAGMGGJEEDO.BIPMLFONNHA;
		IBMAMGLLFIH = FAGMGGJEEDO.IBMAMGLLFIH;
		JDBPEFKODDK = FAGMGGJEEDO.JDBPEFKODDK;
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		HDOLADPABEB = FAGMGGJEEDO.HDOLADPABEB;
		CLJONAMKMNM = FAGMGGJEEDO.CLJONAMKMNM;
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				MMPOODBFDHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GPCMLNHJCJH = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				PHGBEILDNCE = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JEPIDDBKLIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FDJLMEEHFKF = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EEFHMLADKFK FAGMGGJEEDO)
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
		if (MMPOODBFDHA != FAGMGGJEEDO.MMPOODBFDHA)
		{
			return false;
		}
		if (GPCMLNHJCJH != FAGMGGJEEDO.GPCMLNHJCJH)
		{
			return false;
		}
		if (PHGBEILDNCE != FAGMGGJEEDO.PHGBEILDNCE)
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (JEPIDDBKLIN != FAGMGGJEEDO.JEPIDDBKLIN)
		{
			return false;
		}
		if (FDJLMEEHFKF != FAGMGGJEEDO.FDJLMEEHFKF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(GPNEDNDNELJ);
		}
		if (MMPOODBFDHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MMPOODBFDHA);
		}
		if (GPCMLNHJCJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(GPCMLNHJCJH);
		}
		if (PHGBEILDNCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(PHGBEILDNCE);
		}
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HPMLIOLJFFH);
		}
		if (JEPIDDBKLIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JEPIDDBKLIN);
		}
		if (FDJLMEEHFKF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(FDJLMEEHFKF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
		if (MMPOODBFDHA != 0)
		{
			num ^= MMPOODBFDHA.GetHashCode();
		}
		if (GPCMLNHJCJH != 0)
		{
			num ^= GPCMLNHJCJH.GetHashCode();
		}
		if (PHGBEILDNCE != 0)
		{
			num ^= PHGBEILDNCE.GetHashCode();
		}
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (JEPIDDBKLIN != 0)
		{
			num ^= JEPIDDBKLIN.GetHashCode();
		}
		if (FDJLMEEHFKF != 0L)
		{
			num ^= FDJLMEEHFKF.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEFHMLADKFK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EEFHMLADKFK Clone()
	{
		return new EEFHMLADKFK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EEFHMLADKFK()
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
