using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EKDOALDAGJH : IMessage<EKDOALDAGJH>, IMessage, IEquatable<EKDOALDAGJH>, IDeepCloneable<EKDOALDAGJH>, IBufferMessage
{
	private static readonly MessageParser<EKDOALDAGJH> MMNJJHHIGGP = new MessageParser<EKDOALDAGJH>(() => new EKDOALDAGJH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPAIDEHNNOE = 1;

	private LEJCNIMGMDP HEDNAEGBNCD;

	public const int PJMDAACLLLI = 2;

	private uint BOIFIBIGJHD;

	public const int OIOIAIJKDPD = 3;

	private uint PBIAOLFIJOP;

	public const int DMBLANODMLL = 4;

	private uint AKOBLLEIPPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EKDOALDAGJH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(63);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEJCNIMGMDP KKAGCEPDGJI
	{
		get
		{
			return HEDNAEGBNCD;
		}
		set
		{
			HEDNAEGBNCD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CDMPNDFNAMH
	{
		get
		{
			return BOIFIBIGJHD;
		}
		set
		{
			BOIFIBIGJHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKDOALDAGJH Clone()
	{
		return new EKDOALDAGJH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKDOALDAGJH()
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
				KKAGCEPDGJI = (LEJCNIMGMDP)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				CDMPNDFNAMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KKAGCEPDGJI != LEJCNIMGMDP.PoNone)
		{
			num ^= KKAGCEPDGJI.GetHashCode();
		}
		if (CDMPNDFNAMH != 0)
		{
			num ^= CDMPNDFNAMH.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EKDOALDAGJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KKAGCEPDGJI != LEJCNIMGMDP.PoNone)
			{
				KKAGCEPDGJI = FAGMGGJEEDO.KKAGCEPDGJI;
			}
			if (FAGMGGJEEDO.CDMPNDFNAMH != 0)
			{
				CDMPNDFNAMH = FAGMGGJEEDO.CDMPNDFNAMH;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.MBDABOECGJH != 0)
			{
				MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KKAGCEPDGJI != LEJCNIMGMDP.PoNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KKAGCEPDGJI);
		}
		if (CDMPNDFNAMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDMPNDFNAMH);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKDOALDAGJH(EKDOALDAGJH FAGMGGJEEDO)
		: this()
	{
		HEDNAEGBNCD = FAGMGGJEEDO.HEDNAEGBNCD;
		BOIFIBIGJHD = FAGMGGJEEDO.BOIFIBIGJHD;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EKDOALDAGJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KKAGCEPDGJI != FAGMGGJEEDO.KKAGCEPDGJI)
		{
			return false;
		}
		if (CDMPNDFNAMH != FAGMGGJEEDO.CDMPNDFNAMH)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KKAGCEPDGJI != LEJCNIMGMDP.PoNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)KKAGCEPDGJI);
		}
		if (CDMPNDFNAMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CDMPNDFNAMH);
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
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKDOALDAGJH);
	}
}
