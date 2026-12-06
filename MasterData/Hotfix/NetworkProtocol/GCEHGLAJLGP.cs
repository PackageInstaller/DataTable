using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GCEHGLAJLGP : IMessage<GCEHGLAJLGP>, IMessage, IEquatable<GCEHGLAJLGP>, IDeepCloneable<GCEHGLAJLGP>, IBufferMessage
{
	private static readonly MessageParser<GCEHGLAJLGP> MMNJJHHIGGP = new MessageParser<GCEHGLAJLGP>(() => new GCEHGLAJLGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HCADNPFCBOA = 1;

	private uint KJHDPMEKIEL;

	public const int ANMHDHEOICH = 2;

	private uint LACDDELCCFI;

	public const int ECPJMFBGJKI = 3;

	private static readonly FieldCodec<uint> AMJCMHOIBOH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IBBDFEBKCAG = new RepeatedField<uint>();

	public const int OPNDDIKEICO = 4;

	private static readonly MapField<uint, FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP>.Codec OLPFLAEHHON = new MapField<uint, FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP.IDHIIDONIOL), 34u);

	private readonly MapField<uint, FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP> MOLBBMFHJIK = new MapField<uint, FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP>();

	public const int CAGBDCFIJBJ = 5;

	private uint HEJFCIHMCHG;

	public const int BCEDKPENDNN = 6;

	private static readonly FieldCodec<EGHEMKJJCAM> NJMAPNCAKDG = FieldCodec.ForMessage(50u, EGHEMKJJCAM.IDHIIDONIOL);

	private readonly RepeatedField<EGHEMKJJCAM> PKGCMGHPHLL = new RepeatedField<EGHEMKJJCAM>();

	public const int EDGKELELGEG = 7;

	private static readonly FieldCodec<MFMNNPAKPGG> FKFDBNOIMCN = FieldCodec.ForMessage(58u, MFMNNPAKPGG.IDHIIDONIOL);

	private readonly RepeatedField<MFMNNPAKPGG> LGDIBOJCGPB = new RepeatedField<MFMNNPAKPGG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GCEHGLAJLGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FLAMOBEPOGN => IBBDFEBKCAG;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP> AKCNMDBAMAM => MOLBBMFHJIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FJBHLDKGPEO
	{
		get
		{
			return HEJFCIHMCHG;
		}
		set
		{
			HEJFCIHMCHG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EGHEMKJJCAM> BJJGALGICKD => PKGCMGHPHLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MFMNNPAKPGG> AGLJALFIIIG => LGDIBOJCGPB;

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
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				IBBDFEBKCAG.AddEntriesFrom(ref NJLELAOLJLP, AMJCMHOIBOH);
				break;
			case 34u:
				MOLBBMFHJIK.AddEntriesFrom(ref NJLELAOLJLP, OLPFLAEHHON);
				break;
			case 40u:
				FJBHLDKGPEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				PKGCMGHPHLL.AddEntriesFrom(ref NJLELAOLJLP, NJMAPNCAKDG);
				break;
			case 58u:
				LGDIBOJCGPB.AddEntriesFrom(ref NJLELAOLJLP, FKFDBNOIMCN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		IBBDFEBKCAG.WriteTo(ref PIDKCNDGKEF, AMJCMHOIBOH);
		MOLBBMFHJIK.WriteTo(ref PIDKCNDGKEF, OLPFLAEHHON);
		if (FJBHLDKGPEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FJBHLDKGPEO);
		}
		PKGCMGHPHLL.WriteTo(ref PIDKCNDGKEF, NJMAPNCAKDG);
		LGDIBOJCGPB.WriteTo(ref PIDKCNDGKEF, FKFDBNOIMCN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		num ^= IBBDFEBKCAG.GetHashCode();
		num ^= AKCNMDBAMAM.GetHashCode();
		if (FJBHLDKGPEO != 0)
		{
			num ^= FJBHLDKGPEO.GetHashCode();
		}
		num ^= PKGCMGHPHLL.GetHashCode();
		num ^= LGDIBOJCGPB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCEHGLAJLGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (!IBBDFEBKCAG.Equals(FAGMGGJEEDO.IBBDFEBKCAG))
		{
			return false;
		}
		if (!AKCNMDBAMAM.Equals(FAGMGGJEEDO.AKCNMDBAMAM))
		{
			return false;
		}
		if (FJBHLDKGPEO != FAGMGGJEEDO.FJBHLDKGPEO)
		{
			return false;
		}
		if (!PKGCMGHPHLL.Equals(FAGMGGJEEDO.PKGCMGHPHLL))
		{
			return false;
		}
		if (!LGDIBOJCGPB.Equals(FAGMGGJEEDO.LGDIBOJCGPB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCEHGLAJLGP(GCEHGLAJLGP FAGMGGJEEDO)
		: this()
	{
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		IBBDFEBKCAG = FAGMGGJEEDO.IBBDFEBKCAG.Clone();
		MOLBBMFHJIK = FAGMGGJEEDO.MOLBBMFHJIK.Clone();
		HEJFCIHMCHG = FAGMGGJEEDO.HEJFCIHMCHG;
		PKGCMGHPHLL = FAGMGGJEEDO.PKGCMGHPHLL.Clone();
		LGDIBOJCGPB = FAGMGGJEEDO.LGDIBOJCGPB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		num += IBBDFEBKCAG.CalculateSize(AMJCMHOIBOH);
		num += MOLBBMFHJIK.CalculateSize(OLPFLAEHHON);
		if (FJBHLDKGPEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJBHLDKGPEO);
		}
		num += PKGCMGHPHLL.CalculateSize(NJMAPNCAKDG);
		num += LGDIBOJCGPB.CalculateSize(FKFDBNOIMCN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GCEHGLAJLGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
			{
				NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
			}
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			IBBDFEBKCAG.Add(FAGMGGJEEDO.IBBDFEBKCAG);
			MOLBBMFHJIK.Add(FAGMGGJEEDO.MOLBBMFHJIK);
			if (FAGMGGJEEDO.FJBHLDKGPEO != 0)
			{
				FJBHLDKGPEO = FAGMGGJEEDO.FJBHLDKGPEO;
			}
			PKGCMGHPHLL.Add(FAGMGGJEEDO.PKGCMGHPHLL);
			LGDIBOJCGPB.Add(FAGMGGJEEDO.LGDIBOJCGPB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCEHGLAJLGP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCEHGLAJLGP Clone()
	{
		return new GCEHGLAJLGP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCEHGLAJLGP);
	}
}
