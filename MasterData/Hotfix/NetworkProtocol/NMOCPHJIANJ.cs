using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NMOCPHJIANJ : IMessage<NMOCPHJIANJ>, IMessage, IEquatable<NMOCPHJIANJ>, IDeepCloneable<NMOCPHJIANJ>, IBufferMessage
{
	private static readonly MessageParser<NMOCPHJIANJ> MMNJJHHIGGP = new MessageParser<NMOCPHJIANJ>(() => new NMOCPHJIANJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int PCOHKLDAGIG = 2;

	private ulong MNJKIFFDCGF;

	public const int MCJLHABKOHJ = 3;

	private MPCCEHMBGDB PCHPJPFJAOI;

	public const int CCOCMPEFCKL = 4;

	private NMFBEEKMLHC NCHDFFHFDIF;

	public const int LKPBJFDBGIJ = 5;

	private CCNBEBOHKBJ BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NMOCPHJIANJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPCCEHMBGDB KBMILJLBKOH
	{
		get
		{
			return PCHPJPFJAOI;
		}
		set
		{
			PCHPJPFJAOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMFBEEKMLHC AKPDIFDDPGD
	{
		get
		{
			return NCHDFFHFDIF;
		}
		set
		{
			NCHDFFHFDIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCNBEBOHKBJ NNLNCDFHMCM
	{
		get
		{
			return BBNALJPIKLN;
		}
		set
		{
			BBNALJPIKLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMOCPHJIANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (!object.Equals(KBMILJLBKOH, FAGMGGJEEDO.KBMILJLBKOH))
		{
			return false;
		}
		if (!object.Equals(AKPDIFDDPGD, FAGMGGJEEDO.AKPDIFDDPGD))
		{
			return false;
		}
		if (!object.Equals(NNLNCDFHMCM, FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				if (PCHPJPFJAOI == null)
				{
					KBMILJLBKOH = new MPCCEHMBGDB();
				}
				NJLELAOLJLP.ReadMessage(KBMILJLBKOH);
				break;
			case 34u:
				if (NCHDFFHFDIF == null)
				{
					AKPDIFDDPGD = new NMFBEEKMLHC();
				}
				NJLELAOLJLP.ReadMessage(AKPDIFDDPGD);
				break;
			case 42u:
				if (BBNALJPIKLN == null)
				{
					NNLNCDFHMCM = new CCNBEBOHKBJ();
				}
				NJLELAOLJLP.ReadMessage(NNLNCDFHMCM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMOCPHJIANJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (IAFJDOGNNLM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(IAFJDOGNNLM);
		}
		if (PCHPJPFJAOI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KBMILJLBKOH);
		}
		if (NCHDFFHFDIF != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(AKPDIFDDPGD);
		}
		if (BBNALJPIKLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NNLNCDFHMCM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMOCPHJIANJ Clone()
	{
		return new NMOCPHJIANJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (IAFJDOGNNLM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IAFJDOGNNLM);
		}
		if (PCHPJPFJAOI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBMILJLBKOH);
		}
		if (NCHDFFHFDIF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKPDIFDDPGD);
		}
		if (BBNALJPIKLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNLNCDFHMCM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMOCPHJIANJ(NMOCPHJIANJ FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		PCHPJPFJAOI = ((FAGMGGJEEDO.PCHPJPFJAOI != null) ? FAGMGGJEEDO.PCHPJPFJAOI.Clone() : null);
		NCHDFFHFDIF = ((FAGMGGJEEDO.NCHDFFHFDIF != null) ? FAGMGGJEEDO.NCHDFFHFDIF.Clone() : null);
		BBNALJPIKLN = ((FAGMGGJEEDO.BBNALJPIKLN != null) ? FAGMGGJEEDO.BBNALJPIKLN.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NMOCPHJIANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.IAFJDOGNNLM != 0L)
		{
			IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
		}
		if (FAGMGGJEEDO.PCHPJPFJAOI != null)
		{
			if (PCHPJPFJAOI == null)
			{
				KBMILJLBKOH = new MPCCEHMBGDB();
			}
			KBMILJLBKOH.MergeFrom(FAGMGGJEEDO.KBMILJLBKOH);
		}
		if (FAGMGGJEEDO.NCHDFFHFDIF != null)
		{
			if (NCHDFFHFDIF == null)
			{
				AKPDIFDDPGD = new NMFBEEKMLHC();
			}
			AKPDIFDDPGD.MergeFrom(FAGMGGJEEDO.AKPDIFDDPGD);
		}
		if (FAGMGGJEEDO.BBNALJPIKLN != null)
		{
			if (BBNALJPIKLN == null)
			{
				NNLNCDFHMCM = new CCNBEBOHKBJ();
			}
			NNLNCDFHMCM.MergeFrom(FAGMGGJEEDO.NNLNCDFHMCM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (IAFJDOGNNLM != 0L)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		if (PCHPJPFJAOI != null)
		{
			num ^= KBMILJLBKOH.GetHashCode();
		}
		if (NCHDFFHFDIF != null)
		{
			num ^= AKPDIFDDPGD.GetHashCode();
		}
		if (BBNALJPIKLN != null)
		{
			num ^= NNLNCDFHMCM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMOCPHJIANJ()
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
