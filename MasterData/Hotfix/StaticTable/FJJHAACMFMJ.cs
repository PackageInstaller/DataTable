using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJJHAACMFMJ : global::LINLNMOMNGG<LPKLIGNCCGO>, IMessage<FJJHAACMFMJ>, IMessage, IEquatable<FJJHAACMFMJ>, IDeepCloneable<FJJHAACMFMJ>
{
	private static readonly MessageParser<FJJHAACMFMJ> MMNJJHHIGGP = new MessageParser<FJJHAACMFMJ>(() => new FJJHAACMFMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LPKLIGNCCGO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LPKLIGNCCGO.IDHIIDONIOL);

	private readonly RepeatedField<LPKLIGNCCGO> LOMMLHFDEBO = new RepeatedField<LPKLIGNCCGO>();

	[DebuggerNonUserCode]
	public static MessageParser<FJJHAACMFMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeActionSeatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LPKLIGNCCGO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LPKLIGNCCGO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public void MergeFrom(FJJHAACMFMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJJHAACMFMJ(FJJHAACMFMJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FJJHAACMFMJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FJJHAACMFMJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FJJHAACMFMJ Clone()
	{
		return new FJJHAACMFMJ(this);
	}

	[DebuggerNonUserCode]
	public FJJHAACMFMJ()
	{
	}
}
