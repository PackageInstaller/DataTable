using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KPJCFIKKLDC : FNJFJGIKAEC, IMessage<KPJCFIKKLDC>, IMessage, IEquatable<KPJCFIKKLDC>, IDeepCloneable<KPJCFIKKLDC>
{
	private static readonly MessageParser<KPJCFIKKLDC> MMNJJHHIGGP = new MessageParser<KPJCFIKKLDC>(() => new KPJCFIKKLDC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int IFBIAOHHECO = 3;

	private uint EGAJHMFEAOE;

	public const int HFNEDOLDPOE = 4;

	private static readonly FieldCodec<uint> AEMAILPPHBK = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JCJCNHJNLHA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KPJCFIKKLDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimTaskListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEDKEFJLJND
	{
		get
		{
			return EGAJHMFEAOE;
		}
		set
		{
			EGAJHMFEAOE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHCINKIEBB => JCJCNHJNLHA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint MPPMJOFBFII => CEDKEFJLJND;

	public RepeatedField<uint> NLNIODAMACF => BJHCINKIEBB;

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
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (CEDKEFJLJND != 0)
		{
			num ^= CEDKEFJLJND.GetHashCode();
		}
		return num ^ JCJCNHJNLHA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KPJCFIKKLDC Clone()
	{
		return new KPJCFIKKLDC(this);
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
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (CEDKEFJLJND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CEDKEFJLJND);
		}
		JCJCNHJNLHA.WriteTo(PIDKCNDGKEF, AEMAILPPHBK);
	}

	[DebuggerNonUserCode]
	public KPJCFIKKLDC(KPJCFIKKLDC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		EGAJHMFEAOE = FAGMGGJEEDO.EGAJHMFEAOE;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA.Clone();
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CEDKEFJLJND = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				JCJCNHJNLHA.AddEntriesFrom(NJLELAOLJLP, AEMAILPPHBK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPJCFIKKLDC);
	}

	[DebuggerNonUserCode]
	public KPJCFIKKLDC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KPJCFIKKLDC FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (CEDKEFJLJND != FAGMGGJEEDO.CEDKEFJLJND)
		{
			return false;
		}
		if (!JCJCNHJNLHA.Equals(FAGMGGJEEDO.JCJCNHJNLHA))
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
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (CEDKEFJLJND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEDKEFJLJND);
		}
		return num + JCJCNHJNLHA.CalculateSize(AEMAILPPHBK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KPJCFIKKLDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
			{
				ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
			}
			if (FAGMGGJEEDO.CEDKEFJLJND != 0)
			{
				CEDKEFJLJND = FAGMGGJEEDO.CEDKEFJLJND;
			}
			JCJCNHJNLHA.Add(FAGMGGJEEDO.JCJCNHJNLHA);
		}
	}
}
