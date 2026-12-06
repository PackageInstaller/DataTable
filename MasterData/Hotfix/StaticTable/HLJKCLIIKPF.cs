using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HLJKCLIIKPF : FNJFJGIKAEC, IMessage<HLJKCLIIKPF>, IMessage, IEquatable<HLJKCLIIKPF>, IDeepCloneable<HLJKCLIIKPF>
{
	private static readonly MessageParser<HLJKCLIIKPF> MMNJJHHIGGP = new MessageParser<HLJKCLIIKPF>(() => new HLJKCLIIKPF());

	public const int CDJDGFICLKB = 1;

	private uint DODDBMOHJEM;

	public const int EOLKAOLJDHC = 2;

	private static readonly FieldCodec<uint> KDALENLFCCG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PFMBMCOEAJH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HLJKCLIIKPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSettingReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FNOENKPNKHI => PFMBMCOEAJH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		PFMBMCOEAJH.WriteTo(PIDKCNDGKEF, KDALENLFCCG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		return num ^ PFMBMCOEAJH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLJKCLIIKPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
			{
				LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
			}
			PFMBMCOEAJH.Add(FAGMGGJEEDO.PFMBMCOEAJH);
		}
	}

	public override long GetID()
	{
		return LKOFFGEAJNJ;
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
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PFMBMCOEAJH.AddEntriesFrom(NJLELAOLJLP, KDALENLFCCG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HLJKCLIIKPF Clone()
	{
		return new HLJKCLIIKPF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HLJKCLIIKPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (!PFMBMCOEAJH.Equals(FAGMGGJEEDO.PFMBMCOEAJH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HLJKCLIIKPF(HLJKCLIIKPF FAGMGGJEEDO)
		: this()
	{
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		PFMBMCOEAJH = FAGMGGJEEDO.PFMBMCOEAJH.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLJKCLIIKPF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		return num + PFMBMCOEAJH.CalculateSize(KDALENLFCCG);
	}

	[DebuggerNonUserCode]
	public HLJKCLIIKPF()
	{
	}
}
