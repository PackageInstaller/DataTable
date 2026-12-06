using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IDACGGJGIGJ : FNJFJGIKAEC, IMessage<IDACGGJGIGJ>, IMessage, IEquatable<IDACGGJGIGJ>, IDeepCloneable<IDACGGJGIGJ>
{
	private static readonly MessageParser<IDACGGJGIGJ> MMNJJHHIGGP = new MessageParser<IDACGGJGIGJ>(() => new IDACGGJGIGJ());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int EHNCHFHHLOA = 2;

	private JPKBLHJDOAI CNIPJGDNKCI;

	public const int KBGMBKMBHPC = 3;

	private string JGFPHPGMPJE = "";

	public const int GOHAIIFLAAE = 4;

	private string CKKKFPJBCFM = "";

	public const int DINDMGNJHIF = 5;

	private string GMAEMCGIHND = "";

	public const int LOMBLLKBLMP = 6;

	private string BBPKKKFMIPL = "";

	public const int CILIMEJFIJD = 7;

	private uint GLIELKLMPMO;

	public const int IIKELDLOOFM = 8;

	private uint IHHBEMMENOH;

	[DebuggerNonUserCode]
	public static MessageParser<IDACGGJGIGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TaskTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PKODEHJJAIN
	{
		get
		{
			return CNIPJGDNKCI;
		}
		set
		{
			CNIPJGDNKCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string GFDGEIHJDBO
	{
		get
		{
			return JGFPHPGMPJE;
		}
		set
		{
			JGFPHPGMPJE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BDGODPFDMFH
	{
		get
		{
			return CKKKFPJBCFM;
		}
		set
		{
			CKKKFPJBCFM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PDOLDLKCMLL
	{
		get
		{
			return GMAEMCGIHND;
		}
		set
		{
			GMAEMCGIHND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PDIBDIMAOFJ
	{
		get
		{
			return BBPKKKFMIPL;
		}
		set
		{
			BBPKKKFMIPL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

	public string EPIJCLBGBDI => GFDGEIHJDBO;

	public string OMAJLNLBHFJ => BDGODPFDMFH;

	public string EKIKDKIBGMC => PDOLDLKCMLL;

	public string OFLKAPBMGJO => PDIBDIMAOFJ;

	public uint CKGCAOMHEGM => EJINJNLEOFD;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
		if (GFDGEIHJDBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GFDGEIHJDBO);
		}
		if (BDGODPFDMFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BDGODPFDMFH);
		}
		if (PDOLDLKCMLL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PDOLDLKCMLL);
		}
		if (PDIBDIMAOFJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(PDIBDIMAOFJ);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
	}

	[DebuggerNonUserCode]
	public IDACGGJGIGJ Clone()
	{
		return new IDACGGJGIGJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (CNIPJGDNKCI != null)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		if (GFDGEIHJDBO.Length != 0)
		{
			num ^= GFDGEIHJDBO.GetHashCode();
		}
		if (BDGODPFDMFH.Length != 0)
		{
			num ^= BDGODPFDMFH.GetHashCode();
		}
		if (PDOLDLKCMLL.Length != 0)
		{
			num ^= PDOLDLKCMLL.GetHashCode();
		}
		if (PDIBDIMAOFJ.Length != 0)
		{
			num ^= PDIBDIMAOFJ.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IDACGGJGIGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(PKODEHJJAIN, FAGMGGJEEDO.PKODEHJJAIN))
		{
			return false;
		}
		if (GFDGEIHJDBO != FAGMGGJEEDO.GFDGEIHJDBO)
		{
			return false;
		}
		if (BDGODPFDMFH != FAGMGGJEEDO.BDGODPFDMFH)
		{
			return false;
		}
		if (PDOLDLKCMLL != FAGMGGJEEDO.PDOLDLKCMLL)
		{
			return false;
		}
		if (PDIBDIMAOFJ != FAGMGGJEEDO.PDIBDIMAOFJ)
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		return true;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CNIPJGDNKCI == null)
				{
					CNIPJGDNKCI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNIPJGDNKCI);
				break;
			case 26u:
				GFDGEIHJDBO = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BDGODPFDMFH = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				PDOLDLKCMLL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				PDIBDIMAOFJ = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (CNIPJGDNKCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKODEHJJAIN);
		}
		if (GFDGEIHJDBO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GFDGEIHJDBO);
		}
		if (BDGODPFDMFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDGODPFDMFH);
		}
		if (PDOLDLKCMLL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PDOLDLKCMLL);
		}
		if (PDIBDIMAOFJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PDIBDIMAOFJ);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IDACGGJGIGJ(IDACGGJGIGJ FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
		JGFPHPGMPJE = FAGMGGJEEDO.JGFPHPGMPJE;
		CKKKFPJBCFM = FAGMGGJEEDO.CKKKFPJBCFM;
		GMAEMCGIHND = FAGMGGJEEDO.GMAEMCGIHND;
		BBPKKKFMIPL = FAGMGGJEEDO.BBPKKKFMIPL;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IDACGGJGIGJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IDACGGJGIGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.CNIPJGDNKCI != null)
		{
			if (CNIPJGDNKCI == null)
			{
				CNIPJGDNKCI = new JPKBLHJDOAI();
			}
			PKODEHJJAIN.MergeFrom(FAGMGGJEEDO.PKODEHJJAIN);
		}
		if (FAGMGGJEEDO.GFDGEIHJDBO.Length != 0)
		{
			GFDGEIHJDBO = FAGMGGJEEDO.GFDGEIHJDBO;
		}
		if (FAGMGGJEEDO.BDGODPFDMFH.Length != 0)
		{
			BDGODPFDMFH = FAGMGGJEEDO.BDGODPFDMFH;
		}
		if (FAGMGGJEEDO.PDOLDLKCMLL.Length != 0)
		{
			PDOLDLKCMLL = FAGMGGJEEDO.PDOLDLKCMLL;
		}
		if (FAGMGGJEEDO.PDIBDIMAOFJ.Length != 0)
		{
			PDIBDIMAOFJ = FAGMGGJEEDO.PDIBDIMAOFJ;
		}
		if (FAGMGGJEEDO.EJINJNLEOFD != 0)
		{
			EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDACGGJGIGJ);
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}
}
