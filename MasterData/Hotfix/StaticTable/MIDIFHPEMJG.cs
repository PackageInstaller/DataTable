using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MIDIFHPEMJG : FNJFJGIKAEC, IMessage<MIDIFHPEMJG>, IMessage, IEquatable<MIDIFHPEMJG>, IDeepCloneable<MIDIFHPEMJG>
{
	private static readonly MessageParser<MIDIFHPEMJG> MMNJJHHIGGP = new MessageParser<MIDIFHPEMJG>(() => new MIDIFHPEMJG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IALBCLLGGFC = 2;

	private string JHFLBMNHCND = "";

	[DebuggerNonUserCode]
	public static MessageParser<MIDIFHPEMJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpBossReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NFEPAPOLJLN
	{
		get
		{
			return JHFLBMNHCND;
		}
		set
		{
			JHFLBMNHCND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DFCOKOAMNMC => NFEPAPOLJLN;

	[DebuggerNonUserCode]
	public void MergeFrom(MIDIFHPEMJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NFEPAPOLJLN.Length != 0)
			{
				NFEPAPOLJLN = FAGMGGJEEDO.NFEPAPOLJLN;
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
		if (NFEPAPOLJLN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NFEPAPOLJLN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MIDIFHPEMJG Clone()
	{
		return new MIDIFHPEMJG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIDIFHPEMJG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NFEPAPOLJLN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NFEPAPOLJLN);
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
				NFEPAPOLJLN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(MIDIFHPEMJG FAGMGGJEEDO)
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
		if (NFEPAPOLJLN != FAGMGGJEEDO.NFEPAPOLJLN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MIDIFHPEMJG(MIDIFHPEMJG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JHFLBMNHCND = FAGMGGJEEDO.JHFLBMNHCND;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NFEPAPOLJLN.Length != 0)
		{
			num ^= NFEPAPOLJLN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MIDIFHPEMJG()
	{
	}
}
