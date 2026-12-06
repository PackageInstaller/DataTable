using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GINIBPPENDJ : global::LINLNMOMNGG<CAEDAECMNBG>, IMessage<GINIBPPENDJ>, IMessage, IEquatable<GINIBPPENDJ>, IDeepCloneable<GINIBPPENDJ>
{
	private static readonly MessageParser<GINIBPPENDJ> MMNJJHHIGGP = new MessageParser<GINIBPPENDJ>(() => new GINIBPPENDJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CAEDAECMNBG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CAEDAECMNBG.IDHIIDONIOL);

	private readonly RepeatedField<CAEDAECMNBG> LOMMLHFDEBO = new RepeatedField<CAEDAECMNBG>();

	[DebuggerNonUserCode]
	public static MessageParser<GINIBPPENDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NPCTemplateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CAEDAECMNBG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GINIBPPENDJ Clone()
	{
		return new GINIBPPENDJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GINIBPPENDJ);
	}

	[DebuggerNonUserCode]
	public GINIBPPENDJ()
	{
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
	public void MergeFrom(GINIBPPENDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CAEDAECMNBG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GINIBPPENDJ(GINIBPPENDJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GINIBPPENDJ FAGMGGJEEDO)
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
}
