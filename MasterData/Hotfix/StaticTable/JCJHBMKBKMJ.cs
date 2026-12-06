using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JCJHBMKBKMJ : FNJFJGIKAEC, IMessage<JCJHBMKBKMJ>, IMessage, IEquatable<JCJHBMKBKMJ>, IDeepCloneable<JCJHBMKBKMJ>
{
	private static readonly MessageParser<JCJHBMKBKMJ> MMNJJHHIGGP = new MessageParser<JCJHBMKBKMJ>(() => new JCJHBMKBKMJ());

	public const int KKJHBHBHHGC = 1;

	private uint EJANLFAKBLK;

	public const int CKKPAFAALKL = 2;

	private JPKBLHJDOAI DEPLPCOBDLK;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<JCJHBMKBKMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PreciousTagReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LBBPNEPGCAK
	{
		get
		{
			return DEPLPCOBDLK;
		}
		set
		{
			DEPLPCOBDLK = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint LCHEENAAGGA => OBMPCABEPHF;

	public JPKBLHJDOAI HFPBKKEMBMI => LBBPNEPGCAK;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
		}
		if (DEPLPCOBDLK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LBBPNEPGCAK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (DEPLPCOBDLK != null)
		{
			num ^= LBBPNEPGCAK.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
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
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		if (DEPLPCOBDLK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LBBPNEPGCAK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JCJHBMKBKMJ()
	{
	}

	public override long GetID()
	{
		return OBMPCABEPHF;
	}

	[DebuggerNonUserCode]
	public bool Equals(JCJHBMKBKMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (!object.Equals(LBBPNEPGCAK, FAGMGGJEEDO.LBBPNEPGCAK))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCJHBMKBKMJ);
	}

	[DebuggerNonUserCode]
	public JCJHBMKBKMJ Clone()
	{
		return new JCJHBMKBKMJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCJHBMKBKMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OBMPCABEPHF != 0)
		{
			OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
		}
		if (FAGMGGJEEDO.DEPLPCOBDLK != null)
		{
			if (DEPLPCOBDLK == null)
			{
				DEPLPCOBDLK = new JPKBLHJDOAI();
			}
			LBBPNEPGCAK.MergeFrom(FAGMGGJEEDO.LBBPNEPGCAK);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	[DebuggerNonUserCode]
	public JCJHBMKBKMJ(JCJHBMKBKMJ FAGMGGJEEDO)
		: this()
	{
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		LBBPNEPGCAK = ((FAGMGGJEEDO.DEPLPCOBDLK != null) ? FAGMGGJEEDO.LBBPNEPGCAK.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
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
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (DEPLPCOBDLK == null)
				{
					DEPLPCOBDLK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DEPLPCOBDLK);
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
