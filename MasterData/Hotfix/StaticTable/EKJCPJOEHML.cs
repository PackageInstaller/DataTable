using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKJCPJOEHML : FNJFJGIKAEC, IMessage<EKJCPJOEHML>, IMessage, IEquatable<EKJCPJOEHML>, IDeepCloneable<EKJCPJOEHML>
{
	private static readonly MessageParser<EKJCPJOEHML> MMNJJHHIGGP = new MessageParser<EKJCPJOEHML>(() => new EKJCPJOEHML());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KNILMDHLMIL = 3;

	private static readonly FieldCodec<uint> HFBJHCBABKI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JJNDJNHDFDF = new RepeatedField<uint>();

	public const int JJIAABMAMOG = 4;

	private string HCJBKBINIMF = "";

	[DebuggerNonUserCode]
	public static MessageParser<EKJCPJOEHML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGalleryItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> OINJGJLHJBD => JJNDJNHDFDF;

	[DebuggerNonUserCode]
	public string GHGCIMPPAEN
	{
		get
		{
			return HCJBKBINIMF;
		}
		set
		{
			HCJBKBINIMF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> NLAJOEIEOBF => OINJGJLHJBD;

	public string MFODIOEBNCP => GHGCIMPPAEN;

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
			case 24u:
			case 26u:
				JJNDJNHDFDF.AddEntriesFrom(NJLELAOLJLP, HFBJHCBABKI);
				break;
			case 34u:
				GHGCIMPPAEN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EKJCPJOEHML()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKJCPJOEHML);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EKJCPJOEHML Clone()
	{
		return new EKJCPJOEHML(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EKJCPJOEHML FAGMGGJEEDO)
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
		if (!JJNDJNHDFDF.Equals(FAGMGGJEEDO.JJNDJNHDFDF))
		{
			return false;
		}
		if (GHGCIMPPAEN != FAGMGGJEEDO.GHGCIMPPAEN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EKJCPJOEHML(EKJCPJOEHML FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JJNDJNHDFDF = FAGMGGJEEDO.JJNDJNHDFDF.Clone();
		HCJBKBINIMF = FAGMGGJEEDO.HCJBKBINIMF;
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
		JJNDJNHDFDF.WriteTo(PIDKCNDGKEF, HFBJHCBABKI);
		if (GHGCIMPPAEN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GHGCIMPPAEN);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKJCPJOEHML FAGMGGJEEDO)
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
		JJNDJNHDFDF.Add(FAGMGGJEEDO.JJNDJNHDFDF);
		if (FAGMGGJEEDO.GHGCIMPPAEN.Length != 0)
		{
			GHGCIMPPAEN = FAGMGGJEEDO.GHGCIMPPAEN;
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= JJNDJNHDFDF.GetHashCode();
		if (GHGCIMPPAEN.Length != 0)
		{
			num ^= GHGCIMPPAEN.GetHashCode();
		}
		return num;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += JJNDJNHDFDF.CalculateSize(HFBJHCBABKI);
		if (GHGCIMPPAEN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHGCIMPPAEN);
		}
		return num;
	}
}
