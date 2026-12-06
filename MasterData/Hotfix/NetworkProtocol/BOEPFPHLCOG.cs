using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BOEPFPHLCOG : IMessage<BOEPFPHLCOG>, IMessage, IEquatable<BOEPFPHLCOG>, IDeepCloneable<BOEPFPHLCOG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BOEPFPHLCOG> MMNJJHHIGGP = new MessageParser<BOEPFPHLCOG>(() => new BOEPFPHLCOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int BFMIPOMKCLA = 2;

	private uint IHFMBNPIHDE;

	public const int ELBPIBKJJAH = 3;

	private uint LAEBPEIEEKC;

	public const int LDCJJIPABOD = 4;

	private uint HLOGHMPOAAB;

	public const int MMAKHMAKNBF = 5;

	private static readonly MapField<uint, uint>.Codec DAEIKDELPCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> CFEGEPHEIAC = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BOEPFPHLCOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FKIOOCKKJKG
	{
		get
		{
			return LAEBPEIEEKC;
		}
		set
		{
			LAEBPEIEEKC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FENBEKGPODJ
	{
		get
		{
			return HLOGHMPOAAB;
		}
		set
		{
			HLOGHMPOAAB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> HOIDABPGLNH => CFEGEPHEIAC;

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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FKIOOCKKJKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FENBEKGPODJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CFEGEPHEIAC.AddEntriesFrom(ref NJLELAOLJLP, DAEIKDELPCE);
				break;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOEPFPHLCOG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
		}
		if (FKIOOCKKJKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FKIOOCKKJKG);
		}
		if (FENBEKGPODJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FENBEKGPODJ);
		}
		CFEGEPHEIAC.WriteTo(ref PIDKCNDGKEF, DAEIKDELPCE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22124u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		if (FKIOOCKKJKG != 0)
		{
			num ^= FKIOOCKKJKG.GetHashCode();
		}
		if (FENBEKGPODJ != 0)
		{
			num ^= FENBEKGPODJ.GetHashCode();
		}
		num ^= HOIDABPGLNH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOEPFPHLCOG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOEPFPHLCOG(BOEPFPHLCOG FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
		LAEBPEIEEKC = FAGMGGJEEDO.LAEBPEIEEKC;
		HLOGHMPOAAB = FAGMGGJEEDO.HLOGHMPOAAB;
		CFEGEPHEIAC = FAGMGGJEEDO.CFEGEPHEIAC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BOEPFPHLCOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.AICJDAFFBNB != 0)
			{
				AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
			}
			if (FAGMGGJEEDO.FKIOOCKKJKG != 0)
			{
				FKIOOCKKJKG = FAGMGGJEEDO.FKIOOCKKJKG;
			}
			if (FAGMGGJEEDO.FENBEKGPODJ != 0)
			{
				FENBEKGPODJ = FAGMGGJEEDO.FENBEKGPODJ;
			}
			CFEGEPHEIAC.Add(FAGMGGJEEDO.CFEGEPHEIAC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOEPFPHLCOG Clone()
	{
		return new BOEPFPHLCOG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BOEPFPHLCOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		if (FKIOOCKKJKG != FAGMGGJEEDO.FKIOOCKKJKG)
		{
			return false;
		}
		if (FENBEKGPODJ != FAGMGGJEEDO.FENBEKGPODJ)
		{
			return false;
		}
		if (!HOIDABPGLNH.Equals(FAGMGGJEEDO.HOIDABPGLNH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		if (FKIOOCKKJKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKIOOCKKJKG);
		}
		if (FENBEKGPODJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FENBEKGPODJ);
		}
		num += CFEGEPHEIAC.CalculateSize(DAEIKDELPCE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
