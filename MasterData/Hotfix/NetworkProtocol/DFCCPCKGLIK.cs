using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DFCCPCKGLIK : IMessage<DFCCPCKGLIK>, IMessage, IEquatable<DFCCPCKGLIK>, IDeepCloneable<DFCCPCKGLIK>, IBufferMessage
{
	private static readonly MessageParser<DFCCPCKGLIK> MMNJJHHIGGP = new MessageParser<DFCCPCKGLIK>(() => new DFCCPCKGLIK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int KENONGHDBAP = 2;

	private uint FNMFCMADMCE;

	public const int CIMMPHGJGBA = 3;

	private uint FPBODCHCDFF;

	public const int PNLLOICBHAO = 4;

	private uint OJJLAHGIOFJ;

	public const int MGOBGABJPAH = 5;

	private uint ECDFHGINCPC;

	public const int FEHNCCILMBE = 6;

	private uint NLIOFEIPMNP;

	public const int ANIBGPOIPIC = 7;

	private uint GIIAAPGDIME;

	public const int HOACFIIJANL = 8;

	private uint IFDIDKAAOJG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DFCCPCKGLIK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(186);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint MAAHNFPPCKM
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
		if (JBLBJGKNJDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JBLBJGKNJDK);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (MAAHNFPPCKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MAAHNFPPCKM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFCCPCKGLIK Clone()
	{
		return new DFCCPCKGLIK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFCCPCKGLIK(DFCCPCKGLIK FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		OJJLAHGIOFJ = FAGMGGJEEDO.OJJLAHGIOFJ;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		NLIOFEIPMNP = FAGMGGJEEDO.NLIOFEIPMNP;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (MAAHNFPPCKM != 0)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFCCPCKGLIK()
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
	public bool Equals(DFCCPCKGLIK FAGMGGJEEDO)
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
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GKEJLABDEEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JBLBJGKNJDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MAAHNFPPCKM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFCCPCKGLIK);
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
		if (BAHBPMFMOFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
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
		if (MAAHNFPPCKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAAHNFPPCKM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DFCCPCKGLIK FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.MAAHNFPPCKM != 0)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
