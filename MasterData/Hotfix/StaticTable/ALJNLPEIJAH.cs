using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALJNLPEIJAH : global::LINLNMOMNGG<OEEBCOFCAHM>, IMessage<ALJNLPEIJAH>, IMessage, IEquatable<ALJNLPEIJAH>, IDeepCloneable<ALJNLPEIJAH>
{
	private static readonly MessageParser<ALJNLPEIJAH> MMNJJHHIGGP = new MessageParser<ALJNLPEIJAH>(() => new ALJNLPEIJAH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OEEBCOFCAHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OEEBCOFCAHM.IDHIIDONIOL);

	private readonly RepeatedField<OEEBCOFCAHM> LOMMLHFDEBO = new RepeatedField<OEEBCOFCAHM>();

	[DebuggerNonUserCode]
	public static MessageParser<ALJNLPEIJAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsBlackstoreTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OEEBCOFCAHM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ALJNLPEIJAH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<OEEBCOFCAHM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALJNLPEIJAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ALJNLPEIJAH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALJNLPEIJAH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ALJNLPEIJAH Clone()
	{
		return new ALJNLPEIJAH(this);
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
	public ALJNLPEIJAH(ALJNLPEIJAH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
