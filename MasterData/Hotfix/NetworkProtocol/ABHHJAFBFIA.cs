using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ABHHJAFBFIA : IMessage<ABHHJAFBFIA>, IMessage, IEquatable<ABHHJAFBFIA>, IDeepCloneable<ABHHJAFBFIA>, IBufferMessage
{
	private static readonly MessageParser<ABHHJAFBFIA> MMNJJHHIGGP = new MessageParser<ABHHJAFBFIA>(() => new ABHHJAFBFIA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int FBHJFMPKFJI = 2;

	private LKBDOPPDDPA LECGHCBBJJC;

	public const int OIOIAIJKDPD = 3;

	private uint PBIAOLFIJOP;

	public const int DMBLANODMLL = 4;

	private uint AKOBLLEIPPI;

	public const int CIMMPHGJGBA = 5;

	private uint FPBODCHCDFF;

	public const int BFOBFIJOFBJ = 6;

	private uint KEDIGHNJBOJ;

	public const int ANIBGPOIPIC = 7;

	private uint GIIAAPGDIME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ABHHJAFBFIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(84);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKBDOPPDDPA JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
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
	public uint DDJKOIBCEJK
	{
		get
		{
			return KEDIGHNJBOJ;
		}
		set
		{
			KEDIGHNJBOJ = value;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JJEIJPAPPME = (LKBDOPPDDPA)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DDJKOIBCEJK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABHHJAFBFIA(ABHHJAFBFIA FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		KEDIGHNJBOJ = FAGMGGJEEDO.KEDIGHNJBOJ;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (JJEIJPAPPME != LKBDOPPDDPA.GunIntimacyNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JJEIJPAPPME);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		if (DHAFFJNMHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHAFFJNMHLN);
		}
		if (DDJKOIBCEJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDJKOIBCEJK);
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
	public void MergeFrom(ABHHJAFBFIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.JJEIJPAPPME != LKBDOPPDDPA.GunIntimacyNone)
			{
				JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.MBDABOECGJH != 0)
			{
				MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
			}
			if (FAGMGGJEEDO.DHAFFJNMHLN != 0)
			{
				DHAFFJNMHLN = FAGMGGJEEDO.DHAFFJNMHLN;
			}
			if (FAGMGGJEEDO.DDJKOIBCEJK != 0)
			{
				DDJKOIBCEJK = FAGMGGJEEDO.DDJKOIBCEJK;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (JJEIJPAPPME != LKBDOPPDDPA.GunIntimacyNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)JJEIJPAPPME);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (DDJKOIBCEJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DDJKOIBCEJK);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public bool Equals(ABHHJAFBFIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		if (DHAFFJNMHLN != FAGMGGJEEDO.DHAFFJNMHLN)
		{
			return false;
		}
		if (DDJKOIBCEJK != FAGMGGJEEDO.DDJKOIBCEJK)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (JJEIJPAPPME != LKBDOPPDDPA.GunIntimacyNone)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (DHAFFJNMHLN != 0)
		{
			num ^= DHAFFJNMHLN.GetHashCode();
		}
		if (DDJKOIBCEJK != 0)
		{
			num ^= DDJKOIBCEJK.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ABHHJAFBFIA()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABHHJAFBFIA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABHHJAFBFIA Clone()
	{
		return new ABHHJAFBFIA(this);
	}
}
