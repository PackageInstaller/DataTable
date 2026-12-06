using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KAELDPIMDGC : FNJFJGIKAEC, IMessage<KAELDPIMDGC>, IMessage, IEquatable<KAELDPIMDGC>, IDeepCloneable<KAELDPIMDGC>
{
	private static readonly MessageParser<KAELDPIMDGC> MMNJJHHIGGP = new MessageParser<KAELDPIMDGC>(() => new KAELDPIMDGC());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int PGDICCPJIMO = 2;

	private static readonly FieldCodec<uint> JPDNHLHPGJK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LEEGEFDPOFE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KAELDPIMDGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpecialReflection.Descriptor.MessageTypes.get_Item(2);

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
	public KAELDPIMDGC(KAELDPIMDGC FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KAELDPIMDGC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KAELDPIMDGC FAGMGGJEEDO)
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
	public bool Equals(KAELDPIMDGC FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAELDPIMDGC);
	}

	[DebuggerNonUserCode]
	public KAELDPIMDGC Clone()
	{
		return new KAELDPIMDGC(this);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		return num ^ LEEGEFDPOFE.GetHashCode();
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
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
}
