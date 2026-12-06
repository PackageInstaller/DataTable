using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJMHJBFIHKH : IMessage<OJMHJBFIHKH>, IMessage, IEquatable<OJMHJBFIHKH>, IDeepCloneable<OJMHJBFIHKH>, IBufferMessage
{
	private static readonly MessageParser<OJMHJBFIHKH> MMNJJHHIGGP = new MessageParser<OJMHJBFIHKH>(() => new OJMHJBFIHKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int BFMIPOMKCLA = 2;

	private uint IHFMBNPIHDE;

	public const int PAIMCPPOHAI = 3;

	private ulong BCMPLBCHPBF;

	public const int NPLDAGIPMHO = 4;

	private ulong LOGJHFKHMBL;

	public const int AENAOEKANON = 5;

	private uint DJKLPLJCNAN;

	public const int EOEDNLPKEPN = 6;

	private PPAMDENFCBI GDIMJDDPNKK;

	public const int HJBPNDPLECM = 7;

	private uint MDEHOCNHMMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OJMHJBFIHKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssCenterReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DHBPGBGMBFN
	{
		get
		{
			return DJKLPLJCNAN;
		}
		set
		{
			DJKLPLJCNAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPAMDENFCBI OBCNKHDDCMM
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
	public uint GMBLKCGICEK
	{
		get
		{
			return MDEHOCNHMMA;
		}
		set
		{
			MDEHOCNHMMA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJMHJBFIHKH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (DHBPGBGMBFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHBPGBGMBFN);
		}
		if (OBCNKHDDCMM != PPAMDENFCBI.GuildwarForceChooseNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OBCNKHDDCMM);
		}
		if (GMBLKCGICEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMBLKCGICEK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OJMHJBFIHKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (DHBPGBGMBFN != FAGMGGJEEDO.DHBPGBGMBFN)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (GMBLKCGICEK != FAGMGGJEEDO.GMBLKCGICEK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMHJBFIHKH Clone()
	{
		return new OJMHJBFIHKH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (DHBPGBGMBFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHBPGBGMBFN);
		}
		if (OBCNKHDDCMM != PPAMDENFCBI.GuildwarForceChooseNone)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)OBCNKHDDCMM);
		}
		if (GMBLKCGICEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GMBLKCGICEK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OJMHJBFIHKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.AICJDAFFBNB != 0)
			{
				AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
			}
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.DHBPGBGMBFN != 0)
			{
				DHBPGBGMBFN = FAGMGGJEEDO.DHBPGBGMBFN;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != PPAMDENFCBI.GuildwarForceChooseNone)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.GMBLKCGICEK != 0)
			{
				GMBLKCGICEK = FAGMGGJEEDO.GMBLKCGICEK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (DHBPGBGMBFN != 0)
		{
			num ^= DHBPGBGMBFN.GetHashCode();
		}
		if (OBCNKHDDCMM != PPAMDENFCBI.GuildwarForceChooseNone)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (GMBLKCGICEK != 0)
		{
			num ^= GMBLKCGICEK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMHJBFIHKH(OJMHJBFIHKH FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		DJKLPLJCNAN = FAGMGGJEEDO.DJKLPLJCNAN;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		MDEHOCNHMMA = FAGMGGJEEDO.MDEHOCNHMMA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMHJBFIHKH()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				DHBPGBGMBFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OBCNKHDDCMM = (PPAMDENFCBI)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				GMBLKCGICEK = NJLELAOLJLP.ReadUInt32();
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
}
