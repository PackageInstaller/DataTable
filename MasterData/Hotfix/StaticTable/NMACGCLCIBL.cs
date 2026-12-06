using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NMACGCLCIBL : FNJFJGIKAEC, IMessage<NMACGCLCIBL>, IMessage, IEquatable<NMACGCLCIBL>, IDeepCloneable<NMACGCLCIBL>
{
	private static readonly MessageParser<NMACGCLCIBL> MMNJJHHIGGP = new MessageParser<NMACGCLCIBL>(() => new NMACGCLCIBL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int MEMHKFIHOMB = 5;

	private string DEGJFEIGBBC = "";

	public const int HFNEDOLDPOE = 6;

	private uint JCJCNHJNLHA;

	[DebuggerNonUserCode]
	public static MessageParser<NMACGCLCIBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarInformationGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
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
	public string HMNNLOKILOB
	{
		get
		{
			return DEGJFEIGBBC;
		}
		set
		{
			DEGJFEIGBBC = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string PKLDANNOAMF => HMNNLOKILOB;

	public uint NLNIODAMACF => BJHCINKIEBB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (HMNNLOKILOB.Length != 0)
		{
			num ^= HMNNLOKILOB.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NMACGCLCIBL()
	{
	}

	[DebuggerNonUserCode]
	public NMACGCLCIBL(NMACGCLCIBL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DEGJFEIGBBC = FAGMGGJEEDO.DEGJFEIGBBC;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (HMNNLOKILOB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HMNNLOKILOB);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				HMNNLOKILOB = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NMACGCLCIBL FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (HMNNLOKILOB != FAGMGGJEEDO.HMNNLOKILOB)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (HMNNLOKILOB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HMNNLOKILOB);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMACGCLCIBL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NMACGCLCIBL Clone()
	{
		return new NMACGCLCIBL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMACGCLCIBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.HMNNLOKILOB.Length != 0)
		{
			HMNNLOKILOB = FAGMGGJEEDO.HMNNLOKILOB;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
