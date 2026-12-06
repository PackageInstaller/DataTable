using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OLNBBCAONFF : FNJFJGIKAEC, IMessage<OLNBBCAONFF>, IMessage, IEquatable<OLNBBCAONFF>, IDeepCloneable<OLNBBCAONFF>
{
	private static readonly MessageParser<OLNBBCAONFF> MMNJJHHIGGP = new MessageParser<OLNBBCAONFF>(() => new OLNBBCAONFF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DOBONPOHPKE = 2;

	private long OLGEKMIJDJJ;

	public const int LIJHINFLEMJ = 3;

	private long ECIPABADPCL;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DENMDFAAIOP = 5;

	private string EJIGAEHIIEA = "";

	public const int ANIAGLFFKFO = 6;

	private int LICJINBEDME;

	public const int HKKKCBGPEBO = 7;

	private uint FEJJBALAEIF;

	[DebuggerNonUserCode]
	public static MessageParser<OLNBBCAONFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AnniversaryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long JIPCEGJDGIF
	{
		get
		{
			return ECIPABADPCL;
		}
		set
		{
			ECIPABADPCL = value;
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
	public string BOGEJNHEPIK
	{
		get
		{
			return EJIGAEHIIEA;
		}
		set
		{
			EJIGAEHIIEA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PMEGCIOMBDH
	{
		get
		{
			return LICJINBEDME;
		}
		set
		{
			LICJINBEDME = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long EIDLLAIHCCC => JIPCEGJDGIF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HCACBJKHKPB => BOGEJNHEPIK;

	public int KDFPLBNMEPH => PMEGCIOMBDH;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	[DebuggerNonUserCode]
	public OLNBBCAONFF Clone()
	{
		return new OLNBBCAONFF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OLNBBCAONFF FAGMGGJEEDO)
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
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (JIPCEGJDGIF != FAGMGGJEEDO.JIPCEGJDGIF)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (BOGEJNHEPIK != FAGMGGJEEDO.BOGEJNHEPIK)
		{
			return false;
		}
		if (PMEGCIOMBDH != FAGMGGJEEDO.PMEGCIOMBDH)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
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
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(JIPCEGJDGIF);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BOGEJNHEPIK);
		}
		if (PMEGCIOMBDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(PMEGCIOMBDH);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
	}

	[DebuggerNonUserCode]
	public OLNBBCAONFF()
	{
	}

	[DebuggerNonUserCode]
	public OLNBBCAONFF(OLNBBCAONFF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EJIGAEHIIEA = FAGMGGJEEDO.EJIGAEHIIEA;
		LICJINBEDME = FAGMGGJEEDO.LICJINBEDME;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLNBBCAONFF);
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
			case 16u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				BOGEJNHEPIK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				PMEGCIOMBDH = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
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
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JIPCEGJDGIF);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BOGEJNHEPIK);
		}
		if (PMEGCIOMBDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PMEGCIOMBDH);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (JIPCEGJDGIF != 0L)
		{
			num ^= JIPCEGJDGIF.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			num ^= BOGEJNHEPIK.GetHashCode();
		}
		if (PMEGCIOMBDH != 0)
		{
			num ^= PMEGCIOMBDH.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OLNBBCAONFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.JIPCEGJDGIF != 0L)
		{
			JIPCEGJDGIF = FAGMGGJEEDO.JIPCEGJDGIF;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.BOGEJNHEPIK.Length != 0)
		{
			BOGEJNHEPIK = FAGMGGJEEDO.BOGEJNHEPIK;
		}
		if (FAGMGGJEEDO.PMEGCIOMBDH != 0)
		{
			PMEGCIOMBDH = FAGMGGJEEDO.PMEGCIOMBDH;
		}
		if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
		{
			GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
