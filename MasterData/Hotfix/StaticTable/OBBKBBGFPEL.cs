using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OBBKBBGFPEL : FNJFJGIKAEC, IMessage<OBBKBBGFPEL>, IMessage, IEquatable<OBBKBBGFPEL>, IDeepCloneable<OBBKBBGFPEL>
{
	private static readonly MessageParser<OBBKBBGFPEL> MMNJJHHIGGP = new MessageParser<OBBKBBGFPEL>(() => new OBBKBBGFPEL());

	public const int LCCPONNLFDL = 1;

	private uint GGFGHKEDIDM;

	public const int BANFGNNJHPC = 2;

	private uint IIFEOLOMCAJ;

	public const int GCIEKPNBCOM = 3;

	private JPKBLHJDOAI LOJKIKPICAE;

	public const int PFJPCHAINKH = 4;

	private string LOCIFJIFCHD = "";

	public const int MDMOLDFFMIJ = 5;

	private uint MIKPNECJENM;

	public const int FOCPPHKONGD = 6;

	private uint JGOHKIDIPJK;

	public const int KNMGIAJKPPJ = 7;

	private uint AEJOOIPOHPM;

	public const int BEDBPAEAGIO = 8;

	private uint CIOJFLPKBFE;

	public const int ECKECIBJHCI = 9;

	private uint BJDMHGMOCKL;

	public const int OCGHPKAEPFL = 10;

	private uint AADOIBGMNHK;

	[DebuggerNonUserCode]
	public static MessageParser<OBBKBBGFPEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimRecipeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GCKODEEJDMP
	{
		get
		{
			return IIFEOLOMCAJ;
		}
		set
		{
			IIFEOLOMCAJ = value;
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
	public uint IAJNLAOGADE
	{
		get
		{
			return MIKPNECJENM;
		}
		set
		{
			MIKPNECJENM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PENPFCCIAAH
	{
		get
		{
			return JGOHKIDIPJK;
		}
		set
		{
			JGOHKIDIPJK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JNBLNNDEDBP
	{
		get
		{
			return AEJOOIPOHPM;
		}
		set
		{
			AEJOOIPOHPM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JAMKGPHBOJJ
	{
		get
		{
			return CIOJFLPKBFE;
		}
		set
		{
			CIOJFLPKBFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	public uint LNDDNIDDPND => PJANDAKLMFD;

	public uint FNFAOHNCBBG => GCKODEEJDMP;

	public JPKBLHJDOAI DBCHFKDOFCJ => DGDOMFEACDB;

	public string LPJJJAIBMCO => CKHEJFABKIO;

	public uint HMLBFOGPODI => IAJNLAOGADE;

	public uint NPCAKMLJGIJ => PENPFCCIAAH;

	public uint NIHHLAILPOL => JNBLNNDEDBP;

	public uint JPGIEMAMMPJ => JAMKGPHBOJJ;

	public uint LMPKNNDBFFF => FJGEBJEBPJG;

	public uint IMBDBDFDNLH => DNKINNAGKKE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PJANDAKLMFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJANDAKLMFD);
		}
		if (GCKODEEJDMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCKODEEJDMP);
		}
		if (LOJKIKPICAE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGDOMFEACDB);
		}
		if (CKHEJFABKIO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CKHEJFABKIO);
		}
		if (IAJNLAOGADE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAJNLAOGADE);
		}
		if (PENPFCCIAAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PENPFCCIAAH);
		}
		if (JNBLNNDEDBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNBLNNDEDBP);
		}
		if (JAMKGPHBOJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAMKGPHBOJJ);
		}
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJGEBJEBPJG);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNKINNAGKKE);
		}
		return num;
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
			case 16u:
				GCKODEEJDMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (LOJKIKPICAE == null)
				{
					LOJKIKPICAE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LOJKIKPICAE);
				break;
			case 34u:
				CKHEJFABKIO = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IAJNLAOGADE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PENPFCCIAAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JNBLNNDEDBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JAMKGPHBOJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DNKINNAGKKE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PJANDAKLMFD != 0)
		{
			num ^= PJANDAKLMFD.GetHashCode();
		}
		if (GCKODEEJDMP != 0)
		{
			num ^= GCKODEEJDMP.GetHashCode();
		}
		if (LOJKIKPICAE != null)
		{
			num ^= DGDOMFEACDB.GetHashCode();
		}
		if (CKHEJFABKIO.Length != 0)
		{
			num ^= CKHEJFABKIO.GetHashCode();
		}
		if (IAJNLAOGADE != 0)
		{
			num ^= IAJNLAOGADE.GetHashCode();
		}
		if (PENPFCCIAAH != 0)
		{
			num ^= PENPFCCIAAH.GetHashCode();
		}
		if (JNBLNNDEDBP != 0)
		{
			num ^= JNBLNNDEDBP.GetHashCode();
		}
		if (JAMKGPHBOJJ != 0)
		{
			num ^= JAMKGPHBOJJ.GetHashCode();
		}
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBBKBBGFPEL);
	}

	public override long GetID()
	{
		return PJANDAKLMFD;
	}

	[DebuggerNonUserCode]
	public bool Equals(OBBKBBGFPEL FAGMGGJEEDO)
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
		if (GCKODEEJDMP != FAGMGGJEEDO.GCKODEEJDMP)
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
		if (IAJNLAOGADE != FAGMGGJEEDO.IAJNLAOGADE)
		{
			return false;
		}
		if (PENPFCCIAAH != FAGMGGJEEDO.PENPFCCIAAH)
		{
			return false;
		}
		if (JNBLNNDEDBP != FAGMGGJEEDO.JNBLNNDEDBP)
		{
			return false;
		}
		if (JAMKGPHBOJJ != FAGMGGJEEDO.JAMKGPHBOJJ)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OBBKBBGFPEL Clone()
	{
		return new OBBKBBGFPEL(this);
	}

	[DebuggerNonUserCode]
	public OBBKBBGFPEL()
	{
	}

	[DebuggerNonUserCode]
	public OBBKBBGFPEL(OBBKBBGFPEL FAGMGGJEEDO)
		: this()
	{
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM;
		IIFEOLOMCAJ = FAGMGGJEEDO.IIFEOLOMCAJ;
		DGDOMFEACDB = ((FAGMGGJEEDO.LOJKIKPICAE != null) ? FAGMGGJEEDO.DGDOMFEACDB.Clone() : null);
		LOCIFJIFCHD = FAGMGGJEEDO.LOCIFJIFCHD;
		MIKPNECJENM = FAGMGGJEEDO.MIKPNECJENM;
		JGOHKIDIPJK = FAGMGGJEEDO.JGOHKIDIPJK;
		AEJOOIPOHPM = FAGMGGJEEDO.AEJOOIPOHPM;
		CIOJFLPKBFE = FAGMGGJEEDO.CIOJFLPKBFE;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PJANDAKLMFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PJANDAKLMFD);
		}
		if (GCKODEEJDMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GCKODEEJDMP);
		}
		if (LOJKIKPICAE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DGDOMFEACDB);
		}
		if (CKHEJFABKIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CKHEJFABKIO);
		}
		if (IAJNLAOGADE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IAJNLAOGADE);
		}
		if (PENPFCCIAAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PENPFCCIAAH);
		}
		if (JNBLNNDEDBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JNBLNNDEDBP);
		}
		if (JAMKGPHBOJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JAMKGPHBOJJ);
		}
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FJGEBJEBPJG);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DNKINNAGKKE);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBBKBBGFPEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PJANDAKLMFD != 0)
		{
			PJANDAKLMFD = FAGMGGJEEDO.PJANDAKLMFD;
		}
		if (FAGMGGJEEDO.GCKODEEJDMP != 0)
		{
			GCKODEEJDMP = FAGMGGJEEDO.GCKODEEJDMP;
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
		if (FAGMGGJEEDO.IAJNLAOGADE != 0)
		{
			IAJNLAOGADE = FAGMGGJEEDO.IAJNLAOGADE;
		}
		if (FAGMGGJEEDO.PENPFCCIAAH != 0)
		{
			PENPFCCIAAH = FAGMGGJEEDO.PENPFCCIAAH;
		}
		if (FAGMGGJEEDO.JNBLNNDEDBP != 0)
		{
			JNBLNNDEDBP = FAGMGGJEEDO.JNBLNNDEDBP;
		}
		if (FAGMGGJEEDO.JAMKGPHBOJJ != 0)
		{
			JAMKGPHBOJJ = FAGMGGJEEDO.JAMKGPHBOJJ;
		}
		if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
		if (FAGMGGJEEDO.DNKINNAGKKE != 0)
		{
			DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
		}
	}
}
