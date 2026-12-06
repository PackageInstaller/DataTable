using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DIDLNGEGFCH : global::LINLNMOMNGG<KGMEOKPHIPD>, IMessage<DIDLNGEGFCH>, IMessage, IEquatable<DIDLNGEGFCH>, IDeepCloneable<DIDLNGEGFCH>
{
	private static readonly MessageParser<DIDLNGEGFCH> MMNJJHHIGGP = new MessageParser<DIDLNGEGFCH>(() => new DIDLNGEGFCH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KGMEOKPHIPD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KGMEOKPHIPD.IDHIIDONIOL);

	private readonly RepeatedField<KGMEOKPHIPD> LOMMLHFDEBO = new RepeatedField<KGMEOKPHIPD>();

	[DebuggerNonUserCode]
	public static MessageParser<DIDLNGEGFCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessBuffLayersReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KGMEOKPHIPD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DIDLNGEGFCH(DIDLNGEGFCH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DIDLNGEGFCH()
	{
	}

	[DebuggerNonUserCode]
	public DIDLNGEGFCH Clone()
	{
		return new DIDLNGEGFCH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DIDLNGEGFCH FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as DIDLNGEGFCH);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KGMEOKPHIPD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DIDLNGEGFCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
