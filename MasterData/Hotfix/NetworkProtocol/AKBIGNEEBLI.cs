using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AKBIGNEEBLI : IMessage<AKBIGNEEBLI>, IMessage, IEquatable<AKBIGNEEBLI>, IDeepCloneable<AKBIGNEEBLI>, IBufferMessage
{
	private static readonly MessageParser<AKBIGNEEBLI> MMNJJHHIGGP = new MessageParser<AKBIGNEEBLI>(() => new AKBIGNEEBLI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NPLDAGIPMHO = 1;

	private ulong LOGJHFKHMBL;

	public const int JIJDHILBPED = 2;

	private string KACOBEENLJN = "";

	public const int HHMDLCKLMOH = 3;

	private uint FNMJGOEAPIO;

	public const int MKEBICELJOB = 4;

	private ENKFOKMJAGJ NLPHBCMCIKP;

	public const int NLKMGFGFNLI = 5;

	private ulong JEDGEBCLGME;

	public const int JOHNLNCFLCN = 6;

	private string EOEDDAOMNKN = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AKBIGNEEBLI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(115);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public ENKFOKMJAGJ MOMFBGBNCDD
	{
		get
		{
			return NLPHBCMCIKP;
		}
		set
		{
			NLPHBCMCIKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong NDDHKJCKGNE
	{
		get
		{
			return JEDGEBCLGME;
		}
		set
		{
			JEDGEBCLGME = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BKECLBMFKAF
	{
		get
		{
			return EOEDDAOMNKN;
		}
		set
		{
			EOEDDAOMNKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (MOMFBGBNCDD != ENKFOKMJAGJ.None)
		{
			num ^= MOMFBGBNCDD.GetHashCode();
		}
		if (NDDHKJCKGNE != 0L)
		{
			num ^= NDDHKJCKGNE.GetHashCode();
		}
		if (BKECLBMFKAF.Length != 0)
		{
			num ^= BKECLBMFKAF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKBIGNEEBLI Clone()
	{
		return new AKBIGNEEBLI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKBIGNEEBLI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AKBIGNEEBLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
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
			if (FAGMGGJEEDO.MOMFBGBNCDD != ENKFOKMJAGJ.None)
			{
				MOMFBGBNCDD = FAGMGGJEEDO.MOMFBGBNCDD;
			}
			if (FAGMGGJEEDO.NDDHKJCKGNE != 0L)
			{
				NDDHKJCKGNE = FAGMGGJEEDO.NDDHKJCKGNE;
			}
			if (FAGMGGJEEDO.BKECLBMFKAF.Length != 0)
			{
				BKECLBMFKAF = FAGMGGJEEDO.BKECLBMFKAF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				EIADDNIJOLC = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				KNFMAEBENDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MOMFBGBNCDD = (ENKFOKMJAGJ)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				NDDHKJCKGNE = NJLELAOLJLP.ReadUInt64();
				break;
			case 50u:
				BKECLBMFKAF = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		if (EIADDNIJOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(EIADDNIJOLC);
		}
		if (KNFMAEBENDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KNFMAEBENDB);
		}
		if (MOMFBGBNCDD != ENKFOKMJAGJ.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)MOMFBGBNCDD);
		}
		if (NDDHKJCKGNE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(NDDHKJCKGNE);
		}
		if (BKECLBMFKAF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BKECLBMFKAF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AKBIGNEEBLI FAGMGGJEEDO)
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
		if (EIADDNIJOLC != FAGMGGJEEDO.EIADDNIJOLC)
		{
			return false;
		}
		if (KNFMAEBENDB != FAGMGGJEEDO.KNFMAEBENDB)
		{
			return false;
		}
		if (MOMFBGBNCDD != FAGMGGJEEDO.MOMFBGBNCDD)
		{
			return false;
		}
		if (NDDHKJCKGNE != FAGMGGJEEDO.NDDHKJCKGNE)
		{
			return false;
		}
		if (BKECLBMFKAF != FAGMGGJEEDO.BKECLBMFKAF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKBIGNEEBLI(AKBIGNEEBLI FAGMGGJEEDO)
		: this()
	{
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		KACOBEENLJN = FAGMGGJEEDO.KACOBEENLJN;
		FNMJGOEAPIO = FAGMGGJEEDO.FNMJGOEAPIO;
		NLPHBCMCIKP = FAGMGGJEEDO.NLPHBCMCIKP;
		JEDGEBCLGME = FAGMGGJEEDO.JEDGEBCLGME;
		EOEDDAOMNKN = FAGMGGJEEDO.EOEDDAOMNKN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		if (EIADDNIJOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIADDNIJOLC);
		}
		if (KNFMAEBENDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNFMAEBENDB);
		}
		if (MOMFBGBNCDD != ENKFOKMJAGJ.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MOMFBGBNCDD);
		}
		if (NDDHKJCKGNE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NDDHKJCKGNE);
		}
		if (BKECLBMFKAF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKECLBMFKAF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKBIGNEEBLI()
	{
	}
}
