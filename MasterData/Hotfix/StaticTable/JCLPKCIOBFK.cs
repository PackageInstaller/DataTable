using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCLPKCIOBFK : global::LINLNMOMNGG<JOMBMPDFMEN>, IMessage<JCLPKCIOBFK>, IMessage, IEquatable<JCLPKCIOBFK>, IDeepCloneable<JCLPKCIOBFK>
{
	private static readonly MessageParser<JCLPKCIOBFK> MMNJJHHIGGP = new MessageParser<JCLPKCIOBFK>(() => new JCLPKCIOBFK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JOMBMPDFMEN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JOMBMPDFMEN.IDHIIDONIOL);

	private readonly RepeatedField<JOMBMPDFMEN> LOMMLHFDEBO = new RepeatedField<JOMBMPDFMEN>();

	[DebuggerNonUserCode]
	public static MessageParser<JCLPKCIOBFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JOMBMPDFMEN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<JOMBMPDFMEN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCLPKCIOBFK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JCLPKCIOBFK Clone()
	{
		return new JCLPKCIOBFK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCLPKCIOBFK FAGMGGJEEDO)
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
	public bool Equals(JCLPKCIOBFK FAGMGGJEEDO)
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
	public JCLPKCIOBFK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public JCLPKCIOBFK(JCLPKCIOBFK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
