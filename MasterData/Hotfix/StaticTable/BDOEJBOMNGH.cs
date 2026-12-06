using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDOEJBOMNGH : global::LINLNMOMNGG<GLHKPIAMBGC>, IMessage<BDOEJBOMNGH>, IMessage, IEquatable<BDOEJBOMNGH>, IDeepCloneable<BDOEJBOMNGH>
{
	private static readonly MessageParser<BDOEJBOMNGH> MMNJJHHIGGP = new MessageParser<BDOEJBOMNGH>(() => new BDOEJBOMNGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GLHKPIAMBGC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GLHKPIAMBGC.IDHIIDONIOL);

	private readonly RepeatedField<GLHKPIAMBGC> LOMMLHFDEBO = new RepeatedField<GLHKPIAMBGC>();

	[DebuggerNonUserCode]
	public static MessageParser<BDOEJBOMNGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2GunPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GLHKPIAMBGC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BDOEJBOMNGH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BDOEJBOMNGH(BDOEJBOMNGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BDOEJBOMNGH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BDOEJBOMNGH Clone()
	{
		return new BDOEJBOMNGH(this);
	}

	public override RepeatedField<GLHKPIAMBGC> GHMPEKMPECH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDOEJBOMNGH);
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

	[DebuggerNonUserCode]
	public void MergeFrom(BDOEJBOMNGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
