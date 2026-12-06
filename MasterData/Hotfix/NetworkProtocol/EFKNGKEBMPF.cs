using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EFKNGKEBMPF : IMessage<EFKNGKEBMPF>, IMessage, IEquatable<EFKNGKEBMPF>, IDeepCloneable<EFKNGKEBMPF>, IBufferMessage
{
	private static readonly MessageParser<EFKNGKEBMPF> MMNJJHHIGGP = new MessageParser<EFKNGKEBMPF>(() => new EFKNGKEBMPF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int JCPFIHABGJF = 3;

	private FCBAIIPIBMH EBCFFIJJPBG;

	public const int JJEDNACPMJF = 4;

	private DNABMEAOEPB.FDJAJEHJMLO.DKDBFCNNNOL.FPECMEBBIGN.GCFJJMBDHGE NLHLHGJJMAE;

	public const int DLBKJPPCCOB = 5;

	private string LOMMLHFDEBO = "";

	public const int IFNJJBDGHLH = 6;

	private string AFALMCLMCNB = "";

	public const int ELOKKGKHKMG = 7;

	private string ELAPHHAKMCC = "";

	public const int GOOOIILDPKH = 8;

	private string HFFOJGICMHG = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EFKNGKEBMPF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBAIIPIBMH FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DNABMEAOEPB.FDJAJEHJMLO.DKDBFCNNNOL.FPECMEBBIGN.GCFJJMBDHGE FGHOGOPGPKH
	{
		get
		{
			return NLHLHGJJMAE;
		}
		set
		{
			NLHLHGJJMAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string MDOEPDEILIN
	{
		get
		{
			return LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BNCMPFOPDOA
	{
		get
		{
			return AFALMCLMCNB;
		}
		set
		{
			AFALMCLMCNB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string DFKIPLMGIKO
	{
		get
		{
			return ELAPHHAKMCC;
		}
		set
		{
			ELAPHHAKMCC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CGKOAAPMJPI
	{
		get
		{
			return HFFOJGICMHG;
		}
		set
		{
			HFFOJGICMHG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFKNGKEBMPF(EFKNGKEBMPF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		EBCFFIJJPBG = ((FAGMGGJEEDO.EBCFFIJJPBG != null) ? FAGMGGJEEDO.EBCFFIJJPBG.Clone() : null);
		NLHLHGJJMAE = FAGMGGJEEDO.NLHLHGJJMAE;
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO;
		AFALMCLMCNB = FAGMGGJEEDO.AFALMCLMCNB;
		ELAPHHAKMCC = FAGMGGJEEDO.ELAPHHAKMCC;
		HFFOJGICMHG = FAGMGGJEEDO.HFFOJGICMHG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFKNGKEBMPF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EFKNGKEBMPF FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(FMGBEOFMIDM, FAGMGGJEEDO.FMGBEOFMIDM))
		{
			return false;
		}
		if (FGHOGOPGPKH != FAGMGGJEEDO.FGHOGOPGPKH)
		{
			return false;
		}
		if (MDOEPDEILIN != FAGMGGJEEDO.MDOEPDEILIN)
		{
			return false;
		}
		if (BNCMPFOPDOA != FAGMGGJEEDO.BNCMPFOPDOA)
		{
			return false;
		}
		if (DFKIPLMGIKO != FAGMGGJEEDO.DFKIPLMGIKO)
		{
			return false;
		}
		if (CGKOAAPMJPI != FAGMGGJEEDO.CGKOAAPMJPI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EFKNGKEBMPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.EBCFFIJJPBG != null)
		{
			if (EBCFFIJJPBG == null)
			{
				FMGBEOFMIDM = new FCBAIIPIBMH();
			}
			FMGBEOFMIDM.MergeFrom(FAGMGGJEEDO.FMGBEOFMIDM);
		}
		if (FAGMGGJEEDO.FGHOGOPGPKH != DNABMEAOEPB.FDJAJEHJMLO.DKDBFCNNNOL.FPECMEBBIGN.GCFJJMBDHGE.None)
		{
			FGHOGOPGPKH = FAGMGGJEEDO.FGHOGOPGPKH;
		}
		if (FAGMGGJEEDO.MDOEPDEILIN.Length != 0)
		{
			MDOEPDEILIN = FAGMGGJEEDO.MDOEPDEILIN;
		}
		if (FAGMGGJEEDO.BNCMPFOPDOA.Length != 0)
		{
			BNCMPFOPDOA = FAGMGGJEEDO.BNCMPFOPDOA;
		}
		if (FAGMGGJEEDO.DFKIPLMGIKO.Length != 0)
		{
			DFKIPLMGIKO = FAGMGGJEEDO.DFKIPLMGIKO;
		}
		if (FAGMGGJEEDO.CGKOAAPMJPI.Length != 0)
		{
			CGKOAAPMJPI = FAGMGGJEEDO.CGKOAAPMJPI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (EBCFFIJJPBG != null)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (FGHOGOPGPKH != DNABMEAOEPB.FDJAJEHJMLO.DKDBFCNNNOL.FPECMEBBIGN.GCFJJMBDHGE.None)
		{
			num ^= FGHOGOPGPKH.GetHashCode();
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num ^= MDOEPDEILIN.GetHashCode();
		}
		if (BNCMPFOPDOA.Length != 0)
		{
			num ^= BNCMPFOPDOA.GetHashCode();
		}
		if (DFKIPLMGIKO.Length != 0)
		{
			num ^= DFKIPLMGIKO.GetHashCode();
		}
		if (CGKOAAPMJPI.Length != 0)
		{
			num ^= CGKOAAPMJPI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (EBCFFIJJPBG == null)
				{
					FMGBEOFMIDM = new FCBAIIPIBMH();
				}
				NJLELAOLJLP.ReadMessage(FMGBEOFMIDM);
				break;
			case 32u:
				FGHOGOPGPKH = (DNABMEAOEPB.FDJAJEHJMLO.DKDBFCNNNOL.FPECMEBBIGN.GCFJJMBDHGE)NJLELAOLJLP.ReadEnum();
				break;
			case 42u:
				MDOEPDEILIN = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BNCMPFOPDOA = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				DFKIPLMGIKO = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				CGKOAAPMJPI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFKNGKEBMPF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFKNGKEBMPF Clone()
	{
		return new EFKNGKEBMPF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (EBCFFIJJPBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FMGBEOFMIDM);
		}
		if (FGHOGOPGPKH != DNABMEAOEPB.FDJAJEHJMLO.DKDBFCNNNOL.FPECMEBBIGN.GCFJJMBDHGE.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FGHOGOPGPKH);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MDOEPDEILIN);
		}
		if (BNCMPFOPDOA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BNCMPFOPDOA);
		}
		if (DFKIPLMGIKO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFKIPLMGIKO);
		}
		if (CGKOAAPMJPI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGKOAAPMJPI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (EBCFFIJJPBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FMGBEOFMIDM);
		}
		if (FGHOGOPGPKH != DNABMEAOEPB.FDJAJEHJMLO.DKDBFCNNNOL.FPECMEBBIGN.GCFJJMBDHGE.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)FGHOGOPGPKH);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MDOEPDEILIN);
		}
		if (BNCMPFOPDOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BNCMPFOPDOA);
		}
		if (DFKIPLMGIKO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(DFKIPLMGIKO);
		}
		if (CGKOAAPMJPI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(CGKOAAPMJPI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
