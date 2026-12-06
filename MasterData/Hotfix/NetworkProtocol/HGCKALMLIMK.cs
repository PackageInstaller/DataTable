using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HGCKALMLIMK : IMessage<HGCKALMLIMK>, IMessage, IEquatable<HGCKALMLIMK>, IDeepCloneable<HGCKALMLIMK>, IBufferMessage
{
	private static readonly MessageParser<HGCKALMLIMK> MMNJJHHIGGP = new MessageParser<HGCKALMLIMK>(() => new HGCKALMLIMK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOMLOFEHAPB = 1;

	private uint FHNHJIAGHHC;

	public const int DIGDCEEACDF = 2;

	private ulong DGHLBIPJKKG;

	public const int CIMMPHGJGBA = 3;

	private uint FPBODCHCDFF;

	public const int PNLLOICBHAO = 4;

	private uint OJJLAHGIOFJ;

	public const int MGOBGABJPAH = 5;

	private uint ECDFHGINCPC;

	public const int ANIBGPOIPIC = 6;

	private uint GIIAAPGDIME;

	public const int FEHNCCILMBE = 7;

	private uint NLIOFEIPMNP;

	public const int HOACFIIJANL = 8;

	private CKDAPIHINHK IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 9;

	private uint ENDAHCENIBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HGCKALMLIMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(41);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKEJLABDEEK
	{
		get
		{
			return OJJLAHGIOFJ;
		}
		set
		{
			OJJLAHGIOFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JBLBJGKNJDK
	{
		get
		{
			return NLIOFEIPMNP;
		}
		set
		{
			NLIOFEIPMNP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKDAPIHINHK MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NOHGJOLBDLP
	{
		get
		{
			return ENDAHCENIBB;
		}
		set
		{
			ENDAHCENIBB = value;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HGCKALMLIMK FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.DHAFFJNMHLN != 0)
			{
				DHAFFJNMHLN = FAGMGGJEEDO.DHAFFJNMHLN;
			}
			if (FAGMGGJEEDO.GKEJLABDEEK != 0)
			{
				GKEJLABDEEK = FAGMGGJEEDO.GKEJLABDEEK;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.AJFKKEOIKJA != 0)
			{
				AJFKKEOIKJA = FAGMGGJEEDO.AJFKKEOIKJA;
			}
			if (FAGMGGJEEDO.JBLBJGKNJDK != 0)
			{
				JBLBJGKNJDK = FAGMGGJEEDO.JBLBJGKNJDK;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.NOHGJOLBDLP != 0)
			{
				NOHGJOLBDLP = FAGMGGJEEDO.NOHGJOLBDLP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (DHAFFJNMHLN != 0)
		{
			num ^= DHAFFJNMHLN.GetHashCode();
		}
		if (GKEJLABDEEK != 0)
		{
			num ^= GKEJLABDEEK.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (AJFKKEOIKJA != 0)
		{
			num ^= AJFKKEOIKJA.GetHashCode();
		}
		if (JBLBJGKNJDK != 0)
		{
			num ^= JBLBJGKNJDK.GetHashCode();
		}
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NOHGJOLBDLP != 0)
		{
			num ^= NOHGJOLBDLP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (DHAFFJNMHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHAFFJNMHLN);
		}
		if (GKEJLABDEEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKEJLABDEEK);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (AJFKKEOIKJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKKEOIKJA);
		}
		if (JBLBJGKNJDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBLBJGKNJDK);
		}
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (GKEJLABDEEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GKEJLABDEEK);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (JBLBJGKNJDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JBLBJGKNJDK);
		}
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGCKALMLIMK(HGCKALMLIMK FAGMGGJEEDO)
		: this()
	{
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		DGHLBIPJKKG = FAGMGGJEEDO.DGHLBIPJKKG;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		OJJLAHGIOFJ = FAGMGGJEEDO.OJJLAHGIOFJ;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		NLIOFEIPMNP = FAGMGGJEEDO.NLIOFEIPMNP;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGCKALMLIMK Clone()
	{
		return new HGCKALMLIMK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGCKALMLIMK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HGCKALMLIMK FAGMGGJEEDO)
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
		if (DHAFFJNMHLN != FAGMGGJEEDO.DHAFFJNMHLN)
		{
			return false;
		}
		if (GKEJLABDEEK != FAGMGGJEEDO.GKEJLABDEEK)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
		{
			return false;
		}
		if (JBLBJGKNJDK != FAGMGGJEEDO.JBLBJGKNJDK)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (NOHGJOLBDLP != FAGMGGJEEDO.NOHGJOLBDLP)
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
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PPPBHNNFAHA = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GKEJLABDEEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JBLBJGKNJDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MAAHNFPPCKM = (CKDAPIHINHK)NJLELAOLJLP.ReadEnum();
				break;
			case 72u:
				NOHGJOLBDLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGCKALMLIMK()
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
