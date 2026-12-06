using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HJMPGCNIDCM : FNJFJGIKAEC, IMessage<HJMPGCNIDCM>, IMessage, IEquatable<HJMPGCNIDCM>, IDeepCloneable<HJMPGCNIDCM>
{
	private static readonly MessageParser<HJMPGCNIDCM> MMNJJHHIGGP = new MessageParser<HJMPGCNIDCM>(() => new HJMPGCNIDCM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EAJAAJCJIPE = 2;

	private uint JAGCAKOHMGF;

	public const int AJPADKPKPBI = 3;

	private static readonly FieldCodec<uint> AHACAJMBJNJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DPHOLFMCKHI = new RepeatedField<uint>();

	public const int DMIDANHEAJI = 4;

	private JPKBLHJDOAI IMCNOJIAOCK;

	public const int GOLAAMBKDLP = 5;

	private string LNAOECFMLCH = "";

	[DebuggerNonUserCode]
	public static MessageParser<HJMPGCNIDCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponStarDesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BMEIDPOBFAE
	{
		get
		{
			return JAGCAKOHMGF;
		}
		set
		{
			JAGCAKOHMGF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MOMEFAKPFBL => DPHOLFMCKHI;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JKNIMHKGECN
	{
		get
		{
			return IMCNOJIAOCK;
		}
		set
		{
			IMCNOJIAOCK = value;
		}
	}

	[DebuggerNonUserCode]
	public string MKAOMPJHEMF
	{
		get
		{
			return LNAOECFMLCH;
		}
		set
		{
			LNAOECFMLCH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJMOHNKPPKA => BMEIDPOBFAE;

	public RepeatedField<uint> IPHIGCPAMGO => MOMEFAKPFBL;

	public JPKBLHJDOAI GJMGLECPHGF => JKNIMHKGECN;

	public string EEPIPDGHEIO => MKAOMPJHEMF;

	[DebuggerNonUserCode]
	public bool Equals(HJMPGCNIDCM FAGMGGJEEDO)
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
		if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
		{
			return false;
		}
		if (!DPHOLFMCKHI.Equals(FAGMGGJEEDO.DPHOLFMCKHI))
		{
			return false;
		}
		if (!object.Equals(JKNIMHKGECN, FAGMGGJEEDO.JKNIMHKGECN))
		{
			return false;
		}
		if (MKAOMPJHEMF != FAGMGGJEEDO.MKAOMPJHEMF)
		{
			return false;
		}
		return true;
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMEIDPOBFAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
		}
		num += DPHOLFMCKHI.CalculateSize(AHACAJMBJNJ);
		if (IMCNOJIAOCK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKNIMHKGECN);
		}
		if (MKAOMPJHEMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MKAOMPJHEMF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJMPGCNIDCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
		{
			BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
		}
		DPHOLFMCKHI.Add(FAGMGGJEEDO.DPHOLFMCKHI);
		if (FAGMGGJEEDO.IMCNOJIAOCK != null)
		{
			if (IMCNOJIAOCK == null)
			{
				IMCNOJIAOCK = new JPKBLHJDOAI();
			}
			JKNIMHKGECN.MergeFrom(FAGMGGJEEDO.JKNIMHKGECN);
		}
		if (FAGMGGJEEDO.MKAOMPJHEMF.Length != 0)
		{
			MKAOMPJHEMF = FAGMGGJEEDO.MKAOMPJHEMF;
		}
	}

	[DebuggerNonUserCode]
	public HJMPGCNIDCM(HJMPGCNIDCM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI.Clone();
		JKNIMHKGECN = ((FAGMGGJEEDO.IMCNOJIAOCK != null) ? FAGMGGJEEDO.JKNIMHKGECN.Clone() : null);
		LNAOECFMLCH = FAGMGGJEEDO.LNAOECFMLCH;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				DPHOLFMCKHI.AddEntriesFrom(NJLELAOLJLP, AHACAJMBJNJ);
				break;
			case 34u:
				if (IMCNOJIAOCK == null)
				{
					IMCNOJIAOCK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IMCNOJIAOCK);
				break;
			case 42u:
				MKAOMPJHEMF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BMEIDPOBFAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
		}
		DPHOLFMCKHI.WriteTo(PIDKCNDGKEF, AHACAJMBJNJ);
		if (IMCNOJIAOCK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JKNIMHKGECN);
		}
		if (MKAOMPJHEMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MKAOMPJHEMF);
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
		if (BMEIDPOBFAE != 0)
		{
			num ^= BMEIDPOBFAE.GetHashCode();
		}
		num ^= DPHOLFMCKHI.GetHashCode();
		if (IMCNOJIAOCK != null)
		{
			num ^= JKNIMHKGECN.GetHashCode();
		}
		if (MKAOMPJHEMF.Length != 0)
		{
			num ^= MKAOMPJHEMF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HJMPGCNIDCM()
	{
	}

	[DebuggerNonUserCode]
	public HJMPGCNIDCM Clone()
	{
		return new HJMPGCNIDCM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJMPGCNIDCM);
	}
}
