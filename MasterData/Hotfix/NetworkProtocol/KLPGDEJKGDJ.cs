using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class KLPGDEJKGDJ : IMessage<KLPGDEJKGDJ>, IMessage, IEquatable<KLPGDEJKGDJ>, IDeepCloneable<KLPGDEJKGDJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KLPGDEJKGDJ> MMNJJHHIGGP = new MessageParser<KLPGDEJKGDJ>(() => new KLPGDEJKGDJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JIOAIPDCMGI = 1;

	private uint NOJDOBHCJIO;

	public const int NHODKBLNIAB = 2;

	private static readonly MapField<uint, uint>.Codec OCGNPPNKOHN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> BKIOPCGACNA = new MapField<uint, uint>();

	public const int GHIFMDKICNB = 3;

	private uint NEBEOEIEGAI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KLPGDEJKGDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PPIOEMOGIAI
	{
		get
		{
			return NOJDOBHCJIO;
		}
		set
		{
			NOJDOBHCJIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CFAGEAGKLIM => BKIOPCGACNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				PPIOEMOGIAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BKIOPCGACNA.AddEntriesFrom(ref NJLELAOLJLP, OCGNPPNKOHN);
				break;
			case 24u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLPGDEJKGDJ(KLPGDEJKGDJ FAGMGGJEEDO)
		: this()
	{
		NOJDOBHCJIO = FAGMGGJEEDO.NOJDOBHCJIO;
		BKIOPCGACNA = FAGMGGJEEDO.BKIOPCGACNA.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12441u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLPGDEJKGDJ Clone()
	{
		return new KLPGDEJKGDJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLPGDEJKGDJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KLPGDEJKGDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPIOEMOGIAI != 0)
			{
				PPIOEMOGIAI = FAGMGGJEEDO.PPIOEMOGIAI;
			}
			BKIOPCGACNA.Add(FAGMGGJEEDO.BKIOPCGACNA);
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PPIOEMOGIAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPIOEMOGIAI);
		}
		num += BKIOPCGACNA.CalculateSize(OCGNPPNKOHN);
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PPIOEMOGIAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPIOEMOGIAI);
		}
		BKIOPCGACNA.WriteTo(ref PIDKCNDGKEF, OCGNPPNKOHN);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KLPGDEJKGDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPIOEMOGIAI != FAGMGGJEEDO.PPIOEMOGIAI)
		{
			return false;
		}
		if (!CFAGEAGKLIM.Equals(FAGMGGJEEDO.CFAGEAGKLIM))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLPGDEJKGDJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPIOEMOGIAI != 0)
		{
			num ^= PPIOEMOGIAI.GetHashCode();
		}
		num ^= CFAGEAGKLIM.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
