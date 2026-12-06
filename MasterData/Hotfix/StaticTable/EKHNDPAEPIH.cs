using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKHNDPAEPIH : FNJFJGIKAEC, IMessage<EKHNDPAEPIH>, IMessage, IEquatable<EKHNDPAEPIH>, IDeepCloneable<EKHNDPAEPIH>
{
	private static readonly MessageParser<EKHNDPAEPIH> MMNJJHHIGGP = new MessageParser<EKHNDPAEPIH>(() => new EKHNDPAEPIH());

	public const int LIIHPFKAMJH = 1;

	private uint PBLIDFHEBFM;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EKHNDPAEPIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyStorePushReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MJFOKKLDAHN
	{
		get
		{
			return PBLIDFHEBFM;
		}
		set
		{
			PBLIDFHEBFM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public EKHNDPAEPIH Clone()
	{
		return new EKHNDPAEPIH(this);
	}

	[DebuggerNonUserCode]
	public EKHNDPAEPIH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKHNDPAEPIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJFOKKLDAHN != 0)
			{
				MJFOKKLDAHN = FAGMGGJEEDO.MJFOKKLDAHN;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public EKHNDPAEPIH(EKHNDPAEPIH FAGMGGJEEDO)
		: this()
	{
		PBLIDFHEBFM = FAGMGGJEEDO.PBLIDFHEBFM;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJFOKKLDAHN != 0)
		{
			num ^= MJFOKKLDAHN.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	public override long GetID()
	{
		return MJFOKKLDAHN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MJFOKKLDAHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJFOKKLDAHN);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				MJFOKKLDAHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EKHNDPAEPIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJFOKKLDAHN != FAGMGGJEEDO.MJFOKKLDAHN)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MJFOKKLDAHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJFOKKLDAHN);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKHNDPAEPIH);
	}
}
