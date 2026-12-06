using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PNEKPKAFGBD : IMessage<PNEKPKAFGBD>, IMessage, IEquatable<PNEKPKAFGBD>, IDeepCloneable<PNEKPKAFGBD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PNEKPKAFGBD> MMNJJHHIGGP = new MessageParser<PNEKPKAFGBD>(() => new PNEKPKAFGBD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDNCAKPGOBF = 1;

	private static readonly FieldCodec<uint> FAGPBKKOLND = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> IECFONLBFEB = new RepeatedField<uint>();

	public const int KKNECDAMFAN = 2;

	private uint OEHDEBOFLIA;

	public const int DIKBGPCLGPD = 3;

	private static readonly MapField<uint, bool>.Codec LMPGNFOKEBF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> NLPLBOEFLNB = new MapField<uint, bool>();

	public const int JIOAIPDCMGI = 4;

	private uint NOJDOBHCJIO;

	public const int NHODKBLNIAB = 5;

	private static readonly MapField<uint, uint>.Codec OCGNPPNKOHN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> BKIOPCGACNA = new MapField<uint, uint>();

	public const int HCADNPFCBOA = 6;

	private static readonly FieldCodec<NMHBECAIFPC> FDACLMACPDM = FieldCodec.ForMessage(50u, NMHBECAIFPC.IDHIIDONIOL);

	private readonly RepeatedField<NMHBECAIFPC> KJHDPMEKIEL = new RepeatedField<NMHBECAIFPC>();

	public const int GHIFMDKICNB = 7;

	private uint NEBEOEIEGAI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PNEKPKAFGBD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MOPJBLBHCNI => IECFONLBFEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CKMCPIOEDOB
	{
		get
		{
			return OEHDEBOFLIA;
		}
		set
		{
			OEHDEBOFLIA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> HHHEDFJBIKC => NLPLBOEFLNB;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CFAGEAGKLIM => BKIOPCGACNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 12401u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PNEKPKAFGBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IECFONLBFEB.Add(FAGMGGJEEDO.IECFONLBFEB);
			if (FAGMGGJEEDO.CKMCPIOEDOB != 0)
			{
				CKMCPIOEDOB = FAGMGGJEEDO.CKMCPIOEDOB;
			}
			NLPLBOEFLNB.Add(FAGMGGJEEDO.NLPLBOEFLNB);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IECFONLBFEB.WriteTo(ref PIDKCNDGKEF, FAGPBKKOLND);
		if (CKMCPIOEDOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CKMCPIOEDOB);
		}
		NLPLBOEFLNB.WriteTo(ref PIDKCNDGKEF, LMPGNFOKEBF);
		if (PPIOEMOGIAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PPIOEMOGIAI);
		}
		BKIOPCGACNA.WriteTo(ref PIDKCNDGKEF, OCGNPPNKOHN);
		KJHDPMEKIEL.WriteTo(ref PIDKCNDGKEF, FDACLMACPDM);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNEKPKAFGBD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNEKPKAFGBD()
	{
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
			case 10u:
				IECFONLBFEB.AddEntriesFrom(ref NJLELAOLJLP, FAGPBKKOLND);
				break;
			case 16u:
				CKMCPIOEDOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NLPLBOEFLNB.AddEntriesFrom(ref NJLELAOLJLP, LMPGNFOKEBF);
				break;
			case 32u:
				PPIOEMOGIAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BKIOPCGACNA.AddEntriesFrom(ref NJLELAOLJLP, OCGNPPNKOHN);
				break;
			case 50u:
				KJHDPMEKIEL.AddEntriesFrom(ref NJLELAOLJLP, FDACLMACPDM);
				break;
			case 56u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IECFONLBFEB.GetHashCode();
		if (CKMCPIOEDOB != 0)
		{
			num ^= CKMCPIOEDOB.GetHashCode();
		}
		num ^= HHHEDFJBIKC.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNEKPKAFGBD(PNEKPKAFGBD FAGMGGJEEDO)
		: this()
	{
		IECFONLBFEB = FAGMGGJEEDO.IECFONLBFEB.Clone();
		OEHDEBOFLIA = FAGMGGJEEDO.OEHDEBOFLIA;
		NLPLBOEFLNB = FAGMGGJEEDO.NLPLBOEFLNB.Clone();
		NOJDOBHCJIO = FAGMGGJEEDO.NOJDOBHCJIO;
		BKIOPCGACNA = FAGMGGJEEDO.BKIOPCGACNA.Clone();
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNEKPKAFGBD Clone()
	{
		return new PNEKPKAFGBD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IECFONLBFEB.CalculateSize(FAGPBKKOLND);
		if (CKMCPIOEDOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKMCPIOEDOB);
		}
		num += NLPLBOEFLNB.CalculateSize(LMPGNFOKEBF);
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
	public bool Equals(PNEKPKAFGBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IECFONLBFEB.Equals(FAGMGGJEEDO.IECFONLBFEB))
		{
			return false;
		}
		if (CKMCPIOEDOB != FAGMGGJEEDO.CKMCPIOEDOB)
		{
			return false;
		}
		if (!HHHEDFJBIKC.Equals(FAGMGGJEEDO.HHHEDFJBIKC))
		{
			return false;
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
}
