using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IDEBGNEEBJG : FNJFJGIKAEC, IMessage<IDEBGNEEBJG>, IMessage, IEquatable<IDEBGNEEBJG>, IDeepCloneable<IDEBGNEEBJG>
{
	private static readonly MessageParser<IDEBGNEEBJG> MMNJJHHIGGP = new MessageParser<IDEBGNEEBJG>(() => new IDEBGNEEBJG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BHGLMPMELIN = 2;

	private static readonly FieldCodec<uint> HDNGICJPDFJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LBPJKDNPNBM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IDEBGNEEBJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzLoadingTipsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> BMNDAIPEMIP => LBPJKDNPNBM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> KOFNEEGPHLN => BMNDAIPEMIP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ LBPJKDNPNBM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IDEBGNEEBJG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDEBGNEEBJG);
	}

	[DebuggerNonUserCode]
	public bool Equals(IDEBGNEEBJG FAGMGGJEEDO)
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
		if (!LBPJKDNPNBM.Equals(FAGMGGJEEDO.LBPJKDNPNBM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IDEBGNEEBJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			LBPJKDNPNBM.Add(FAGMGGJEEDO.LBPJKDNPNBM);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IDEBGNEEBJG Clone()
	{
		return new IDEBGNEEBJG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		LBPJKDNPNBM.WriteTo(PIDKCNDGKEF, HDNGICJPDFJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + LBPJKDNPNBM.CalculateSize(HDNGICJPDFJ);
	}

	[DebuggerNonUserCode]
	public IDEBGNEEBJG(IDEBGNEEBJG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LBPJKDNPNBM = FAGMGGJEEDO.LBPJKDNPNBM.Clone();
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
			case 18u:
				LBPJKDNPNBM.AddEntriesFrom(NJLELAOLJLP, HDNGICJPDFJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
