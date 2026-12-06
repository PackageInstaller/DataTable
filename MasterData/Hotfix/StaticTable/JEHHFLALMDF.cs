using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JEHHFLALMDF : FNJFJGIKAEC, IMessage<JEHHFLALMDF>, IMessage, IEquatable<JEHHFLALMDF>, IDeepCloneable<JEHHFLALMDF>
{
	private static readonly MessageParser<JEHHFLALMDF> MMNJJHHIGGP = new MessageParser<JEHHFLALMDF>(() => new JEHHFLALMDF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CGADMEMCPGP = 2;

	private JPKBLHJDOAI LGLECCKBKNI;

	public const int KANMKNEIPFL = 3;

	private JPKBLHJDOAI GCCEPCNLBPI;

	public const int HGAGINPHCFG = 4;

	private string BKBGFNGEFJB = "";

	[DebuggerNonUserCode]
	public static MessageParser<JEHHFLALMDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeShopDesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DEPHNOEGAFH
	{
		get
		{
			return LGLECCKBKNI;
		}
		set
		{
			LGLECCKBKNI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JAMGEIPHAME
	{
		get
		{
			return GCCEPCNLBPI;
		}
		set
		{
			GCCEPCNLBPI = value;
		}
	}

	[DebuggerNonUserCode]
	public string PKINGNJCLPE
	{
		get
		{
			return BKBGFNGEFJB;
		}
		set
		{
			BKBGFNGEFJB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI CHBKPEIDKKI => DEPHNOEGAFH;

	public JPKBLHJDOAI BJGOCKDBDIN => JAMGEIPHAME;

	public string HNKMHNBCDNL => PKINGNJCLPE;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEHHFLALMDF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEHHFLALMDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LGLECCKBKNI != null)
		{
			if (LGLECCKBKNI == null)
			{
				LGLECCKBKNI = new JPKBLHJDOAI();
			}
			DEPHNOEGAFH.MergeFrom(FAGMGGJEEDO.DEPHNOEGAFH);
		}
		if (FAGMGGJEEDO.GCCEPCNLBPI != null)
		{
			if (GCCEPCNLBPI == null)
			{
				GCCEPCNLBPI = new JPKBLHJDOAI();
			}
			JAMGEIPHAME.MergeFrom(FAGMGGJEEDO.JAMGEIPHAME);
		}
		if (FAGMGGJEEDO.PKINGNJCLPE.Length != 0)
		{
			PKINGNJCLPE = FAGMGGJEEDO.PKINGNJCLPE;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JEHHFLALMDF FAGMGGJEEDO)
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
		if (!object.Equals(DEPHNOEGAFH, FAGMGGJEEDO.DEPHNOEGAFH))
		{
			return false;
		}
		if (!object.Equals(JAMGEIPHAME, FAGMGGJEEDO.JAMGEIPHAME))
		{
			return false;
		}
		if (PKINGNJCLPE != FAGMGGJEEDO.PKINGNJCLPE)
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
		if (LGLECCKBKNI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DEPHNOEGAFH);
		}
		if (GCCEPCNLBPI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JAMGEIPHAME);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKINGNJCLPE);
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
		if (LGLECCKBKNI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DEPHNOEGAFH);
		}
		if (GCCEPCNLBPI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JAMGEIPHAME);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PKINGNJCLPE);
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
		if (LGLECCKBKNI != null)
		{
			num ^= DEPHNOEGAFH.GetHashCode();
		}
		if (GCCEPCNLBPI != null)
		{
			num ^= JAMGEIPHAME.GetHashCode();
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num ^= PKINGNJCLPE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JEHHFLALMDF()
	{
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
				if (LGLECCKBKNI == null)
				{
					LGLECCKBKNI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LGLECCKBKNI);
				break;
			case 26u:
				if (GCCEPCNLBPI == null)
				{
					GCCEPCNLBPI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCCEPCNLBPI);
				break;
			case 34u:
				PKINGNJCLPE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JEHHFLALMDF Clone()
	{
		return new JEHHFLALMDF(this);
	}

	[DebuggerNonUserCode]
	public JEHHFLALMDF(JEHHFLALMDF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DEPHNOEGAFH = ((FAGMGGJEEDO.LGLECCKBKNI != null) ? FAGMGGJEEDO.DEPHNOEGAFH.Clone() : null);
		JAMGEIPHAME = ((FAGMGGJEEDO.GCCEPCNLBPI != null) ? FAGMGGJEEDO.JAMGEIPHAME.Clone() : null);
		BKBGFNGEFJB = FAGMGGJEEDO.BKBGFNGEFJB;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
