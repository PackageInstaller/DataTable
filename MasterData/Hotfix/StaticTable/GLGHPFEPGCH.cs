using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GLGHPFEPGCH : FNJFJGIKAEC, IMessage<GLGHPFEPGCH>, IMessage, IEquatable<GLGHPFEPGCH>, IDeepCloneable<GLGHPFEPGCH>
{
	private static readonly MessageParser<GLGHPFEPGCH> MMNJJHHIGGP = new MessageParser<GLGHPFEPGCH>(() => new GLGHPFEPGCH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PIFOHCLBJGF = 2;

	private bool MHJJIDKKMGD;

	public const int AKHIFJMHOPP = 3;

	private string GKCNBIBGDJI = "";

	[DebuggerNonUserCode]
	public static MessageParser<GLGHPFEPGCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialTututorialMessageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	public string ODDCJAOGGFH
	{
		get
		{
			return GKCNBIBGDJI;
		}
		set
		{
			GKCNBIBGDJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public bool KKPPGNAGBME => AOJLKMGGJCD;

	public string PEILFOAKMED => ODDCJAOGGFH;

	[DebuggerNonUserCode]
	public GLGHPFEPGCH Clone()
	{
		return new GLGHPFEPGCH(this);
	}

	[DebuggerNonUserCode]
	public GLGHPFEPGCH(GLGHPFEPGCH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		GKCNBIBGDJI = FAGMGGJEEDO.GKCNBIBGDJI;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GLGHPFEPGCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AOJLKMGGJCD)
			{
				AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
			}
			if (FAGMGGJEEDO.ODDCJAOGGFH.Length != 0)
			{
				ODDCJAOGGFH = FAGMGGJEEDO.ODDCJAOGGFH;
			}
		}
	}

	[DebuggerNonUserCode]
	public GLGHPFEPGCH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLGHPFEPGCH);
	}

	[DebuggerNonUserCode]
	public bool Equals(GLGHPFEPGCH FAGMGGJEEDO)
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
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (ODDCJAOGGFH != FAGMGGJEEDO.ODDCJAOGGFH)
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
		if (AOJLKMGGJCD)
		{
			num += 2;
		}
		if (ODDCJAOGGFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODDCJAOGGFH);
		}
		return num;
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
		if (AOJLKMGGJCD)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (ODDCJAOGGFH.Length != 0)
		{
			num ^= ODDCJAOGGFH.GetHashCode();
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
		if (AOJLKMGGJCD)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(AOJLKMGGJCD);
		}
		if (ODDCJAOGGFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(ODDCJAOGGFH);
		}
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
				AOJLKMGGJCD = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				ODDCJAOGGFH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
