using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PIMKKLCHMJD : FNJFJGIKAEC, IMessage<PIMKKLCHMJD>, IMessage, IEquatable<PIMKKLCHMJD>, IDeepCloneable<PIMKKLCHMJD>
{
	private static readonly MessageParser<PIMKKLCHMJD> MMNJJHHIGGP = new MessageParser<PIMKKLCHMJD>(() => new PIMKKLCHMJD());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int BMAMHMJOHBL = 2;

	private LEAFEKFNKIO KEDGLHMJMIG;

	public const int MKNIKICPGDO = 3;

	private JPKBLHJDOAI IMEMCJGFPPE;

	public const int HJIOHLKDKDD = 4;

	private string AMPGOFNKJKN = "";

	public const int JPKHNJDDFIF = 5;

	private DBFBAGHFNGC AKHGFEKJFDE;

	public const int FFOELACHOHE = 6;

	private static readonly FieldCodec<uint> IEHFGMFNLHB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> CBDCCMLOAMO = new RepeatedField<uint>();

	public const int IEAHLCIAPEL = 7;

	private uint KAFIPENOOAF;

	public const int NDGCLNNDDAG = 8;

	private uint CJHHMABPKJM;

	public const int MCNNJLNIDMN = 9;

	private uint BIBBJIIOEJP;

	[DebuggerNonUserCode]
	public static MessageParser<PIMKKLCHMJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public LEAFEKFNKIO GKKGIDAEMFK
	{
		get
		{
			return KEDGLHMJMIG;
		}
		set
		{
			KEDGLHMJMIG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MJCCJIAMGLI
	{
		get
		{
			return IMEMCJGFPPE;
		}
		set
		{
			IMEMCJGFPPE = value;
		}
	}

	[DebuggerNonUserCode]
	public string FIHIOOIEMPG
	{
		get
		{
			return AMPGOFNKJKN;
		}
		set
		{
			AMPGOFNKJKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public DBFBAGHFNGC EOODMNGPLBG
	{
		get
		{
			return AKHGFEKJFDE;
		}
		set
		{
			AKHGFEKJFDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NADEHFLKBLP => CBDCCMLOAMO;

	[DebuggerNonUserCode]
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGENLOMJHOK
	{
		get
		{
			return CJHHMABPKJM;
		}
		set
		{
			CJHHMABPKJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJMDMEEDFAC
	{
		get
		{
			return BIBBJIIOEJP;
		}
		set
		{
			BIBBJIIOEJP = value;
		}
	}

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public LEAFEKFNKIO MOCPBJJIDNB => GKKGIDAEMFK;

	public JPKBLHJDOAI DPFGPFKGCJO => MJCCJIAMGLI;

	public string NEEMGOMLFFE => FIHIOOIEMPG;

	public DBFBAGHFNGC GCGALJKGBCI => EOODMNGPLBG;

	public RepeatedField<uint> PPNCHEFALFD => NADEHFLKBLP;

	public uint CEIHHNFIKJP => OIOGIAAKIGN;

	public uint IHIPNBAPOLA => MGENLOMJHOK;

	public uint GPBPGEOIJAE => AJMDMEEDFAC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIMKKLCHMJD);
	}

	[DebuggerNonUserCode]
	public PIMKKLCHMJD Clone()
	{
		return new PIMKKLCHMJD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (GKKGIDAEMFK != LEAFEKFNKIO.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)GKKGIDAEMFK);
		}
		if (IMEMCJGFPPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MJCCJIAMGLI);
		}
		if (FIHIOOIEMPG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FIHIOOIEMPG);
		}
		if (EOODMNGPLBG != DBFBAGHFNGC.None)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)EOODMNGPLBG);
		}
		CBDCCMLOAMO.WriteTo(PIDKCNDGKEF, IEHFGMFNLHB);
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		if (MGENLOMJHOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MGENLOMJHOK);
		}
		if (AJMDMEEDFAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(AJMDMEEDFAC);
		}
	}

	[DebuggerNonUserCode]
	public PIMKKLCHMJD()
	{
	}

	[DebuggerNonUserCode]
	public PIMKKLCHMJD(PIMKKLCHMJD FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		KEDGLHMJMIG = FAGMGGJEEDO.KEDGLHMJMIG;
		MJCCJIAMGLI = ((FAGMGGJEEDO.IMEMCJGFPPE != null) ? FAGMGGJEEDO.MJCCJIAMGLI.Clone() : null);
		AMPGOFNKJKN = FAGMGGJEEDO.AMPGOFNKJKN;
		AKHGFEKJFDE = FAGMGGJEEDO.AKHGFEKJFDE;
		CBDCCMLOAMO = FAGMGGJEEDO.CBDCCMLOAMO.Clone();
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		CJHHMABPKJM = FAGMGGJEEDO.CJHHMABPKJM;
		BIBBJIIOEJP = FAGMGGJEEDO.BIBBJIIOEJP;
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PIMKKLCHMJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.GKKGIDAEMFK != LEAFEKFNKIO.None)
		{
			GKKGIDAEMFK = FAGMGGJEEDO.GKKGIDAEMFK;
		}
		if (FAGMGGJEEDO.IMEMCJGFPPE != null)
		{
			if (IMEMCJGFPPE == null)
			{
				IMEMCJGFPPE = new JPKBLHJDOAI();
			}
			MJCCJIAMGLI.MergeFrom(FAGMGGJEEDO.MJCCJIAMGLI);
		}
		if (FAGMGGJEEDO.FIHIOOIEMPG.Length != 0)
		{
			FIHIOOIEMPG = FAGMGGJEEDO.FIHIOOIEMPG;
		}
		if (FAGMGGJEEDO.EOODMNGPLBG != DBFBAGHFNGC.None)
		{
			EOODMNGPLBG = FAGMGGJEEDO.EOODMNGPLBG;
		}
		CBDCCMLOAMO.Add(FAGMGGJEEDO.CBDCCMLOAMO);
		if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
		{
			OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
		}
		if (FAGMGGJEEDO.MGENLOMJHOK != 0)
		{
			MGENLOMJHOK = FAGMGGJEEDO.MGENLOMJHOK;
		}
		if (FAGMGGJEEDO.AJMDMEEDFAC != 0)
		{
			AJMDMEEDFAC = FAGMGGJEEDO.AJMDMEEDFAC;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (GKKGIDAEMFK != LEAFEKFNKIO.None)
		{
			num ^= GKKGIDAEMFK.GetHashCode();
		}
		if (IMEMCJGFPPE != null)
		{
			num ^= MJCCJIAMGLI.GetHashCode();
		}
		if (FIHIOOIEMPG.Length != 0)
		{
			num ^= FIHIOOIEMPG.GetHashCode();
		}
		if (EOODMNGPLBG != DBFBAGHFNGC.None)
		{
			num ^= EOODMNGPLBG.GetHashCode();
		}
		num ^= CBDCCMLOAMO.GetHashCode();
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		if (MGENLOMJHOK != 0)
		{
			num ^= MGENLOMJHOK.GetHashCode();
		}
		if (AJMDMEEDFAC != 0)
		{
			num ^= AJMDMEEDFAC.GetHashCode();
		}
		return num;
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
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (GKKGIDAEMFK != LEAFEKFNKIO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GKKGIDAEMFK);
		}
		if (IMEMCJGFPPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJCCJIAMGLI);
		}
		if (FIHIOOIEMPG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FIHIOOIEMPG);
		}
		if (EOODMNGPLBG != DBFBAGHFNGC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EOODMNGPLBG);
		}
		num += CBDCCMLOAMO.CalculateSize(IEHFGMFNLHB);
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		if (MGENLOMJHOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGENLOMJHOK);
		}
		if (AJMDMEEDFAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJMDMEEDFAC);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KEDGLHMJMIG = (LEAFEKFNKIO)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				if (IMEMCJGFPPE == null)
				{
					IMEMCJGFPPE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IMEMCJGFPPE);
				break;
			case 34u:
				FIHIOOIEMPG = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				AKHGFEKJFDE = (DBFBAGHFNGC)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
			case 50u:
				CBDCCMLOAMO.AddEntriesFrom(NJLELAOLJLP, IEHFGMFNLHB);
				break;
			case 56u:
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MGENLOMJHOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				AJMDMEEDFAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PIMKKLCHMJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (GKKGIDAEMFK != FAGMGGJEEDO.GKKGIDAEMFK)
		{
			return false;
		}
		if (!object.Equals(MJCCJIAMGLI, FAGMGGJEEDO.MJCCJIAMGLI))
		{
			return false;
		}
		if (FIHIOOIEMPG != FAGMGGJEEDO.FIHIOOIEMPG)
		{
			return false;
		}
		if (EOODMNGPLBG != FAGMGGJEEDO.EOODMNGPLBG)
		{
			return false;
		}
		if (!CBDCCMLOAMO.Equals(FAGMGGJEEDO.CBDCCMLOAMO))
		{
			return false;
		}
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (MGENLOMJHOK != FAGMGGJEEDO.MGENLOMJHOK)
		{
			return false;
		}
		if (AJMDMEEDFAC != FAGMGGJEEDO.AJMDMEEDFAC)
		{
			return false;
		}
		return true;
	}
}
