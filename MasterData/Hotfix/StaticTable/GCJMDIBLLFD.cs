using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCJMDIBLLFD : global::LINLNMOMNGG<NLMPBNPEMJL>, IMessage<GCJMDIBLLFD>, IMessage, IEquatable<GCJMDIBLLFD>, IDeepCloneable<GCJMDIBLLFD>
{
	private static readonly MessageParser<GCJMDIBLLFD> MMNJJHHIGGP = new MessageParser<GCJMDIBLLFD>(() => new GCJMDIBLLFD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NLMPBNPEMJL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NLMPBNPEMJL.IDHIIDONIOL);

	private readonly RepeatedField<NLMPBNPEMJL> LOMMLHFDEBO = new RepeatedField<NLMPBNPEMJL>();

	[DebuggerNonUserCode]
	public static MessageParser<GCJMDIBLLFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSubHintReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NLMPBNPEMJL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GCJMDIBLLFD()
	{
	}

	[DebuggerNonUserCode]
	public GCJMDIBLLFD(GCJMDIBLLFD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GCJMDIBLLFD FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCJMDIBLLFD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCJMDIBLLFD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GCJMDIBLLFD Clone()
	{
		return new GCJMDIBLLFD(this);
	}

	public override RepeatedField<NLMPBNPEMJL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
