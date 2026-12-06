using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OFBHGBPAOBJ : FNJFJGIKAEC, IMessage<OFBHGBPAOBJ>, IMessage, IEquatable<OFBHGBPAOBJ>, IDeepCloneable<OFBHGBPAOBJ>
{
	private static readonly MessageParser<OFBHGBPAOBJ> MMNJJHHIGGP = new MessageParser<OFBHGBPAOBJ>(() => new OFBHGBPAOBJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int JELOKNAMLKP = 4;

	private string JNKPGIMBBOI = "";

	public const int ECKECIBJHCI = 5;

	private uint BJDMHGMOCKL;

	public const int BLPCLJOMIFF = 6;

	private uint GOANGODKIFA;

	public const int INKLHNEKGJF = 7;

	private uint OJLBHDPDCIH;

	[DebuggerNonUserCode]
	public static MessageParser<OFBHGBPAOBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BehaviorDialogReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BJPEHPBPKOM
	{
		get
		{
			return JNKPGIMBBOI;
		}
		set
		{
			JNKPGIMBBOI = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint JODMODJEBCG
	{
		get
		{
			return GOANGODKIFA;
		}
		set
		{
			GOANGODKIFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGDHLPECLNN
	{
		get
		{
			return OJLBHDPDCIH;
		}
		set
		{
			OJLBHDPDCIH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string JCEIECIHNLE => BJPEHPBPKOM;

	public uint LMPKNNDBFFF => FJGEBJEBPJG;

	public uint EJEAFLAIJLG => JODMODJEBCG;

	public uint AKAHFJHHCML => DGDHLPECLNN;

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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BJPEHPBPKOM);
		}
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FJGEBJEBPJG);
		}
		if (JODMODJEBCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JODMODJEBCG);
		}
		if (DGDHLPECLNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DGDHLPECLNN);
		}
	}

	[DebuggerNonUserCode]
	public OFBHGBPAOBJ(OFBHGBPAOBJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		JNKPGIMBBOI = FAGMGGJEEDO.JNKPGIMBBOI;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		GOANGODKIFA = FAGMGGJEEDO.GOANGODKIFA;
		OJLBHDPDCIH = FAGMGGJEEDO.OJLBHDPDCIH;
	}

	[DebuggerNonUserCode]
	public bool Equals(OFBHGBPAOBJ FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (BJPEHPBPKOM != FAGMGGJEEDO.BJPEHPBPKOM)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (JODMODJEBCG != FAGMGGJEEDO.JODMODJEBCG)
		{
			return false;
		}
		if (DGDHLPECLNN != FAGMGGJEEDO.DGDHLPECLNN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFBHGBPAOBJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFBHGBPAOBJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.BJPEHPBPKOM.Length != 0)
			{
				BJPEHPBPKOM = FAGMGGJEEDO.BJPEHPBPKOM;
			}
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			if (FAGMGGJEEDO.JODMODJEBCG != 0)
			{
				JODMODJEBCG = FAGMGGJEEDO.JODMODJEBCG;
			}
			if (FAGMGGJEEDO.DGDHLPECLNN != 0)
			{
				DGDHLPECLNN = FAGMGGJEEDO.DGDHLPECLNN;
			}
		}
	}

	[DebuggerNonUserCode]
	public OFBHGBPAOBJ Clone()
	{
		return new OFBHGBPAOBJ(this);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			num ^= BJPEHPBPKOM.GetHashCode();
		}
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (JODMODJEBCG != 0)
		{
			num ^= JODMODJEBCG.GetHashCode();
		}
		if (DGDHLPECLNN != 0)
		{
			num ^= DGDHLPECLNN.GetHashCode();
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BJPEHPBPKOM = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JODMODJEBCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DGDHLPECLNN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPEHPBPKOM);
		}
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJGEBJEBPJG);
		}
		if (JODMODJEBCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODMODJEBCG);
		}
		if (DGDHLPECLNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGDHLPECLNN);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OFBHGBPAOBJ()
	{
	}
}
