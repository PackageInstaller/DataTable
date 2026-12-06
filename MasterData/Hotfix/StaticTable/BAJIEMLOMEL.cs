using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BAJIEMLOMEL : FNJFJGIKAEC, IMessage<BAJIEMLOMEL>, IMessage, IEquatable<BAJIEMLOMEL>, IDeepCloneable<BAJIEMLOMEL>
{
	private static readonly MessageParser<BAJIEMLOMEL> MMNJJHHIGGP = new MessageParser<BAJIEMLOMEL>(() => new BAJIEMLOMEL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JKIDPCLDLKK = 2;

	private string PNLCFILIBKO = "";

	public const int DDPBCNLFJEI = 3;

	private string KLGHJIAALEF = "";

	public const int CKKJNFPOIEF = 4;

	private string DEMNKNDBLGH = "";

	public const int KPKNHBOFNKJ = 5;

	private string ICBMAKDANBF = "";

	[DebuggerNonUserCode]
	public static MessageParser<BAJIEMLOMEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSubTriggerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PJEELIDHJJM
	{
		get
		{
			return PNLCFILIBKO;
		}
		set
		{
			PNLCFILIBKO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JHPDKJJONBK
	{
		get
		{
			return KLGHJIAALEF;
		}
		set
		{
			KLGHJIAALEF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string CIGEINLGAGO => PJEELIDHJJM;

	public string LIJGLGIOGNO => JHPDKJJONBK;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	[DebuggerNonUserCode]
	public BAJIEMLOMEL Clone()
	{
		return new BAJIEMLOMEL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BAJIEMLOMEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PJEELIDHJJM.Length != 0)
			{
				PJEELIDHJJM = FAGMGGJEEDO.PJEELIDHJJM;
			}
			if (FAGMGGJEEDO.JHPDKJJONBK.Length != 0)
			{
				JHPDKJJONBK = FAGMGGJEEDO.JHPDKJJONBK;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAJIEMLOMEL);
	}

	[DebuggerNonUserCode]
	public bool Equals(BAJIEMLOMEL FAGMGGJEEDO)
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
		if (PJEELIDHJJM != FAGMGGJEEDO.PJEELIDHJJM)
		{
			return false;
		}
		if (JHPDKJJONBK != FAGMGGJEEDO.JHPDKJJONBK)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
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
		if (PJEELIDHJJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PJEELIDHJJM);
		}
		if (JHPDKJJONBK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHPDKJJONBK);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BAJIEMLOMEL()
	{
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
				PJEELIDHJJM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				JHPDKJJONBK = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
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
		if (PJEELIDHJJM.Length != 0)
		{
			num ^= PJEELIDHJJM.GetHashCode();
		}
		if (JHPDKJJONBK.Length != 0)
		{
			num ^= JHPDKJJONBK.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PJEELIDHJJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PJEELIDHJJM);
		}
		if (JHPDKJJONBK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JHPDKJJONBK);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
	}

	[DebuggerNonUserCode]
	public BAJIEMLOMEL(BAJIEMLOMEL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PNLCFILIBKO = FAGMGGJEEDO.PNLCFILIBKO;
		KLGHJIAALEF = FAGMGGJEEDO.KLGHJIAALEF;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
	}
}
