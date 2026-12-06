using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NBIDADCLKGM : FNJFJGIKAEC, IMessage<NBIDADCLKGM>, IMessage, IEquatable<NBIDADCLKGM>, IDeepCloneable<NBIDADCLKGM>
{
	private static readonly MessageParser<NBIDADCLKGM> MMNJJHHIGGP = new MessageParser<NBIDADCLKGM>(() => new NBIDADCLKGM());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int OJOKINFHHMF = 2;

	private string GIHANJCNMBO = "";

	public const int JNBALBEKCGE = 3;

	private string JGKLJKPJJEA = "";

	public const int NEKLOIHNPHF = 4;

	private string NBPMOPFLCAI = "";

	public const int GFBLILENCLH = 5;

	private uint LCJCGIPLPEM;

	[DebuggerNonUserCode]
	public static MessageParser<NBIDADCLKGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyBuffGunReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public string OOPDFDEBCFO
	{
		get
		{
			return GIHANJCNMBO;
		}
		set
		{
			GIHANJCNMBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NBDEHPJFELO
	{
		get
		{
			return JGKLJKPJJEA;
		}
		set
		{
			JGKLJKPJJEA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JKDDEPBGDLK
	{
		get
		{
			return NBPMOPFLCAI;
		}
		set
		{
			NBPMOPFLCAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JOBKBDLDKJM
	{
		get
		{
			return LCJCGIPLPEM;
		}
		set
		{
			LCJCGIPLPEM = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string KOHGLLMGNME => OOPDFDEBCFO;

	public string ICECAHIFMNP => NBDEHPJFELO;

	public string EGHLKDEFNBJ => JKDDEPBGDLK;

	public uint ADFNDMGGGPK => JOBKBDLDKJM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBIDADCLKGM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OOPDFDEBCFO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OOPDFDEBCFO);
		}
		if (NBDEHPJFELO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NBDEHPJFELO);
		}
		if (JKDDEPBGDLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JKDDEPBGDLK);
		}
		if (JOBKBDLDKJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JOBKBDLDKJM);
		}
	}

	[DebuggerNonUserCode]
	public NBIDADCLKGM Clone()
	{
		return new NBIDADCLKGM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBIDADCLKGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.OOPDFDEBCFO.Length != 0)
			{
				OOPDFDEBCFO = FAGMGGJEEDO.OOPDFDEBCFO;
			}
			if (FAGMGGJEEDO.NBDEHPJFELO.Length != 0)
			{
				NBDEHPJFELO = FAGMGGJEEDO.NBDEHPJFELO;
			}
			if (FAGMGGJEEDO.JKDDEPBGDLK.Length != 0)
			{
				JKDDEPBGDLK = FAGMGGJEEDO.JKDDEPBGDLK;
			}
			if (FAGMGGJEEDO.JOBKBDLDKJM != 0)
			{
				JOBKBDLDKJM = FAGMGGJEEDO.JOBKBDLDKJM;
			}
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OOPDFDEBCFO = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NBDEHPJFELO = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				JKDDEPBGDLK = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				JOBKBDLDKJM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NBIDADCLKGM(NBIDADCLKGM FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		GIHANJCNMBO = FAGMGGJEEDO.GIHANJCNMBO;
		JGKLJKPJJEA = FAGMGGJEEDO.JGKLJKPJJEA;
		NBPMOPFLCAI = FAGMGGJEEDO.NBPMOPFLCAI;
		LCJCGIPLPEM = FAGMGGJEEDO.LCJCGIPLPEM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (OOPDFDEBCFO.Length != 0)
		{
			num ^= OOPDFDEBCFO.GetHashCode();
		}
		if (NBDEHPJFELO.Length != 0)
		{
			num ^= NBDEHPJFELO.GetHashCode();
		}
		if (JKDDEPBGDLK.Length != 0)
		{
			num ^= JKDDEPBGDLK.GetHashCode();
		}
		if (JOBKBDLDKJM != 0)
		{
			num ^= JOBKBDLDKJM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NBIDADCLKGM()
	{
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public bool Equals(NBIDADCLKGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (OOPDFDEBCFO != FAGMGGJEEDO.OOPDFDEBCFO)
		{
			return false;
		}
		if (NBDEHPJFELO != FAGMGGJEEDO.NBDEHPJFELO)
		{
			return false;
		}
		if (JKDDEPBGDLK != FAGMGGJEEDO.JKDDEPBGDLK)
		{
			return false;
		}
		if (JOBKBDLDKJM != FAGMGGJEEDO.JOBKBDLDKJM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (OOPDFDEBCFO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OOPDFDEBCFO);
		}
		if (NBDEHPJFELO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBDEHPJFELO);
		}
		if (JKDDEPBGDLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JKDDEPBGDLK);
		}
		if (JOBKBDLDKJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOBKBDLDKJM);
		}
		return num;
	}
}
