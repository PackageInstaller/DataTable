using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BGJBKIONLDC : global::LINLNMOMNGG<FBDDIKKDPOG>, IMessage<BGJBKIONLDC>, IMessage, IEquatable<BGJBKIONLDC>, IDeepCloneable<BGJBKIONLDC>
{
	private static readonly MessageParser<BGJBKIONLDC> MMNJJHHIGGP = new MessageParser<BGJBKIONLDC>(() => new BGJBKIONLDC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FBDDIKKDPOG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FBDDIKKDPOG.IDHIIDONIOL);

	private readonly RepeatedField<FBDDIKKDPOG> LOMMLHFDEBO = new RepeatedField<FBDDIKKDPOG>();

	[DebuggerNonUserCode]
	public static MessageParser<BGJBKIONLDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FBDDIKKDPOG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BGJBKIONLDC Clone()
	{
		return new BGJBKIONLDC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGJBKIONLDC);
	}

	public override RepeatedField<FBDDIKKDPOG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BGJBKIONLDC(BGJBKIONLDC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(BGJBKIONLDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BGJBKIONLDC FAGMGGJEEDO)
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
	public BGJBKIONLDC()
	{
	}
}
