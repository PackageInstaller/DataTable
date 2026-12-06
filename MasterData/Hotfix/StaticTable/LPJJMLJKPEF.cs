using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LPJJMLJKPEF : global::LINLNMOMNGG<LGNKGDLFGDI>, IMessage<LPJJMLJKPEF>, IMessage, IEquatable<LPJJMLJKPEF>, IDeepCloneable<LPJJMLJKPEF>
{
	private static readonly MessageParser<LPJJMLJKPEF> MMNJJHHIGGP = new MessageParser<LPJJMLJKPEF>(() => new LPJJMLJKPEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LGNKGDLFGDI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LGNKGDLFGDI.IDHIIDONIOL);

	private readonly RepeatedField<LGNKGDLFGDI> LOMMLHFDEBO = new RepeatedField<LGNKGDLFGDI>();

	[DebuggerNonUserCode]
	public static MessageParser<LPJJMLJKPEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MapTurnRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LGNKGDLFGDI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(LPJJMLJKPEF FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as LPJJMLJKPEF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LPJJMLJKPEF()
	{
	}

	[DebuggerNonUserCode]
	public LPJJMLJKPEF Clone()
	{
		return new LPJJMLJKPEF(this);
	}

	[DebuggerNonUserCode]
	public LPJJMLJKPEF(LPJJMLJKPEF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LPJJMLJKPEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<LGNKGDLFGDI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
