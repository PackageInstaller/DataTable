using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OAJFPMPCEOM : IMessage<OAJFPMPCEOM>, IMessage, IEquatable<OAJFPMPCEOM>, IDeepCloneable<OAJFPMPCEOM>, IBufferMessage
{
	private static readonly MessageParser<OAJFPMPCEOM> MMNJJHHIGGP = new MessageParser<OAJFPMPCEOM>(() => new OAJFPMPCEOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOMLOFEHAPB = 1;

	private uint FHNHJIAGHHC;

	public const int DIGDCEEACDF = 2;

	private ulong DGHLBIPJKKG;

	public const int CFMANFGBDLH = 3;

	private uint GFMDINJFALL;

	public const int KGAPDNNELLH = 4;

	private uint OGAHMFHPCEC;

	public const int NFFKLFNKNMN = 5;

	private ulong CFKNGNGLEOK;

	public const int JNNCDGDDCOE = 6;

	private uint AGBBIJGNDNM;

	public const int ABIEENFFEHG = 7;

	private uint CMHJIGIJHJG;

	public const int CLHIFCNHKAA = 8;

	private uint JOEEFILHHDA;

	public const int PLCJGKHMEGN = 9;

	private uint JJCEBNAMNJD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OAJFPMPCEOM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public uint PHMBDONOBPA
	{
		get
		{
			return GFMDINJFALL;
		}
		set
		{
			GFMDINJFALL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GKPFKAGLMBB
	{
		get
		{
			return OGAHMFHPCEC;
		}
		set
		{
			OGAHMFHPCEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LMCEFIBOBLK
	{
		get
		{
			return CFKNGNGLEOK;
		}
		set
		{
			CFKNGNGLEOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFJCJBLMPHP
	{
		get
		{
			return AGBBIJGNDNM;
		}
		set
		{
			AGBBIJGNDNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AHKCJNAHKOI
	{
		get
		{
			return CMHJIGIJHJG;
		}
		set
		{
			CMHJIGIJHJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BGIODHJDGPK
	{
		get
		{
			return JOEEFILHHDA;
		}
		set
		{
			JOEEFILHHDA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GAELANHOPDJ
	{
		get
		{
			return JJCEBNAMNJD;
		}
		set
		{
			JJCEBNAMNJD = value;
		}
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
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (PPPBHNNFAHA != 0L)
		{
			num ^= PPPBHNNFAHA.GetHashCode();
		}
		if (PHMBDONOBPA != 0)
		{
			num ^= PHMBDONOBPA.GetHashCode();
		}
		if (GKPFKAGLMBB != 0)
		{
			num ^= GKPFKAGLMBB.GetHashCode();
		}
		if (LMCEFIBOBLK != 0L)
		{
			num ^= LMCEFIBOBLK.GetHashCode();
		}
		if (PFJCJBLMPHP != 0)
		{
			num ^= PFJCJBLMPHP.GetHashCode();
		}
		if (AHKCJNAHKOI != 0)
		{
			num ^= AHKCJNAHKOI.GetHashCode();
		}
		if (BGIODHJDGPK != 0)
		{
			num ^= BGIODHJDGPK.GetHashCode();
		}
		if (GAELANHOPDJ != 0)
		{
			num ^= GAELANHOPDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OAJFPMPCEOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (PPPBHNNFAHA != FAGMGGJEEDO.PPPBHNNFAHA)
		{
			return false;
		}
		if (PHMBDONOBPA != FAGMGGJEEDO.PHMBDONOBPA)
		{
			return false;
		}
		if (GKPFKAGLMBB != FAGMGGJEEDO.GKPFKAGLMBB)
		{
			return false;
		}
		if (LMCEFIBOBLK != FAGMGGJEEDO.LMCEFIBOBLK)
		{
			return false;
		}
		if (PFJCJBLMPHP != FAGMGGJEEDO.PFJCJBLMPHP)
		{
			return false;
		}
		if (AHKCJNAHKOI != FAGMGGJEEDO.AHKCJNAHKOI)
		{
			return false;
		}
		if (BGIODHJDGPK != FAGMGGJEEDO.BGIODHJDGPK)
		{
			return false;
		}
		if (GAELANHOPDJ != FAGMGGJEEDO.GAELANHOPDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OAJFPMPCEOM Clone()
	{
		return new OAJFPMPCEOM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public OAJFPMPCEOM()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (PPPBHNNFAHA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(PPPBHNNFAHA);
		}
		if (PHMBDONOBPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PHMBDONOBPA);
		}
		if (GKPFKAGLMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(LMCEFIBOBLK);
		}
		if (PFJCJBLMPHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PFJCJBLMPHP);
		}
		if (AHKCJNAHKOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AHKCJNAHKOI);
		}
		if (BGIODHJDGPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BGIODHJDGPK);
		}
		if (GAELANHOPDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GAELANHOPDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OAJFPMPCEOM(OAJFPMPCEOM FAGMGGJEEDO)
		: this()
	{
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		DGHLBIPJKKG = FAGMGGJEEDO.DGHLBIPJKKG;
		GFMDINJFALL = FAGMGGJEEDO.GFMDINJFALL;
		OGAHMFHPCEC = FAGMGGJEEDO.OGAHMFHPCEC;
		CFKNGNGLEOK = FAGMGGJEEDO.CFKNGNGLEOK;
		AGBBIJGNDNM = FAGMGGJEEDO.AGBBIJGNDNM;
		CMHJIGIJHJG = FAGMGGJEEDO.CMHJIGIJHJG;
		JOEEFILHHDA = FAGMGGJEEDO.JOEEFILHHDA;
		JJCEBNAMNJD = FAGMGGJEEDO.JJCEBNAMNJD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OAJFPMPCEOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
			{
				HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
			}
			if (FAGMGGJEEDO.PPPBHNNFAHA != 0L)
			{
				PPPBHNNFAHA = FAGMGGJEEDO.PPPBHNNFAHA;
			}
			if (FAGMGGJEEDO.PHMBDONOBPA != 0)
			{
				PHMBDONOBPA = FAGMGGJEEDO.PHMBDONOBPA;
			}
			if (FAGMGGJEEDO.GKPFKAGLMBB != 0)
			{
				GKPFKAGLMBB = FAGMGGJEEDO.GKPFKAGLMBB;
			}
			if (FAGMGGJEEDO.LMCEFIBOBLK != 0L)
			{
				LMCEFIBOBLK = FAGMGGJEEDO.LMCEFIBOBLK;
			}
			if (FAGMGGJEEDO.PFJCJBLMPHP != 0)
			{
				PFJCJBLMPHP = FAGMGGJEEDO.PFJCJBLMPHP;
			}
			if (FAGMGGJEEDO.AHKCJNAHKOI != 0)
			{
				AHKCJNAHKOI = FAGMGGJEEDO.AHKCJNAHKOI;
			}
			if (FAGMGGJEEDO.BGIODHJDGPK != 0)
			{
				BGIODHJDGPK = FAGMGGJEEDO.BGIODHJDGPK;
			}
			if (FAGMGGJEEDO.GAELANHOPDJ != 0)
			{
				GAELANHOPDJ = FAGMGGJEEDO.GAELANHOPDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PPPBHNNFAHA = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				PHMBDONOBPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GKPFKAGLMBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LMCEFIBOBLK = NJLELAOLJLP.ReadUInt64();
				break;
			case 48u:
				PFJCJBLMPHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AHKCJNAHKOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BGIODHJDGPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GAELANHOPDJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAJFPMPCEOM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (PPPBHNNFAHA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PPPBHNNFAHA);
		}
		if (PHMBDONOBPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHMBDONOBPA);
		}
		if (GKPFKAGLMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LMCEFIBOBLK);
		}
		if (PFJCJBLMPHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFJCJBLMPHP);
		}
		if (AHKCJNAHKOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHKCJNAHKOI);
		}
		if (BGIODHJDGPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGIODHJDGPK);
		}
		if (GAELANHOPDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAELANHOPDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
