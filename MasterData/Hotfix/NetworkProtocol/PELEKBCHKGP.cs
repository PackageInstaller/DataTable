using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PELEKBCHKGP : IMessage<PELEKBCHKGP>, IMessage, IEquatable<PELEKBCHKGP>, IDeepCloneable<PELEKBCHKGP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PELEKBCHKGP> MMNJJHHIGGP = new MessageParser<PELEKBCHKGP>(() => new PELEKBCHKGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGAPIJLNNIB = 1;

	private HCNDLKLOBNJ MNANDKFPMBP;

	public const int OGLAIJFCCMC = 2;

	private uint DKPKAHOMFFC;

	public const int IKELKIIPAIK = 3;

	private bool CKPGEJNBNND;

	public const int KFFMBDJNKKP = 4;

	private uint EACCAJKCJAG;

	public const int IALPHNPJONG = 5;

	private uint NPEMPHABCMM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PELEKBCHKGP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCNDLKLOBNJ KPJHGPOLIOJ
	{
		get
		{
			return MNANDKFPMBP;
		}
		set
		{
			MNANDKFPMBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NLJHODPHHPH
	{
		get
		{
			return CKPGEJNBNND;
		}
		set
		{
			CKPGEJNBNND = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACGHGENHBGP
	{
		get
		{
			return NPEMPHABCMM;
		}
		set
		{
			NPEMPHABCMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PELEKBCHKGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MNANDKFPMBP != null)
		{
			if (MNANDKFPMBP == null)
			{
				KPJHGPOLIOJ = new HCNDLKLOBNJ();
			}
			KPJHGPOLIOJ.MergeFrom(FAGMGGJEEDO.KPJHGPOLIOJ);
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.NLJHODPHHPH)
		{
			NLJHODPHHPH = FAGMGGJEEDO.NLJHODPHHPH;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.ACGHGENHBGP != 0)
		{
			ACGHGENHBGP = FAGMGGJEEDO.ACGHGENHBGP;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PELEKBCHKGP Clone()
	{
		return new PELEKBCHKGP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PELEKBCHKGP(PELEKBCHKGP FAGMGGJEEDO)
		: this()
	{
		MNANDKFPMBP = ((FAGMGGJEEDO.MNANDKFPMBP != null) ? FAGMGGJEEDO.MNANDKFPMBP.Clone() : null);
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		CKPGEJNBNND = FAGMGGJEEDO.CKPGEJNBNND;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		NPEMPHABCMM = FAGMGGJEEDO.NPEMPHABCMM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21905u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PELEKBCHKGP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PELEKBCHKGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KPJHGPOLIOJ, FAGMGGJEEDO.KPJHGPOLIOJ))
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (NLJHODPHHPH != FAGMGGJEEDO.NLJHODPHHPH)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (ACGHGENHBGP != FAGMGGJEEDO.ACGHGENHBGP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PELEKBCHKGP()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MNANDKFPMBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KPJHGPOLIOJ);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (NLJHODPHHPH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(NLJHODPHHPH);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (ACGHGENHBGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ACGHGENHBGP);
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
	public int CalculateSize()
	{
		int num = 0;
		if (MNANDKFPMBP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KPJHGPOLIOJ);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (NLJHODPHHPH)
		{
			num += 2;
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (ACGHGENHBGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACGHGENHBGP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MNANDKFPMBP != null)
		{
			num ^= KPJHGPOLIOJ.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (NLJHODPHHPH)
		{
			num ^= NLJHODPHHPH.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (ACGHGENHBGP != 0)
		{
			num ^= ACGHGENHBGP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 10u:
				if (MNANDKFPMBP == null)
				{
					KPJHGPOLIOJ = new HCNDLKLOBNJ();
				}
				NJLELAOLJLP.ReadMessage(KPJHGPOLIOJ);
				break;
			case 16u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLJHODPHHPH = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ACGHGENHBGP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
