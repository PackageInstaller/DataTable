using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAJFPFMAKBI : FNJFJGIKAEC, IMessage<JAJFPFMAKBI>, IMessage, IEquatable<JAJFPFMAKBI>, IDeepCloneable<JAJFPFMAKBI>
{
	private static readonly MessageParser<JAJFPFMAKBI> MMNJJHHIGGP = new MessageParser<JAJFPFMAKBI>(() => new JAJFPFMAKBI());

	public const int OJHLCIJBAKP = 1;

	private uint ADEEBBNAEJE;

	public const int NFDGHOCKOKC = 2;

	private uint NPNBILLABOL;

	public const int KBJBGBIGFEM = 3;

	private string PJGJHKFLNOF = "";

	public const int NNMLIOFLFJP = 4;

	private uint LFKCBPHLJPC;

	public const int KDHDHPDJCEG = 5;

	private JPKBLHJDOAI AFDKJOKBDFL;

	public const int JAEJNCHCOEH = 6;

	private string DMNNCGNKKJG = "";

	public const int OENMAFHLGOJ = 7;

	private uint JDBIGNIPJCJ;

	public const int MHFCKEIKKEH = 8;

	private uint NIGNBJDNLPJ;

	public const int CIKGPPNMCNP = 9;

	private static readonly FieldCodec<uint> LJFCAHOBEGL = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> MKPFFKDDHEB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JAJFPFMAKBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ArticleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KJDGFOJPJCL
	{
		get
		{
			return ADEEBBNAEJE;
		}
		set
		{
			ADEEBBNAEJE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGBHEEJGMBK
	{
		get
		{
			return NPNBILLABOL;
		}
		set
		{
			NPNBILLABOL = value;
		}
	}

	[DebuggerNonUserCode]
	public string NFAFOKCJINK
	{
		get
		{
			return PJGJHKFLNOF;
		}
		set
		{
			PJGJHKFLNOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EBBMKNMKILA
	{
		get
		{
			return LFKCBPHLJPC;
		}
		set
		{
			LFKCBPHLJPC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BNCONPKIAKF
	{
		get
		{
			return AFDKJOKBDFL;
		}
		set
		{
			AFDKJOKBDFL = value;
		}
	}

	[DebuggerNonUserCode]
	public string JIOIBJPNNDB
	{
		get
		{
			return DMNNCGNKKJG;
		}
		set
		{
			DMNNCGNKKJG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CMCIMDCHCFL
	{
		get
		{
			return JDBIGNIPJCJ;
		}
		set
		{
			JDBIGNIPJCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCAPPFGMKCB
	{
		get
		{
			return NIGNBJDNLPJ;
		}
		set
		{
			NIGNBJDNLPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JMPIDLEGGNB => MKPFFKDDHEB;

	public uint OAECAMNLCID => KJDGFOJPJCL;

	public uint MEADJEFAKLH => OGBHEEJGMBK;

	public string EKEGCFLMJLD => NFAFOKCJINK;

	public uint GPDDACIFEMK => EBBMKNMKILA;

	public JPKBLHJDOAI PAHGGMFHDJO => BNCONPKIAKF;

	public string EDNHHEIJAFM => JIOIBJPNNDB;

	public uint CNHAGDMIOMC => CMCIMDCHCFL;

	public uint FHENCNIJMCG => DCAPPFGMKCB;

	public RepeatedField<uint> AIPMEHDLOGA => JMPIDLEGGNB;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KJDGFOJPJCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJDGFOJPJCL);
		}
		if (OGBHEEJGMBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OGBHEEJGMBK);
		}
		if (NFAFOKCJINK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NFAFOKCJINK);
		}
		if (EBBMKNMKILA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EBBMKNMKILA);
		}
		if (AFDKJOKBDFL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(BNCONPKIAKF);
		}
		if (JIOIBJPNNDB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JIOIBJPNNDB);
		}
		if (CMCIMDCHCFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CMCIMDCHCFL);
		}
		if (DCAPPFGMKCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DCAPPFGMKCB);
		}
		MKPFFKDDHEB.WriteTo(PIDKCNDGKEF, LJFCAHOBEGL);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAJFPFMAKBI);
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
				KJDGFOJPJCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OGBHEEJGMBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NFAFOKCJINK = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				EBBMKNMKILA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (AFDKJOKBDFL == null)
				{
					AFDKJOKBDFL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AFDKJOKBDFL);
				break;
			case 50u:
				JIOIBJPNNDB = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				CMCIMDCHCFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DCAPPFGMKCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				MKPFFKDDHEB.AddEntriesFrom(NJLELAOLJLP, LJFCAHOBEGL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJDGFOJPJCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJDGFOJPJCL);
		}
		if (OGBHEEJGMBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBHEEJGMBK);
		}
		if (NFAFOKCJINK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NFAFOKCJINK);
		}
		if (EBBMKNMKILA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBBMKNMKILA);
		}
		if (AFDKJOKBDFL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BNCONPKIAKF);
		}
		if (JIOIBJPNNDB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JIOIBJPNNDB);
		}
		if (CMCIMDCHCFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMCIMDCHCFL);
		}
		if (DCAPPFGMKCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCAPPFGMKCB);
		}
		return num + MKPFFKDDHEB.CalculateSize(LJFCAHOBEGL);
	}

	[DebuggerNonUserCode]
	public JAJFPFMAKBI(JAJFPFMAKBI FAGMGGJEEDO)
		: this()
	{
		ADEEBBNAEJE = FAGMGGJEEDO.ADEEBBNAEJE;
		NPNBILLABOL = FAGMGGJEEDO.NPNBILLABOL;
		PJGJHKFLNOF = FAGMGGJEEDO.PJGJHKFLNOF;
		LFKCBPHLJPC = FAGMGGJEEDO.LFKCBPHLJPC;
		BNCONPKIAKF = ((FAGMGGJEEDO.AFDKJOKBDFL != null) ? FAGMGGJEEDO.BNCONPKIAKF.Clone() : null);
		DMNNCGNKKJG = FAGMGGJEEDO.DMNNCGNKKJG;
		JDBIGNIPJCJ = FAGMGGJEEDO.JDBIGNIPJCJ;
		NIGNBJDNLPJ = FAGMGGJEEDO.NIGNBJDNLPJ;
		MKPFFKDDHEB = FAGMGGJEEDO.MKPFFKDDHEB.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJDGFOJPJCL != 0)
		{
			num ^= KJDGFOJPJCL.GetHashCode();
		}
		if (OGBHEEJGMBK != 0)
		{
			num ^= OGBHEEJGMBK.GetHashCode();
		}
		if (NFAFOKCJINK.Length != 0)
		{
			num ^= NFAFOKCJINK.GetHashCode();
		}
		if (EBBMKNMKILA != 0)
		{
			num ^= EBBMKNMKILA.GetHashCode();
		}
		if (AFDKJOKBDFL != null)
		{
			num ^= BNCONPKIAKF.GetHashCode();
		}
		if (JIOIBJPNNDB.Length != 0)
		{
			num ^= JIOIBJPNNDB.GetHashCode();
		}
		if (CMCIMDCHCFL != 0)
		{
			num ^= CMCIMDCHCFL.GetHashCode();
		}
		if (DCAPPFGMKCB != 0)
		{
			num ^= DCAPPFGMKCB.GetHashCode();
		}
		return num ^ MKPFFKDDHEB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAJFPFMAKBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KJDGFOJPJCL != 0)
		{
			KJDGFOJPJCL = FAGMGGJEEDO.KJDGFOJPJCL;
		}
		if (FAGMGGJEEDO.OGBHEEJGMBK != 0)
		{
			OGBHEEJGMBK = FAGMGGJEEDO.OGBHEEJGMBK;
		}
		if (FAGMGGJEEDO.NFAFOKCJINK.Length != 0)
		{
			NFAFOKCJINK = FAGMGGJEEDO.NFAFOKCJINK;
		}
		if (FAGMGGJEEDO.EBBMKNMKILA != 0)
		{
			EBBMKNMKILA = FAGMGGJEEDO.EBBMKNMKILA;
		}
		if (FAGMGGJEEDO.AFDKJOKBDFL != null)
		{
			if (AFDKJOKBDFL == null)
			{
				AFDKJOKBDFL = new JPKBLHJDOAI();
			}
			BNCONPKIAKF.MergeFrom(FAGMGGJEEDO.BNCONPKIAKF);
		}
		if (FAGMGGJEEDO.JIOIBJPNNDB.Length != 0)
		{
			JIOIBJPNNDB = FAGMGGJEEDO.JIOIBJPNNDB;
		}
		if (FAGMGGJEEDO.CMCIMDCHCFL != 0)
		{
			CMCIMDCHCFL = FAGMGGJEEDO.CMCIMDCHCFL;
		}
		if (FAGMGGJEEDO.DCAPPFGMKCB != 0)
		{
			DCAPPFGMKCB = FAGMGGJEEDO.DCAPPFGMKCB;
		}
		MKPFFKDDHEB.Add(FAGMGGJEEDO.MKPFFKDDHEB);
	}

	[DebuggerNonUserCode]
	public bool Equals(JAJFPFMAKBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJDGFOJPJCL != FAGMGGJEEDO.KJDGFOJPJCL)
		{
			return false;
		}
		if (OGBHEEJGMBK != FAGMGGJEEDO.OGBHEEJGMBK)
		{
			return false;
		}
		if (NFAFOKCJINK != FAGMGGJEEDO.NFAFOKCJINK)
		{
			return false;
		}
		if (EBBMKNMKILA != FAGMGGJEEDO.EBBMKNMKILA)
		{
			return false;
		}
		if (!object.Equals(BNCONPKIAKF, FAGMGGJEEDO.BNCONPKIAKF))
		{
			return false;
		}
		if (JIOIBJPNNDB != FAGMGGJEEDO.JIOIBJPNNDB)
		{
			return false;
		}
		if (CMCIMDCHCFL != FAGMGGJEEDO.CMCIMDCHCFL)
		{
			return false;
		}
		if (DCAPPFGMKCB != FAGMGGJEEDO.DCAPPFGMKCB)
		{
			return false;
		}
		if (!MKPFFKDDHEB.Equals(FAGMGGJEEDO.MKPFFKDDHEB))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return KJDGFOJPJCL;
	}

	[DebuggerNonUserCode]
	public JAJFPFMAKBI Clone()
	{
		return new JAJFPFMAKBI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JAJFPFMAKBI()
	{
	}
}
