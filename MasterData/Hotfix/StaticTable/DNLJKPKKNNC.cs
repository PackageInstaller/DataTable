using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNLJKPKKNNC : global::LINLNMOMNGG<OKIBPIENNCK>, IMessage<DNLJKPKKNNC>, IMessage, IEquatable<DNLJKPKKNNC>, IDeepCloneable<DNLJKPKKNNC>
{
	private static readonly MessageParser<DNLJKPKKNNC> MMNJJHHIGGP = new MessageParser<DNLJKPKKNNC>(() => new DNLJKPKKNNC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OKIBPIENNCK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OKIBPIENNCK.IDHIIDONIOL);

	private readonly RepeatedField<OKIBPIENNCK> LOMMLHFDEBO = new RepeatedField<OKIBPIENNCK>();

	[DebuggerNonUserCode]
	public static MessageParser<DNLJKPKKNNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageFeatureReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OKIBPIENNCK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(DNLJKPKKNNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<OKIBPIENNCK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNLJKPKKNNC);
	}

	[DebuggerNonUserCode]
	public DNLJKPKKNNC(DNLJKPKKNNC FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DNLJKPKKNNC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DNLJKPKKNNC FAGMGGJEEDO)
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
	public DNLJKPKKNNC Clone()
	{
		return new DNLJKPKKNNC(this);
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
}
