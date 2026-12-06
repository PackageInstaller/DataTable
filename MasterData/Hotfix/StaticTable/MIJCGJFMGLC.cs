using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MIJCGJFMGLC : global::LINLNMOMNGG<MJDEAHKDDDF>, IMessage<MIJCGJFMGLC>, IMessage, IEquatable<MIJCGJFMGLC>, IDeepCloneable<MIJCGJFMGLC>
{
	private static readonly MessageParser<MIJCGJFMGLC> MMNJJHHIGGP = new MessageParser<MIJCGJFMGLC>(() => new MIJCGJFMGLC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MJDEAHKDDDF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MJDEAHKDDDF.IDHIIDONIOL);

	private readonly RepeatedField<MJDEAHKDDDF> LOMMLHFDEBO = new RepeatedField<MJDEAHKDDDF>();

	[DebuggerNonUserCode]
	public static MessageParser<MIJCGJFMGLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessChapterDifficultyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MJDEAHKDDDF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(MIJCGJFMGLC FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MIJCGJFMGLC(MIJCGJFMGLC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MIJCGJFMGLC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MIJCGJFMGLC Clone()
	{
		return new MIJCGJFMGLC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIJCGJFMGLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<MJDEAHKDDDF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIJCGJFMGLC);
	}
}
