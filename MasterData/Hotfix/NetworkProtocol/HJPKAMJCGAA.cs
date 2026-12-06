using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HJPKAMJCGAA : IMessage<HJPKAMJCGAA>, IMessage, IEquatable<HJPKAMJCGAA>, IDeepCloneable<HJPKAMJCGAA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HJPKAMJCGAA> MMNJJHHIGGP = new MessageParser<HJPKAMJCGAA>(() => new HJPKAMJCGAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int IMGFFPKILGE = 3;

	private static readonly MapField<uint, uint>.Codec FLJIEFBLGNC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> JHIFIPAMONN = new MapField<uint, uint>();

	public const int KCHOHIOIEMK = 4;

	private uint JNGMPMPOBIA;

	public const int ELCDKFFEDLA = 5;

	private uint HIGCDMAPHKE;

	public const int KIJDKOPBDAI = 6;

	private bool DDLGPKAGHDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HJPKAMJCGAA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(140);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CDAMBBCNFED => JHIFIPAMONN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CPNDFIDKOMJ
	{
		get
		{
			return JNGMPMPOBIA;
		}
		set
		{
			JNGMPMPOBIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JHKIEBMGDAE
	{
		get
		{
			return HIGCDMAPHKE;
		}
		set
		{
			HIGCDMAPHKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEGLHKANJBO
	{
		get
		{
			return DDLGPKAGHDL;
		}
		set
		{
			DDLGPKAGHDL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HJPKAMJCGAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			JHIFIPAMONN.Add(FAGMGGJEEDO.JHIFIPAMONN);
			if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
			{
				CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
			}
			if (FAGMGGJEEDO.JHKIEBMGDAE != 0)
			{
				JHKIEBMGDAE = FAGMGGJEEDO.JHKIEBMGDAE;
			}
			if (FAGMGGJEEDO.AEGLHKANJBO)
			{
				AEGLHKANJBO = FAGMGGJEEDO.AEGLHKANJBO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += JHIFIPAMONN.CalculateSize(FLJIEFBLGNC);
		if (CPNDFIDKOMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
		}
		if (JHKIEBMGDAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHKIEBMGDAE);
		}
		if (AEGLHKANJBO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJPKAMJCGAA Clone()
	{
		return new HJPKAMJCGAA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		JHIFIPAMONN.WriteTo(ref PIDKCNDGKEF, FLJIEFBLGNC);
		if (CPNDFIDKOMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
		}
		if (JHKIEBMGDAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JHKIEBMGDAE);
		}
		if (AEGLHKANJBO)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(AEGLHKANJBO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJPKAMJCGAA()
	{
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JHIFIPAMONN.AddEntriesFrom(ref NJLELAOLJLP, FLJIEFBLGNC);
				break;
			case 32u:
				CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JHKIEBMGDAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AEGLHKANJBO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJPKAMJCGAA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= CDAMBBCNFED.GetHashCode();
		if (CPNDFIDKOMJ != 0)
		{
			num ^= CPNDFIDKOMJ.GetHashCode();
		}
		if (JHKIEBMGDAE != 0)
		{
			num ^= JHKIEBMGDAE.GetHashCode();
		}
		if (AEGLHKANJBO)
		{
			num ^= AEGLHKANJBO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HJPKAMJCGAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!CDAMBBCNFED.Equals(FAGMGGJEEDO.CDAMBBCNFED))
		{
			return false;
		}
		if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
		{
			return false;
		}
		if (JHKIEBMGDAE != FAGMGGJEEDO.JHKIEBMGDAE)
		{
			return false;
		}
		if (AEGLHKANJBO != FAGMGGJEEDO.AEGLHKANJBO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJPKAMJCGAA(HJPKAMJCGAA FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JHIFIPAMONN = FAGMGGJEEDO.JHIFIPAMONN.Clone();
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
		HIGCDMAPHKE = FAGMGGJEEDO.HIGCDMAPHKE;
		DDLGPKAGHDL = FAGMGGJEEDO.DDLGPKAGHDL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29223u;
	}
}
