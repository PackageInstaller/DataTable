using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDMDMPHADHM : FNJFJGIKAEC, IMessage<EDMDMPHADHM>, IMessage, IEquatable<EDMDMPHADHM>, IDeepCloneable<EDMDMPHADHM>
{
	private static readonly MessageParser<EDMDMPHADHM> MMNJJHHIGGP = new MessageParser<EDMDMPHADHM>(() => new EDMDMPHADHM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KLJJPIBNHOC = 2;

	private uint KEADINEFOMM;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int OCGHPKAEPFL = 4;

	private uint AADOIBGMNHK;

	public const int MOPEFCAJPAN = 5;

	private static readonly FieldCodec<uint> GDFMJDFDJBE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> JMCMENHEHEO = new RepeatedField<uint>();

	public const int EHIGBFKDMNC = 6;

	private string NGOCDDJIDAH = "";

	[DebuggerNonUserCode]
	public static MessageParser<EDMDMPHADHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AnniversaryConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ICAIOOPLBAD
	{
		get
		{
			return KEADINEFOMM;
		}
		set
		{
			KEADINEFOMM = value;
		}
	}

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

	[DebuggerNonUserCode]
	public RepeatedField<uint> BMOLBNJOBDB => JMCMENHEHEO;

	[DebuggerNonUserCode]
	public string LIINNODFBNF
	{
		get
		{
			return NGOCDDJIDAH;
		}
		set
		{
			NGOCDDJIDAH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KNEMMMIOCAB => ICAIOOPLBAD;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint IMBDBDFDNLH => DNKINNAGKKE;

	public RepeatedField<uint> KIGFCKJIJIA => BMOLBNJOBDB;

	public string KHPHBMHEKFE => LIINNODFBNF;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ICAIOOPLBAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICAIOOPLBAD);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNKINNAGKKE);
		}
		num += JMCMENHEHEO.CalculateSize(GDFMJDFDJBE);
		if (LIINNODFBNF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LIINNODFBNF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ICAIOOPLBAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ICAIOOPLBAD);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DNKINNAGKKE);
		}
		JMCMENHEHEO.WriteTo(PIDKCNDGKEF, GDFMJDFDJBE);
		if (LIINNODFBNF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(LIINNODFBNF);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EDMDMPHADHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ICAIOOPLBAD != 0)
			{
				ICAIOOPLBAD = FAGMGGJEEDO.ICAIOOPLBAD;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			JMCMENHEHEO.Add(FAGMGGJEEDO.JMCMENHEHEO);
			if (FAGMGGJEEDO.LIINNODFBNF.Length != 0)
			{
				LIINNODFBNF = FAGMGGJEEDO.LIINNODFBNF;
			}
		}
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
			case 16u:
				ICAIOOPLBAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DNKINNAGKKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				JMCMENHEHEO.AddEntriesFrom(NJLELAOLJLP, GDFMJDFDJBE);
				break;
			case 50u:
				LIINNODFBNF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(EDMDMPHADHM FAGMGGJEEDO)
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
		if (ICAIOOPLBAD != FAGMGGJEEDO.ICAIOOPLBAD)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (!JMCMENHEHEO.Equals(FAGMGGJEEDO.JMCMENHEHEO))
		{
			return false;
		}
		if (LIINNODFBNF != FAGMGGJEEDO.LIINNODFBNF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EDMDMPHADHM Clone()
	{
		return new EDMDMPHADHM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDMDMPHADHM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EDMDMPHADHM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ICAIOOPLBAD != 0)
		{
			num ^= ICAIOOPLBAD.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		num ^= JMCMENHEHEO.GetHashCode();
		if (LIINNODFBNF.Length != 0)
		{
			num ^= LIINNODFBNF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EDMDMPHADHM(EDMDMPHADHM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KEADINEFOMM = FAGMGGJEEDO.KEADINEFOMM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		JMCMENHEHEO = FAGMGGJEEDO.JMCMENHEHEO.Clone();
		NGOCDDJIDAH = FAGMGGJEEDO.NGOCDDJIDAH;
	}
}
