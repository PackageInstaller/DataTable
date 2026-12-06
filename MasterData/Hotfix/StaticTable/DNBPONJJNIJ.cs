using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNBPONJJNIJ : global::LINLNMOMNGG<EGDCCLNEGDL>, IMessage<DNBPONJJNIJ>, IMessage, IEquatable<DNBPONJJNIJ>, IDeepCloneable<DNBPONJJNIJ>
{
	private static readonly MessageParser<DNBPONJJNIJ> MMNJJHHIGGP = new MessageParser<DNBPONJJNIJ>(() => new DNBPONJJNIJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EGDCCLNEGDL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EGDCCLNEGDL.IDHIIDONIOL);

	private readonly RepeatedField<EGDCCLNEGDL> LOMMLHFDEBO = new RepeatedField<EGDCCLNEGDL>();

	[DebuggerNonUserCode]
	public static MessageParser<DNBPONJJNIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionNumRankReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EGDCCLNEGDL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(DNBPONJJNIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNBPONJJNIJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNBPONJJNIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public DNBPONJJNIJ()
	{
	}

	[DebuggerNonUserCode]
	public DNBPONJJNIJ Clone()
	{
		return new DNBPONJJNIJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<EGDCCLNEGDL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DNBPONJJNIJ(DNBPONJJNIJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
