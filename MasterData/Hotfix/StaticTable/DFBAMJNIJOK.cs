using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DFBAMJNIJOK : FNJFJGIKAEC, IMessage<DFBAMJNIJOK>, IMessage, IEquatable<DFBAMJNIJOK>, IDeepCloneable<DFBAMJNIJOK>
{
	private static readonly MessageParser<DFBAMJNIJOK> MMNJJHHIGGP = new MessageParser<DFBAMJNIJOK>(() => new DFBAMJNIJOK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCNILFMJKJN = 2;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int CAEJFJOFBHI = 3;

	private string KMOEFJMAKGI = "";

	public const int MJOJOCCODOF = 4;

	private uint OKCIGEFNANL;

	public const int AKLFFOHPGFA = 5;

	private string HLEAAEPCPPI = "";

	public const int MBKDANLEPDK = 6;

	private uint GCMIOPOCHGH;

	public const int HFNEDOLDPOE = 7;

	private uint JCJCNHJNLHA;

	public const int HCADNPFCBOA = 8;

	private uint KJHDPMEKIEL;

	[DebuggerNonUserCode]
	public static MessageParser<DFBAMJNIJOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoadingTipsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string IDNFCIAGFFO
	{
		get
		{
			return KMOEFJMAKGI;
		}
		set
		{
			KMOEFJMAKGI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public string GIIPCKPLDCL
	{
		get
		{
			return HLEAAEPCPPI;
		}
		set
		{
			HLEAAEPCPPI = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string IOHOKFDEBHD => IDNFCIAGFFO;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public string GEKFOBICEEM => GIIPCKPLDCL;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (IDNFCIAGFFO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IDNFCIAGFFO);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (GIIPCKPLDCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GIIPCKPLDCL);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 26u:
				IDNFCIAGFFO = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				GIIPCKPLDCL = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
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
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (IDNFCIAGFFO.Length != 0)
		{
			num ^= IDNFCIAGFFO.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (GIIPCKPLDCL.Length != 0)
		{
			num ^= GIIPCKPLDCL.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DFBAMJNIJOK()
	{
	}

	[DebuggerNonUserCode]
	public DFBAMJNIJOK(DFBAMJNIJOK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		KMOEFJMAKGI = FAGMGGJEEDO.KMOEFJMAKGI;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		HLEAAEPCPPI = FAGMGGJEEDO.HLEAAEPCPPI;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (IDNFCIAGFFO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IDNFCIAGFFO);
		}
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (GIIPCKPLDCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GIIPCKPLDCL);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DFBAMJNIJOK Clone()
	{
		return new DFBAMJNIJOK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFBAMJNIJOK);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DFBAMJNIJOK FAGMGGJEEDO)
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
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (IDNFCIAGFFO != FAGMGGJEEDO.IDNFCIAGFFO)
		{
			return false;
		}
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (GIIPCKPLDCL != FAGMGGJEEDO.GIIPCKPLDCL)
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
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFBAMJNIJOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.IDNFCIAGFFO.Length != 0)
		{
			IDNFCIAGFFO = FAGMGGJEEDO.IDNFCIAGFFO;
		}
		if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
		{
			MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
		}
		if (FAGMGGJEEDO.GIIPCKPLDCL.Length != 0)
		{
			GIIPCKPLDCL = FAGMGGJEEDO.GIIPCKPLDCL;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
		{
			NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
		}
	}
}
