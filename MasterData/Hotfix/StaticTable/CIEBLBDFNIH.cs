using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CIEBLBDFNIH : FNJFJGIKAEC, IMessage<CIEBLBDFNIH>, IMessage, IEquatable<CIEBLBDFNIH>, IDeepCloneable<CIEBLBDFNIH>
{
	private static readonly MessageParser<CIEBLBDFNIH> MMNJJHHIGGP = new MessageParser<CIEBLBDFNIH>(() => new CIEBLBDFNIH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int PFGJLDJHAIE = 4;

	private uint PHGIKJOKPFI;

	public const int ONOHHBBPDMG = 5;

	private static readonly FieldCodec<uint> NEOHKMGLMAA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OJPAIPCCBAA = new RepeatedField<uint>();

	public const int PFNBDLJCNEF = 6;

	private static readonly FieldCodec<uint> LHEENKMAIOM = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JFODHCBJLDJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CIEBLBDFNIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NFavorDefinitionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EMGJFOBBAAK
	{
		get
		{
			return PHGIKJOKPFI;
		}
		set
		{
			PHGIKJOKPFI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CHGPKLPIOLG => OJPAIPCCBAA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FDDCEOPCIDA => JFODHCBJLDJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint NOMICHBCPEB => EMGJFOBBAAK;

	public RepeatedField<uint> DHKBIKLGEEO => CHGPKLPIOLG;

	public RepeatedField<uint> PIHMCGALGGN => FDDCEOPCIDA;

	[DebuggerNonUserCode]
	public CIEBLBDFNIH Clone()
	{
		return new CIEBLBDFNIH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIEBLBDFNIH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (EMGJFOBBAAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMGJFOBBAAK);
		}
		num += OJPAIPCCBAA.CalculateSize(NEOHKMGLMAA);
		return num + JFODHCBJLDJ.CalculateSize(LHEENKMAIOM);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				EMGJFOBBAAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				OJPAIPCCBAA.AddEntriesFrom(NJLELAOLJLP, NEOHKMGLMAA);
				break;
			case 48u:
			case 50u:
				JFODHCBJLDJ.AddEntriesFrom(NJLELAOLJLP, LHEENKMAIOM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CIEBLBDFNIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.EMGJFOBBAAK != 0)
			{
				EMGJFOBBAAK = FAGMGGJEEDO.EMGJFOBBAAK;
			}
			OJPAIPCCBAA.Add(FAGMGGJEEDO.OJPAIPCCBAA);
			JFODHCBJLDJ.Add(FAGMGGJEEDO.JFODHCBJLDJ);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (EMGJFOBBAAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EMGJFOBBAAK);
		}
		OJPAIPCCBAA.WriteTo(PIDKCNDGKEF, NEOHKMGLMAA);
		JFODHCBJLDJ.WriteTo(PIDKCNDGKEF, LHEENKMAIOM);
	}

	[DebuggerNonUserCode]
	public CIEBLBDFNIH(CIEBLBDFNIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		PHGIKJOKPFI = FAGMGGJEEDO.PHGIKJOKPFI;
		OJPAIPCCBAA = FAGMGGJEEDO.OJPAIPCCBAA.Clone();
		JFODHCBJLDJ = FAGMGGJEEDO.JFODHCBJLDJ.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (EMGJFOBBAAK != 0)
		{
			num ^= EMGJFOBBAAK.GetHashCode();
		}
		num ^= OJPAIPCCBAA.GetHashCode();
		return num ^ JFODHCBJLDJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CIEBLBDFNIH()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CIEBLBDFNIH FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (EMGJFOBBAAK != FAGMGGJEEDO.EMGJFOBBAAK)
		{
			return false;
		}
		if (!OJPAIPCCBAA.Equals(FAGMGGJEEDO.OJPAIPCCBAA))
		{
			return false;
		}
		if (!JFODHCBJLDJ.Equals(FAGMGGJEEDO.JFODHCBJLDJ))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
