using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IPJJIBDEKOI : FNJFJGIKAEC, IMessage<IPJJIBDEKOI>, IMessage, IEquatable<IPJJIBDEKOI>, IDeepCloneable<IPJJIBDEKOI>
{
	private static readonly MessageParser<IPJJIBDEKOI> MMNJJHHIGGP = new MessageParser<IPJJIBDEKOI>(() => new IPJJIBDEKOI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int EKLFEKDAAIL = 3;

	private JPKBLHJDOAI NBJAFHLAGDN;

	public const int AJBJAJPEKFK = 4;

	private uint FHKCEMCOBIF;

	public const int ACFKMPGKPCM = 5;

	private string MKJMBJNODCP = "";

	[DebuggerNonUserCode]
	public static MessageParser<IPJJIBDEKOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessScoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI JMLPCBCFHOC
	{
		get
		{
			return NBJAFHLAGDN;
		}
		set
		{
			NBJAFHLAGDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LCGGCJMOPMF
	{
		get
		{
			return FHKCEMCOBIF;
		}
		set
		{
			FHKCEMCOBIF = value;
		}
	}

	[DebuggerNonUserCode]
	public string HGNBNIBBIBO
	{
		get
		{
			return MKJMBJNODCP;
		}
		set
		{
			MKJMBJNODCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI BFOKANBHAHP => JMLPCBCFHOC;

	public uint MPHFEJDJNHE => LCGGCJMOPMF;

	public string CJHHGFFOIFI => HGNBNIBBIBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NBJAFHLAGDN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JMLPCBCFHOC);
		}
		if (LCGGCJMOPMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LCGGCJMOPMF);
		}
		if (HGNBNIBBIBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HGNBNIBBIBO);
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NBJAFHLAGDN != null)
		{
			num ^= JMLPCBCFHOC.GetHashCode();
		}
		if (LCGGCJMOPMF != 0)
		{
			num ^= LCGGCJMOPMF.GetHashCode();
		}
		if (HGNBNIBBIBO.Length != 0)
		{
			num ^= HGNBNIBBIBO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPJJIBDEKOI);
	}

	[DebuggerNonUserCode]
	public IPJJIBDEKOI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IPJJIBDEKOI Clone()
	{
		return new IPJJIBDEKOI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPJJIBDEKOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NBJAFHLAGDN != null)
		{
			if (NBJAFHLAGDN == null)
			{
				NBJAFHLAGDN = new JPKBLHJDOAI();
			}
			JMLPCBCFHOC.MergeFrom(FAGMGGJEEDO.JMLPCBCFHOC);
		}
		if (FAGMGGJEEDO.LCGGCJMOPMF != 0)
		{
			LCGGCJMOPMF = FAGMGGJEEDO.LCGGCJMOPMF;
		}
		if (FAGMGGJEEDO.HGNBNIBBIBO.Length != 0)
		{
			HGNBNIBBIBO = FAGMGGJEEDO.HGNBNIBBIBO;
		}
	}

	[DebuggerNonUserCode]
	public IPJJIBDEKOI(IPJJIBDEKOI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JMLPCBCFHOC = ((FAGMGGJEEDO.NBJAFHLAGDN != null) ? FAGMGGJEEDO.JMLPCBCFHOC.Clone() : null);
		FHKCEMCOBIF = FAGMGGJEEDO.FHKCEMCOBIF;
		MKJMBJNODCP = FAGMGGJEEDO.MKJMBJNODCP;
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NBJAFHLAGDN == null)
				{
					NBJAFHLAGDN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NBJAFHLAGDN);
				break;
			case 32u:
				LCGGCJMOPMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				HGNBNIBBIBO = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NBJAFHLAGDN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JMLPCBCFHOC);
		}
		if (LCGGCJMOPMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGGCJMOPMF);
		}
		if (HGNBNIBBIBO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HGNBNIBBIBO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IPJJIBDEKOI FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!object.Equals(JMLPCBCFHOC, FAGMGGJEEDO.JMLPCBCFHOC))
		{
			return false;
		}
		if (LCGGCJMOPMF != FAGMGGJEEDO.LCGGCJMOPMF)
		{
			return false;
		}
		if (HGNBNIBBIBO != FAGMGGJEEDO.HGNBNIBBIBO)
		{
			return false;
		}
		return true;
	}
}
