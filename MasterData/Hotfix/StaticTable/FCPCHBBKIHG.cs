using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCPCHBBKIHG : global::LINLNMOMNGG<LGAAHBIJCGM>, IMessage<FCPCHBBKIHG>, IMessage, IEquatable<FCPCHBBKIHG>, IDeepCloneable<FCPCHBBKIHG>
{
	private static readonly MessageParser<FCPCHBBKIHG> MMNJJHHIGGP = new MessageParser<FCPCHBBKIHG>(() => new FCPCHBBKIHG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LGAAHBIJCGM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LGAAHBIJCGM.IDHIIDONIOL);

	private readonly RepeatedField<LGAAHBIJCGM> LOMMLHFDEBO = new RepeatedField<LGAAHBIJCGM>();

	[DebuggerNonUserCode]
	public static MessageParser<FCPCHBBKIHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleDialogueReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LGAAHBIJCGM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCPCHBBKIHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FCPCHBBKIHG(FCPCHBBKIHG FAGMGGJEEDO)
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
	public FCPCHBBKIHG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FCPCHBBKIHG FAGMGGJEEDO)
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
	public FCPCHBBKIHG Clone()
	{
		return new FCPCHBBKIHG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<LGAAHBIJCGM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCPCHBBKIHG);
	}
}
