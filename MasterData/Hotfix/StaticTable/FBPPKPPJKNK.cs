using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBPPKPPJKNK : global::LINLNMOMNGG<CGEKOJDHNDB>, IMessage<FBPPKPPJKNK>, IMessage, IEquatable<FBPPKPPJKNK>, IDeepCloneable<FBPPKPPJKNK>
{
	private static readonly MessageParser<FBPPKPPJKNK> MMNJJHHIGGP = new MessageParser<FBPPKPPJKNK>(() => new FBPPKPPJKNK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CGEKOJDHNDB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CGEKOJDHNDB.IDHIIDONIOL);

	private readonly RepeatedField<CGEKOJDHNDB> LOMMLHFDEBO = new RepeatedField<CGEKOJDHNDB>();

	[DebuggerNonUserCode]
	public static MessageParser<FBPPKPPJKNK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportLevelResultReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CGEKOJDHNDB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FBPPKPPJKNK()
	{
	}

	[DebuggerNonUserCode]
	public FBPPKPPJKNK(FBPPKPPJKNK FAGMGGJEEDO)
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
	public void MergeFrom(FBPPKPPJKNK FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FBPPKPPJKNK FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FBPPKPPJKNK);
	}

	[DebuggerNonUserCode]
	public FBPPKPPJKNK Clone()
	{
		return new FBPPKPPJKNK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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

	public override RepeatedField<CGEKOJDHNDB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
