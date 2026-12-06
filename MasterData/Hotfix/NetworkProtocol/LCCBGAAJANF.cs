using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LCCBGAAJANF : IMessage<LCCBGAAJANF>, IMessage, IEquatable<LCCBGAAJANF>, IDeepCloneable<LCCBGAAJANF>, IBufferMessage
{
	private static readonly MessageParser<LCCBGAAJANF> MMNJJHHIGGP = new MessageParser<LCCBGAAJANF>(() => new LCCBGAAJANF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int NPLDAGIPMHO = 2;

	private ulong LOGJHFKHMBL;

	public const int JIJDHILBPED = 3;

	private string KACOBEENLJN = "";

	public const int HHMDLCKLMOH = 4;

	private uint FNMJGOEAPIO;

	public const int MOOPIJBACLH = 5;

	private uint NMDMGKFMFLB;

	public const int OPGLOHMMIII = 6;

	private FHMPIHEHBNO PCOKJCMEKPM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LCCBGAAJANF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssCenterReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string EIADDNIJOLC
	{
		get
		{
			return KACOBEENLJN;
		}
		set
		{
			KACOBEENLJN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KNFMAEBENDB
	{
		get
		{
			return FNMJGOEAPIO;
		}
		set
		{
			FNMJGOEAPIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKADEPFNLPH
	{
		get
		{
			return NMDMGKFMFLB;
		}
		set
		{
			NMDMGKFMFLB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHMPIHEHBNO BDECDKOIEJO
	{
		get
		{
			return PCOKJCMEKPM;
		}
		set
		{
			PCOKJCMEKPM = value;
		}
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
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (EIADDNIJOLC.Length != 0)
		{
			num ^= EIADDNIJOLC.GetHashCode();
		}
		if (KNFMAEBENDB != 0)
		{
			num ^= KNFMAEBENDB.GetHashCode();
		}
		if (LKADEPFNLPH != 0)
		{
			num ^= LKADEPFNLPH.GetHashCode();
		}
		if (BDECDKOIEJO != FHMPIHEHBNO.GuildNumberNone)
		{
			num ^= BDECDKOIEJO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (EIADDNIJOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIADDNIJOLC);
		}
		if (KNFMAEBENDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNFMAEBENDB);
		}
		if (LKADEPFNLPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKADEPFNLPH);
		}
		if (BDECDKOIEJO != FHMPIHEHBNO.GuildNumberNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BDECDKOIEJO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCCBGAAJANF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCCBGAAJANF(LCCBGAAJANF FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		KACOBEENLJN = FAGMGGJEEDO.KACOBEENLJN;
		FNMJGOEAPIO = FAGMGGJEEDO.FNMJGOEAPIO;
		NMDMGKFMFLB = FAGMGGJEEDO.NMDMGKFMFLB;
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCCBGAAJANF Clone()
	{
		return new LCCBGAAJANF(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				EIADDNIJOLC = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				KNFMAEBENDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LKADEPFNLPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BDECDKOIEJO = (FHMPIHEHBNO)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LCCBGAAJANF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.EIADDNIJOLC.Length != 0)
			{
				EIADDNIJOLC = FAGMGGJEEDO.EIADDNIJOLC;
			}
			if (FAGMGGJEEDO.KNFMAEBENDB != 0)
			{
				KNFMAEBENDB = FAGMGGJEEDO.KNFMAEBENDB;
			}
			if (FAGMGGJEEDO.LKADEPFNLPH != 0)
			{
				LKADEPFNLPH = FAGMGGJEEDO.LKADEPFNLPH;
			}
			if (FAGMGGJEEDO.BDECDKOIEJO != FHMPIHEHBNO.GuildNumberNone)
			{
				BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCCBGAAJANF);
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
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (EIADDNIJOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EIADDNIJOLC);
		}
		if (KNFMAEBENDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KNFMAEBENDB);
		}
		if (LKADEPFNLPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LKADEPFNLPH);
		}
		if (BDECDKOIEJO != FHMPIHEHBNO.GuildNumberNone)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)BDECDKOIEJO);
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
	public bool Equals(LCCBGAAJANF FAGMGGJEEDO)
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
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (EIADDNIJOLC != FAGMGGJEEDO.EIADDNIJOLC)
		{
			return false;
		}
		if (KNFMAEBENDB != FAGMGGJEEDO.KNFMAEBENDB)
		{
			return false;
		}
		if (LKADEPFNLPH != FAGMGGJEEDO.LKADEPFNLPH)
		{
			return false;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
