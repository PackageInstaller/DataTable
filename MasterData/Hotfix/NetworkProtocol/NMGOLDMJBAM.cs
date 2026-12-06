using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NMGOLDMJBAM : IMessage<NMGOLDMJBAM>, IMessage, IEquatable<NMGOLDMJBAM>, IDeepCloneable<NMGOLDMJBAM>, IBufferMessage
{
	public enum JHDHFJPAOCO
	{
		None = 0,
		StageCover = 101
	}

	private static readonly MessageParser<NMGOLDMJBAM> MMNJJHHIGGP = new MessageParser<NMGOLDMJBAM>(() => new NMGOLDMJBAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HBJFBAAANPI = 1;

	private int DHNIFEDGFNO;

	public const int IFNMGDKEEIM = 101;

	private object IFGEKNPHOLG;

	private JHDHFJPAOCO NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NMGOLDMJBAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BOKGBPANEEH
	{
		get
		{
			return DHNIFEDGFNO;
		}
		set
		{
			DHNIFEDGFNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBOJCHMIDBN PGMIPCKPINK
	{
		get
		{
			if (NFMKFPDAPIK != JHDHFJPAOCO.StageCover)
			{
				return null;
			}
			return (FBOJCHMIDBN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JHDHFJPAOCO.StageCover : JHDHFJPAOCO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHDHFJPAOCO BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMGOLDMJBAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOKGBPANEEH != FAGMGGJEEDO.BOKGBPANEEH)
		{
			return false;
		}
		if (!object.Equals(PGMIPCKPINK, FAGMGGJEEDO.PGMIPCKPINK))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMGOLDMJBAM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BOKGBPANEEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BOKGBPANEEH);
		}
		if (NFMKFPDAPIK == JHDHFJPAOCO.StageCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PGMIPCKPINK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMGOLDMJBAM()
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
	public void MergeFrom(NMGOLDMJBAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BOKGBPANEEH != 0)
		{
			BOKGBPANEEH = FAGMGGJEEDO.BOKGBPANEEH;
		}
		JHDHFJPAOCO jHDHFJPAOCO = FAGMGGJEEDO.BMNIEEOHEIA;
		if (jHDHFJPAOCO == JHDHFJPAOCO.StageCover)
		{
			if (PGMIPCKPINK == null)
			{
				PGMIPCKPINK = new FBOJCHMIDBN();
			}
			PGMIPCKPINK.MergeFrom(FAGMGGJEEDO.PGMIPCKPINK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = JHDHFJPAOCO.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMGOLDMJBAM Clone()
	{
		return new NMGOLDMJBAM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOKGBPANEEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BOKGBPANEEH);
		}
		if (NFMKFPDAPIK == JHDHFJPAOCO.StageCover)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(PGMIPCKPINK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public NMGOLDMJBAM(NMGOLDMJBAM FAGMGGJEEDO)
		: this()
	{
		DHNIFEDGFNO = FAGMGGJEEDO.DHNIFEDGFNO;
		JHDHFJPAOCO jHDHFJPAOCO = FAGMGGJEEDO.BMNIEEOHEIA;
		if (jHDHFJPAOCO == JHDHFJPAOCO.StageCover)
		{
			PGMIPCKPINK = FAGMGGJEEDO.PGMIPCKPINK.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BOKGBPANEEH = NJLELAOLJLP.ReadInt32();
				break;
			case 810u:
			{
				FBOJCHMIDBN fBOJCHMIDBN = new FBOJCHMIDBN();
				if (NFMKFPDAPIK == JHDHFJPAOCO.StageCover)
				{
					fBOJCHMIDBN.MergeFrom(PGMIPCKPINK);
				}
				NJLELAOLJLP.ReadMessage(fBOJCHMIDBN);
				PGMIPCKPINK = fBOJCHMIDBN;
				break;
			}
			}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BOKGBPANEEH != 0)
		{
			num ^= BOKGBPANEEH.GetHashCode();
		}
		if (NFMKFPDAPIK == JHDHFJPAOCO.StageCover)
		{
			num ^= PGMIPCKPINK.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
