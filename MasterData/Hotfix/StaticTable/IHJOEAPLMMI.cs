using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IHJOEAPLMMI : FNJFJGIKAEC, IMessage<IHJOEAPLMMI>, IMessage, IEquatable<IHJOEAPLMMI>, IDeepCloneable<IHJOEAPLMMI>
{
	private static readonly MessageParser<IHJOEAPLMMI> MMNJJHHIGGP = new MessageParser<IHJOEAPLMMI>(() => new IHJOEAPLMMI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PGNCJKJMPOO = 2;

	private JPKBLHJDOAI FIBJJLDHHEK;

	public const int JOJICFLCFAN = 3;

	private JPKBLHJDOAI LOKNPPGPNOA;

	public const int JMCGEIIKLAK = 4;

	private JPKBLHJDOAI PAODPACIILO;

	public const int JPDBILJAILE = 5;

	private JPKBLHJDOAI FDJOMJOHHBC;

	public const int NGNPDFFPJND = 6;

	private uint BCOKOCFKLOA;

	public const int BMJLLNAFMHO = 7;

	private uint AKKMFALLFGE;

	public const int HGAGINPHCFG = 8;

	private string BKBGFNGEFJB = "";

	[DebuggerNonUserCode]
	public static MessageParser<IHJOEAPLMMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeSupplyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI IHIIICIHJII
	{
		get
		{
			return FIBJJLDHHEK;
		}
		set
		{
			FIBJJLDHHEK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GJKCOMJMDOO
	{
		get
		{
			return LOKNPPGPNOA;
		}
		set
		{
			LOKNPPGPNOA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DHFJKLDACHP
	{
		get
		{
			return PAODPACIILO;
		}
		set
		{
			PAODPACIILO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PCLLPHBPCHH
	{
		get
		{
			return FDJOMJOHHBC;
		}
		set
		{
			FDJOMJOHHBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JBACBHNPONE
	{
		get
		{
			return BCOKOCFKLOA;
		}
		set
		{
			BCOKOCFKLOA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LGPEAMJNJIC
	{
		get
		{
			return AKKMFALLFGE;
		}
		set
		{
			AKKMFALLFGE = value;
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

	public JPKBLHJDOAI FBOFDBNDMGM => IHIIICIHJII;

	public JPKBLHJDOAI LFEAFJOHAOI => GJKCOMJMDOO;

	public JPKBLHJDOAI LGLDJOFFFJP => DHFJKLDACHP;

	public JPKBLHJDOAI DDKMHNMNMFM => PCLLPHBPCHH;

	public uint JLFHHAKMIDL => JBACBHNPONE;

	public uint EMMHFOOCJGN => LGPEAMJNJIC;

	public string HNKMHNBCDNL => PKINGNJCLPE;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FIBJJLDHHEK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IHIIICIHJII);
		}
		if (LOKNPPGPNOA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GJKCOMJMDOO);
		}
		if (PAODPACIILO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DHFJKLDACHP);
		}
		if (FDJOMJOHHBC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PCLLPHBPCHH);
		}
		if (JBACBHNPONE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBACBHNPONE);
		}
		if (LGPEAMJNJIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGPEAMJNJIC);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKINGNJCLPE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				if (FIBJJLDHHEK == null)
				{
					FIBJJLDHHEK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FIBJJLDHHEK);
				break;
			case 26u:
				if (LOKNPPGPNOA == null)
				{
					LOKNPPGPNOA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LOKNPPGPNOA);
				break;
			case 34u:
				if (PAODPACIILO == null)
				{
					PAODPACIILO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PAODPACIILO);
				break;
			case 42u:
				if (FDJOMJOHHBC == null)
				{
					FDJOMJOHHBC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FDJOMJOHHBC);
				break;
			case 48u:
				JBACBHNPONE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LGPEAMJNJIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				PKINGNJCLPE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IHJOEAPLMMI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHJOEAPLMMI);
	}

	[DebuggerNonUserCode]
	public IHJOEAPLMMI Clone()
	{
		return new IHJOEAPLMMI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IHJOEAPLMMI FAGMGGJEEDO)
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
		if (!object.Equals(IHIIICIHJII, FAGMGGJEEDO.IHIIICIHJII))
		{
			return false;
		}
		if (!object.Equals(GJKCOMJMDOO, FAGMGGJEEDO.GJKCOMJMDOO))
		{
			return false;
		}
		if (!object.Equals(DHFJKLDACHP, FAGMGGJEEDO.DHFJKLDACHP))
		{
			return false;
		}
		if (!object.Equals(PCLLPHBPCHH, FAGMGGJEEDO.PCLLPHBPCHH))
		{
			return false;
		}
		if (JBACBHNPONE != FAGMGGJEEDO.JBACBHNPONE)
		{
			return false;
		}
		if (LGPEAMJNJIC != FAGMGGJEEDO.LGPEAMJNJIC)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FIBJJLDHHEK != null)
		{
			num ^= IHIIICIHJII.GetHashCode();
		}
		if (LOKNPPGPNOA != null)
		{
			num ^= GJKCOMJMDOO.GetHashCode();
		}
		if (PAODPACIILO != null)
		{
			num ^= DHFJKLDACHP.GetHashCode();
		}
		if (FDJOMJOHHBC != null)
		{
			num ^= PCLLPHBPCHH.GetHashCode();
		}
		if (JBACBHNPONE != 0)
		{
			num ^= JBACBHNPONE.GetHashCode();
		}
		if (LGPEAMJNJIC != 0)
		{
			num ^= LGPEAMJNJIC.GetHashCode();
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num ^= PKINGNJCLPE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IHJOEAPLMMI(IHJOEAPLMMI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IHIIICIHJII = ((FAGMGGJEEDO.FIBJJLDHHEK != null) ? FAGMGGJEEDO.IHIIICIHJII.Clone() : null);
		GJKCOMJMDOO = ((FAGMGGJEEDO.LOKNPPGPNOA != null) ? FAGMGGJEEDO.GJKCOMJMDOO.Clone() : null);
		DHFJKLDACHP = ((FAGMGGJEEDO.PAODPACIILO != null) ? FAGMGGJEEDO.DHFJKLDACHP.Clone() : null);
		PCLLPHBPCHH = ((FAGMGGJEEDO.FDJOMJOHHBC != null) ? FAGMGGJEEDO.PCLLPHBPCHH.Clone() : null);
		BCOKOCFKLOA = FAGMGGJEEDO.BCOKOCFKLOA;
		AKKMFALLFGE = FAGMGGJEEDO.AKKMFALLFGE;
		BKBGFNGEFJB = FAGMGGJEEDO.BKBGFNGEFJB;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FIBJJLDHHEK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IHIIICIHJII);
		}
		if (LOKNPPGPNOA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GJKCOMJMDOO);
		}
		if (PAODPACIILO != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DHFJKLDACHP);
		}
		if (FDJOMJOHHBC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PCLLPHBPCHH);
		}
		if (JBACBHNPONE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JBACBHNPONE);
		}
		if (LGPEAMJNJIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LGPEAMJNJIC);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PKINGNJCLPE);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHJOEAPLMMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FIBJJLDHHEK != null)
		{
			if (FIBJJLDHHEK == null)
			{
				FIBJJLDHHEK = new JPKBLHJDOAI();
			}
			IHIIICIHJII.MergeFrom(FAGMGGJEEDO.IHIIICIHJII);
		}
		if (FAGMGGJEEDO.LOKNPPGPNOA != null)
		{
			if (LOKNPPGPNOA == null)
			{
				LOKNPPGPNOA = new JPKBLHJDOAI();
			}
			GJKCOMJMDOO.MergeFrom(FAGMGGJEEDO.GJKCOMJMDOO);
		}
		if (FAGMGGJEEDO.PAODPACIILO != null)
		{
			if (PAODPACIILO == null)
			{
				PAODPACIILO = new JPKBLHJDOAI();
			}
			DHFJKLDACHP.MergeFrom(FAGMGGJEEDO.DHFJKLDACHP);
		}
		if (FAGMGGJEEDO.FDJOMJOHHBC != null)
		{
			if (FDJOMJOHHBC == null)
			{
				FDJOMJOHHBC = new JPKBLHJDOAI();
			}
			PCLLPHBPCHH.MergeFrom(FAGMGGJEEDO.PCLLPHBPCHH);
		}
		if (FAGMGGJEEDO.JBACBHNPONE != 0)
		{
			JBACBHNPONE = FAGMGGJEEDO.JBACBHNPONE;
		}
		if (FAGMGGJEEDO.LGPEAMJNJIC != 0)
		{
			LGPEAMJNJIC = FAGMGGJEEDO.LGPEAMJNJIC;
		}
		if (FAGMGGJEEDO.PKINGNJCLPE.Length != 0)
		{
			PKINGNJCLPE = FAGMGGJEEDO.PKINGNJCLPE;
		}
	}
}
