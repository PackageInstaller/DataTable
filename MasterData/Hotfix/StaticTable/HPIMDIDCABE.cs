using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HPIMDIDCABE : FNJFJGIKAEC, IMessage<HPIMDIDCABE>, IMessage, IEquatable<HPIMDIDCABE>, IDeepCloneable<HPIMDIDCABE>
{
	private static readonly MessageParser<HPIMDIDCABE> MMNJJHHIGGP = new MessageParser<HPIMDIDCABE>(() => new HPIMDIDCABE());

	public const int BMNMJGCPLLD = 1;

	private uint JICHCEHPBBN;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HPIMDIDCABE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPoolChestReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BDHJCNLOHKE
	{
		get
		{
			return JICHCEHPBBN;
		}
		set
		{
			JICHCEHPBBN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BDHJCNLOHKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BDHJCNLOHKE);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public HPIMDIDCABE(HPIMDIDCABE FAGMGGJEEDO)
		: this()
	{
		JICHCEHPBBN = FAGMGGJEEDO.JICHCEHPBBN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				BDHJCNLOHKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BDHJCNLOHKE != 0)
		{
			num ^= BDHJCNLOHKE.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPIMDIDCABE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDHJCNLOHKE != 0)
			{
				BDHJCNLOHKE = FAGMGGJEEDO.BDHJCNLOHKE;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HPIMDIDCABE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPIMDIDCABE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDHJCNLOHKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDHJCNLOHKE);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public HPIMDIDCABE Clone()
	{
		return new HPIMDIDCABE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HPIMDIDCABE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDHJCNLOHKE != FAGMGGJEEDO.BDHJCNLOHKE)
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
		return BDHJCNLOHKE;
	}
}
