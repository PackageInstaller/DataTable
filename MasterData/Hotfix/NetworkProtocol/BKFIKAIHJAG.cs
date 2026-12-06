using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class BKFIKAIHJAG : IMessage<BKFIKAIHJAG>, IMessage, IEquatable<BKFIKAIHJAG>, IDeepCloneable<BKFIKAIHJAG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BKFIKAIHJAG> MMNJJHHIGGP = new MessageParser<BKFIKAIHJAG>(() => new BKFIKAIHJAG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JIOAIPDCMGI = 1;

	private uint NOJDOBHCJIO;

	public const int NHODKBLNIAB = 2;

	private static readonly MapField<uint, uint>.Codec OCGNPPNKOHN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> BKIOPCGACNA = new MapField<uint, uint>();

	public const int HCADNPFCBOA = 3;

	private static readonly FieldCodec<NMHBECAIFPC> FDACLMACPDM = FieldCodec.ForMessage(26u, NMHBECAIFPC.IDHIIDONIOL);

	private readonly RepeatedField<NMHBECAIFPC> KJHDPMEKIEL = new RepeatedField<NMHBECAIFPC>();

	public const int GHIFMDKICNB = 4;

	private uint NEBEOEIEGAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BKFIKAIHJAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CFAGEAGKLIM => BKIOPCGACNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NMHBECAIFPC> NHPBMHOLNIJ => KJHDPMEKIEL;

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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PPIOEMOGIAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPIOEMOGIAI);
		}
		BKIOPCGACNA.WriteTo(ref PIDKCNDGKEF, OCGNPPNKOHN);
		KJHDPMEKIEL.WriteTo(ref PIDKCNDGKEF, FDACLMACPDM);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKFIKAIHJAG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BKFIKAIHJAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPIOEMOGIAI != 0)
			{
				PPIOEMOGIAI = FAGMGGJEEDO.PPIOEMOGIAI;
			}
			BKIOPCGACNA.Add(FAGMGGJEEDO.BKIOPCGACNA);
			KJHDPMEKIEL.Add(FAGMGGJEEDO.KJHDPMEKIEL);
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
		num += KJHDPMEKIEL.CalculateSize(FDACLMACPDM);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BKFIKAIHJAG FAGMGGJEEDO)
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
		if (!KJHDPMEKIEL.Equals(FAGMGGJEEDO.KJHDPMEKIEL))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPIOEMOGIAI != 0)
		{
			num ^= PPIOEMOGIAI.GetHashCode();
		}
		num ^= CFAGEAGKLIM.GetHashCode();
		num ^= KJHDPMEKIEL.GetHashCode();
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
			case 26u:
				KJHDPMEKIEL.AddEntriesFrom(ref NJLELAOLJLP, FDACLMACPDM);
				break;
			case 32u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKFIKAIHJAG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKFIKAIHJAG Clone()
	{
		return new BKFIKAIHJAG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 12397u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BKFIKAIHJAG(BKFIKAIHJAG FAGMGGJEEDO)
		: this()
	{
		NOJDOBHCJIO = FAGMGGJEEDO.NOJDOBHCJIO;
		BKIOPCGACNA = FAGMGGJEEDO.BKIOPCGACNA.Clone();
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
