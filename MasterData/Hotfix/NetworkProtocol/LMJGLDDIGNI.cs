using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LMJGLDDIGNI : IMessage<LMJGLDDIGNI>, IMessage, IEquatable<LMJGLDDIGNI>, IDeepCloneable<LMJGLDDIGNI>, IBufferMessage
{
	private static readonly MessageParser<LMJGLDDIGNI> MMNJJHHIGGP = new MessageParser<LMJGLDDIGNI>(() => new LMJGLDDIGNI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CIMMPHGJGBA = 1;

	private uint FPBODCHCDFF;

	public const int PNLLOICBHAO = 2;

	private uint OJJLAHGIOFJ;

	public const int MGOBGABJPAH = 3;

	private uint ECDFHGINCPC;

	public const int FEHNCCILMBE = 4;

	private uint NLIOFEIPMNP;

	public const int ANIBGPOIPIC = 5;

	private uint GIIAAPGDIME;

	public const int AHGIGIBIHKI = 6;

	private CKDAPIHINHK KMDBELGPELP;

	public const int HANHMELMOAB = 7;

	private uint OGOGNEBEBMP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LMJGLDDIGNI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public CKDAPIHINHK LCHOFNCHLGE
	{
		get
		{
			return KMDBELGPELP;
		}
		set
		{
			KMDBELGPELP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FGEKFKPFBBB
	{
		get
		{
			return OGOGNEBEBMP;
		}
		set
		{
			OGOGNEBEBMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (JBLBJGKNJDK != 0)
		{
			num ^= JBLBJGKNJDK.GetHashCode();
		}
		if (AJFKKEOIKJA != 0)
		{
			num ^= AJFKKEOIKJA.GetHashCode();
		}
		if (LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
		{
			num ^= LCHOFNCHLGE.GetHashCode();
		}
		if (FGEKFKPFBBB != 0)
		{
			num ^= FGEKFKPFBBB.GetHashCode();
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
	public void MergeFrom(LMJGLDDIGNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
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
			if (FAGMGGJEEDO.JBLBJGKNJDK != 0)
			{
				JBLBJGKNJDK = FAGMGGJEEDO.JBLBJGKNJDK;
			}
			if (FAGMGGJEEDO.AJFKKEOIKJA != 0)
			{
				AJFKKEOIKJA = FAGMGGJEEDO.AJFKKEOIKJA;
			}
			if (FAGMGGJEEDO.LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
			{
				LCHOFNCHLGE = FAGMGGJEEDO.LCHOFNCHLGE;
			}
			if (FAGMGGJEEDO.FGEKFKPFBBB != 0)
			{
				FGEKFKPFBBB = FAGMGGJEEDO.FGEKFKPFBBB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMJGLDDIGNI(LMJGLDDIGNI FAGMGGJEEDO)
		: this()
	{
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		OJJLAHGIOFJ = FAGMGGJEEDO.OJJLAHGIOFJ;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		NLIOFEIPMNP = FAGMGGJEEDO.NLIOFEIPMNP;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		KMDBELGPELP = FAGMGGJEEDO.KMDBELGPELP;
		OGOGNEBEBMP = FAGMGGJEEDO.OGOGNEBEBMP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (GKEJLABDEEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GKEJLABDEEK);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JBLBJGKNJDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JBLBJGKNJDK);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)LCHOFNCHLGE);
		}
		if (FGEKFKPFBBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FGEKFKPFBBB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GKEJLABDEEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JBLBJGKNJDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LCHOFNCHLGE = (CKDAPIHINHK)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				FGEKFKPFBBB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMJGLDDIGNI Clone()
	{
		return new LMJGLDDIGNI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMJGLDDIGNI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LMJGLDDIGNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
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
		if (JBLBJGKNJDK != FAGMGGJEEDO.JBLBJGKNJDK)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
		{
			return false;
		}
		if (LCHOFNCHLGE != FAGMGGJEEDO.LCHOFNCHLGE)
		{
			return false;
		}
		if (FGEKFKPFBBB != FAGMGGJEEDO.FGEKFKPFBBB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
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
		if (JBLBJGKNJDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBLBJGKNJDK);
		}
		if (AJFKKEOIKJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKKEOIKJA);
		}
		if (LCHOFNCHLGE != CKDAPIHINHK.NoneNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LCHOFNCHLGE);
		}
		if (FGEKFKPFBBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGEKFKPFBBB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMJGLDDIGNI()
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
