using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBDGONMGOJC : global::LINLNMOMNGG<GINEKLPODFE>, IMessage<NBDGONMGOJC>, IMessage, IEquatable<NBDGONMGOJC>, IDeepCloneable<NBDGONMGOJC>
{
	private static readonly MessageParser<NBDGONMGOJC> MMNJJHHIGGP = new MessageParser<NBDGONMGOJC>(() => new NBDGONMGOJC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GINEKLPODFE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GINEKLPODFE.IDHIIDONIOL);

	private readonly RepeatedField<GINEKLPODFE> LOMMLHFDEBO = new RepeatedField<GINEKLPODFE>();

	[DebuggerNonUserCode]
	public static MessageParser<NBDGONMGOJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPolarityPlanReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GINEKLPODFE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GINEKLPODFE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NBDGONMGOJC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBDGONMGOJC FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBDGONMGOJC);
	}

	[DebuggerNonUserCode]
	public NBDGONMGOJC Clone()
	{
		return new NBDGONMGOJC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NBDGONMGOJC FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NBDGONMGOJC(NBDGONMGOJC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
