using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LOMLPPMLFJB : FNJFJGIKAEC, IMessage<LOMLPPMLFJB>, IMessage, IEquatable<LOMLPPMLFJB>, IDeepCloneable<LOMLPPMLFJB>
{
	private static readonly MessageParser<LOMLPPMLFJB> MMNJJHHIGGP = new MessageParser<LOMLPPMLFJB>(() => new LOMLPPMLFJB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CAJGLKKHDML = 2;

	private uint BGFGBHLGICN;

	public const int GGKFBHKANLA = 3;

	private static readonly FieldCodec<uint> HKLBFMDGEDI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ANIGEPFCIAD = new RepeatedField<uint>();

	public const int EAJAAJCJIPE = 4;

	private static readonly FieldCodec<uint> IJOKKJOMCBD = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JAGCAKOHMGF = new RepeatedField<uint>();

	public const int MPLAOOLHAPE = 5;

	private string KMGMHCOOGPF = "";

	[DebuggerNonUserCode]
	public static MessageParser<LOMLPPMLFJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteStarRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FGCEIMGPMMK
	{
		get
		{
			return BGFGBHLGICN;
		}
		set
		{
			BGFGBHLGICN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBLHHMLLKCE => ANIGEPFCIAD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BMEIDPOBFAE => JAGCAKOHMGF;

	[DebuggerNonUserCode]
	public string JABHDJIOGKD
	{
		get
		{
			return KMGMHCOOGPF;
		}
		set
		{
			KMGMHCOOGPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IHHCGFHDAOF => FGCEIMGPMMK;

	public RepeatedField<uint> JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> CJMOHNKPPKA => BMEIDPOBFAE;

	public string FEJHPDMBNJH => JABHDJIOGKD;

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
				FGCEIMGPMMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ANIGEPFCIAD.AddEntriesFrom(NJLELAOLJLP, HKLBFMDGEDI);
				break;
			case 32u:
			case 34u:
				JAGCAKOHMGF.AddEntriesFrom(NJLELAOLJLP, IJOKKJOMCBD);
				break;
			case 42u:
				JABHDJIOGKD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LOMLPPMLFJB FAGMGGJEEDO)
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
		if (FGCEIMGPMMK != FAGMGGJEEDO.FGCEIMGPMMK)
		{
			return false;
		}
		if (!ANIGEPFCIAD.Equals(FAGMGGJEEDO.ANIGEPFCIAD))
		{
			return false;
		}
		if (!JAGCAKOHMGF.Equals(FAGMGGJEEDO.JAGCAKOHMGF))
		{
			return false;
		}
		if (JABHDJIOGKD != FAGMGGJEEDO.JABHDJIOGKD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LOMLPPMLFJB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOMLPPMLFJB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOMLPPMLFJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FGCEIMGPMMK != 0)
			{
				FGCEIMGPMMK = FAGMGGJEEDO.FGCEIMGPMMK;
			}
			ANIGEPFCIAD.Add(FAGMGGJEEDO.ANIGEPFCIAD);
			JAGCAKOHMGF.Add(FAGMGGJEEDO.JAGCAKOHMGF);
			if (FAGMGGJEEDO.JABHDJIOGKD.Length != 0)
			{
				JABHDJIOGKD = FAGMGGJEEDO.JABHDJIOGKD;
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
		if (FGCEIMGPMMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FGCEIMGPMMK);
		}
		ANIGEPFCIAD.WriteTo(PIDKCNDGKEF, HKLBFMDGEDI);
		JAGCAKOHMGF.WriteTo(PIDKCNDGKEF, IJOKKJOMCBD);
		if (JABHDJIOGKD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JABHDJIOGKD);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FGCEIMGPMMK != 0)
		{
			num ^= FGCEIMGPMMK.GetHashCode();
		}
		num ^= ANIGEPFCIAD.GetHashCode();
		num ^= JAGCAKOHMGF.GetHashCode();
		if (JABHDJIOGKD.Length != 0)
		{
			num ^= JABHDJIOGKD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LOMLPPMLFJB(LOMLPPMLFJB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BGFGBHLGICN = FAGMGGJEEDO.BGFGBHLGICN;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD.Clone();
		JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF.Clone();
		KMGMHCOOGPF = FAGMGGJEEDO.KMGMHCOOGPF;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LOMLPPMLFJB Clone()
	{
		return new LOMLPPMLFJB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FGCEIMGPMMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGCEIMGPMMK);
		}
		num += ANIGEPFCIAD.CalculateSize(HKLBFMDGEDI);
		num += JAGCAKOHMGF.CalculateSize(IJOKKJOMCBD);
		if (JABHDJIOGKD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JABHDJIOGKD);
		}
		return num;
	}
}
