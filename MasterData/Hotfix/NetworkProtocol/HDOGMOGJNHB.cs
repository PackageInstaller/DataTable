using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HDOGMOGJNHB : IMessage<HDOGMOGJNHB>, IMessage, IEquatable<HDOGMOGJNHB>, IDeepCloneable<HDOGMOGJNHB>, IBufferMessage
{
	private static readonly MessageParser<HDOGMOGJNHB> MMNJJHHIGGP = new MessageParser<HDOGMOGJNHB>(() => new HDOGMOGJNHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KEOIKNKOFNC = 1;

	private long FNPMLEMHJGL;

	public const int FLIIHDGHEPH = 2;

	private bool GOGAFLLMFEL;

	public const int OHDLDDKACKN = 3;

	private bool OHEKKFEFIIN;

	public const int BGFGCOLMJCA = 5;

	private long LDMAIEMDPMH;

	public const int OKIEHBHHCOE = 6;

	private EKGCDJIBGHF PLBICOILBOO;

	public const int OMAJCLAEAPA = 7;

	private ByteString MFIHMCNMFLG = ByteString.Empty;

	public const int IOELHNCNKLN = 8;

	private uint IAHJELDPCNJ;

	public const int POPEBNOCKCN = 9;

	private int GKGOKMBBIAP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HDOGMOGJNHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IEPCHPLIGJL
	{
		get
		{
			return FNPMLEMHJGL;
		}
		set
		{
			FNPMLEMHJGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BHIMGAHAANM
	{
		get
		{
			return GOGAFLLMFEL;
		}
		set
		{
			GOGAFLLMFEL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EINLJKCLLCC
	{
		get
		{
			return LDMAIEMDPMH;
		}
		set
		{
			LDMAIEMDPMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGCDJIBGHF CLGPEPODCKM
	{
		get
		{
			return PLBICOILBOO;
		}
		set
		{
			PLBICOILBOO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString CDDKHDOFCJF
	{
		get
		{
			return MFIHMCNMFLG;
		}
		set
		{
			MFIHMCNMFLG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OAGEFFHIKPD
	{
		get
		{
			return IAHJELDPCNJ;
		}
		set
		{
			IAHJELDPCNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ENGLIKKKHOB
	{
		get
		{
			return GKGOKMBBIAP;
		}
		set
		{
			GKGOKMBBIAP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDOGMOGJNHB(HDOGMOGJNHB FAGMGGJEEDO)
		: this()
	{
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		GOGAFLLMFEL = FAGMGGJEEDO.GOGAFLLMFEL;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		LDMAIEMDPMH = FAGMGGJEEDO.LDMAIEMDPMH;
		PLBICOILBOO = ((FAGMGGJEEDO.PLBICOILBOO != null) ? FAGMGGJEEDO.PLBICOILBOO.Clone() : null);
		MFIHMCNMFLG = FAGMGGJEEDO.MFIHMCNMFLG;
		IAHJELDPCNJ = FAGMGGJEEDO.IAHJELDPCNJ;
		GKGOKMBBIAP = FAGMGGJEEDO.GKGOKMBBIAP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDOGMOGJNHB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HDOGMOGJNHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IEPCHPLIGJL != 0L)
		{
			IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
		}
		if (FAGMGGJEEDO.BHIMGAHAANM)
		{
			BHIMGAHAANM = FAGMGGJEEDO.BHIMGAHAANM;
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.EINLJKCLLCC != 0L)
		{
			EINLJKCLLCC = FAGMGGJEEDO.EINLJKCLLCC;
		}
		if (FAGMGGJEEDO.PLBICOILBOO != null)
		{
			if (PLBICOILBOO == null)
			{
				CLGPEPODCKM = new EKGCDJIBGHF();
			}
			CLGPEPODCKM.MergeFrom(FAGMGGJEEDO.CLGPEPODCKM);
		}
		if (FAGMGGJEEDO.CDDKHDOFCJF.Length != 0)
		{
			CDDKHDOFCJF = FAGMGGJEEDO.CDDKHDOFCJF;
		}
		if (FAGMGGJEEDO.OAGEFFHIKPD != 0)
		{
			OAGEFFHIKPD = FAGMGGJEEDO.OAGEFFHIKPD;
		}
		if (FAGMGGJEEDO.ENGLIKKKHOB != 0)
		{
			ENGLIKKKHOB = FAGMGGJEEDO.ENGLIKKKHOB;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HDOGMOGJNHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
		{
			return false;
		}
		if (BHIMGAHAANM != FAGMGGJEEDO.BHIMGAHAANM)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (EINLJKCLLCC != FAGMGGJEEDO.EINLJKCLLCC)
		{
			return false;
		}
		if (!object.Equals(CLGPEPODCKM, FAGMGGJEEDO.CLGPEPODCKM))
		{
			return false;
		}
		if (CDDKHDOFCJF != FAGMGGJEEDO.CDDKHDOFCJF)
		{
			return false;
		}
		if (OAGEFFHIKPD != FAGMGGJEEDO.OAGEFFHIKPD)
		{
			return false;
		}
		if (ENGLIKKKHOB != FAGMGGJEEDO.ENGLIKKKHOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEPCHPLIGJL != 0L)
		{
			num ^= IEPCHPLIGJL.GetHashCode();
		}
		if (BHIMGAHAANM)
		{
			num ^= BHIMGAHAANM.GetHashCode();
		}
		if (KMJFHKHIHJC)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (EINLJKCLLCC != 0L)
		{
			num ^= EINLJKCLLCC.GetHashCode();
		}
		if (PLBICOILBOO != null)
		{
			num ^= CLGPEPODCKM.GetHashCode();
		}
		if (CDDKHDOFCJF.Length != 0)
		{
			num ^= CDDKHDOFCJF.GetHashCode();
		}
		if (OAGEFFHIKPD != 0)
		{
			num ^= OAGEFFHIKPD.GetHashCode();
		}
		if (ENGLIKKKHOB != 0)
		{
			num ^= ENGLIKKKHOB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEPCHPLIGJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IEPCHPLIGJL);
		}
		if (BHIMGAHAANM)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(BHIMGAHAANM);
		}
		if (KMJFHKHIHJC)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(KMJFHKHIHJC);
		}
		if (EINLJKCLLCC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(EINLJKCLLCC);
		}
		if (PLBICOILBOO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CLGPEPODCKM);
		}
		if (CDDKHDOFCJF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteBytes(CDDKHDOFCJF);
		}
		if (OAGEFFHIKPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OAGEFFHIKPD);
		}
		if (ENGLIKKKHOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(ENGLIKKKHOB);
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
	public HDOGMOGJNHB Clone()
	{
		return new HDOGMOGJNHB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IEPCHPLIGJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEPCHPLIGJL);
		}
		if (BHIMGAHAANM)
		{
			num += 2;
		}
		if (KMJFHKHIHJC)
		{
			num += 2;
		}
		if (EINLJKCLLCC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EINLJKCLLCC);
		}
		if (PLBICOILBOO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CLGPEPODCKM);
		}
		if (CDDKHDOFCJF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(CDDKHDOFCJF);
		}
		if (OAGEFFHIKPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAGEFFHIKPD);
		}
		if (ENGLIKKKHOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ENGLIKKKHOB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HDOGMOGJNHB()
	{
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
				IEPCHPLIGJL = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				BHIMGAHAANM = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				EINLJKCLLCC = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				if (PLBICOILBOO == null)
				{
					CLGPEPODCKM = new EKGCDJIBGHF();
				}
				NJLELAOLJLP.ReadMessage(CLGPEPODCKM);
				break;
			case 58u:
				CDDKHDOFCJF = NJLELAOLJLP.ReadBytes();
				break;
			case 64u:
				OAGEFFHIKPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				ENGLIKKKHOB = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
