using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENMENCJBHNI : global::LINLNMOMNGG<HCDIBCIJPBK>, IMessage<ENMENCJBHNI>, IMessage, IEquatable<ENMENCJBHNI>, IDeepCloneable<ENMENCJBHNI>
{
	private static readonly MessageParser<ENMENCJBHNI> MMNJJHHIGGP = new MessageParser<ENMENCJBHNI>(() => new ENMENCJBHNI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HCDIBCIJPBK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HCDIBCIJPBK.IDHIIDONIOL);

	private readonly RepeatedField<HCDIBCIJPBK> LOMMLHFDEBO = new RepeatedField<HCDIBCIJPBK>();

	[DebuggerNonUserCode]
	public static MessageParser<ENMENCJBHNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IwannaMissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HCDIBCIJPBK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ENMENCJBHNI Clone()
	{
		return new ENMENCJBHNI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<HCDIBCIJPBK> GHMPEKMPECH()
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
	public ENMENCJBHNI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ENMENCJBHNI FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENMENCJBHNI);
	}

	[DebuggerNonUserCode]
	public ENMENCJBHNI(ENMENCJBHNI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENMENCJBHNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
