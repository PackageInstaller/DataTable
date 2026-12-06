using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOCIAPJBGFO : FNJFJGIKAEC, IMessage<HOCIAPJBGFO>, IMessage, IEquatable<HOCIAPJBGFO>, IDeepCloneable<HOCIAPJBGFO>
{
	private static readonly MessageParser<HOCIAPJBGFO> MMNJJHHIGGP = new MessageParser<HOCIAPJBGFO>(() => new HOCIAPJBGFO());

	public const int DPHNMAENKNN = 1;

	private uint EDIBCJPAIDI;

	public const int LKJEALDLNJN = 2;

	private static readonly FieldCodec<uint> JIHGJHDAHIG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LAFLBAKGJAE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HOCIAPJBGFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DDuoPlotReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PGOIBKFGLIA
	{
		get
		{
			return EDIBCJPAIDI;
		}
		set
		{
			EDIBCJPAIDI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MEKILAIFELI => LAFLBAKGJAE;

	public uint DJAJFGJAAFC => PGOIBKFGLIA;

	public RepeatedField<uint> BDJKFGJJKEC => MEKILAIFELI;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PGOIBKFGLIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGOIBKFGLIA);
		}
		return num + LAFLBAKGJAE.CalculateSize(JIHGJHDAHIG);
	}

	[DebuggerNonUserCode]
	public HOCIAPJBGFO(HOCIAPJBGFO FAGMGGJEEDO)
		: this()
	{
		EDIBCJPAIDI = FAGMGGJEEDO.EDIBCJPAIDI;
		LAFLBAKGJAE = FAGMGGJEEDO.LAFLBAKGJAE.Clone();
	}

	[DebuggerNonUserCode]
	public HOCIAPJBGFO Clone()
	{
		return new HOCIAPJBGFO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PGOIBKFGLIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PGOIBKFGLIA);
		}
		LAFLBAKGJAE.WriteTo(PIDKCNDGKEF, JIHGJHDAHIG);
	}

	[DebuggerNonUserCode]
	public bool Equals(HOCIAPJBGFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PGOIBKFGLIA != FAGMGGJEEDO.PGOIBKFGLIA)
		{
			return false;
		}
		if (!LAFLBAKGJAE.Equals(FAGMGGJEEDO.LAFLBAKGJAE))
		{
			return false;
		}
		return true;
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
				PGOIBKFGLIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LAFLBAKGJAE.AddEntriesFrom(NJLELAOLJLP, JIHGJHDAHIG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOCIAPJBGFO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOCIAPJBGFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PGOIBKFGLIA != 0)
			{
				PGOIBKFGLIA = FAGMGGJEEDO.PGOIBKFGLIA;
			}
			LAFLBAKGJAE.Add(FAGMGGJEEDO.LAFLBAKGJAE);
		}
	}

	public override long GetID()
	{
		return PGOIBKFGLIA;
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
		if (PGOIBKFGLIA != 0)
		{
			num ^= PGOIBKFGLIA.GetHashCode();
		}
		return num ^ LAFLBAKGJAE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HOCIAPJBGFO()
	{
	}
}
