using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BHBECKPLMBF : IMessage<BHBECKPLMBF>, IMessage, IEquatable<BHBECKPLMBF>, IDeepCloneable<BHBECKPLMBF>, IBufferMessage
{
	private static readonly MessageParser<BHBECKPLMBF> MMNJJHHIGGP = new MessageParser<BHBECKPLMBF>(() => new BHBECKPLMBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AMIFJBPKCCL = 1;

	private GDMJGFANEAM NIDMLFGGAOL;

	public const int NFIMKOCLOPE = 2;

	private FPNOGMGDHMM NIGMFLPJKHF;

	public const int PMAAPNJJNGE = 3;

	private long OBDNOOOCDFE;

	public const int HKMJLLCBCMF = 4;

	private uint GCIKLJEAOFI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BHBECKPLMBF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDMJGFANEAM PGAEONFLLNP
	{
		get
		{
			return NIDMLFGGAOL;
		}
		set
		{
			NIDMLFGGAOL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPNOGMGDHMM BLHALMIBDOJ
	{
		get
		{
			return NIGMFLPJKHF;
		}
		set
		{
			NIGMFLPJKHF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ABHHMJGPKNF
	{
		get
		{
			return GCIKLJEAOFI;
		}
		set
		{
			GCIKLJEAOFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIDMLFGGAOL != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PGAEONFLLNP);
		}
		if (NIGMFLPJKHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BLHALMIBDOJ);
		}
		if (JOGLHHDALBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(JOGLHHDALBE);
		}
		if (ABHHMJGPKNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ABHHMJGPKNF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHBECKPLMBF()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHBECKPLMBF);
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
		if (NIDMLFGGAOL != null)
		{
			num ^= PGAEONFLLNP.GetHashCode();
		}
		if (NIGMFLPJKHF != null)
		{
			num ^= BLHALMIBDOJ.GetHashCode();
		}
		if (JOGLHHDALBE != 0L)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (ABHHMJGPKNF != 0)
		{
			num ^= ABHHMJGPKNF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BHBECKPLMBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PGAEONFLLNP, FAGMGGJEEDO.PGAEONFLLNP))
		{
			return false;
		}
		if (!object.Equals(BLHALMIBDOJ, FAGMGGJEEDO.BLHALMIBDOJ))
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (ABHHMJGPKNF != FAGMGGJEEDO.ABHHMJGPKNF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHBECKPLMBF(BHBECKPLMBF FAGMGGJEEDO)
		: this()
	{
		NIDMLFGGAOL = ((FAGMGGJEEDO.NIDMLFGGAOL != null) ? FAGMGGJEEDO.NIDMLFGGAOL.Clone() : null);
		NIGMFLPJKHF = ((FAGMGGJEEDO.NIGMFLPJKHF != null) ? FAGMGGJEEDO.NIGMFLPJKHF.Clone() : null);
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		GCIKLJEAOFI = FAGMGGJEEDO.GCIKLJEAOFI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BHBECKPLMBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIDMLFGGAOL != null)
		{
			if (NIDMLFGGAOL == null)
			{
				PGAEONFLLNP = new GDMJGFANEAM();
			}
			PGAEONFLLNP.MergeFrom(FAGMGGJEEDO.PGAEONFLLNP);
		}
		if (FAGMGGJEEDO.NIGMFLPJKHF != null)
		{
			if (NIGMFLPJKHF == null)
			{
				BLHALMIBDOJ = new FPNOGMGDHMM();
			}
			BLHALMIBDOJ.MergeFrom(FAGMGGJEEDO.BLHALMIBDOJ);
		}
		if (FAGMGGJEEDO.JOGLHHDALBE != 0L)
		{
			JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
		}
		if (FAGMGGJEEDO.ABHHMJGPKNF != 0)
		{
			ABHHMJGPKNF = FAGMGGJEEDO.ABHHMJGPKNF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHBECKPLMBF Clone()
	{
		return new BHBECKPLMBF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NIDMLFGGAOL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGAEONFLLNP);
		}
		if (NIGMFLPJKHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BLHALMIBDOJ);
		}
		if (JOGLHHDALBE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JOGLHHDALBE);
		}
		if (ABHHMJGPKNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABHHMJGPKNF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
				if (NIDMLFGGAOL == null)
				{
					PGAEONFLLNP = new GDMJGFANEAM();
				}
				NJLELAOLJLP.ReadMessage(PGAEONFLLNP);
				break;
			case 18u:
				if (NIGMFLPJKHF == null)
				{
					BLHALMIBDOJ = new FPNOGMGDHMM();
				}
				NJLELAOLJLP.ReadMessage(BLHALMIBDOJ);
				break;
			case 24u:
				JOGLHHDALBE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				ABHHMJGPKNF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
