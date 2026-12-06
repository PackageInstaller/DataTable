using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJLHDAJMJEK : global::LINLNMOMNGG<CDGDCOFEIDO>, IMessage<CJLHDAJMJEK>, IMessage, IEquatable<CJLHDAJMJEK>, IDeepCloneable<CJLHDAJMJEK>
{
	private static readonly MessageParser<CJLHDAJMJEK> MMNJJHHIGGP = new MessageParser<CJLHDAJMJEK>(() => new CJLHDAJMJEK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDGDCOFEIDO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDGDCOFEIDO.IDHIIDONIOL);

	private readonly RepeatedField<CDGDCOFEIDO> LOMMLHFDEBO = new RepeatedField<CDGDCOFEIDO>();

	[DebuggerNonUserCode]
	public static MessageParser<CJLHDAJMJEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessPlayerBuffReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDGDCOFEIDO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public CJLHDAJMJEK()
	{
	}

	[DebuggerNonUserCode]
	public CJLHDAJMJEK(CJLHDAJMJEK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CJLHDAJMJEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJLHDAJMJEK);
	}

	[DebuggerNonUserCode]
	public bool Equals(CJLHDAJMJEK FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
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
	public CJLHDAJMJEK Clone()
	{
		return new CJLHDAJMJEK(this);
	}

	public override RepeatedField<CDGDCOFEIDO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
