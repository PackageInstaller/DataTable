using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMGGHNEBIOA : FNJFJGIKAEC, IMessage<LMGGHNEBIOA>, IMessage, IEquatable<LMGGHNEBIOA>, IDeepCloneable<LMGGHNEBIOA>
{
	private static readonly MessageParser<LMGGHNEBIOA> MMNJJHHIGGP = new MessageParser<LMGGHNEBIOA>(() => new LMGGHNEBIOA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GKGDNFDEENO = 2;

	private uint IAMGMGCNADN;

	public const int KFDMBOGKPAG = 3;

	private uint FLBKMPHKMMK;

	public const int HGPGCIKMFAH = 4;

	private uint CDJLABMLHMA;

	public const int KFHOBDFBOGM = 5;

	private static readonly FieldCodec<uint> HLPNBNNGNLG = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NOKCOJJDMIH = new RepeatedField<uint>();

	public const int DHEKLJCJNHN = 6;

	private string ACMCPMKIJEH = "";

	[DebuggerNonUserCode]
	public static MessageParser<LMGGHNEBIOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MultiWaveRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OCEIGDEEDEI
	{
		get
		{
			return IAMGMGCNADN;
		}
		set
		{
			IAMGMGCNADN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DEKOOBFMHFD
	{
		get
		{
			return CDJLABMLHMA;
		}
		set
		{
			CDJLABMLHMA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HDCAFNJDIJI => NOKCOJJDMIH;

	[DebuggerNonUserCode]
	public string GNBFPJHOOCH
	{
		get
		{
			return ACMCPMKIJEH;
		}
		set
		{
			ACMCPMKIJEH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IJHFJNJANJL => OCEIGDEEDEI;

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public uint DNFOLBANAFI => DEKOOBFMHFD;

	public RepeatedField<uint> ODKCKBAMFCB => HDCAFNJDIJI;

	public string AGENOFGHDJE => GNBFPJHOOCH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMGGHNEBIOA);
	}

	[DebuggerNonUserCode]
	public LMGGHNEBIOA(LMGGHNEBIOA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IAMGMGCNADN = FAGMGGJEEDO.IAMGMGCNADN;
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		CDJLABMLHMA = FAGMGGJEEDO.CDJLABMLHMA;
		NOKCOJJDMIH = FAGMGGJEEDO.NOKCOJJDMIH.Clone();
		ACMCPMKIJEH = FAGMGGJEEDO.ACMCPMKIJEH;
	}

	[DebuggerNonUserCode]
	public LMGGHNEBIOA Clone()
	{
		return new LMGGHNEBIOA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OCEIGDEEDEI != 0)
		{
			num ^= OCEIGDEEDEI.GetHashCode();
		}
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (DEKOOBFMHFD != 0)
		{
			num ^= DEKOOBFMHFD.GetHashCode();
		}
		num ^= NOKCOJJDMIH.GetHashCode();
		if (GNBFPJHOOCH.Length != 0)
		{
			num ^= GNBFPJHOOCH.GetHashCode();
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
			case 16u:
				OCEIGDEEDEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DEKOOBFMHFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				NOKCOJJDMIH.AddEntriesFrom(NJLELAOLJLP, HLPNBNNGNLG);
				break;
			case 50u:
				GNBFPJHOOCH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LMGGHNEBIOA FAGMGGJEEDO)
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
		if (OCEIGDEEDEI != FAGMGGJEEDO.OCEIGDEEDEI)
		{
			return false;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (DEKOOBFMHFD != FAGMGGJEEDO.DEKOOBFMHFD)
		{
			return false;
		}
		if (!NOKCOJJDMIH.Equals(FAGMGGJEEDO.NOKCOJJDMIH))
		{
			return false;
		}
		if (GNBFPJHOOCH != FAGMGGJEEDO.GNBFPJHOOCH)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OCEIGDEEDEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCEIGDEEDEI);
		}
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (DEKOOBFMHFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEKOOBFMHFD);
		}
		num += NOKCOJJDMIH.CalculateSize(HLPNBNNGNLG);
		if (GNBFPJHOOCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GNBFPJHOOCH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LMGGHNEBIOA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMGGHNEBIOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OCEIGDEEDEI != 0)
			{
				OCEIGDEEDEI = FAGMGGJEEDO.OCEIGDEEDEI;
			}
			if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
			{
				OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
			}
			if (FAGMGGJEEDO.DEKOOBFMHFD != 0)
			{
				DEKOOBFMHFD = FAGMGGJEEDO.DEKOOBFMHFD;
			}
			NOKCOJJDMIH.Add(FAGMGGJEEDO.NOKCOJJDMIH);
			if (FAGMGGJEEDO.GNBFPJHOOCH.Length != 0)
			{
				GNBFPJHOOCH = FAGMGGJEEDO.GNBFPJHOOCH;
			}
		}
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
		if (OCEIGDEEDEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCEIGDEEDEI);
		}
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (DEKOOBFMHFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DEKOOBFMHFD);
		}
		NOKCOJJDMIH.WriteTo(PIDKCNDGKEF, HLPNBNNGNLG);
		if (GNBFPJHOOCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GNBFPJHOOCH);
		}
	}
}
