using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CFOALKFCDOE : FNJFJGIKAEC, IMessage<CFOALKFCDOE>, IMessage, IEquatable<CFOALKFCDOE>, IDeepCloneable<CFOALKFCDOE>
{
	private static readonly MessageParser<CFOALKFCDOE> MMNJJHHIGGP = new MessageParser<CFOALKFCDOE>(() => new CFOALKFCDOE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FEEHPPPFACO = 2;

	private JPKBLHJDOAI IPHMMKHENMB;

	public const int HMOMFJJMKPP = 3;

	private JPKBLHJDOAI GBEGNLOCOPH;

	public const int HGAGINPHCFG = 4;

	private string BKBGFNGEFJB = "";

	[DebuggerNonUserCode]
	public static MessageParser<CFOALKFCDOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeGunDesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI IEHGNLBAODJ
	{
		get
		{
			return IPHMMKHENMB;
		}
		set
		{
			IPHMMKHENMB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DGGOIPOMKNE
	{
		get
		{
			return GBEGNLOCOPH;
		}
		set
		{
			GBEGNLOCOPH = value;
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

	public JPKBLHJDOAI KLFHNMGMEOB => IEHGNLBAODJ;

	public JPKBLHJDOAI GHKKGEDFKME => DGGOIPOMKNE;

	public string HNKMHNBCDNL => PKINGNJCLPE;

	[DebuggerNonUserCode]
	public CFOALKFCDOE(CFOALKFCDOE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IEHGNLBAODJ = ((FAGMGGJEEDO.IPHMMKHENMB != null) ? FAGMGGJEEDO.IEHGNLBAODJ.Clone() : null);
		DGGOIPOMKNE = ((FAGMGGJEEDO.GBEGNLOCOPH != null) ? FAGMGGJEEDO.DGGOIPOMKNE.Clone() : null);
		BKBGFNGEFJB = FAGMGGJEEDO.BKBGFNGEFJB;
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
				if (IPHMMKHENMB == null)
				{
					IPHMMKHENMB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IPHMMKHENMB);
				break;
			case 26u:
				if (GBEGNLOCOPH == null)
				{
					GBEGNLOCOPH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GBEGNLOCOPH);
				break;
			case 34u:
				PKINGNJCLPE = NJLELAOLJLP.ReadString();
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
		if (IPHMMKHENMB != null)
		{
			num ^= IEHGNLBAODJ.GetHashCode();
		}
		if (GBEGNLOCOPH != null)
		{
			num ^= DGGOIPOMKNE.GetHashCode();
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num ^= PKINGNJCLPE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CFOALKFCDOE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFOALKFCDOE);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(CFOALKFCDOE FAGMGGJEEDO)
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
		if (!object.Equals(IEHGNLBAODJ, FAGMGGJEEDO.IEHGNLBAODJ))
		{
			return false;
		}
		if (!object.Equals(DGGOIPOMKNE, FAGMGGJEEDO.DGGOIPOMKNE))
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
	public void MergeFrom(CFOALKFCDOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IPHMMKHENMB != null)
		{
			if (IPHMMKHENMB == null)
			{
				IPHMMKHENMB = new JPKBLHJDOAI();
			}
			IEHGNLBAODJ.MergeFrom(FAGMGGJEEDO.IEHGNLBAODJ);
		}
		if (FAGMGGJEEDO.GBEGNLOCOPH != null)
		{
			if (GBEGNLOCOPH == null)
			{
				GBEGNLOCOPH = new JPKBLHJDOAI();
			}
			DGGOIPOMKNE.MergeFrom(FAGMGGJEEDO.DGGOIPOMKNE);
		}
		if (FAGMGGJEEDO.PKINGNJCLPE.Length != 0)
		{
			PKINGNJCLPE = FAGMGGJEEDO.PKINGNJCLPE;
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
		if (IPHMMKHENMB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IEHGNLBAODJ);
		}
		if (GBEGNLOCOPH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DGGOIPOMKNE);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PKINGNJCLPE);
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
		if (IPHMMKHENMB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEHGNLBAODJ);
		}
		if (GBEGNLOCOPH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGGOIPOMKNE);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKINGNJCLPE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CFOALKFCDOE Clone()
	{
		return new CFOALKFCDOE(this);
	}
}
