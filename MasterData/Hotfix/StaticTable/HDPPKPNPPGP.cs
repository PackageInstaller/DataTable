using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HDPPKPNPPGP : FNJFJGIKAEC, IMessage<HDPPKPNPPGP>, IMessage, IEquatable<HDPPKPNPPGP>, IDeepCloneable<HDPPKPNPPGP>
{
	private static readonly MessageParser<HDPPKPNPPGP> MMNJJHHIGGP = new MessageParser<HDPPKPNPPGP>(() => new HDPPKPNPPGP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BLEAHBEPPGL = 2;

	private string EFDLEFINOMA = "";

	public const int AMMHHFLHLEA = 3;

	private string GFKHIHGAJLJ = "";

	public const int LJLLMBBJJFC = 4;

	private uint OGGIOINNHAJ;

	public const int KBKGNEDEEKH = 5;

	private uint GLKGBFLHKBD;

	public const int KBMFMBAGIKE = 6;

	private uint DGKDABKFGNC;

	public const int MDOLPDPPFEO = 7;

	private string KMMNEOIDNEL = "";

	public const int KMPBOGDDNEF = 8;

	private string HEJNFHHLEKC = "";

	[DebuggerNonUserCode]
	public static MessageParser<HDPPKPNPPGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleAircraftReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public string ADJMMMLNCDK
	{
		get
		{
			return EFDLEFINOMA;
		}
		set
		{
			EFDLEFINOMA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OBBFHLICMPP
	{
		get
		{
			return GFKHIHGAJLJ;
		}
		set
		{
			GFKHIHGAJLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PNILJAKCCBL
	{
		get
		{
			return OGGIOINNHAJ;
		}
		set
		{
			OGGIOINNHAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IAIBIGFEDFH
	{
		get
		{
			return GLKGBFLHKBD;
		}
		set
		{
			GLKGBFLHKBD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint POBHLLBLOML
	{
		get
		{
			return DGKDABKFGNC;
		}
		set
		{
			DGKDABKFGNC = value;
		}
	}

	[DebuggerNonUserCode]
	public string LBFFHLHDPHF
	{
		get
		{
			return KMMNEOIDNEL;
		}
		set
		{
			KMMNEOIDNEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DDIPHFLNMFC
	{
		get
		{
			return HEJNFHHLEKC;
		}
		set
		{
			HEJNFHHLEKC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PKPJIBPPPDM => ADJMMMLNCDK;

	public string ECGBIBEHEPE => OBBFHLICMPP;

	public uint FEIDDFDOJIP => PNILJAKCCBL;

	public uint PIJBEKCBLCP => IAIBIGFEDFH;

	public uint BEFDEPPMGBK => POBHLLBLOML;

	public string KAFHEPNCPKM => LBFFHLHDPHF;

	public string AGFNMDBNJAH => DDIPHFLNMFC;

	[DebuggerNonUserCode]
	public bool Equals(HDPPKPNPPGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (ADJMMMLNCDK != FAGMGGJEEDO.ADJMMMLNCDK)
		{
			return false;
		}
		if (OBBFHLICMPP != FAGMGGJEEDO.OBBFHLICMPP)
		{
			return false;
		}
		if (PNILJAKCCBL != FAGMGGJEEDO.PNILJAKCCBL)
		{
			return false;
		}
		if (IAIBIGFEDFH != FAGMGGJEEDO.IAIBIGFEDFH)
		{
			return false;
		}
		if (POBHLLBLOML != FAGMGGJEEDO.POBHLLBLOML)
		{
			return false;
		}
		if (LBFFHLHDPHF != FAGMGGJEEDO.LBFFHLHDPHF)
		{
			return false;
		}
		if (DDIPHFLNMFC != FAGMGGJEEDO.DDIPHFLNMFC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ADJMMMLNCDK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ADJMMMLNCDK);
		}
		if (OBBFHLICMPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OBBFHLICMPP);
		}
		if (PNILJAKCCBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PNILJAKCCBL);
		}
		if (IAIBIGFEDFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IAIBIGFEDFH);
		}
		if (POBHLLBLOML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(POBHLLBLOML);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LBFFHLHDPHF);
		}
		if (DDIPHFLNMFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DDIPHFLNMFC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDPPKPNPPGP);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				ADJMMMLNCDK = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OBBFHLICMPP = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				PNILJAKCCBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IAIBIGFEDFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				POBHLLBLOML = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				LBFFHLHDPHF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				DDIPHFLNMFC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDPPKPNPPGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ADJMMMLNCDK.Length != 0)
			{
				ADJMMMLNCDK = FAGMGGJEEDO.ADJMMMLNCDK;
			}
			if (FAGMGGJEEDO.OBBFHLICMPP.Length != 0)
			{
				OBBFHLICMPP = FAGMGGJEEDO.OBBFHLICMPP;
			}
			if (FAGMGGJEEDO.PNILJAKCCBL != 0)
			{
				PNILJAKCCBL = FAGMGGJEEDO.PNILJAKCCBL;
			}
			if (FAGMGGJEEDO.IAIBIGFEDFH != 0)
			{
				IAIBIGFEDFH = FAGMGGJEEDO.IAIBIGFEDFH;
			}
			if (FAGMGGJEEDO.POBHLLBLOML != 0)
			{
				POBHLLBLOML = FAGMGGJEEDO.POBHLLBLOML;
			}
			if (FAGMGGJEEDO.LBFFHLHDPHF.Length != 0)
			{
				LBFFHLHDPHF = FAGMGGJEEDO.LBFFHLHDPHF;
			}
			if (FAGMGGJEEDO.DDIPHFLNMFC.Length != 0)
			{
				DDIPHFLNMFC = FAGMGGJEEDO.DDIPHFLNMFC;
			}
		}
	}

	[DebuggerNonUserCode]
	public HDPPKPNPPGP()
	{
	}

	[DebuggerNonUserCode]
	public HDPPKPNPPGP(HDPPKPNPPGP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EFDLEFINOMA = FAGMGGJEEDO.EFDLEFINOMA;
		GFKHIHGAJLJ = FAGMGGJEEDO.GFKHIHGAJLJ;
		OGGIOINNHAJ = FAGMGGJEEDO.OGGIOINNHAJ;
		GLKGBFLHKBD = FAGMGGJEEDO.GLKGBFLHKBD;
		DGKDABKFGNC = FAGMGGJEEDO.DGKDABKFGNC;
		KMMNEOIDNEL = FAGMGGJEEDO.KMMNEOIDNEL;
		HEJNFHHLEKC = FAGMGGJEEDO.HEJNFHHLEKC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ADJMMMLNCDK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ADJMMMLNCDK);
		}
		if (OBBFHLICMPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBBFHLICMPP);
		}
		if (PNILJAKCCBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNILJAKCCBL);
		}
		if (IAIBIGFEDFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAIBIGFEDFH);
		}
		if (POBHLLBLOML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POBHLLBLOML);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LBFFHLHDPHF);
		}
		if (DDIPHFLNMFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDIPHFLNMFC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ADJMMMLNCDK.Length != 0)
		{
			num ^= ADJMMMLNCDK.GetHashCode();
		}
		if (OBBFHLICMPP.Length != 0)
		{
			num ^= OBBFHLICMPP.GetHashCode();
		}
		if (PNILJAKCCBL != 0)
		{
			num ^= PNILJAKCCBL.GetHashCode();
		}
		if (IAIBIGFEDFH != 0)
		{
			num ^= IAIBIGFEDFH.GetHashCode();
		}
		if (POBHLLBLOML != 0)
		{
			num ^= POBHLLBLOML.GetHashCode();
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num ^= LBFFHLHDPHF.GetHashCode();
		}
		if (DDIPHFLNMFC.Length != 0)
		{
			num ^= DDIPHFLNMFC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HDPPKPNPPGP Clone()
	{
		return new HDPPKPNPPGP(this);
	}
}
