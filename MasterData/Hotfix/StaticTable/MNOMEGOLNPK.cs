using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNOMEGOLNPK : FNJFJGIKAEC, IMessage<MNOMEGOLNPK>, IMessage, IEquatable<MNOMEGOLNPK>, IDeepCloneable<MNOMEGOLNPK>
{
	private static readonly MessageParser<MNOMEGOLNPK> MMNJJHHIGGP = new MessageParser<MNOMEGOLNPK>(() => new MNOMEGOLNPK());

	public const int CJHHJHPEPHH = 1;

	private uint FLFKPGGMLOK;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int OCDGCFDBBDO = 3;

	private static readonly FieldCodec<uint> LGIBNIALHFF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DFLCHOAJJLA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MNOMEGOLNPK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyVoiceReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EJOEJOKBFHH
	{
		get
		{
			return FLFKPGGMLOK;
		}
		set
		{
			FLFKPGGMLOK = value;
		}
	}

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
	public RepeatedField<uint> HDKLPHJHCKB => DFLCHOAJJLA;

	public uint FDKMFJFIDEI => EJOEJOKBFHH;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public RepeatedField<uint> MKLLPDEFBON => HDKLPHJHCKB;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNOMEGOLNPK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNOMEGOLNPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EJOEJOKBFHH != 0)
			{
				EJOEJOKBFHH = FAGMGGJEEDO.EJOEJOKBFHH;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			DFLCHOAJJLA.Add(FAGMGGJEEDO.DFLCHOAJJLA);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EJOEJOKBFHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EJOEJOKBFHH);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		DFLCHOAJJLA.WriteTo(PIDKCNDGKEF, LGIBNIALHFF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EJOEJOKBFHH != 0)
		{
			num ^= EJOEJOKBFHH.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		return num ^ DFLCHOAJJLA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MNOMEGOLNPK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MNOMEGOLNPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EJOEJOKBFHH != FAGMGGJEEDO.EJOEJOKBFHH)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!DFLCHOAJJLA.Equals(FAGMGGJEEDO.DFLCHOAJJLA))
		{
			return false;
		}
		return true;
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
				EJOEJOKBFHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				DFLCHOAJJLA.AddEntriesFrom(NJLELAOLJLP, LGIBNIALHFF);
				break;
			}
		}
	}

	public override long GetID()
	{
		return EJOEJOKBFHH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EJOEJOKBFHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJOEJOKBFHH);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		return num + DFLCHOAJJLA.CalculateSize(LGIBNIALHFF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MNOMEGOLNPK(MNOMEGOLNPK FAGMGGJEEDO)
		: this()
	{
		FLFKPGGMLOK = FAGMGGJEEDO.FLFKPGGMLOK;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		DFLCHOAJJLA = FAGMGGJEEDO.DFLCHOAJJLA.Clone();
	}

	[DebuggerNonUserCode]
	public MNOMEGOLNPK Clone()
	{
		return new MNOMEGOLNPK(this);
	}
}
