using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OKFPIILDHKJ : FNJFJGIKAEC, IMessage<OKFPIILDHKJ>, IMessage, IEquatable<OKFPIILDHKJ>, IDeepCloneable<OKFPIILDHKJ>
{
	private static readonly MessageParser<OKFPIILDHKJ> MMNJJHHIGGP = new MessageParser<OKFPIILDHKJ>(() => new OKFPIILDHKJ());

	public const int HMJNJBEMLIA = 1;

	private uint HMOHOJJMDHK;

	public const int GCMNONEFFKC = 2;

	private JPKBLHJDOAI FKDNBHENGJD;

	public const int EPMJDLDJDPN = 3;

	private string OABELHHFAEK = "";

	[DebuggerNonUserCode]
	public static MessageParser<OKFPIILDHKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterAvgTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CANLHBDBIBC
	{
		get
		{
			return HMOHOJJMDHK;
		}
		set
		{
			HMOHOJJMDHK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GIPMBGKJNLJ
	{
		get
		{
			return FKDNBHENGJD;
		}
		set
		{
			FKDNBHENGJD = value;
		}
	}

	[DebuggerNonUserCode]
	public string BAPNEOIIFCG
	{
		get
		{
			return OABELHHFAEK;
		}
		set
		{
			OABELHHFAEK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint NMHECGKLEKN => CANLHBDBIBC;

	public JPKBLHJDOAI KMPJGFBIHNN => GIPMBGKJNLJ;

	public string HIBFHPKDCLF => BAPNEOIIFCG;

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
				CANLHBDBIBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (FKDNBHENGJD == null)
				{
					FKDNBHENGJD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FKDNBHENGJD);
				break;
			case 26u:
				BAPNEOIIFCG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CANLHBDBIBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CANLHBDBIBC);
		}
		if (FKDNBHENGJD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GIPMBGKJNLJ);
		}
		if (BAPNEOIIFCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BAPNEOIIFCG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CANLHBDBIBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CANLHBDBIBC);
		}
		if (FKDNBHENGJD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GIPMBGKJNLJ);
		}
		if (BAPNEOIIFCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BAPNEOIIFCG);
		}
	}

	public override long GetID()
	{
		return CANLHBDBIBC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKFPIILDHKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CANLHBDBIBC != 0)
		{
			CANLHBDBIBC = FAGMGGJEEDO.CANLHBDBIBC;
		}
		if (FAGMGGJEEDO.FKDNBHENGJD != null)
		{
			if (FKDNBHENGJD == null)
			{
				FKDNBHENGJD = new JPKBLHJDOAI();
			}
			GIPMBGKJNLJ.MergeFrom(FAGMGGJEEDO.GIPMBGKJNLJ);
		}
		if (FAGMGGJEEDO.BAPNEOIIFCG.Length != 0)
		{
			BAPNEOIIFCG = FAGMGGJEEDO.BAPNEOIIFCG;
		}
	}

	[DebuggerNonUserCode]
	public OKFPIILDHKJ()
	{
	}

	[DebuggerNonUserCode]
	public OKFPIILDHKJ(OKFPIILDHKJ FAGMGGJEEDO)
		: this()
	{
		HMOHOJJMDHK = FAGMGGJEEDO.HMOHOJJMDHK;
		GIPMBGKJNLJ = ((FAGMGGJEEDO.FKDNBHENGJD != null) ? FAGMGGJEEDO.GIPMBGKJNLJ.Clone() : null);
		OABELHHFAEK = FAGMGGJEEDO.OABELHHFAEK;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CANLHBDBIBC != 0)
		{
			num ^= CANLHBDBIBC.GetHashCode();
		}
		if (FKDNBHENGJD != null)
		{
			num ^= GIPMBGKJNLJ.GetHashCode();
		}
		if (BAPNEOIIFCG.Length != 0)
		{
			num ^= BAPNEOIIFCG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OKFPIILDHKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CANLHBDBIBC != FAGMGGJEEDO.CANLHBDBIBC)
		{
			return false;
		}
		if (!object.Equals(GIPMBGKJNLJ, FAGMGGJEEDO.GIPMBGKJNLJ))
		{
			return false;
		}
		if (BAPNEOIIFCG != FAGMGGJEEDO.BAPNEOIIFCG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OKFPIILDHKJ Clone()
	{
		return new OKFPIILDHKJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKFPIILDHKJ);
	}
}
