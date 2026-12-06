using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBGOIJJHMMC : global::LINLNMOMNGG<AHIKBGLDEGB>, IMessage<BBGOIJJHMMC>, IMessage, IEquatable<BBGOIJJHMMC>, IDeepCloneable<BBGOIJJHMMC>
{
	private static readonly MessageParser<BBGOIJJHMMC> MMNJJHHIGGP = new MessageParser<BBGOIJJHMMC>(() => new BBGOIJJHMMC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AHIKBGLDEGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AHIKBGLDEGB.IDHIIDONIOL);

	private readonly RepeatedField<AHIKBGLDEGB> LOMMLHFDEBO = new RepeatedField<AHIKBGLDEGB>();

	[DebuggerNonUserCode]
	public static MessageParser<BBGOIJJHMMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AHIKBGLDEGB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BBGOIJJHMMC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBGOIJJHMMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BBGOIJJHMMC Clone()
	{
		return new BBGOIJJHMMC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BBGOIJJHMMC FAGMGGJEEDO)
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
	public BBGOIJJHMMC(BBGOIJJHMMC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<AHIKBGLDEGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBGOIJJHMMC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
