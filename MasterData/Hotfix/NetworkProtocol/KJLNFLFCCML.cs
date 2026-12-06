using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KJLNFLFCCML : IMessage<KJLNFLFCCML>, IMessage, IEquatable<KJLNFLFCCML>, IDeepCloneable<KJLNFLFCCML>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KJLNFLFCCML> MMNJJHHIGGP = new MessageParser<KJLNFLFCCML>(() => new KJLNFLFCCML());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int AGKACFFOMEG = 2;

	private uint INNCKILGHPN;

	public const int ENGGNPHOBOL = 3;

	private IICHMKNFKGC PBHHHCMGFEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KJLNFLFCCML> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(47);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IICHMKNFKGC FEKJBCPAJJK
	{
		get
		{
			return PBHHHCMGFEF;
		}
		set
		{
			PBHHHCMGFEF = value;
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
	public KJLNFLFCCML(KJLNFLFCCML FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		PBHHHCMGFEF = ((FAGMGGJEEDO.PBHHHCMGFEF != null) ? FAGMGGJEEDO.PBHHHCMGFEF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJLNFLFCCML Clone()
	{
		return new KJLNFLFCCML(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJLNFLFCCML()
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

	public uint KGGCAEPMFHB()
	{
		return 20531u;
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
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (PBHHHCMGFEF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FEKJBCPAJJK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJLNFLFCCML);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (PBHHHCMGFEF != null)
		{
			num ^= FEKJBCPAJJK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KJLNFLFCCML FAGMGGJEEDO)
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
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (!object.Equals(FEKJBCPAJJK, FAGMGGJEEDO.FEKJBCPAJJK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KJLNFLFCCML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
		{
			BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
		}
		if (FAGMGGJEEDO.PBHHHCMGFEF != null)
		{
			if (PBHHHCMGFEF == null)
			{
				FEKJBCPAJJK = new IICHMKNFKGC();
			}
			FEKJBCPAJJK.MergeFrom(FAGMGGJEEDO.FEKJBCPAJJK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (PBHHHCMGFEF == null)
				{
					FEKJBCPAJJK = new IICHMKNFKGC();
				}
				NJLELAOLJLP.ReadMessage(FEKJBCPAJJK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (PBHHHCMGFEF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEKJBCPAJJK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
