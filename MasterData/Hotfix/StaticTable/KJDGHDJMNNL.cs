using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJDGHDJMNNL : global::LINLNMOMNGG<KFFHFBDADEM>, IMessage<KJDGHDJMNNL>, IMessage, IEquatable<KJDGHDJMNNL>, IDeepCloneable<KJDGHDJMNNL>
{
	private static readonly MessageParser<KJDGHDJMNNL> MMNJJHHIGGP = new MessageParser<KJDGHDJMNNL>(() => new KJDGHDJMNNL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KFFHFBDADEM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KFFHFBDADEM.IDHIIDONIOL);

	private readonly RepeatedField<KFFHFBDADEM> LOMMLHFDEBO = new RepeatedField<KFFHFBDADEM>();

	[DebuggerNonUserCode]
	public static MessageParser<KJDGHDJMNNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessPlayerBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KFFHFBDADEM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KJDGHDJMNNL(KJDGHDJMNNL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(KJDGHDJMNNL FAGMGGJEEDO)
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
	public void MergeFrom(KJDGHDJMNNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KJDGHDJMNNL Clone()
	{
		return new KJDGHDJMNNL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<KFFHFBDADEM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJDGHDJMNNL);
	}

	[DebuggerNonUserCode]
	public KJDGHDJMNNL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
