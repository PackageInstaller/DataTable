using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OIHFCFDHHEC : IMessage<OIHFCFDHHEC>, IMessage, IEquatable<OIHFCFDHHEC>, IDeepCloneable<OIHFCFDHHEC>, IBufferMessage
{
	private static readonly MessageParser<OIHFCFDHHEC> MMNJJHHIGGP = new MessageParser<OIHFCFDHHEC>(() => new OIHFCFDHHEC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IKNEEEAOKEP = 1;

	private uint CHGEHNNNMOI;

	public const int MHHKILOMFBJ = 2;

	private uint NEOACBFGOHF;

	public const int HOPOKPJAIOA = 3;

	private uint HLMGMDIFHNL;

	public const int MMKBBOIIDCA = 4;

	private uint INDKKFNIHGO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OIHFCFDHHEC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(60);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint INOJGDPNGII
	{
		get
		{
			return CHGEHNNNMOI;
		}
		set
		{
			CHGEHNNNMOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PIILCHFAHOF
	{
		get
		{
			return NEOACBFGOHF;
		}
		set
		{
			NEOACBFGOHF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint COPPLGGBDGL
	{
		get
		{
			return HLMGMDIFHNL;
		}
		set
		{
			HLMGMDIFHNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LBHKEIPAPOM
	{
		get
		{
			return INDKKFNIHGO;
		}
		set
		{
			INDKKFNIHGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (INOJGDPNGII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INOJGDPNGII);
		}
		if (PIILCHFAHOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PIILCHFAHOF);
		}
		if (COPPLGGBDGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(COPPLGGBDGL);
		}
		if (LBHKEIPAPOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBHKEIPAPOM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIHFCFDHHEC Clone()
	{
		return new OIHFCFDHHEC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIHFCFDHHEC(OIHFCFDHHEC FAGMGGJEEDO)
		: this()
	{
		CHGEHNNNMOI = FAGMGGJEEDO.CHGEHNNNMOI;
		NEOACBFGOHF = FAGMGGJEEDO.NEOACBFGOHF;
		HLMGMDIFHNL = FAGMGGJEEDO.HLMGMDIFHNL;
		INDKKFNIHGO = FAGMGGJEEDO.INDKKFNIHGO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OIHFCFDHHEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (INOJGDPNGII != FAGMGGJEEDO.INOJGDPNGII)
		{
			return false;
		}
		if (PIILCHFAHOF != FAGMGGJEEDO.PIILCHFAHOF)
		{
			return false;
		}
		if (COPPLGGBDGL != FAGMGGJEEDO.COPPLGGBDGL)
		{
			return false;
		}
		if (LBHKEIPAPOM != FAGMGGJEEDO.LBHKEIPAPOM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIHFCFDHHEC()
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
		if (INOJGDPNGII != 0)
		{
			num ^= INOJGDPNGII.GetHashCode();
		}
		if (PIILCHFAHOF != 0)
		{
			num ^= PIILCHFAHOF.GetHashCode();
		}
		if (COPPLGGBDGL != 0)
		{
			num ^= COPPLGGBDGL.GetHashCode();
		}
		if (LBHKEIPAPOM != 0)
		{
			num ^= LBHKEIPAPOM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (INOJGDPNGII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(INOJGDPNGII);
		}
		if (PIILCHFAHOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PIILCHFAHOF);
		}
		if (COPPLGGBDGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(COPPLGGBDGL);
		}
		if (LBHKEIPAPOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LBHKEIPAPOM);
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
				INOJGDPNGII = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PIILCHFAHOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				COPPLGGBDGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LBHKEIPAPOM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIHFCFDHHEC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OIHFCFDHHEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.INOJGDPNGII != 0)
			{
				INOJGDPNGII = FAGMGGJEEDO.INOJGDPNGII;
			}
			if (FAGMGGJEEDO.PIILCHFAHOF != 0)
			{
				PIILCHFAHOF = FAGMGGJEEDO.PIILCHFAHOF;
			}
			if (FAGMGGJEEDO.COPPLGGBDGL != 0)
			{
				COPPLGGBDGL = FAGMGGJEEDO.COPPLGGBDGL;
			}
			if (FAGMGGJEEDO.LBHKEIPAPOM != 0)
			{
				LBHKEIPAPOM = FAGMGGJEEDO.LBHKEIPAPOM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
