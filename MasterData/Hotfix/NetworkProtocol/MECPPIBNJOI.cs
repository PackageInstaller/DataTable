using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MECPPIBNJOI : IMessage<MECPPIBNJOI>, IMessage, IEquatable<MECPPIBNJOI>, IDeepCloneable<MECPPIBNJOI>, IBufferMessage
{
	private static readonly MessageParser<MECPPIBNJOI> MMNJJHHIGGP = new MessageParser<MECPPIBNJOI>(() => new MECPPIBNJOI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IFDGBIKAIDP = 1;

	private uint ECGNGHNHPJI;

	public const int OCGKGIFAKHL = 2;

	private uint JMIIJKIPGDE;

	public const int PDLDAKNFEJM = 3;

	private uint EAIOBFBBAIF;

	public const int MCNFMGGCJDP = 4;

	private uint JCBBBKEGEJP;

	public const int BPODPGEFEEB = 5;

	private uint EKCHKLOEMMP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MECPPIBNJOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(33);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DEBOJCLKHCC
	{
		get
		{
			return JMIIJKIPGDE;
		}
		set
		{
			JMIIJKIPGDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JDPOJMCJMMI
	{
		get
		{
			return EAIOBFBBAIF;
		}
		set
		{
			EAIOBFBBAIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ENKNOGIPFIN
	{
		get
		{
			return JCBBBKEGEJP;
		}
		set
		{
			JCBBBKEGEJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NBPNBAICLJI
	{
		get
		{
			return EKCHKLOEMMP;
		}
		set
		{
			EKCHKLOEMMP = value;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MECPPIBNJOI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MECPPIBNJOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.DEBOJCLKHCC != 0)
			{
				DEBOJCLKHCC = FAGMGGJEEDO.DEBOJCLKHCC;
			}
			if (FAGMGGJEEDO.JDPOJMCJMMI != 0)
			{
				JDPOJMCJMMI = FAGMGGJEEDO.JDPOJMCJMMI;
			}
			if (FAGMGGJEEDO.ENKNOGIPFIN != 0)
			{
				ENKNOGIPFIN = FAGMGGJEEDO.ENKNOGIPFIN;
			}
			if (FAGMGGJEEDO.NBPNBAICLJI != 0)
			{
				NBPNBAICLJI = FAGMGGJEEDO.NBPNBAICLJI;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MECPPIBNJOI Clone()
	{
		return new MECPPIBNJOI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (DEBOJCLKHCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DEBOJCLKHCC);
		}
		if (JDPOJMCJMMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JDPOJMCJMMI);
		}
		if (ENKNOGIPFIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ENKNOGIPFIN);
		}
		if (NBPNBAICLJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NBPNBAICLJI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MECPPIBNJOI()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (DEBOJCLKHCC != 0)
		{
			num ^= DEBOJCLKHCC.GetHashCode();
		}
		if (JDPOJMCJMMI != 0)
		{
			num ^= JDPOJMCJMMI.GetHashCode();
		}
		if (ENKNOGIPFIN != 0)
		{
			num ^= ENKNOGIPFIN.GetHashCode();
		}
		if (NBPNBAICLJI != 0)
		{
			num ^= NBPNBAICLJI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MECPPIBNJOI(MECPPIBNJOI FAGMGGJEEDO)
		: this()
	{
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		JMIIJKIPGDE = FAGMGGJEEDO.JMIIJKIPGDE;
		EAIOBFBBAIF = FAGMGGJEEDO.EAIOBFBBAIF;
		JCBBBKEGEJP = FAGMGGJEEDO.JCBBBKEGEJP;
		EKCHKLOEMMP = FAGMGGJEEDO.EKCHKLOEMMP;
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
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DEBOJCLKHCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JDPOJMCJMMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ENKNOGIPFIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NBPNBAICLJI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MECPPIBNJOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (DEBOJCLKHCC != FAGMGGJEEDO.DEBOJCLKHCC)
		{
			return false;
		}
		if (JDPOJMCJMMI != FAGMGGJEEDO.JDPOJMCJMMI)
		{
			return false;
		}
		if (ENKNOGIPFIN != FAGMGGJEEDO.ENKNOGIPFIN)
		{
			return false;
		}
		if (NBPNBAICLJI != FAGMGGJEEDO.NBPNBAICLJI)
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
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (DEBOJCLKHCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEBOJCLKHCC);
		}
		if (JDPOJMCJMMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDPOJMCJMMI);
		}
		if (ENKNOGIPFIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENKNOGIPFIN);
		}
		if (NBPNBAICLJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBPNBAICLJI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
