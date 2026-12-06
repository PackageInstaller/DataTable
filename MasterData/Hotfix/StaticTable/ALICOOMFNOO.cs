using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALICOOMFNOO : FNJFJGIKAEC, IMessage<ALICOOMFNOO>, IMessage, IEquatable<ALICOOMFNOO>, IDeepCloneable<ALICOOMFNOO>
{
	private static readonly MessageParser<ALICOOMFNOO> MMNJJHHIGGP = new MessageParser<ALICOOMFNOO>(() => new ALICOOMFNOO());

	public const int HIBKJHLILPE = 1;

	private uint GMHKEPJKMIJ;

	public const int CCCCCKBGKHB = 2;

	private static readonly FieldCodec<uint> OGAEIFMPFIG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LAFHJIBGFCH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ALICOOMFNOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttachmentAttrbuteLibraryReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AHJPDMPGKDO
	{
		get
		{
			return GMHKEPJKMIJ;
		}
		set
		{
			GMHKEPJKMIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NEOJDAFLAJB => LAFHJIBGFCH;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AHJPDMPGKDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHJPDMPGKDO);
		}
		return num + LAFHJIBGFCH.CalculateSize(OGAEIFMPFIG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ALICOOMFNOO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ALICOOMFNOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AHJPDMPGKDO != FAGMGGJEEDO.AHJPDMPGKDO)
		{
			return false;
		}
		if (!LAFHJIBGFCH.Equals(FAGMGGJEEDO.LAFHJIBGFCH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALICOOMFNOO);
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
				AHJPDMPGKDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LAFHJIBGFCH.AddEntriesFrom(NJLELAOLJLP, OGAEIFMPFIG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALICOOMFNOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AHJPDMPGKDO != 0)
			{
				AHJPDMPGKDO = FAGMGGJEEDO.AHJPDMPGKDO;
			}
			LAFHJIBGFCH.Add(FAGMGGJEEDO.LAFHJIBGFCH);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AHJPDMPGKDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AHJPDMPGKDO);
		}
		LAFHJIBGFCH.WriteTo(PIDKCNDGKEF, OGAEIFMPFIG);
	}

	[DebuggerNonUserCode]
	public ALICOOMFNOO(ALICOOMFNOO FAGMGGJEEDO)
		: this()
	{
		GMHKEPJKMIJ = FAGMGGJEEDO.GMHKEPJKMIJ;
		LAFHJIBGFCH = FAGMGGJEEDO.LAFHJIBGFCH.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AHJPDMPGKDO != 0)
		{
			num ^= AHJPDMPGKDO.GetHashCode();
		}
		return num ^ LAFHJIBGFCH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ALICOOMFNOO Clone()
	{
		return new ALICOOMFNOO(this);
	}

	public override long GetID()
	{
		return AHJPDMPGKDO;
	}
}
