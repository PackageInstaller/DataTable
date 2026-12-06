using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBIJMFMOKDC : FNJFJGIKAEC, IMessage<NBIJMFMOKDC>, IMessage, IEquatable<NBIJMFMOKDC>, IDeepCloneable<NBIJMFMOKDC>
{
	private static readonly MessageParser<NBIJMFMOKDC> MMNJJHHIGGP = new MessageParser<NBIJMFMOKDC>(() => new NBIJMFMOKDC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MPBFIHCPNNI = 2;

	private static readonly FieldCodec<uint> OPCDDAMAOLI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FLFJCIIDIKJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NBIJMFMOKDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BuffClassReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> FHDFDOHJHPE => FLFJCIIDIKJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> MFDKMONHEBG => FHDFDOHJHPE;

	[DebuggerNonUserCode]
	public NBIJMFMOKDC Clone()
	{
		return new NBIJMFMOKDC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NBIJMFMOKDC FAGMGGJEEDO)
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
		if (!FLFJCIIDIKJ.Equals(FAGMGGJEEDO.FLFJCIIDIKJ))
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
		return num + FLFJCIIDIKJ.CalculateSize(OPCDDAMAOLI);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBIJMFMOKDC);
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
				FLFJCIIDIKJ.AddEntriesFrom(NJLELAOLJLP, OPCDDAMAOLI);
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
		return num ^ FLFJCIIDIKJ.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBIJMFMOKDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FLFJCIIDIKJ.Add(FAGMGGJEEDO.FLFJCIIDIKJ);
		}
	}

	[DebuggerNonUserCode]
	public NBIJMFMOKDC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FLFJCIIDIKJ.WriteTo(PIDKCNDGKEF, OPCDDAMAOLI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NBIJMFMOKDC(NBIJMFMOKDC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FLFJCIIDIKJ = FAGMGGJEEDO.FLFJCIIDIKJ.Clone();
	}
}
