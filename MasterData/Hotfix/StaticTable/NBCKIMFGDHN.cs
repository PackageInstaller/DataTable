using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBCKIMFGDHN : FNJFJGIKAEC, IMessage<NBCKIMFGDHN>, IMessage, IEquatable<NBCKIMFGDHN>, IDeepCloneable<NBCKIMFGDHN>
{
	private static readonly MessageParser<NBCKIMFGDHN> MMNJJHHIGGP = new MessageParser<NBCKIMFGDHN>(() => new NBCKIMFGDHN());

	public const int DLDNEMIMHJB = 1;

	private uint OGDCACIPNHJ;

	public const int BPGHPFIOLFJ = 2;

	private static readonly FieldCodec<uint> NNBIAFLINMO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BLGFJPIEIEI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NBCKIMFGDHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpotReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ELMFPICBGKN
	{
		get
		{
			return OGDCACIPNHJ;
		}
		set
		{
			OGDCACIPNHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IEFEGJGGKMH => BLGFJPIEIEI;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ELMFPICBGKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELMFPICBGKN);
		}
		return num + BLGFJPIEIEI.CalculateSize(NNBIAFLINMO);
	}

	[DebuggerNonUserCode]
	public NBCKIMFGDHN()
	{
	}

	[DebuggerNonUserCode]
	public NBCKIMFGDHN Clone()
	{
		return new NBCKIMFGDHN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBCKIMFGDHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ELMFPICBGKN != 0)
			{
				ELMFPICBGKN = FAGMGGJEEDO.ELMFPICBGKN;
			}
			BLGFJPIEIEI.Add(FAGMGGJEEDO.BLGFJPIEIEI);
		}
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
				ELMFPICBGKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BLGFJPIEIEI.AddEntriesFrom(NJLELAOLJLP, NNBIAFLINMO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBCKIMFGDHN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ELMFPICBGKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ELMFPICBGKN);
		}
		BLGFJPIEIEI.WriteTo(PIDKCNDGKEF, NNBIAFLINMO);
	}

	[DebuggerNonUserCode]
	public NBCKIMFGDHN(NBCKIMFGDHN FAGMGGJEEDO)
		: this()
	{
		OGDCACIPNHJ = FAGMGGJEEDO.OGDCACIPNHJ;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NBCKIMFGDHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ELMFPICBGKN != FAGMGGJEEDO.ELMFPICBGKN)
		{
			return false;
		}
		if (!BLGFJPIEIEI.Equals(FAGMGGJEEDO.BLGFJPIEIEI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ELMFPICBGKN != 0)
		{
			num ^= ELMFPICBGKN.GetHashCode();
		}
		return num ^ BLGFJPIEIEI.GetHashCode();
	}

	public override long GetID()
	{
		return ELMFPICBGKN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
