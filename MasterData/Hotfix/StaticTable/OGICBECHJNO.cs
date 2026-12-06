using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGICBECHJNO : FNJFJGIKAEC, IMessage<OGICBECHJNO>, IMessage, IEquatable<OGICBECHJNO>, IDeepCloneable<OGICBECHJNO>
{
	private static readonly MessageParser<OGICBECHJNO> MMNJJHHIGGP = new MessageParser<OGICBECHJNO>(() => new OGICBECHJNO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FGLNKOMNFAA = 2;

	private string FCOJBMPHJFD = "";

	public const int OKBMBGDGEBG = 3;

	private string FFDEMHFDIDE = "";

	public const int LLDAELEDCPI = 4;

	private static readonly FieldCodec<string> IOGJFNHLKAI = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> INFLPFPOAOP = new RepeatedField<string>();

	public const int JJPCGMOCPEN = 5;

	private string HHBILMIFPBH = "";

	[DebuggerNonUserCode]
	public static MessageParser<OGICBECHJNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => T0TimelineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CLEPCENDDDA
	{
		get
		{
			return FCOJBMPHJFD;
		}
		set
		{
			FCOJBMPHJFD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HDEPLCOHLKM
	{
		get
		{
			return FFDEMHFDIDE;
		}
		set
		{
			FFDEMHFDIDE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> EIDODBDDEIE => INFLPFPOAOP;

	[DebuggerNonUserCode]
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DOBECFGDNCH => CLEPCENDDDA;

	public string CJLDFLGBEMG => HDEPLCOHLKM;

	public RepeatedField<string> DOHENJNBHGB => EIDODBDDEIE;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	[DebuggerNonUserCode]
	public OGICBECHJNO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OGICBECHJNO Clone()
	{
		return new OGICBECHJNO(this);
	}

	[DebuggerNonUserCode]
	public OGICBECHJNO(OGICBECHJNO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FCOJBMPHJFD = FAGMGGJEEDO.FCOJBMPHJFD;
		FFDEMHFDIDE = FAGMGGJEEDO.FFDEMHFDIDE;
		INFLPFPOAOP = FAGMGGJEEDO.INFLPFPOAOP.Clone();
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGICBECHJNO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGICBECHJNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CLEPCENDDDA.Length != 0)
			{
				CLEPCENDDDA = FAGMGGJEEDO.CLEPCENDDDA;
			}
			if (FAGMGGJEEDO.HDEPLCOHLKM.Length != 0)
			{
				HDEPLCOHLKM = FAGMGGJEEDO.HDEPLCOHLKM;
			}
			INFLPFPOAOP.Add(FAGMGGJEEDO.INFLPFPOAOP);
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CLEPCENDDDA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				HDEPLCOHLKM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				INFLPFPOAOP.AddEntriesFrom(NJLELAOLJLP, IOGJFNHLKAI);
				break;
			case 42u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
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
		if (CLEPCENDDDA.Length != 0)
		{
			num ^= CLEPCENDDDA.GetHashCode();
		}
		if (HDEPLCOHLKM.Length != 0)
		{
			num ^= HDEPLCOHLKM.GetHashCode();
		}
		num ^= INFLPFPOAOP.GetHashCode();
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OGICBECHJNO FAGMGGJEEDO)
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
		if (CLEPCENDDDA != FAGMGGJEEDO.CLEPCENDDDA)
		{
			return false;
		}
		if (HDEPLCOHLKM != FAGMGGJEEDO.HDEPLCOHLKM)
		{
			return false;
		}
		if (!INFLPFPOAOP.Equals(FAGMGGJEEDO.INFLPFPOAOP))
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CLEPCENDDDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CLEPCENDDDA);
		}
		if (HDEPLCOHLKM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HDEPLCOHLKM);
		}
		INFLPFPOAOP.WriteTo(PIDKCNDGKEF, IOGJFNHLKAI);
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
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
		if (CLEPCENDDDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CLEPCENDDDA);
		}
		if (HDEPLCOHLKM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HDEPLCOHLKM);
		}
		num += INFLPFPOAOP.CalculateSize(IOGJFNHLKAI);
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		return num;
	}
}
