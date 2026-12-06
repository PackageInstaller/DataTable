using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class INGECMPAHCD : FNJFJGIKAEC, IMessage<INGECMPAHCD>, IMessage, IEquatable<INGECMPAHCD>, IDeepCloneable<INGECMPAHCD>
{
	private static readonly MessageParser<INGECMPAHCD> MMNJJHHIGGP = new MessageParser<INGECMPAHCD>(() => new INGECMPAHCD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFMBMDDLIFG = 2;

	private string LIIDHDOPCFF = "";

	public const int AENFMCPALBH = 3;

	private string FNGEMNBKJHB = "";

	public const int CKBCNJMEHLF = 4;

	private string PCKLDKLKDCH = "";

	[DebuggerNonUserCode]
	public static MessageParser<INGECMPAHCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSceneShiftReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MGDMLAGADBO
	{
		get
		{
			return LIIDHDOPCFF;
		}
		set
		{
			LIIDHDOPCFF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KHJNLDKKNFN
	{
		get
		{
			return FNGEMNBKJHB;
		}
		set
		{
			FNGEMNBKJHB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DLDCPAAKJFB
	{
		get
		{
			return PCKLDKLKDCH;
		}
		set
		{
			PCKLDKLKDCH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LALDIAJMAIA => MGDMLAGADBO;

	public string BBCEPPJFFGP => KHJNLDKKNFN;

	public string HOBCDODDGDL => DLDCPAAKJFB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MGDMLAGADBO.Length != 0)
		{
			num ^= MGDMLAGADBO.GetHashCode();
		}
		if (KHJNLDKKNFN.Length != 0)
		{
			num ^= KHJNLDKKNFN.GetHashCode();
		}
		if (DLDCPAAKJFB.Length != 0)
		{
			num ^= DLDCPAAKJFB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(INGECMPAHCD FAGMGGJEEDO)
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
		if (MGDMLAGADBO != FAGMGGJEEDO.MGDMLAGADBO)
		{
			return false;
		}
		if (KHJNLDKKNFN != FAGMGGJEEDO.KHJNLDKKNFN)
		{
			return false;
		}
		if (DLDCPAAKJFB != FAGMGGJEEDO.DLDCPAAKJFB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INGECMPAHCD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INGECMPAHCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MGDMLAGADBO.Length != 0)
			{
				MGDMLAGADBO = FAGMGGJEEDO.MGDMLAGADBO;
			}
			if (FAGMGGJEEDO.KHJNLDKKNFN.Length != 0)
			{
				KHJNLDKKNFN = FAGMGGJEEDO.KHJNLDKKNFN;
			}
			if (FAGMGGJEEDO.DLDCPAAKJFB.Length != 0)
			{
				DLDCPAAKJFB = FAGMGGJEEDO.DLDCPAAKJFB;
			}
		}
	}

	[DebuggerNonUserCode]
	public INGECMPAHCD Clone()
	{
		return new INGECMPAHCD(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MGDMLAGADBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MGDMLAGADBO);
		}
		if (KHJNLDKKNFN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KHJNLDKKNFN);
		}
		if (DLDCPAAKJFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DLDCPAAKJFB);
		}
	}

	[DebuggerNonUserCode]
	public INGECMPAHCD(INGECMPAHCD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LIIDHDOPCFF = FAGMGGJEEDO.LIIDHDOPCFF;
		FNGEMNBKJHB = FAGMGGJEEDO.FNGEMNBKJHB;
		PCKLDKLKDCH = FAGMGGJEEDO.PCKLDKLKDCH;
	}

	[DebuggerNonUserCode]
	public INGECMPAHCD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MGDMLAGADBO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MGDMLAGADBO);
		}
		if (KHJNLDKKNFN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHJNLDKKNFN);
		}
		if (DLDCPAAKJFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLDCPAAKJFB);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MGDMLAGADBO = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				KHJNLDKKNFN = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				DLDCPAAKJFB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
