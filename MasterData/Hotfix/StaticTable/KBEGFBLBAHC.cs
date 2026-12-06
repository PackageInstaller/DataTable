using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KBEGFBLBAHC : FNJFJGIKAEC, IMessage<KBEGFBLBAHC>, IMessage, IEquatable<KBEGFBLBAHC>, IDeepCloneable<KBEGFBLBAHC>
{
	private static readonly MessageParser<KBEGFBLBAHC> MMNJJHHIGGP = new MessageParser<KBEGFBLBAHC>(() => new KBEGFBLBAHC());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int LAJALFJENKH = 2;

	private int PIHDDFKBLJN;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int APKAJNGMFAN = 4;

	private JPKBLHJDOAI AJILMAKEGNI;

	[DebuggerNonUserCode]
	public static MessageParser<KBEGFBLBAHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementDescribeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public int IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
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
	public JPKBLHJDOAI LOBBEKICANH
	{
		get
		{
			return AJILMAKEGNI;
		}
		set
		{
			AJILMAKEGNI = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public int LLHOLOLDGHL => IILPPJKCLIO;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI KABIAOIHOKC => LOBBEKICANH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IILPPJKCLIO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (AJILMAKEGNI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LOBBEKICANH);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IILPPJKCLIO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (AJILMAKEGNI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOBBEKICANH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KBEGFBLBAHC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBEGFBLBAHC);
	}

	[DebuggerNonUserCode]
	public KBEGFBLBAHC(KBEGFBLBAHC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		LOBBEKICANH = ((FAGMGGJEEDO.AJILMAKEGNI != null) ? FAGMGGJEEDO.LOBBEKICANH.Clone() : null);
	}

	[DebuggerNonUserCode]
	public KBEGFBLBAHC Clone()
	{
		return new KBEGFBLBAHC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBEGFBLBAHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.AJILMAKEGNI != null)
		{
			if (AJILMAKEGNI == null)
			{
				AJILMAKEGNI = new JPKBLHJDOAI();
			}
			LOBBEKICANH.MergeFrom(FAGMGGJEEDO.LOBBEKICANH);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				IILPPJKCLIO = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (AJILMAKEGNI == null)
				{
					AJILMAKEGNI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AJILMAKEGNI);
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
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (AJILMAKEGNI != null)
		{
			num ^= LOBBEKICANH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBEGFBLBAHC FAGMGGJEEDO)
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
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(LOBBEKICANH, FAGMGGJEEDO.LOBBEKICANH))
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
