using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIIHLGCPMPA : global::LINLNMOMNGG<DACLJHKBJAB>, IMessage<BIIHLGCPMPA>, IMessage, IEquatable<BIIHLGCPMPA>, IDeepCloneable<BIIHLGCPMPA>
{
	private static readonly MessageParser<BIIHLGCPMPA> MMNJJHHIGGP = new MessageParser<BIIHLGCPMPA>(() => new BIIHLGCPMPA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DACLJHKBJAB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DACLJHKBJAB.IDHIIDONIOL);

	private readonly RepeatedField<DACLJHKBJAB> LOMMLHFDEBO = new RepeatedField<DACLJHKBJAB>();

	[DebuggerNonUserCode]
	public static MessageParser<BIIHLGCPMPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarStoryByDateReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DACLJHKBJAB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIIHLGCPMPA);
	}

	[DebuggerNonUserCode]
	public BIIHLGCPMPA()
	{
	}

	public override RepeatedField<DACLJHKBJAB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BIIHLGCPMPA Clone()
	{
		return new BIIHLGCPMPA(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BIIHLGCPMPA(BIIHLGCPMPA FAGMGGJEEDO)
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
	public bool Equals(BIIHLGCPMPA FAGMGGJEEDO)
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
	public void MergeFrom(BIIHLGCPMPA FAGMGGJEEDO)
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
}
