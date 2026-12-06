using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DNKEIPBGLHF : FNJFJGIKAEC, IMessage<DNKEIPBGLHF>, IMessage, IEquatable<DNKEIPBGLHF>, IDeepCloneable<DNKEIPBGLHF>
{
	private static readonly MessageParser<DNKEIPBGLHF> MMNJJHHIGGP = new MessageParser<DNKEIPBGLHF>(() => new DNKEIPBGLHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJBPGLNIDBN = 2;

	private string BNDDDMMHJMO = "";

	public const int OPKBONJNBNL = 3;

	private uint FNMGGMNNHDC;

	public const int IBDCNNBIIDM = 4;

	private uint MGJFDBFHLAE;

	public const int OACOAFCLLMC = 5;

	private string PBAPGPLKMLP = "";

	[DebuggerNonUserCode]
	public static MessageParser<DNKEIPBGLHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CellEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PFGOIOFMADL
	{
		get
		{
			return BNDDDMMHJMO;
		}
		set
		{
			BNDDDMMHJMO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GFDNJKLMELG
	{
		get
		{
			return FNMGGMNNHDC;
		}
		set
		{
			FNMGGMNNHDC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHMFJLPJPFC
	{
		get
		{
			return MGJFDBFHLAE;
		}
		set
		{
			MGJFDBFHLAE = value;
		}
	}

	[DebuggerNonUserCode]
	public string HHOHEJCDEJD
	{
		get
		{
			return PBAPGPLKMLP;
		}
		set
		{
			PBAPGPLKMLP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HKFPGJNHKPJ => PFGOIOFMADL;

	public uint NBAIOLMDMDJ => GFDNJKLMELG;

	public uint FANGBKLFPHE => DHMFJLPJPFC;

	public string MGBACDMNILG => HHOHEJCDEJD;

	[DebuggerNonUserCode]
	public void MergeFrom(DNKEIPBGLHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PFGOIOFMADL.Length != 0)
			{
				PFGOIOFMADL = FAGMGGJEEDO.PFGOIOFMADL;
			}
			if (FAGMGGJEEDO.GFDNJKLMELG != 0)
			{
				GFDNJKLMELG = FAGMGGJEEDO.GFDNJKLMELG;
			}
			if (FAGMGGJEEDO.DHMFJLPJPFC != 0)
			{
				DHMFJLPJPFC = FAGMGGJEEDO.DHMFJLPJPFC;
			}
			if (FAGMGGJEEDO.HHOHEJCDEJD.Length != 0)
			{
				HHOHEJCDEJD = FAGMGGJEEDO.HHOHEJCDEJD;
			}
		}
	}

	[DebuggerNonUserCode]
	public DNKEIPBGLHF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PFGOIOFMADL.Length != 0)
		{
			num ^= PFGOIOFMADL.GetHashCode();
		}
		if (GFDNJKLMELG != 0)
		{
			num ^= GFDNJKLMELG.GetHashCode();
		}
		if (DHMFJLPJPFC != 0)
		{
			num ^= DHMFJLPJPFC.GetHashCode();
		}
		if (HHOHEJCDEJD.Length != 0)
		{
			num ^= HHOHEJCDEJD.GetHashCode();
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
				PFGOIOFMADL = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				GFDNJKLMELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DHMFJLPJPFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				HHOHEJCDEJD = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		if (PFGOIOFMADL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PFGOIOFMADL);
		}
		if (GFDNJKLMELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFDNJKLMELG);
		}
		if (DHMFJLPJPFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHMFJLPJPFC);
		}
		if (HHOHEJCDEJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HHOHEJCDEJD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DNKEIPBGLHF(DNKEIPBGLHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BNDDDMMHJMO = FAGMGGJEEDO.BNDDDMMHJMO;
		FNMGGMNNHDC = FAGMGGJEEDO.FNMGGMNNHDC;
		MGJFDBFHLAE = FAGMGGJEEDO.MGJFDBFHLAE;
		PBAPGPLKMLP = FAGMGGJEEDO.PBAPGPLKMLP;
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
		if (PFGOIOFMADL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PFGOIOFMADL);
		}
		if (GFDNJKLMELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GFDNJKLMELG);
		}
		if (DHMFJLPJPFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DHMFJLPJPFC);
		}
		if (HHOHEJCDEJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HHOHEJCDEJD);
		}
	}

	[DebuggerNonUserCode]
	public DNKEIPBGLHF Clone()
	{
		return new DNKEIPBGLHF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DNKEIPBGLHF FAGMGGJEEDO)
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
		if (PFGOIOFMADL != FAGMGGJEEDO.PFGOIOFMADL)
		{
			return false;
		}
		if (GFDNJKLMELG != FAGMGGJEEDO.GFDNJKLMELG)
		{
			return false;
		}
		if (DHMFJLPJPFC != FAGMGGJEEDO.DHMFJLPJPFC)
		{
			return false;
		}
		if (HHOHEJCDEJD != FAGMGGJEEDO.HHOHEJCDEJD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNKEIPBGLHF);
	}
}
