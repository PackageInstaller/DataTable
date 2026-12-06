using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLIJAGFIGAB : global::LINLNMOMNGG<IKHFMEHPHBD>, IMessage<PLIJAGFIGAB>, IMessage, IEquatable<PLIJAGFIGAB>, IDeepCloneable<PLIJAGFIGAB>
{
	private static readonly MessageParser<PLIJAGFIGAB> MMNJJHHIGGP = new MessageParser<PLIJAGFIGAB>(() => new PLIJAGFIGAB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IKHFMEHPHBD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IKHFMEHPHBD.IDHIIDONIOL);

	private readonly RepeatedField<IKHFMEHPHBD> LOMMLHFDEBO = new RepeatedField<IKHFMEHPHBD>();

	[DebuggerNonUserCode]
	public static MessageParser<PLIJAGFIGAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameTreadmillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IKHFMEHPHBD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PLIJAGFIGAB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PLIJAGFIGAB Clone()
	{
		return new PLIJAGFIGAB(this);
	}

	public override RepeatedField<IKHFMEHPHBD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLIJAGFIGAB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLIJAGFIGAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PLIJAGFIGAB(PLIJAGFIGAB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PLIJAGFIGAB FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
