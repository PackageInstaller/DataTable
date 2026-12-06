using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPFCOAKOGBB : FNJFJGIKAEC, IMessage<NPFCOAKOGBB>, IMessage, IEquatable<NPFCOAKOGBB>, IDeepCloneable<NPFCOAKOGBB>
{
	private static readonly MessageParser<NPFCOAKOGBB> MMNJJHHIGGP = new MessageParser<NPFCOAKOGBB>(() => new NPFCOAKOGBB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EEFEHHIJKMB = 2;

	private static readonly FieldCodec<uint> BAOMGHKNFLD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KMCAHAGJMPI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NPFCOAKOGBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunSoundConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> KONFPACOMPN => KMCAHAGJMPI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> PBAAHACIKAB => KONFPACOMPN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPFCOAKOGBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KMCAHAGJMPI.Add(FAGMGGJEEDO.KMCAHAGJMPI);
		}
	}

	[DebuggerNonUserCode]
	public NPFCOAKOGBB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPFCOAKOGBB);
	}

	[DebuggerNonUserCode]
	public NPFCOAKOGBB Clone()
	{
		return new NPFCOAKOGBB(this);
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
				KMCAHAGJMPI.AddEntriesFrom(NJLELAOLJLP, BAOMGHKNFLD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + KMCAHAGJMPI.CalculateSize(BAOMGHKNFLD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(NPFCOAKOGBB FAGMGGJEEDO)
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
		if (!KMCAHAGJMPI.Equals(FAGMGGJEEDO.KMCAHAGJMPI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KMCAHAGJMPI.WriteTo(PIDKCNDGKEF, BAOMGHKNFLD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ KMCAHAGJMPI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NPFCOAKOGBB(NPFCOAKOGBB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KMCAHAGJMPI = FAGMGGJEEDO.KMCAHAGJMPI.Clone();
	}
}
