using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NNAPDDLLBNP : FNJFJGIKAEC, IMessage<NNAPDDLLBNP>, IMessage, IEquatable<NNAPDDLLBNP>, IDeepCloneable<NNAPDDLLBNP>
{
	private static readonly MessageParser<NNAPDDLLBNP> MMNJJHHIGGP = new MessageParser<NNAPDDLLBNP>(() => new NNAPDDLLBNP());

	public const int KOOBLGAJPKF = 1;

	private uint JIBGBFBLJEB;

	public const int AHONNCLMKDC = 2;

	private JPKBLHJDOAI PCPFMOOIDEM;

	public const int GFGDKPOLBMC = 3;

	private JHCFGJPMEPJ ADNHMMKANOL;

	[DebuggerNonUserCode]
	public static MessageParser<NNAPDDLLBNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DailyQuestTabReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BNGIJKJJHPO
	{
		get
		{
			return JIBGBFBLJEB;
		}
		set
		{
			JIBGBFBLJEB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OOMPMKEGHFJ
	{
		get
		{
			return PCPFMOOIDEM;
		}
		set
		{
			PCPFMOOIDEM = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NJPEOJINHMN
	{
		get
		{
			return ADNHMMKANOL;
		}
		set
		{
			ADNHMMKANOL = value;
		}
	}

	public uint JAADMLMLIAB => BNGIJKJJHPO;

	public JPKBLHJDOAI DDBPIHKDGCM => OOMPMKEGHFJ;

	public JHCFGJPMEPJ KFHOHLFPJJP => NJPEOJINHMN;

	[DebuggerNonUserCode]
	public NNAPDDLLBNP()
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
				BNGIJKJJHPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (PCPFMOOIDEM == null)
				{
					PCPFMOOIDEM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PCPFMOOIDEM);
				break;
			case 26u:
				if (ADNHMMKANOL == null)
				{
					ADNHMMKANOL = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(ADNHMMKANOL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNAPDDLLBNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BNGIJKJJHPO != 0)
		{
			BNGIJKJJHPO = FAGMGGJEEDO.BNGIJKJJHPO;
		}
		if (FAGMGGJEEDO.PCPFMOOIDEM != null)
		{
			if (PCPFMOOIDEM == null)
			{
				PCPFMOOIDEM = new JPKBLHJDOAI();
			}
			OOMPMKEGHFJ.MergeFrom(FAGMGGJEEDO.OOMPMKEGHFJ);
		}
		if (FAGMGGJEEDO.ADNHMMKANOL != null)
		{
			if (ADNHMMKANOL == null)
			{
				ADNHMMKANOL = new JHCFGJPMEPJ();
			}
			NJPEOJINHMN.MergeFrom(FAGMGGJEEDO.NJPEOJINHMN);
		}
	}

	[DebuggerNonUserCode]
	public NNAPDDLLBNP(NNAPDDLLBNP FAGMGGJEEDO)
		: this()
	{
		JIBGBFBLJEB = FAGMGGJEEDO.JIBGBFBLJEB;
		OOMPMKEGHFJ = ((FAGMGGJEEDO.PCPFMOOIDEM != null) ? FAGMGGJEEDO.OOMPMKEGHFJ.Clone() : null);
		NJPEOJINHMN = ((FAGMGGJEEDO.ADNHMMKANOL != null) ? FAGMGGJEEDO.NJPEOJINHMN.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNAPDDLLBNP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BNGIJKJJHPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BNGIJKJJHPO);
		}
		if (PCPFMOOIDEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OOMPMKEGHFJ);
		}
		if (ADNHMMKANOL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NJPEOJINHMN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NNAPDDLLBNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BNGIJKJJHPO != FAGMGGJEEDO.BNGIJKJJHPO)
		{
			return false;
		}
		if (!object.Equals(OOMPMKEGHFJ, FAGMGGJEEDO.OOMPMKEGHFJ))
		{
			return false;
		}
		if (!object.Equals(NJPEOJINHMN, FAGMGGJEEDO.NJPEOJINHMN))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BNGIJKJJHPO;
	}

	[DebuggerNonUserCode]
	public NNAPDDLLBNP Clone()
	{
		return new NNAPDDLLBNP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BNGIJKJJHPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNGIJKJJHPO);
		}
		if (PCPFMOOIDEM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OOMPMKEGHFJ);
		}
		if (ADNHMMKANOL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJPEOJINHMN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BNGIJKJJHPO != 0)
		{
			num ^= BNGIJKJJHPO.GetHashCode();
		}
		if (PCPFMOOIDEM != null)
		{
			num ^= OOMPMKEGHFJ.GetHashCode();
		}
		if (ADNHMMKANOL != null)
		{
			num ^= NJPEOJINHMN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
