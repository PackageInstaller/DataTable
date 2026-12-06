using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ALEPDIOCFKG : IMessage<ALEPDIOCFKG>, IMessage, IEquatable<ALEPDIOCFKG>, IDeepCloneable<ALEPDIOCFKG>, IBufferMessage
{
	private static readonly MessageParser<ALEPDIOCFKG> MMNJJHHIGGP = new MessageParser<ALEPDIOCFKG>(() => new ALEPDIOCFKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private int OJBCMJOEKIJ;

	public const int IMMINKJHMLP = 2;

	private bool JMANDIBDEJD;

	public const int EEDDCFFIIOM = 3;

	private int GEFNOENLOGJ;

	public const int HBPLHACIAND = 4;

	private bool IGLOEKNMIJE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ALEPDIOCFKG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GHBBPPICJHA
	{
		get
		{
			return JMANDIBDEJD;
		}
		set
		{
			JMANDIBDEJD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GIDNPPNHNJI
	{
		get
		{
			return GEFNOENLOGJ;
		}
		set
		{
			GEFNOENLOGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MJHJDECAOOA
	{
		get
		{
			return IGLOEKNMIJE;
		}
		set
		{
			IGLOEKNMIJE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALEPDIOCFKG(ALEPDIOCFKG FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		JMANDIBDEJD = FAGMGGJEEDO.JMANDIBDEJD;
		GEFNOENLOGJ = FAGMGGJEEDO.GEFNOENLOGJ;
		IGLOEKNMIJE = FAGMGGJEEDO.IGLOEKNMIJE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (GHBBPPICJHA)
		{
			num ^= GHBBPPICJHA.GetHashCode();
		}
		if (GIDNPPNHNJI != 0)
		{
			num ^= GIDNPPNHNJI.GetHashCode();
		}
		if (MJHJDECAOOA)
		{
			num ^= MJHJDECAOOA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ALEPDIOCFKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (GHBBPPICJHA != FAGMGGJEEDO.GHBBPPICJHA)
		{
			return false;
		}
		if (GIDNPPNHNJI != FAGMGGJEEDO.GIDNPPNHNJI)
		{
			return false;
		}
		if (MJHJDECAOOA != FAGMGGJEEDO.MJHJDECAOOA)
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
		if (GPNEDNDNELJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GPNEDNDNELJ);
		}
		if (GHBBPPICJHA)
		{
			num += 2;
		}
		if (GIDNPPNHNJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GIDNPPNHNJI);
		}
		if (MJHJDECAOOA)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALEPDIOCFKG Clone()
	{
		return new ALEPDIOCFKG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALEPDIOCFKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(GPNEDNDNELJ);
		}
		if (GHBBPPICJHA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(GHBBPPICJHA);
		}
		if (GIDNPPNHNJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(GIDNPPNHNJI);
		}
		if (MJHJDECAOOA)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(MJHJDECAOOA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ALEPDIOCFKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.GHBBPPICJHA)
			{
				GHBBPPICJHA = FAGMGGJEEDO.GHBBPPICJHA;
			}
			if (FAGMGGJEEDO.GIDNPPNHNJI != 0)
			{
				GIDNPPNHNJI = FAGMGGJEEDO.GIDNPPNHNJI;
			}
			if (FAGMGGJEEDO.MJHJDECAOOA)
			{
				MJHJDECAOOA = FAGMGGJEEDO.MJHJDECAOOA;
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				GHBBPPICJHA = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				GIDNPPNHNJI = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				MJHJDECAOOA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALEPDIOCFKG()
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
