using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBLPGMOENHM : FNJFJGIKAEC, IMessage<JBLPGMOENHM>, IMessage, IEquatable<JBLPGMOENHM>, IDeepCloneable<JBLPGMOENHM>
{
	private static readonly MessageParser<JBLPGMOENHM> MMNJJHHIGGP = new MessageParser<JBLPGMOENHM>(() => new JBLPGMOENHM());

	public const int IJPJPAMDJNE = 1;

	private uint BCKPJAIENMK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JBLPGMOENHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponAttachmentTypeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JBLPGMOENHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AGOJPOMBPDK != 0)
			{
				AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return AGOJPOMBPDK;
	}

	[DebuggerNonUserCode]
	public bool Equals(JBLPGMOENHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (AGOJPOMBPDK != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AGOJPOMBPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGOJPOMBPDK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public JBLPGMOENHM(JBLPGMOENHM FAGMGGJEEDO)
		: this()
	{
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AGOJPOMBPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AGOJPOMBPDK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBLPGMOENHM);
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
				AGOJPOMBPDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JBLPGMOENHM()
	{
	}

	[DebuggerNonUserCode]
	public JBLPGMOENHM Clone()
	{
		return new JBLPGMOENHM(this);
	}
}
