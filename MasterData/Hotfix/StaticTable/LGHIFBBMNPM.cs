using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGHIFBBMNPM : FNJFJGIKAEC, IMessage<LGHIFBBMNPM>, IMessage, IEquatable<LGHIFBBMNPM>, IDeepCloneable<LGHIFBBMNPM>
{
	private static readonly MessageParser<LGHIFBBMNPM> MMNJJHHIGGP = new MessageParser<LGHIFBBMNPM>(() => new LGHIFBBMNPM());

	public const int BFJAOHHGAIG = 1;

	private uint GCCFAODKBEC;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LGHIFBBMNPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPoolReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OCHMKGPNKPK
	{
		get
		{
			return GCCFAODKBEC;
		}
		set
		{
			GCCFAODKBEC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public LGHIFBBMNPM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LGHIFBBMNPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OCHMKGPNKPK != FAGMGGJEEDO.OCHMKGPNKPK)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return OCHMKGPNKPK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGHIFBBMNPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OCHMKGPNKPK != 0)
			{
				OCHMKGPNKPK = FAGMGGJEEDO.OCHMKGPNKPK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGHIFBBMNPM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OCHMKGPNKPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OCHMKGPNKPK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LGHIFBBMNPM(LGHIFBBMNPM FAGMGGJEEDO)
		: this()
	{
		GCCFAODKBEC = FAGMGGJEEDO.GCCFAODKBEC;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OCHMKGPNKPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCHMKGPNKPK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LGHIFBBMNPM Clone()
	{
		return new LGHIFBBMNPM(this);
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
				OCHMKGPNKPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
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
		if (OCHMKGPNKPK != 0)
		{
			num ^= OCHMKGPNKPK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}
}
