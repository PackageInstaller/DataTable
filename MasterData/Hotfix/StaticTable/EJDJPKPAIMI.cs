using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EJDJPKPAIMI : FNJFJGIKAEC, IMessage<EJDJPKPAIMI>, IMessage, IEquatable<EJDJPKPAIMI>, IDeepCloneable<EJDJPKPAIMI>
{
	private static readonly MessageParser<EJDJPKPAIMI> MMNJJHHIGGP = new MessageParser<EJDJPKPAIMI>(() => new EJDJPKPAIMI());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int ANMHDHEOICH = 2;

	private static readonly FieldCodec<uint> DFOKACKLPCM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LACDDELCCFI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EJDJPKPAIMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteRotateMissionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PHFCPKNENHD => LACDDELCCFI;

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJDJPKPAIMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			LACDDELCCFI.Add(FAGMGGJEEDO.LACDDELCCFI);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		return num + LACDDELCCFI.CalculateSize(DFOKACKLPCM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		LACDDELCCFI.WriteTo(PIDKCNDGKEF, DFOKACKLPCM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EJDJPKPAIMI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		return num ^ LACDDELCCFI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EJDJPKPAIMI Clone()
	{
		return new EJDJPKPAIMI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EJDJPKPAIMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!LACDDELCCFI.Equals(FAGMGGJEEDO.LACDDELCCFI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJDJPKPAIMI);
	}

	[DebuggerNonUserCode]
	public EJDJPKPAIMI(EJDJPKPAIMI FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI.Clone();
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LACDDELCCFI.AddEntriesFrom(NJLELAOLJLP, DFOKACKLPCM);
				break;
			}
		}
	}
}
