using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HCOOHIHCDGI : IMessage<HCOOHIHCDGI>, IMessage, IEquatable<HCOOHIHCDGI>, IDeepCloneable<HCOOHIHCDGI>, IBufferMessage
{
	private static readonly MessageParser<HCOOHIHCDGI> MMNJJHHIGGP = new MessageParser<HCOOHIHCDGI>(() => new HCOOHIHCDGI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GLFKEPNJHND = 1;

	private uint GOIKHEGFHJK;

	public const int AGMJABOKMPD = 2;

	private uint HPOOBBILFNL;

	public const int CFGHCIIPFNJ = 3;

	private uint LHDAJFJDNGB;

	public const int CDEEIGIMNBP = 4;

	private int HBJBNBPNDCB;

	public const int LHJBCCHLLHB = 5;

	private int OABFILPBLDD;

	public const int GGKFBHKANLA = 6;

	private uint ANIGEPFCIAD;

	public const int JAIPOLJPEBD = 7;

	private uint HGNADIDAENN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HCOOHIHCDGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBELJBAFONM
	{
		get
		{
			return GOIKHEGFHJK;
		}
		set
		{
			GOIKHEGFHJK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOLNHJPCGLC
	{
		get
		{
			return HPOOBBILFNL;
		}
		set
		{
			HPOOBBILFNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IEHAHIOKPEA
	{
		get
		{
			return HBJBNBPNDCB;
		}
		set
		{
			HBJBNBPNDCB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FMMHLGLPKKM
	{
		get
		{
			return HGNADIDAENN;
		}
		set
		{
			HGNADIDAENN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCOOHIHCDGI()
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
	public void MergeFrom(HCOOHIHCDGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBELJBAFONM != 0)
			{
				OBELJBAFONM = FAGMGGJEEDO.OBELJBAFONM;
			}
			if (FAGMGGJEEDO.BOLNHJPCGLC != 0)
			{
				BOLNHJPCGLC = FAGMGGJEEDO.BOLNHJPCGLC;
			}
			if (FAGMGGJEEDO.FDGBMNHFJAL != 0)
			{
				FDGBMNHFJAL = FAGMGGJEEDO.FDGBMNHFJAL;
			}
			if (FAGMGGJEEDO.IEHAHIOKPEA != 0)
			{
				IEHAHIOKPEA = FAGMGGJEEDO.IEHAHIOKPEA;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.FMMHLGLPKKM != 0)
			{
				FMMHLGLPKKM = FAGMGGJEEDO.FMMHLGLPKKM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OBELJBAFONM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBELJBAFONM);
		}
		if (BOLNHJPCGLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOLNHJPCGLC);
		}
		if (FDGBMNHFJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGBMNHFJAL);
		}
		if (IEHAHIOKPEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IEHAHIOKPEA);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (FMMHLGLPKKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMMHLGLPKKM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCOOHIHCDGI(HCOOHIHCDGI FAGMGGJEEDO)
		: this()
	{
		GOIKHEGFHJK = FAGMGGJEEDO.GOIKHEGFHJK;
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL;
		LHDAJFJDNGB = FAGMGGJEEDO.LHDAJFJDNGB;
		HBJBNBPNDCB = FAGMGGJEEDO.HBJBNBPNDCB;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		HGNADIDAENN = FAGMGGJEEDO.HGNADIDAENN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HCOOHIHCDGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBELJBAFONM != FAGMGGJEEDO.OBELJBAFONM)
		{
			return false;
		}
		if (BOLNHJPCGLC != FAGMGGJEEDO.BOLNHJPCGLC)
		{
			return false;
		}
		if (FDGBMNHFJAL != FAGMGGJEEDO.FDGBMNHFJAL)
		{
			return false;
		}
		if (IEHAHIOKPEA != FAGMGGJEEDO.IEHAHIOKPEA)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (FMMHLGLPKKM != FAGMGGJEEDO.FMMHLGLPKKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OBELJBAFONM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BOLNHJPCGLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FDGBMNHFJAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEHAHIOKPEA = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FMMHLGLPKKM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCOOHIHCDGI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCOOHIHCDGI Clone()
	{
		return new HCOOHIHCDGI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBELJBAFONM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBELJBAFONM);
		}
		if (BOLNHJPCGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BOLNHJPCGLC);
		}
		if (FDGBMNHFJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FDGBMNHFJAL);
		}
		if (IEHAHIOKPEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(IEHAHIOKPEA);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (FMMHLGLPKKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FMMHLGLPKKM);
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
		if (OBELJBAFONM != 0)
		{
			num ^= OBELJBAFONM.GetHashCode();
		}
		if (BOLNHJPCGLC != 0)
		{
			num ^= BOLNHJPCGLC.GetHashCode();
		}
		if (FDGBMNHFJAL != 0)
		{
			num ^= FDGBMNHFJAL.GetHashCode();
		}
		if (IEHAHIOKPEA != 0)
		{
			num ^= IEHAHIOKPEA.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (FMMHLGLPKKM != 0)
		{
			num ^= FMMHLGLPKKM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
