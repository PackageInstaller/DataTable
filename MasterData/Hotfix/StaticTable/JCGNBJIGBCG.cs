using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCGNBJIGBCG : FNJFJGIKAEC, IMessage<JCGNBJIGBCG>, IMessage, IEquatable<JCGNBJIGBCG>, IDeepCloneable<JCGNBJIGBCG>
{
	private static readonly MessageParser<JCGNBJIGBCG> MMNJJHHIGGP = new MessageParser<JCGNBJIGBCG>(() => new JCGNBJIGBCG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int LKLGFFBMGNN = 3;

	private uint BLBHJKJBAKM;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int GCDPNIAGFDI = 5;

	private static readonly MapField<uint, uint>.Codec HBKPBIPPLIP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> OFPHJABODPE = new MapField<uint, uint>();

	public const int CJNAAJNBDDD = 6;

	private uint NIIEPDKCAGH;

	[DebuggerNonUserCode]
	public static MessageParser<JCGNBJIGBCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSkillLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BCOCAKLHABK => OFPHJABODPE;

	[DebuggerNonUserCode]
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public MapField<uint, uint> DHFDLIIJLKP => BCOCAKLHABK;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	[DebuggerNonUserCode]
	public bool Equals(JCGNBJIGBCG FAGMGGJEEDO)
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
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!BCOCAKLHABK.Equals(FAGMGGJEEDO.BCOCAKLHABK))
		{
			return false;
		}
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		return true;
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
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= BCOCAKLHABK.GetHashCode();
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCGNBJIGBCG FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
			{
				AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			OFPHJABODPE.Add(FAGMGGJEEDO.OFPHJABODPE);
			if (FAGMGGJEEDO.JIIEFKICIIB != 0)
			{
				JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
			}
		}
	}

	[DebuggerNonUserCode]
	public JCGNBJIGBCG(JCGNBJIGBCG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE.Clone();
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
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
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		OFPHJABODPE.WriteTo(PIDKCNDGKEF, HBKPBIPPLIP);
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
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
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += OFPHJABODPE.CalculateSize(HBKPBIPPLIP);
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCGNBJIGBCG);
	}

	[DebuggerNonUserCode]
	public JCGNBJIGBCG Clone()
	{
		return new JCGNBJIGBCG(this);
	}

	[DebuggerNonUserCode]
	public JCGNBJIGBCG()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OFPHJABODPE.AddEntriesFrom(NJLELAOLJLP, HBKPBIPPLIP);
				break;
			case 48u:
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
