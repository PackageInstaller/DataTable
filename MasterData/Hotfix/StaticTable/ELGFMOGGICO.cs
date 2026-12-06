using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ELGFMOGGICO : FNJFJGIKAEC, IMessage<ELGFMOGGICO>, IMessage, IEquatable<ELGFMOGGICO>, IDeepCloneable<ELGFMOGGICO>
{
	private static readonly MessageParser<ELGFMOGGICO> MMNJJHHIGGP = new MessageParser<ELGFMOGGICO>(() => new ELGFMOGGICO());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int PGDICCPJIMO = 2;

	private static readonly FieldCodec<uint> JPDNHLHPGJK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LEEGEFDPOFE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ELGFMOGGICO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyActionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KPHCPDGPJBC => LEEGEFDPOFE;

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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LEEGEFDPOFE.AddEntriesFrom(NJLELAOLJLP, JPDNHLHPGJK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		return num + LEEGEFDPOFE.CalculateSize(JPDNHLHPGJK);
	}

	[DebuggerNonUserCode]
	public ELGFMOGGICO Clone()
	{
		return new ELGFMOGGICO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		return num ^ LEEGEFDPOFE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(ELGFMOGGICO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!LEEGEFDPOFE.Equals(FAGMGGJEEDO.LEEGEFDPOFE))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ELGFMOGGICO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			LEEGEFDPOFE.Add(FAGMGGJEEDO.LEEGEFDPOFE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELGFMOGGICO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ELGFMOGGICO()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		LEEGEFDPOFE.WriteTo(PIDKCNDGKEF, JPDNHLHPGJK);
	}

	[DebuggerNonUserCode]
	public ELGFMOGGICO(ELGFMOGGICO FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE.Clone();
	}
}
