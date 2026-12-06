using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECCMIEJCEBK : FNJFJGIKAEC, IMessage<ECCMIEJCEBK>, IMessage, IEquatable<ECCMIEJCEBK>, IDeepCloneable<ECCMIEJCEBK>
{
	private static readonly MessageParser<ECCMIEJCEBK> MMNJJHHIGGP = new MessageParser<ECCMIEJCEBK>(() => new ECCMIEJCEBK());

	public const int HDNHGKJFNOL = 1;

	private uint PHJPKGBDBKD;

	public const int ILGNCEKLDCI = 2;

	private static readonly FieldCodec<uint> GMPCCCINNAO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JNLKMFNAODC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ECCMIEJCEBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCommanderClothesReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FKCKMFIFDGD
	{
		get
		{
			return PHJPKGBDBKD;
		}
		set
		{
			PHJPKGBDBKD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LCGJGHODNLB => JNLKMFNAODC;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FKCKMFIFDGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FKCKMFIFDGD);
		}
		JNLKMFNAODC.WriteTo(PIDKCNDGKEF, GMPCCCINNAO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECCMIEJCEBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FKCKMFIFDGD != 0)
			{
				FKCKMFIFDGD = FAGMGGJEEDO.FKCKMFIFDGD;
			}
			JNLKMFNAODC.Add(FAGMGGJEEDO.JNLKMFNAODC);
		}
	}

	[DebuggerNonUserCode]
	public ECCMIEJCEBK()
	{
	}

	[DebuggerNonUserCode]
	public ECCMIEJCEBK Clone()
	{
		return new ECCMIEJCEBK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ECCMIEJCEBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FKCKMFIFDGD != FAGMGGJEEDO.FKCKMFIFDGD)
		{
			return false;
		}
		if (!JNLKMFNAODC.Equals(FAGMGGJEEDO.JNLKMFNAODC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECCMIEJCEBK);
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
				FKCKMFIFDGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JNLKMFNAODC.AddEntriesFrom(NJLELAOLJLP, GMPCCCINNAO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ECCMIEJCEBK(ECCMIEJCEBK FAGMGGJEEDO)
		: this()
	{
		PHJPKGBDBKD = FAGMGGJEEDO.PHJPKGBDBKD;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC.Clone();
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
		if (FKCKMFIFDGD != 0)
		{
			num ^= FKCKMFIFDGD.GetHashCode();
		}
		return num ^ JNLKMFNAODC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FKCKMFIFDGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCKMFIFDGD);
		}
		return num + JNLKMFNAODC.CalculateSize(GMPCCCINNAO);
	}

	public override long GetID()
	{
		return FKCKMFIFDGD;
	}
}
