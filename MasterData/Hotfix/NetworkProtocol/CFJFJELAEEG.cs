using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CFJFJELAEEG : IMessage<CFJFJELAEEG>, IMessage, IEquatable<CFJFJELAEEG>, IDeepCloneable<CFJFJELAEEG>, IBufferMessage
{
	private static readonly MessageParser<CFJFJELAEEG> MMNJJHHIGGP = new MessageParser<CFJFJELAEEG>(() => new CFJFJELAEEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int KENONGHDBAP = 2;

	private uint FNMFCMADMCE;

	public const int PMKFGMNOHNA = 3;

	private uint BOPJJMDPJNJ;

	public const int LPDMKABEHLJ = 4;

	private uint PPEKMLDDNND;

	public const int CIMMPHGJGBA = 5;

	private uint FPBODCHCDFF;

	public const int PNLLOICBHAO = 6;

	private uint OJJLAHGIOFJ;

	public const int MGOBGABJPAH = 7;

	private uint ECDFHGINCPC;

	public const int FEHNCCILMBE = 8;

	private uint NLIOFEIPMNP;

	public const int ANIBGPOIPIC = 9;

	private uint GIIAAPGDIME;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CFJFJELAEEG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(188);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint BAHBPMFMOFJ
	{
		get
		{
			return FNMFCMADMCE;
		}
		set
		{
			FNMFCMADMCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FPKMFENGMCB
	{
		get
		{
			return BOPJJMDPJNJ;
		}
		set
		{
			BOPJJMDPJNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFJFJELAEEG Clone()
	{
		return new CFJFJELAEEG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFJFJELAEEG()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (BAHBPMFMOFJ != 0)
		{
			num ^= BAHBPMFMOFJ.GetHashCode();
		}
		if (FPKMFENGMCB != 0)
		{
			num ^= FPKMFENGMCB.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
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
		if (JBLBJGKNJDK != 0)
		{
			num ^= JBLBJGKNJDK.GetHashCode();
		}
		if (AJFKKEOIKJA != 0)
		{
			num ^= AJFKKEOIKJA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFJFJELAEEG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CFJFJELAEEG FAGMGGJEEDO)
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
		if (BAHBPMFMOFJ != FAGMGGJEEDO.BAHBPMFMOFJ)
		{
			return false;
		}
		if (FPKMFENGMCB != FAGMGGJEEDO.FPKMFENGMCB)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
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
		if (JBLBJGKNJDK != FAGMGGJEEDO.JBLBJGKNJDK)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CFJFJELAEEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.BAHBPMFMOFJ != 0)
			{
				BAHBPMFMOFJ = FAGMGGJEEDO.BAHBPMFMOFJ;
			}
			if (FAGMGGJEEDO.FPKMFENGMCB != 0)
			{
				FPKMFENGMCB = FAGMGGJEEDO.FPKMFENGMCB;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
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
			if (FAGMGGJEEDO.JBLBJGKNJDK != 0)
			{
				JBLBJGKNJDK = FAGMGGJEEDO.JBLBJGKNJDK;
			}
			if (FAGMGGJEEDO.AJFKKEOIKJA != 0)
			{
				AJFKKEOIKJA = FAGMGGJEEDO.AJFKKEOIKJA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFJFJELAEEG(CFJFJELAEEG FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
		BOPJJMDPJNJ = FAGMGGJEEDO.BOPJJMDPJNJ;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		OJJLAHGIOFJ = FAGMGGJEEDO.OJJLAHGIOFJ;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		NLIOFEIPMNP = FAGMGGJEEDO.NLIOFEIPMNP;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BAHBPMFMOFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FPKMFENGMCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GKEJLABDEEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JBLBJGKNJDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (BAHBPMFMOFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMFENGMCB);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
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
		if (JBLBJGKNJDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBLBJGKNJDK);
		}
		if (AJFKKEOIKJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKKEOIKJA);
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
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (BAHBPMFMOFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPKMFENGMCB);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (GKEJLABDEEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GKEJLABDEEK);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JBLBJGKNJDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JBLBJGKNJDK);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
