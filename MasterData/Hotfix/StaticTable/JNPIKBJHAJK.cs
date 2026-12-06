using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JNPIKBJHAJK : global::LINLNMOMNGG<NGAJBFHJENP>, IMessage<JNPIKBJHAJK>, IMessage, IEquatable<JNPIKBJHAJK>, IDeepCloneable<JNPIKBJHAJK>
{
	private static readonly MessageParser<JNPIKBJHAJK> MMNJJHHIGGP = new MessageParser<JNPIKBJHAJK>(() => new JNPIKBJHAJK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGAJBFHJENP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGAJBFHJENP.IDHIIDONIOL);

	private readonly RepeatedField<NGAJBFHJENP> LOMMLHFDEBO = new RepeatedField<NGAJBFHJENP>();

	[DebuggerNonUserCode]
	public static MessageParser<JNPIKBJHAJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialSystempageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGAJBFHJENP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNPIKBJHAJK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JNPIKBJHAJK FAGMGGJEEDO)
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
	public JNPIKBJHAJK Clone()
	{
		return new JNPIKBJHAJK(this);
	}

	[DebuggerNonUserCode]
	public JNPIKBJHAJK()
	{
	}

	public override RepeatedField<NGAJBFHJENP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNPIKBJHAJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JNPIKBJHAJK(JNPIKBJHAJK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
