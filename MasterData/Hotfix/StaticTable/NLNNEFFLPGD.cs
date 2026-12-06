using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLNNEFFLPGD : FNJFJGIKAEC, IMessage<NLNNEFFLPGD>, IMessage, IEquatable<NLNNEFFLPGD>, IDeepCloneable<NLNNEFFLPGD>
{
	private static readonly MessageParser<NLNNEFFLPGD> MMNJJHHIGGP = new MessageParser<NLNNEFFLPGD>(() => new NLNNEFFLPGD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PAIMCPPOHAI = 2;

	private static readonly FieldCodec<uint> IGGPAHBMFFA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BCMPLBCHPBF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NLNNEFFLPGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStageLevelReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> EEKPIJAHOFK => BCMPLBCHPBF;

	[DebuggerNonUserCode]
	public NLNNEFFLPGD Clone()
	{
		return new NLNNEFFLPGD(this);
	}

	[DebuggerNonUserCode]
	public NLNNEFFLPGD(NLNNEFFLPGD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF.Clone();
	}

	[DebuggerNonUserCode]
	public NLNNEFFLPGD()
	{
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
			case 18u:
				BCMPLBCHPBF.AddEntriesFrom(NJLELAOLJLP, IGGPAHBMFFA);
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
		BCMPLBCHPBF.WriteTo(PIDKCNDGKEF, IGGPAHBMFFA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + BCMPLBCHPBF.CalculateSize(IGGPAHBMFFA);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLNNEFFLPGD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ BCMPLBCHPBF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLNNEFFLPGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			BCMPLBCHPBF.Add(FAGMGGJEEDO.BCMPLBCHPBF);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NLNNEFFLPGD FAGMGGJEEDO)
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
		if (!BCMPLBCHPBF.Equals(FAGMGGJEEDO.BCMPLBCHPBF))
		{
			return false;
		}
		return true;
	}
}
