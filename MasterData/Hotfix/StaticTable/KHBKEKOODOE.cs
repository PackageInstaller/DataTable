using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KHBKEKOODOE : FNJFJGIKAEC, IMessage<KHBKEKOODOE>, IMessage, IEquatable<KHBKEKOODOE>, IDeepCloneable<KHBKEKOODOE>
{
	private static readonly MessageParser<KHBKEKOODOE> MMNJJHHIGGP = new MessageParser<KHBKEKOODOE>(() => new KHBKEKOODOE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JBBLBLBIPDN = 2;

	private string EPMFFFFHCIB = "";

	public const int JEIHOJFPOJH = 3;

	private static readonly MapField<uint, uint>.Codec HCJEHLIAHIA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> KELGJFFNIBE = new MapField<uint, uint>();

	public const int PBNFCBHHOIE = 4;

	private string OFOICMAGJDA = "";

	public const int KGPEFJCIAEE = 5;

	private static readonly MapField<uint, uint>.Codec COJGKKAGAEO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> EMCEGADBMAP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KHBKEKOODOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIngameFactoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PLACILCFEGI
	{
		get
		{
			return EPMFFFFHCIB;
		}
		set
		{
			EPMFFFFHCIB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EEPMKMCFANM => KELGJFFNIBE;

	[DebuggerNonUserCode]
	public string JIMIAKLFLKN
	{
		get
		{
			return OFOICMAGJDA;
		}
		set
		{
			OFOICMAGJDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EDDHHJDMMAA => EMCEGADBMAP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OFCANFNGNME => PLACILCFEGI;

	public MapField<uint, uint> OBEEEOMDNMD => EEPMKMCFANM;

	public string IPFDBEKOKOD => JIMIAKLFLKN;

	public MapField<uint, uint> AJGJEMGAOIE => EDDHHJDMMAA;

	[DebuggerNonUserCode]
	public KHBKEKOODOE Clone()
	{
		return new KHBKEKOODOE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PLACILCFEGI.Length != 0)
		{
			num ^= PLACILCFEGI.GetHashCode();
		}
		num ^= EEPMKMCFANM.GetHashCode();
		if (JIMIAKLFLKN.Length != 0)
		{
			num ^= JIMIAKLFLKN.GetHashCode();
		}
		return num ^ EDDHHJDMMAA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KHBKEKOODOE(KHBKEKOODOE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EPMFFFFHCIB = FAGMGGJEEDO.EPMFFFFHCIB;
		KELGJFFNIBE = FAGMGGJEEDO.KELGJFFNIBE.Clone();
		OFOICMAGJDA = FAGMGGJEEDO.OFOICMAGJDA;
		EMCEGADBMAP = FAGMGGJEEDO.EMCEGADBMAP.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PLACILCFEGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PLACILCFEGI);
		}
		KELGJFFNIBE.WriteTo(PIDKCNDGKEF, HCJEHLIAHIA);
		if (JIMIAKLFLKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JIMIAKLFLKN);
		}
		EMCEGADBMAP.WriteTo(PIDKCNDGKEF, COJGKKAGAEO);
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PLACILCFEGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PLACILCFEGI);
		}
		num += KELGJFFNIBE.CalculateSize(HCJEHLIAHIA);
		if (JIMIAKLFLKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JIMIAKLFLKN);
		}
		return num + EMCEGADBMAP.CalculateSize(COJGKKAGAEO);
	}

	[DebuggerNonUserCode]
	public bool Equals(KHBKEKOODOE FAGMGGJEEDO)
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
		if (PLACILCFEGI != FAGMGGJEEDO.PLACILCFEGI)
		{
			return false;
		}
		if (!EEPMKMCFANM.Equals(FAGMGGJEEDO.EEPMKMCFANM))
		{
			return false;
		}
		if (JIMIAKLFLKN != FAGMGGJEEDO.JIMIAKLFLKN)
		{
			return false;
		}
		if (!EDDHHJDMMAA.Equals(FAGMGGJEEDO.EDDHHJDMMAA))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KHBKEKOODOE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KHBKEKOODOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PLACILCFEGI.Length != 0)
			{
				PLACILCFEGI = FAGMGGJEEDO.PLACILCFEGI;
			}
			KELGJFFNIBE.Add(FAGMGGJEEDO.KELGJFFNIBE);
			if (FAGMGGJEEDO.JIMIAKLFLKN.Length != 0)
			{
				JIMIAKLFLKN = FAGMGGJEEDO.JIMIAKLFLKN;
			}
			EMCEGADBMAP.Add(FAGMGGJEEDO.EMCEGADBMAP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHBKEKOODOE);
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
				PLACILCFEGI = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				KELGJFFNIBE.AddEntriesFrom(NJLELAOLJLP, HCJEHLIAHIA);
				break;
			case 34u:
				JIMIAKLFLKN = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				EMCEGADBMAP.AddEntriesFrom(NJLELAOLJLP, COJGKKAGAEO);
				break;
			}
		}
	}
}
