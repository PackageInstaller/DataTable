using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FFNMHCFDCFF : global::LINLNMOMNGG<CPABIHFABJM>, IMessage<FFNMHCFDCFF>, IMessage, IEquatable<FFNMHCFDCFF>, IDeepCloneable<FFNMHCFDCFF>
{
	private static readonly MessageParser<FFNMHCFDCFF> MMNJJHHIGGP = new MessageParser<FFNMHCFDCFF>(() => new FFNMHCFDCFF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CPABIHFABJM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CPABIHFABJM.IDHIIDONIOL);

	private readonly RepeatedField<CPABIHFABJM> LOMMLHFDEBO = new RepeatedField<CPABIHFABJM>();

	[DebuggerNonUserCode]
	public static MessageParser<FFNMHCFDCFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DropBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CPABIHFABJM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FFNMHCFDCFF()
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
	public bool Equals(FFNMHCFDCFF FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFNMHCFDCFF FAGMGGJEEDO)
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

	public override RepeatedField<CPABIHFABJM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFNMHCFDCFF);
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
	public FFNMHCFDCFF Clone()
	{
		return new FFNMHCFDCFF(this);
	}

	[DebuggerNonUserCode]
	public FFNMHCFDCFF(FFNMHCFDCFF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
