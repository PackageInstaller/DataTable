using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFEBFOGKNID : FNJFJGIKAEC, IMessage<HFEBFOGKNID>, IMessage, IEquatable<HFEBFOGKNID>, IDeepCloneable<HFEBFOGKNID>
{
	private static readonly MessageParser<HFEBFOGKNID> MMNJJHHIGGP = new MessageParser<HFEBFOGKNID>(() => new HFEBFOGKNID());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CILIMEJFIJD = 2;

	private uint GLIELKLMPMO;

	public const int DDDIBKOKHKK = 3;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int MMBEKDPOBDJ = 5;

	private static readonly FieldCodec<uint> JJNNPNCFICM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DMNLGKCFFGL = new RepeatedField<uint>();

	public const int KPKNHBOFNKJ = 6;

	private static readonly FieldCodec<uint> MDGGMFNOPBC = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> ICBMAKDANBF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HFEBFOGKNID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RepositoryToptagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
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

	[DebuggerNonUserCode]
	public RepeatedField<uint> LDDHHGFEBBI => DMNLGKCFFGL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JJJJFNFNCAI => ICBMAKDANBF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CKGCAOMHEGM => EJINJNLEOFD;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<uint> GFJBMGCOCDC => LDDHHGFEBBI;

	public RepeatedField<uint> FJOHFBDLKDH => JJJJFNFNCAI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		DMNLGKCFFGL.WriteTo(PIDKCNDGKEF, JJNNPNCFICM);
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HFEBFOGKNID Clone()
	{
		return new HFEBFOGKNID(this);
	}

	[DebuggerNonUserCode]
	public HFEBFOGKNID()
	{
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
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				DMNLGKCFFGL.AddEntriesFrom(NJLELAOLJLP, JJNNPNCFICM);
				break;
			case 48u:
			case 50u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			}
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
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= DMNLGKCFFGL.GetHashCode();
		return num ^ ICBMAKDANBF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(HFEBFOGKNID FAGMGGJEEDO)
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
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!DMNLGKCFFGL.Equals(FAGMGGJEEDO.DMNLGKCFFGL))
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += DMNLGKCFFGL.CalculateSize(JJNNPNCFICM);
		return num + ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFEBFOGKNID);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HFEBFOGKNID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EJINJNLEOFD != 0)
		{
			EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		DMNLGKCFFGL.Add(FAGMGGJEEDO.DMNLGKCFFGL);
		ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
	}

	[DebuggerNonUserCode]
	public HFEBFOGKNID(HFEBFOGKNID FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL.Clone();
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
	}
}
