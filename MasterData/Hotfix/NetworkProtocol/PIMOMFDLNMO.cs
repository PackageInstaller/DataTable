using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PIMOMFDLNMO : IMessage<PIMOMFDLNMO>, IMessage, IEquatable<PIMOMFDLNMO>, IDeepCloneable<PIMOMFDLNMO>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class BCBDBPMGCNN
	{
		public enum HPJFNPCGOLI
		{
			[OriginalName("opState_none")]
			None,
			[OriginalName("opState_agree")]
			Agree,
			[OriginalName("opstate_reject")]
			Reject
		}
	}

	private static readonly MessageParser<PIMOMFDLNMO> MMNJJHHIGGP = new MessageParser<PIMOMFDLNMO>(() => new PIMOMFDLNMO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NPLDAGIPMHO = 1;

	private ulong LOGJHFKHMBL;

	public const int DEJNLMFNHAG = 2;

	private IPODFDGJIFP EINPJDDJNGF;

	public const int AFAHGDDEMHD = 3;

	private BCBDBPMGCNN.HPJFNPCGOLI OHFEHAPNGJM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PIMOMFDLNMO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPODFDGJIFP APEADKEAOKF
	{
		get
		{
			return EINPJDDJNGF;
		}
		set
		{
			EINPJDDJNGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCBDBPMGCNN.HPJFNPCGOLI JHOIKBGPPNG
	{
		get
		{
			return OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (EINPJDDJNGF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(APEADKEAOKF);
		}
		if (JHOIKBGPPNG != BCBDBPMGCNN.HPJFNPCGOLI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JHOIKBGPPNG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PIMOMFDLNMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (!object.Equals(APEADKEAOKF, FAGMGGJEEDO.APEADKEAOKF))
		{
			return false;
		}
		if (JHOIKBGPPNG != FAGMGGJEEDO.JHOIKBGPPNG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIMOMFDLNMO(PIMOMFDLNMO FAGMGGJEEDO)
		: this()
	{
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		EINPJDDJNGF = ((FAGMGGJEEDO.EINPJDDJNGF != null) ? FAGMGGJEEDO.EINPJDDJNGF.Clone() : null);
		OHFEHAPNGJM = FAGMGGJEEDO.OHFEHAPNGJM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (EINPJDDJNGF != null)
		{
			num ^= APEADKEAOKF.GetHashCode();
		}
		if (JHOIKBGPPNG != BCBDBPMGCNN.HPJFNPCGOLI.None)
		{
			num ^= JHOIKBGPPNG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PIMOMFDLNMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
		{
			JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
		}
		if (FAGMGGJEEDO.EINPJDDJNGF != null)
		{
			if (EINPJDDJNGF == null)
			{
				APEADKEAOKF = new IPODFDGJIFP();
			}
			APEADKEAOKF.MergeFrom(FAGMGGJEEDO.APEADKEAOKF);
		}
		if (FAGMGGJEEDO.JHOIKBGPPNG != BCBDBPMGCNN.HPJFNPCGOLI.None)
		{
			JHOIKBGPPNG = FAGMGGJEEDO.JHOIKBGPPNG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIMOMFDLNMO()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIMOMFDLNMO);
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
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (EINPJDDJNGF == null)
				{
					APEADKEAOKF = new IPODFDGJIFP();
				}
				NJLELAOLJLP.ReadMessage(APEADKEAOKF);
				break;
			case 24u:
				JHOIKBGPPNG = (BCBDBPMGCNN.HPJFNPCGOLI)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIMOMFDLNMO Clone()
	{
		return new PIMOMFDLNMO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (EINPJDDJNGF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(APEADKEAOKF);
		}
		if (JHOIKBGPPNG != BCBDBPMGCNN.HPJFNPCGOLI.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)JHOIKBGPPNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
