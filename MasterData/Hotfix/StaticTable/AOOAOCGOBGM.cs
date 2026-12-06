using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOOAOCGOBGM : global::LINLNMOMNGG<FJCGPAFIHFP>, IMessage<AOOAOCGOBGM>, IMessage, IEquatable<AOOAOCGOBGM>, IDeepCloneable<AOOAOCGOBGM>
{
	private static readonly MessageParser<AOOAOCGOBGM> MMNJJHHIGGP = new MessageParser<AOOAOCGOBGM>(() => new AOOAOCGOBGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FJCGPAFIHFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FJCGPAFIHFP.IDHIIDONIOL);

	private readonly RepeatedField<FJCGPAFIHFP> LOMMLHFDEBO = new RepeatedField<FJCGPAFIHFP>();

	[DebuggerNonUserCode]
	public static MessageParser<AOOAOCGOBGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteRotateMissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FJCGPAFIHFP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AOOAOCGOBGM Clone()
	{
		return new AOOAOCGOBGM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AOOAOCGOBGM FAGMGGJEEDO)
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
	public AOOAOCGOBGM(AOOAOCGOBGM FAGMGGJEEDO)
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
	public AOOAOCGOBGM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOOAOCGOBGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<FJCGPAFIHFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOOAOCGOBGM);
	}
}
