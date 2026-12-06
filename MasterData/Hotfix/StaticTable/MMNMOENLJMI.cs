using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MMNMOENLJMI : FNJFJGIKAEC, IMessage<MMNMOENLJMI>, IMessage, IEquatable<MMNMOENLJMI>, IDeepCloneable<MMNMOENLJMI>
{
	private static readonly MessageParser<MMNMOENLJMI> MMNJJHHIGGP = new MessageParser<MMNMOENLJMI>(() => new MMNMOENLJMI());

	public const int LCCPONNLFDL = 1;

	private uint GGFGHKEDIDM;

	public const int GCIEKPNBCOM = 2;

	private JPKBLHJDOAI LOJKIKPICAE;

	public const int PFJPCHAINKH = 3;

	private string LOCIFJIFCHD = "";

	public const int HMBMDIAFJOL = 4;

	private uint EDJCAIAOBCA;

	public const int DJKBGKKKPPP = 5;

	private uint IFFCNKAPMKN;

	public const int ADGFCMGAJOB = 6;

	private uint BKKCDOKIKOH;

	public const int NCMHNGOPAEG = 7;

	private uint BIEOBFNKFEH;

	public const int LNEHILIKJFA = 8;

	private uint FIEMJIIFFIH;

	public const int KGBFKAOOIGA = 9;

	private uint IKFLFEICAIB;

	public const int PJLBJIHHJNO = 10;

	private uint BBJGKFIPFOB;

	public const int IOPINMJMOON = 11;

	private uint GANHNBGLIFL;

	[DebuggerNonUserCode]
	public static MessageParser<MMNMOENLJMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2RecipeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PJANDAKLMFD
	{
		get
		{
			return GGFGHKEDIDM;
		}
		set
		{
			GGFGHKEDIDM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DGDOMFEACDB
	{
		get
		{
			return LOJKIKPICAE;
		}
		set
		{
			LOJKIKPICAE = value;
		}
	}

	[DebuggerNonUserCode]
	public string CKHEJFABKIO
	{
		get
		{
			return LOCIFJIFCHD;
		}
		set
		{
			LOCIFJIFCHD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HBJIGKABPOK
	{
		get
		{
			return EDJCAIAOBCA;
		}
		set
		{
			EDJCAIAOBCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNCMBHOBHKC
	{
		get
		{
			return IFFCNKAPMKN;
		}
		set
		{
			IFFCNKAPMKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BPBNLCDJJPF
	{
		get
		{
			return BKKCDOKIKOH;
		}
		set
		{
			BKKCDOKIKOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEMNLMMIHEM
	{
		get
		{
			return BIEOBFNKFEH;
		}
		set
		{
			BIEOBFNKFEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GIELCMMOAPL
	{
		get
		{
			return FIEMJIIFFIH;
		}
		set
		{
			FIEMJIIFFIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DAMLHPBJMNC
	{
		get
		{
			return IKFLFEICAIB;
		}
		set
		{
			IKFLFEICAIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHBNLPLAKFO
	{
		get
		{
			return BBJGKFIPFOB;
		}
		set
		{
			BBJGKFIPFOB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDFBGFNAGMC
	{
		get
		{
			return GANHNBGLIFL;
		}
		set
		{
			GANHNBGLIFL = value;
		}
	}

	public uint LNDDNIDDPND => PJANDAKLMFD;

	public JPKBLHJDOAI DBCHFKDOFCJ => DGDOMFEACDB;

	public string LPJJJAIBMCO => CKHEJFABKIO;

	public uint EMLHMLDBFPE => HBJIGKABPOK;

	public uint BBBPCMOAOJK => NNCMBHOBHKC;

	public uint BEKOFAAOMBN => BPBNLCDJJPF;

	public uint PKLABFNKNFH => KEMNLMMIHEM;

	public uint NEBPHJEJMLF => GIELCMMOAPL;

	public uint LGJGLAANDDN => DAMLHPBJMNC;

	public uint BBFMOAKKHLN => KHBNLPLAKFO;

	public uint PGBFEGBCDJK => IDFBGFNAGMC;

	[DebuggerNonUserCode]
	public MMNMOENLJMI Clone()
	{
		return new MMNMOENLJMI(this);
	}

	public override long GetID()
	{
		return PJANDAKLMFD;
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
				PJANDAKLMFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LOJKIKPICAE == null)
				{
					LOJKIKPICAE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LOJKIKPICAE);
				break;
			case 26u:
				CKHEJFABKIO = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				HBJIGKABPOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NNCMBHOBHKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BPBNLCDJJPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KEMNLMMIHEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GIELCMMOAPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DAMLHPBJMNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KHBNLPLAKFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IDFBGFNAGMC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MMNMOENLJMI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PJANDAKLMFD != 0)
		{
			num ^= PJANDAKLMFD.GetHashCode();
		}
		if (LOJKIKPICAE != null)
		{
			num ^= DGDOMFEACDB.GetHashCode();
		}
		if (CKHEJFABKIO.Length != 0)
		{
			num ^= CKHEJFABKIO.GetHashCode();
		}
		if (HBJIGKABPOK != 0)
		{
			num ^= HBJIGKABPOK.GetHashCode();
		}
		if (NNCMBHOBHKC != 0)
		{
			num ^= NNCMBHOBHKC.GetHashCode();
		}
		if (BPBNLCDJJPF != 0)
		{
			num ^= BPBNLCDJJPF.GetHashCode();
		}
		if (KEMNLMMIHEM != 0)
		{
			num ^= KEMNLMMIHEM.GetHashCode();
		}
		if (GIELCMMOAPL != 0)
		{
			num ^= GIELCMMOAPL.GetHashCode();
		}
		if (DAMLHPBJMNC != 0)
		{
			num ^= DAMLHPBJMNC.GetHashCode();
		}
		if (KHBNLPLAKFO != 0)
		{
			num ^= KHBNLPLAKFO.GetHashCode();
		}
		if (IDFBGFNAGMC != 0)
		{
			num ^= IDFBGFNAGMC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PJANDAKLMFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PJANDAKLMFD);
		}
		if (LOJKIKPICAE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DGDOMFEACDB);
		}
		if (CKHEJFABKIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CKHEJFABKIO);
		}
		if (HBJIGKABPOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HBJIGKABPOK);
		}
		if (NNCMBHOBHKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NNCMBHOBHKC);
		}
		if (BPBNLCDJJPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BPBNLCDJJPF);
		}
		if (KEMNLMMIHEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KEMNLMMIHEM);
		}
		if (GIELCMMOAPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GIELCMMOAPL);
		}
		if (DAMLHPBJMNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DAMLHPBJMNC);
		}
		if (KHBNLPLAKFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KHBNLPLAKFO);
		}
		if (IDFBGFNAGMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IDFBGFNAGMC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMNMOENLJMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PJANDAKLMFD != 0)
		{
			PJANDAKLMFD = FAGMGGJEEDO.PJANDAKLMFD;
		}
		if (FAGMGGJEEDO.LOJKIKPICAE != null)
		{
			if (LOJKIKPICAE == null)
			{
				LOJKIKPICAE = new JPKBLHJDOAI();
			}
			DGDOMFEACDB.MergeFrom(FAGMGGJEEDO.DGDOMFEACDB);
		}
		if (FAGMGGJEEDO.CKHEJFABKIO.Length != 0)
		{
			CKHEJFABKIO = FAGMGGJEEDO.CKHEJFABKIO;
		}
		if (FAGMGGJEEDO.HBJIGKABPOK != 0)
		{
			HBJIGKABPOK = FAGMGGJEEDO.HBJIGKABPOK;
		}
		if (FAGMGGJEEDO.NNCMBHOBHKC != 0)
		{
			NNCMBHOBHKC = FAGMGGJEEDO.NNCMBHOBHKC;
		}
		if (FAGMGGJEEDO.BPBNLCDJJPF != 0)
		{
			BPBNLCDJJPF = FAGMGGJEEDO.BPBNLCDJJPF;
		}
		if (FAGMGGJEEDO.KEMNLMMIHEM != 0)
		{
			KEMNLMMIHEM = FAGMGGJEEDO.KEMNLMMIHEM;
		}
		if (FAGMGGJEEDO.GIELCMMOAPL != 0)
		{
			GIELCMMOAPL = FAGMGGJEEDO.GIELCMMOAPL;
		}
		if (FAGMGGJEEDO.DAMLHPBJMNC != 0)
		{
			DAMLHPBJMNC = FAGMGGJEEDO.DAMLHPBJMNC;
		}
		if (FAGMGGJEEDO.KHBNLPLAKFO != 0)
		{
			KHBNLPLAKFO = FAGMGGJEEDO.KHBNLPLAKFO;
		}
		if (FAGMGGJEEDO.IDFBGFNAGMC != 0)
		{
			IDFBGFNAGMC = FAGMGGJEEDO.IDFBGFNAGMC;
		}
	}

	[DebuggerNonUserCode]
	public MMNMOENLJMI(MMNMOENLJMI FAGMGGJEEDO)
		: this()
	{
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM;
		DGDOMFEACDB = ((FAGMGGJEEDO.LOJKIKPICAE != null) ? FAGMGGJEEDO.DGDOMFEACDB.Clone() : null);
		LOCIFJIFCHD = FAGMGGJEEDO.LOCIFJIFCHD;
		EDJCAIAOBCA = FAGMGGJEEDO.EDJCAIAOBCA;
		IFFCNKAPMKN = FAGMGGJEEDO.IFFCNKAPMKN;
		BKKCDOKIKOH = FAGMGGJEEDO.BKKCDOKIKOH;
		BIEOBFNKFEH = FAGMGGJEEDO.BIEOBFNKFEH;
		FIEMJIIFFIH = FAGMGGJEEDO.FIEMJIIFFIH;
		IKFLFEICAIB = FAGMGGJEEDO.IKFLFEICAIB;
		BBJGKFIPFOB = FAGMGGJEEDO.BBJGKFIPFOB;
		GANHNBGLIFL = FAGMGGJEEDO.GANHNBGLIFL;
	}

	[DebuggerNonUserCode]
	public bool Equals(MMNMOENLJMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PJANDAKLMFD != FAGMGGJEEDO.PJANDAKLMFD)
		{
			return false;
		}
		if (!object.Equals(DGDOMFEACDB, FAGMGGJEEDO.DGDOMFEACDB))
		{
			return false;
		}
		if (CKHEJFABKIO != FAGMGGJEEDO.CKHEJFABKIO)
		{
			return false;
		}
		if (HBJIGKABPOK != FAGMGGJEEDO.HBJIGKABPOK)
		{
			return false;
		}
		if (NNCMBHOBHKC != FAGMGGJEEDO.NNCMBHOBHKC)
		{
			return false;
		}
		if (BPBNLCDJJPF != FAGMGGJEEDO.BPBNLCDJJPF)
		{
			return false;
		}
		if (KEMNLMMIHEM != FAGMGGJEEDO.KEMNLMMIHEM)
		{
			return false;
		}
		if (GIELCMMOAPL != FAGMGGJEEDO.GIELCMMOAPL)
		{
			return false;
		}
		if (DAMLHPBJMNC != FAGMGGJEEDO.DAMLHPBJMNC)
		{
			return false;
		}
		if (KHBNLPLAKFO != FAGMGGJEEDO.KHBNLPLAKFO)
		{
			return false;
		}
		if (IDFBGFNAGMC != FAGMGGJEEDO.IDFBGFNAGMC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMNMOENLJMI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PJANDAKLMFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJANDAKLMFD);
		}
		if (LOJKIKPICAE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGDOMFEACDB);
		}
		if (CKHEJFABKIO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CKHEJFABKIO);
		}
		if (HBJIGKABPOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBJIGKABPOK);
		}
		if (NNCMBHOBHKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNCMBHOBHKC);
		}
		if (BPBNLCDJJPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPBNLCDJJPF);
		}
		if (KEMNLMMIHEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEMNLMMIHEM);
		}
		if (GIELCMMOAPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIELCMMOAPL);
		}
		if (DAMLHPBJMNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAMLHPBJMNC);
		}
		if (KHBNLPLAKFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHBNLPLAKFO);
		}
		if (IDFBGFNAGMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDFBGFNAGMC);
		}
		return num;
	}
}
