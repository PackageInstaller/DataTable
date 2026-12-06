using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GMLHOAHBIPB : IMessage<GMLHOAHBIPB>, IMessage, IEquatable<GMLHOAHBIPB>, IDeepCloneable<GMLHOAHBIPB>, IBufferMessage
{
	private static readonly MessageParser<GMLHOAHBIPB> MMNJJHHIGGP = new MessageParser<GMLHOAHBIPB>(() => new GMLHOAHBIPB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int GFDJCHHCLPO = 2;

	private int DCGPAAJHMOO;

	public const int KKFJFFJGBML = 3;

	private int FKAIFHEAPMO;

	public const int BHODCKJAOPK = 4;

	private int DMFNPBAKIGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GMLHOAHBIPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(47);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int HFGLBPFJAHK
	{
		get
		{
			return DCGPAAJHMOO;
		}
		set
		{
			DCGPAAJHMOO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PNLGLJCACPE
	{
		get
		{
			return FKAIFHEAPMO;
		}
		set
		{
			FKAIFHEAPMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JCCIOMCKNOH
	{
		get
		{
			return DMFNPBAKIGD;
		}
		set
		{
			DMFNPBAKIGD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GMLHOAHBIPB Clone()
	{
		return new GMLHOAHBIPB(this);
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				HFGLBPFJAHK = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				PNLGLJCACPE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JCCIOMCKNOH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMLHOAHBIPB(GMLHOAHBIPB FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		DCGPAAJHMOO = FAGMGGJEEDO.DCGPAAJHMOO;
		FKAIFHEAPMO = FAGMGGJEEDO.FKAIFHEAPMO;
		DMFNPBAKIGD = FAGMGGJEEDO.DMFNPBAKIGD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GMLHOAHBIPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (HFGLBPFJAHK != FAGMGGJEEDO.HFGLBPFJAHK)
		{
			return false;
		}
		if (PNLGLJCACPE != FAGMGGJEEDO.PNLGLJCACPE)
		{
			return false;
		}
		if (JCCIOMCKNOH != FAGMGGJEEDO.JCCIOMCKNOH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (HFGLBPFJAHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(HFGLBPFJAHK);
		}
		if (PNLGLJCACPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PNLGLJCACPE);
		}
		if (JCCIOMCKNOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JCCIOMCKNOH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMLHOAHBIPB()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GMLHOAHBIPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.HFGLBPFJAHK != 0)
			{
				HFGLBPFJAHK = FAGMGGJEEDO.HFGLBPFJAHK;
			}
			if (FAGMGGJEEDO.PNLGLJCACPE != 0)
			{
				PNLGLJCACPE = FAGMGGJEEDO.PNLGLJCACPE;
			}
			if (FAGMGGJEEDO.JCCIOMCKNOH != 0)
			{
				JCCIOMCKNOH = FAGMGGJEEDO.JCCIOMCKNOH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (HFGLBPFJAHK != 0)
		{
			num ^= HFGLBPFJAHK.GetHashCode();
		}
		if (PNLGLJCACPE != 0)
		{
			num ^= PNLGLJCACPE.GetHashCode();
		}
		if (JCCIOMCKNOH != 0)
		{
			num ^= JCCIOMCKNOH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (HFGLBPFJAHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HFGLBPFJAHK);
		}
		if (PNLGLJCACPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNLGLJCACPE);
		}
		if (JCCIOMCKNOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JCCIOMCKNOH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMLHOAHBIPB);
	}
}
