using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGKDHCEIIOD : global::LINLNMOMNGG<HLHGCPBLKNI>, IMessage<KGKDHCEIIOD>, IMessage, IEquatable<KGKDHCEIIOD>, IDeepCloneable<KGKDHCEIIOD>
{
	private static readonly MessageParser<KGKDHCEIIOD> MMNJJHHIGGP = new MessageParser<KGKDHCEIIOD>(() => new KGKDHCEIIOD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLHGCPBLKNI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLHGCPBLKNI.IDHIIDONIOL);

	private readonly RepeatedField<HLHGCPBLKNI> LOMMLHFDEBO = new RepeatedField<HLHGCPBLKNI>();

	[DebuggerNonUserCode]
	public static MessageParser<KGKDHCEIIOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootUnlockReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLHGCPBLKNI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(KGKDHCEIIOD FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KGKDHCEIIOD Clone()
	{
		return new KGKDHCEIIOD(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGKDHCEIIOD);
	}

	[DebuggerNonUserCode]
	public KGKDHCEIIOD(KGKDHCEIIOD FAGMGGJEEDO)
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
	public void MergeFrom(KGKDHCEIIOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KGKDHCEIIOD()
	{
	}

	public override RepeatedField<HLHGCPBLKNI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
