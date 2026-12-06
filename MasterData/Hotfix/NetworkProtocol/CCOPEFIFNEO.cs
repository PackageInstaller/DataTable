using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CCOPEFIFNEO : IMessage<CCOPEFIFNEO>, IMessage, IEquatable<CCOPEFIFNEO>, IDeepCloneable<CCOPEFIFNEO>, IBufferMessage
{
	private static readonly MessageParser<CCOPEFIFNEO> MMNJJHHIGGP = new MessageParser<CCOPEFIFNEO>(() => new CCOPEFIFNEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int DIGDCEEACDF = 2;

	private ulong DGHLBIPJKKG;

	public const int NOMLOFEHAPB = 3;

	private uint FHNHJIAGHHC;

	public const int IJPJPAMDJNE = 4;

	private uint BCKPJAIENMK;

	public const int AGLCOONNFNC = 5;

	private uint NDABDIGNLGN;

	public const int CIMMPHGJGBA = 6;

	private uint FPBODCHCDFF;

	public const int NDAGJGMNIEM = 7;

	private uint CLNAPCHONDL;

	public const int JLPKKDNIHFE = 8;

	private uint MJPHOOBBLHJ;

	public const int EPLIOMJFBPO = 9;

	private uint IHMHAFLBNAF;

	public const int ANIBGPOIPIC = 10;

	private uint GIIAAPGDIME;

	public const int JLENMJIHEJG = 11;

	private uint ACGCHOLMMHB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CCOPEFIFNEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(187);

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
	public ulong PPPBHNNFAHA
	{
		get
		{
			return DGHLBIPJKKG;
		}
		set
		{
			DGHLBIPJKKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CHIIOJNKAML
	{
		get
		{
			return NDABDIGNLGN;
		}
		set
		{
			NDABDIGNLGN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHAFFJNMHLN
	{
		get
		{
			return FPBODCHCDFF;
		}
		set
		{
			FPBODCHCDFF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ELJGKAECMMG
	{
		get
		{
			return CLNAPCHONDL;
		}
		set
		{
			CLNAPCHONDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEDPMIHBGKG
	{
		get
		{
			return MJPHOOBBLHJ;
		}
		set
		{
			MJPHOOBBLHJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHIFHNGMDID
	{
		get
		{
			return IHMHAFLBNAF;
		}
		set
		{
			IHMHAFLBNAF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AJFKKEOIKJA
	{
		get
		{
			return GIIAAPGDIME;
		}
		set
		{
			GIIAAPGDIME = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KAPEOEGNNKK
	{
		get
		{
			return ACGCHOLMMHB;
		}
		set
		{
			ACGCHOLMMHB = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCOPEFIFNEO Clone()
	{
		return new CCOPEFIFNEO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (PPPBHNNFAHA != 0L)
		{
			num ^= PPPBHNNFAHA.GetHashCode();
		}
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (AGOJPOMBPDK != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		if (CHIIOJNKAML != 0)
		{
			num ^= CHIIOJNKAML.GetHashCode();
		}
		if (DHAFFJNMHLN != 0)
		{
			num ^= DHAFFJNMHLN.GetHashCode();
		}
		if (ELJGKAECMMG != 0)
		{
			num ^= ELJGKAECMMG.GetHashCode();
		}
		if (GEDPMIHBGKG != 0)
		{
			num ^= GEDPMIHBGKG.GetHashCode();
		}
		if (DHIFHNGMDID != 0)
		{
			num ^= DHIFHNGMDID.GetHashCode();
		}
		if (AJFKKEOIKJA != 0)
		{
			num ^= AJFKKEOIKJA.GetHashCode();
		}
		if (KAPEOEGNNKK != 0)
		{
			num ^= KAPEOEGNNKK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CCOPEFIFNEO FAGMGGJEEDO)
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
		if (PPPBHNNFAHA != FAGMGGJEEDO.PPPBHNNFAHA)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
		{
			return false;
		}
		if (CHIIOJNKAML != FAGMGGJEEDO.CHIIOJNKAML)
		{
			return false;
		}
		if (DHAFFJNMHLN != FAGMGGJEEDO.DHAFFJNMHLN)
		{
			return false;
		}
		if (ELJGKAECMMG != FAGMGGJEEDO.ELJGKAECMMG)
		{
			return false;
		}
		if (GEDPMIHBGKG != FAGMGGJEEDO.GEDPMIHBGKG)
		{
			return false;
		}
		if (DHIFHNGMDID != FAGMGGJEEDO.DHIFHNGMDID)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
		{
			return false;
		}
		if (KAPEOEGNNKK != FAGMGGJEEDO.KAPEOEGNNKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCOPEFIFNEO(CCOPEFIFNEO FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		DGHLBIPJKKG = FAGMGGJEEDO.DGHLBIPJKKG;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
		NDABDIGNLGN = FAGMGGJEEDO.NDABDIGNLGN;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		CLNAPCHONDL = FAGMGGJEEDO.CLNAPCHONDL;
		MJPHOOBBLHJ = FAGMGGJEEDO.MJPHOOBBLHJ;
		IHMHAFLBNAF = FAGMGGJEEDO.IHMHAFLBNAF;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		ACGCHOLMMHB = FAGMGGJEEDO.ACGCHOLMMHB;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PPPBHNNFAHA = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AGOJPOMBPDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CHIIOJNKAML = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ELJGKAECMMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GEDPMIHBGKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DHIFHNGMDID = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				KAPEOEGNNKK = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public CCOPEFIFNEO()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CCOPEFIFNEO);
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
		if (PPPBHNNFAHA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(PPPBHNNFAHA);
		}
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (AGOJPOMBPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AGOJPOMBPDK);
		}
		if (CHIIOJNKAML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CHIIOJNKAML);
		}
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (ELJGKAECMMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ELJGKAECMMG);
		}
		if (GEDPMIHBGKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GEDPMIHBGKG);
		}
		if (DHIFHNGMDID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DHIFHNGMDID);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (KAPEOEGNNKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KAPEOEGNNKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CCOPEFIFNEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.PPPBHNNFAHA != 0L)
			{
				PPPBHNNFAHA = FAGMGGJEEDO.PPPBHNNFAHA;
			}
			if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
			{
				HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
			}
			if (FAGMGGJEEDO.AGOJPOMBPDK != 0)
			{
				AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
			}
			if (FAGMGGJEEDO.CHIIOJNKAML != 0)
			{
				CHIIOJNKAML = FAGMGGJEEDO.CHIIOJNKAML;
			}
			if (FAGMGGJEEDO.DHAFFJNMHLN != 0)
			{
				DHAFFJNMHLN = FAGMGGJEEDO.DHAFFJNMHLN;
			}
			if (FAGMGGJEEDO.ELJGKAECMMG != 0)
			{
				ELJGKAECMMG = FAGMGGJEEDO.ELJGKAECMMG;
			}
			if (FAGMGGJEEDO.GEDPMIHBGKG != 0)
			{
				GEDPMIHBGKG = FAGMGGJEEDO.GEDPMIHBGKG;
			}
			if (FAGMGGJEEDO.DHIFHNGMDID != 0)
			{
				DHIFHNGMDID = FAGMGGJEEDO.DHIFHNGMDID;
			}
			if (FAGMGGJEEDO.AJFKKEOIKJA != 0)
			{
				AJFKKEOIKJA = FAGMGGJEEDO.AJFKKEOIKJA;
			}
			if (FAGMGGJEEDO.KAPEOEGNNKK != 0)
			{
				KAPEOEGNNKK = FAGMGGJEEDO.KAPEOEGNNKK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (PPPBHNNFAHA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PPPBHNNFAHA);
		}
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (AGOJPOMBPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGOJPOMBPDK);
		}
		if (CHIIOJNKAML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHIIOJNKAML);
		}
		if (DHAFFJNMHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHAFFJNMHLN);
		}
		if (ELJGKAECMMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELJGKAECMMG);
		}
		if (GEDPMIHBGKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEDPMIHBGKG);
		}
		if (DHIFHNGMDID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHIFHNGMDID);
		}
		if (AJFKKEOIKJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKKEOIKJA);
		}
		if (KAPEOEGNNKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAPEOEGNNKK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
