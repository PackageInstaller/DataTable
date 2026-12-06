using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CJLKJKECION : FNJFJGIKAEC, IMessage<CJLKJKECION>, IMessage, IEquatable<CJLKJKECION>, IDeepCloneable<CJLKJKECION>
{
	private static readonly MessageParser<CJLKJKECION> MMNJJHHIGGP = new MessageParser<CJLKJKECION>(() => new CJLKJKECION());

	public const int GLHNIDNEOAP = 1;

	private uint MAOBNGJJMJO;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNFLOOOKOI = 3;

	private uint BNIKGPKOHLI;

	public const int GFKFKIBJFJG = 4;

	private uint IBFIIEGFMNL;

	public const int BEIFMGNABCH = 5;

	private bool EHLGHAJHKJO;

	[DebuggerNonUserCode]
	public static MessageParser<CJLKJKECION> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JGKKPEFFENO
	{
		get
		{
			return MAOBNGJJMJO;
		}
		set
		{
			MAOBNGJJMJO = value;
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
	public uint BPJCGBIBDCI
	{
		get
		{
			return BNIKGPKOHLI;
		}
		set
		{
			BNIKGPKOHLI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIMKDLONGJC
	{
		get
		{
			return IBFIIEGFMNL;
		}
		set
		{
			IBFIIEGFMNL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HBOGFMEEEFO
	{
		get
		{
			return EHLGHAJHKJO;
		}
		set
		{
			EHLGHAJHKJO = value;
		}
	}

	public uint KDMOAMEMAHK => JGKKPEFFENO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint HDEHPHMCDCJ => BPJCGBIBDCI;

	public uint FKGFNGJKOON => CIMKDLONGJC;

	public bool NMDKDKBLLOB => HBOGFMEEEFO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JGKKPEFFENO != 0)
		{
			num ^= JGKKPEFFENO.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BPJCGBIBDCI != 0)
		{
			num ^= BPJCGBIBDCI.GetHashCode();
		}
		if (CIMKDLONGJC != 0)
		{
			num ^= CIMKDLONGJC.GetHashCode();
		}
		if (HBOGFMEEEFO)
		{
			num ^= HBOGFMEEEFO.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return JGKKPEFFENO;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CJLKJKECION FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JGKKPEFFENO != 0)
		{
			JGKKPEFFENO = FAGMGGJEEDO.JGKKPEFFENO;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.BPJCGBIBDCI != 0)
		{
			BPJCGBIBDCI = FAGMGGJEEDO.BPJCGBIBDCI;
		}
		if (FAGMGGJEEDO.CIMKDLONGJC != 0)
		{
			CIMKDLONGJC = FAGMGGJEEDO.CIMKDLONGJC;
		}
		if (FAGMGGJEEDO.HBOGFMEEEFO)
		{
			HBOGFMEEEFO = FAGMGGJEEDO.HBOGFMEEEFO;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JGKKPEFFENO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGKKPEFFENO);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (BPJCGBIBDCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPJCGBIBDCI);
		}
		if (CIMKDLONGJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIMKDLONGJC);
		}
		if (HBOGFMEEEFO)
		{
			num += 2;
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
				JGKKPEFFENO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				BPJCGBIBDCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CIMKDLONGJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HBOGFMEEEFO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CJLKJKECION(CJLKJKECION FAGMGGJEEDO)
		: this()
	{
		MAOBNGJJMJO = FAGMGGJEEDO.MAOBNGJJMJO;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BNIKGPKOHLI = FAGMGGJEEDO.BNIKGPKOHLI;
		IBFIIEGFMNL = FAGMGGJEEDO.IBFIIEGFMNL;
		EHLGHAJHKJO = FAGMGGJEEDO.EHLGHAJHKJO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJLKJKECION);
	}

	[DebuggerNonUserCode]
	public CJLKJKECION()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CJLKJKECION FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JGKKPEFFENO != FAGMGGJEEDO.JGKKPEFFENO)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (BPJCGBIBDCI != FAGMGGJEEDO.BPJCGBIBDCI)
		{
			return false;
		}
		if (CIMKDLONGJC != FAGMGGJEEDO.CIMKDLONGJC)
		{
			return false;
		}
		if (HBOGFMEEEFO != FAGMGGJEEDO.HBOGFMEEEFO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JGKKPEFFENO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JGKKPEFFENO);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (BPJCGBIBDCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BPJCGBIBDCI);
		}
		if (CIMKDLONGJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CIMKDLONGJC);
		}
		if (HBOGFMEEEFO)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(HBOGFMEEEFO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CJLKJKECION Clone()
	{
		return new CJLKJKECION(this);
	}
}
