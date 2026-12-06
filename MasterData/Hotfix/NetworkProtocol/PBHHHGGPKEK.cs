using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PBHHHGGPKEK : IMessage<PBHHHGGPKEK>, IMessage, IEquatable<PBHHHGGPKEK>, IDeepCloneable<PBHHHGGPKEK>, IBufferMessage
{
	private static readonly MessageParser<PBHHHGGPKEK> MMNJJHHIGGP = new MessageParser<PBHHHGGPKEK>(() => new PBHHHGGPKEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int DACPKBFJEJK = 2;

	private uint BFPKBMJMIMO;

	public const int ECLKOGFOPII = 3;

	private uint HFKKKJOOMBP;

	public const int IKCFCKHHLFH = 4;

	private uint KOBPMDMLEJO;

	public const int HCNHPNOKCCE = 5;

	private uint GPPCKLKLMDN;

	public const int MOFGNHFNLHB = 6;

	private int GHBHIBAEFFD;

	public const int IMLCBNNLECD = 7;

	private uint EODNFKCFKED;

	public const int JAIPMFKJLHG = 8;

	private uint ABJCENBIBJF;

	public const int MCNHOJKBKKA = 9;

	private uint KEKAODNMCLC;

	public const int LGJGEALGIBK = 10;

	private uint JCGGNJMJEHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PBHHHGGPKEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(67);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NMNILIOKKFP
	{
		get
		{
			return KOBPMDMLEJO;
		}
		set
		{
			KOBPMDMLEJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HNFMOKFEJFG
	{
		get
		{
			return GPPCKLKLMDN;
		}
		set
		{
			GPPCKLKLMDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GEFPGOLLPDM
	{
		get
		{
			return GHBHIBAEFFD;
		}
		set
		{
			GHBHIBAEFFD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NKMDEFCAOBP
	{
		get
		{
			return EODNFKCFKED;
		}
		set
		{
			EODNFKCFKED = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KONOAELJELG
	{
		get
		{
			return ABJCENBIBJF;
		}
		set
		{
			ABJCENBIBJF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PEAIOJHAFCP
	{
		get
		{
			return KEKAODNMCLC;
		}
		set
		{
			KEKAODNMCLC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (NMNILIOKKFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNILIOKKFP);
		}
		if (HNFMOKFEJFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNFMOKFEJFG);
		}
		if (GEFPGOLLPDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GEFPGOLLPDM);
		}
		if (NKMDEFCAOBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKMDEFCAOBP);
		}
		if (KONOAELJELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KONOAELJELG);
		}
		if (PEAIOJHAFCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEAIOJHAFCP);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (NMNILIOKKFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NMNILIOKKFP);
		}
		if (HNFMOKFEJFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HNFMOKFEJFG);
		}
		if (GEFPGOLLPDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(GEFPGOLLPDM);
		}
		if (NKMDEFCAOBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NKMDEFCAOBP);
		}
		if (KONOAELJELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KONOAELJELG);
		}
		if (PEAIOJHAFCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PEAIOJHAFCP);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public bool Equals(PBHHHGGPKEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (NMNILIOKKFP != FAGMGGJEEDO.NMNILIOKKFP)
		{
			return false;
		}
		if (HNFMOKFEJFG != FAGMGGJEEDO.HNFMOKFEJFG)
		{
			return false;
		}
		if (GEFPGOLLPDM != FAGMGGJEEDO.GEFPGOLLPDM)
		{
			return false;
		}
		if (NKMDEFCAOBP != FAGMGGJEEDO.NKMDEFCAOBP)
		{
			return false;
		}
		if (KONOAELJELG != FAGMGGJEEDO.KONOAELJELG)
		{
			return false;
		}
		if (PEAIOJHAFCP != FAGMGGJEEDO.PEAIOJHAFCP)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PBHHHGGPKEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.NMNILIOKKFP != 0)
			{
				NMNILIOKKFP = FAGMGGJEEDO.NMNILIOKKFP;
			}
			if (FAGMGGJEEDO.HNFMOKFEJFG != 0)
			{
				HNFMOKFEJFG = FAGMGGJEEDO.HNFMOKFEJFG;
			}
			if (FAGMGGJEEDO.GEFPGOLLPDM != 0)
			{
				GEFPGOLLPDM = FAGMGGJEEDO.GEFPGOLLPDM;
			}
			if (FAGMGGJEEDO.NKMDEFCAOBP != 0)
			{
				NKMDEFCAOBP = FAGMGGJEEDO.NKMDEFCAOBP;
			}
			if (FAGMGGJEEDO.KONOAELJELG != 0)
			{
				KONOAELJELG = FAGMGGJEEDO.KONOAELJELG;
			}
			if (FAGMGGJEEDO.PEAIOJHAFCP != 0)
			{
				PEAIOJHAFCP = FAGMGGJEEDO.PEAIOJHAFCP;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBHHHGGPKEK Clone()
	{
		return new PBHHHGGPKEK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBHHHGGPKEK()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (NMNILIOKKFP != 0)
		{
			num ^= NMNILIOKKFP.GetHashCode();
		}
		if (HNFMOKFEJFG != 0)
		{
			num ^= HNFMOKFEJFG.GetHashCode();
		}
		if (GEFPGOLLPDM != 0)
		{
			num ^= GEFPGOLLPDM.GetHashCode();
		}
		if (NKMDEFCAOBP != 0)
		{
			num ^= NKMDEFCAOBP.GetHashCode();
		}
		if (KONOAELJELG != 0)
		{
			num ^= KONOAELJELG.GetHashCode();
		}
		if (PEAIOJHAFCP != 0)
		{
			num ^= PEAIOJHAFCP.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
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
		return Equals(FAGMGGJEEDO as PBHHHGGPKEK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBHHHGGPKEK(PBHHHGGPKEK FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		KOBPMDMLEJO = FAGMGGJEEDO.KOBPMDMLEJO;
		GPPCKLKLMDN = FAGMGGJEEDO.GPPCKLKLMDN;
		GHBHIBAEFFD = FAGMGGJEEDO.GHBHIBAEFFD;
		EODNFKCFKED = FAGMGGJEEDO.EODNFKCFKED;
		ABJCENBIBJF = FAGMGGJEEDO.ABJCENBIBJF;
		KEKAODNMCLC = FAGMGGJEEDO.KEKAODNMCLC;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NMNILIOKKFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HNFMOKFEJFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GEFPGOLLPDM = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				NKMDEFCAOBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KONOAELJELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PEAIOJHAFCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
