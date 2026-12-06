using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DKAFBPNJLIL : FNJFJGIKAEC, IMessage<DKAFBPNJLIL>, IMessage, IEquatable<DKAFBPNJLIL>, IDeepCloneable<DKAFBPNJLIL>
{
	private static readonly MessageParser<DKAFBPNJLIL> MMNJJHHIGGP = new MessageParser<DKAFBPNJLIL>(() => new DKAFBPNJLIL());

	public const int CPMLGPOPMJB = 1;

	private uint LFCCAOJFICH;

	public const int FBMFIHNDNNE = 2;

	private static readonly FieldCodec<long> FJEDPNEIPIH = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> IFBBPJIGCMP = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<DKAFBPNJLIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NDGCIJLPDHM
	{
		get
		{
			return LFCCAOJFICH;
		}
		set
		{
			LFCCAOJFICH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> EKAOLFPNAFM => IFBBPJIGCMP;

	public uint IMLFBPKEKBA => NDGCIJLPDHM;

	public RepeatedField<long> CKLDBOAJABB => EKAOLFPNAFM;

	[DebuggerNonUserCode]
	public void MergeFrom(DKAFBPNJLIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NDGCIJLPDHM != 0)
			{
				NDGCIJLPDHM = FAGMGGJEEDO.NDGCIJLPDHM;
			}
			IFBBPJIGCMP.Add(FAGMGGJEEDO.IFBBPJIGCMP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DKAFBPNJLIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NDGCIJLPDHM != FAGMGGJEEDO.NDGCIJLPDHM)
		{
			return false;
		}
		if (!IFBBPJIGCMP.Equals(FAGMGGJEEDO.IFBBPJIGCMP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DKAFBPNJLIL(DKAFBPNJLIL FAGMGGJEEDO)
		: this()
	{
		LFCCAOJFICH = FAGMGGJEEDO.LFCCAOJFICH;
		IFBBPJIGCMP = FAGMGGJEEDO.IFBBPJIGCMP.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKAFBPNJLIL);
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
				NDGCIJLPDHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				IFBBPJIGCMP.AddEntriesFrom(NJLELAOLJLP, FJEDPNEIPIH);
				break;
			}
		}
	}

	public override long GetID()
	{
		return NDGCIJLPDHM;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NDGCIJLPDHM != 0)
		{
			num ^= NDGCIJLPDHM.GetHashCode();
		}
		return num ^ IFBBPJIGCMP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NDGCIJLPDHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NDGCIJLPDHM);
		}
		IFBBPJIGCMP.WriteTo(PIDKCNDGKEF, FJEDPNEIPIH);
	}

	[DebuggerNonUserCode]
	public DKAFBPNJLIL Clone()
	{
		return new DKAFBPNJLIL(this);
	}

	[DebuggerNonUserCode]
	public DKAFBPNJLIL()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NDGCIJLPDHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDGCIJLPDHM);
		}
		return num + IFBBPJIGCMP.CalculateSize(FJEDPNEIPIH);
	}
}
