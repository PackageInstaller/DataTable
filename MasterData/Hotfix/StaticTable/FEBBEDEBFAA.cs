using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEBBEDEBFAA : global::LINLNMOMNGG<GBIGMCDLEOB>, IMessage<FEBBEDEBFAA>, IMessage, IEquatable<FEBBEDEBFAA>, IDeepCloneable<FEBBEDEBFAA>
{
	private static readonly MessageParser<FEBBEDEBFAA> MMNJJHHIGGP = new MessageParser<FEBBEDEBFAA>(() => new FEBBEDEBFAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GBIGMCDLEOB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GBIGMCDLEOB.IDHIIDONIOL);

	private readonly RepeatedField<GBIGMCDLEOB> LOMMLHFDEBO = new RepeatedField<GBIGMCDLEOB>();

	[DebuggerNonUserCode]
	public static MessageParser<FEBBEDEBFAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GBIGMCDLEOB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GBIGMCDLEOB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FEBBEDEBFAA()
	{
	}

	[DebuggerNonUserCode]
	public FEBBEDEBFAA(FEBBEDEBFAA FAGMGGJEEDO)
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
	public bool Equals(FEBBEDEBFAA FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEBBEDEBFAA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FEBBEDEBFAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FEBBEDEBFAA Clone()
	{
		return new FEBBEDEBFAA(this);
	}
}
