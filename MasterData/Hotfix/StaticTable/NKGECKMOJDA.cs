using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NKGECKMOJDA : FNJFJGIKAEC, IMessage<NKGECKMOJDA>, IMessage, IEquatable<NKGECKMOJDA>, IDeepCloneable<NKGECKMOJDA>
{
	private static readonly MessageParser<NKGECKMOJDA> MMNJJHHIGGP = new MessageParser<NKGECKMOJDA>(() => new NKGECKMOJDA());

	public const int NBOOAHDCEKD = 1;

	private uint EHCKIMFKAOK;

	public const int KHJLDEGMBPK = 2;

	private uint NONADLJIBJH;

	public const int KHGPHKJPMGI = 3;

	private string BICFGFLCJDI = "";

	public const int MMCDNJLAAGL = 4;

	private JPKBLHJDOAI NGJEEAGLOIG;

	[DebuggerNonUserCode]
	public static MessageParser<NKGECKMOJDA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string LEDNCGEJKJG
	{
		get
		{
			return BICFGFLCJDI;
		}
		set
		{
			BICFGFLCJDI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JHEDICMCNEB
	{
		get
		{
			return NGJEEAGLOIG;
		}
		set
		{
			NGJEEAGLOIG = value;
		}
	}

	public uint IGODHGLMPKI => HBLLANIANHO;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string EHBOIAJGJIN => LEDNCGEJKJG;

	public JPKBLHJDOAI PGDJCAMPOBP => JHEDICMCNEB;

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
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				LEDNCGEJKJG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (NGJEEAGLOIG == null)
				{
					NGJEEAGLOIG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NGJEEAGLOIG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKGECKMOJDA);
	}

	[DebuggerNonUserCode]
	public bool Equals(NKGECKMOJDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (LEDNCGEJKJG != FAGMGGJEEDO.LEDNCGEJKJG)
		{
			return false;
		}
		if (!object.Equals(JHEDICMCNEB, FAGMGGJEEDO.JHEDICMCNEB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (LEDNCGEJKJG.Length != 0)
		{
			num ^= LEDNCGEJKJG.GetHashCode();
		}
		if (NGJEEAGLOIG != null)
		{
			num ^= JHEDICMCNEB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NKGECKMOJDA(NKGECKMOJDA FAGMGGJEEDO)
		: this()
	{
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		BICFGFLCJDI = FAGMGGJEEDO.BICFGFLCJDI;
		JHEDICMCNEB = ((FAGMGGJEEDO.NGJEEAGLOIG != null) ? FAGMGGJEEDO.JHEDICMCNEB.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKGECKMOJDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HBLLANIANHO != 0)
		{
			HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.LEDNCGEJKJG.Length != 0)
		{
			LEDNCGEJKJG = FAGMGGJEEDO.LEDNCGEJKJG;
		}
		if (FAGMGGJEEDO.NGJEEAGLOIG != null)
		{
			if (NGJEEAGLOIG == null)
			{
				NGJEEAGLOIG = new JPKBLHJDOAI();
			}
			JHEDICMCNEB.MergeFrom(FAGMGGJEEDO.JHEDICMCNEB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (LEDNCGEJKJG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LEDNCGEJKJG);
		}
		if (NGJEEAGLOIG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHEDICMCNEB);
		}
		return num;
	}

	public override long GetID()
	{
		return HBLLANIANHO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (LEDNCGEJKJG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LEDNCGEJKJG);
		}
		if (NGJEEAGLOIG != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JHEDICMCNEB);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NKGECKMOJDA()
	{
	}

	[DebuggerNonUserCode]
	public NKGECKMOJDA Clone()
	{
		return new NKGECKMOJDA(this);
	}
}
