using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IKCNODDDIHA : FNJFJGIKAEC, IMessage<IKCNODDDIHA>, IMessage, IEquatable<IKCNODDDIHA>, IDeepCloneable<IKCNODDDIHA>
{
	private static readonly MessageParser<IKCNODDDIHA> MMNJJHHIGGP = new MessageParser<IKCNODDDIHA>(() => new IKCNODDDIHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int EGPDIPKHAAE = 4;

	private uint KLCDNJDDNBP;

	public const int KICCCLEIOIA = 5;

	private static readonly FieldCodec<uint> KGJLJIIDMCC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CFBAHCOABCM = new RepeatedField<uint>();

	public const int BOGHDCELIOD = 6;

	private string CJODIKNOIMO = "";

	[DebuggerNonUserCode]
	public static MessageParser<IKCNODDDIHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityGachaGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HAKJIMACJMN
	{
		get
		{
			return KLCDNJDDNBP;
		}
		set
		{
			KLCDNJDDNBP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OAAAPBCGKBM => CFBAHCOABCM;

	[DebuggerNonUserCode]
	public string KENAGJOFPCP
	{
		get
		{
			return CJODIKNOIMO;
		}
		set
		{
			CJODIKNOIMO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint JGCLALCNDOH => HAKJIMACJMN;

	public RepeatedField<uint> PJCENFAKHBI => OAAAPBCGKBM;

	public string DGGKDKEIFCC => KENAGJOFPCP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IKCNODDDIHA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (HAKJIMACJMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HAKJIMACJMN);
		}
		CFBAHCOABCM.WriteTo(PIDKCNDGKEF, KGJLJIIDMCC);
		if (KENAGJOFPCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KENAGJOFPCP);
		}
	}

	[DebuggerNonUserCode]
	public IKCNODDDIHA Clone()
	{
		return new IKCNODDDIHA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKCNODDDIHA);
	}

	[DebuggerNonUserCode]
	public IKCNODDDIHA(IKCNODDDIHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		KLCDNJDDNBP = FAGMGGJEEDO.KLCDNJDDNBP;
		CFBAHCOABCM = FAGMGGJEEDO.CFBAHCOABCM.Clone();
		CJODIKNOIMO = FAGMGGJEEDO.CJODIKNOIMO;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HAKJIMACJMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				CFBAHCOABCM.AddEntriesFrom(NJLELAOLJLP, KGJLJIIDMCC);
				break;
			case 50u:
				KENAGJOFPCP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (HAKJIMACJMN != 0)
		{
			num ^= HAKJIMACJMN.GetHashCode();
		}
		num ^= CFBAHCOABCM.GetHashCode();
		if (KENAGJOFPCP.Length != 0)
		{
			num ^= KENAGJOFPCP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKCNODDDIHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.HAKJIMACJMN != 0)
			{
				HAKJIMACJMN = FAGMGGJEEDO.HAKJIMACJMN;
			}
			CFBAHCOABCM.Add(FAGMGGJEEDO.CFBAHCOABCM);
			if (FAGMGGJEEDO.KENAGJOFPCP.Length != 0)
			{
				KENAGJOFPCP = FAGMGGJEEDO.KENAGJOFPCP;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IKCNODDDIHA FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (HAKJIMACJMN != FAGMGGJEEDO.HAKJIMACJMN)
		{
			return false;
		}
		if (!CFBAHCOABCM.Equals(FAGMGGJEEDO.CFBAHCOABCM))
		{
			return false;
		}
		if (KENAGJOFPCP != FAGMGGJEEDO.KENAGJOFPCP)
		{
			return false;
		}
		return true;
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (HAKJIMACJMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAKJIMACJMN);
		}
		num += CFBAHCOABCM.CalculateSize(KGJLJIIDMCC);
		if (KENAGJOFPCP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KENAGJOFPCP);
		}
		return num;
	}
}
