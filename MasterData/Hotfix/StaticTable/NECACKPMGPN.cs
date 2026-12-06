using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NECACKPMGPN : global::LINLNMOMNGG<EGFBNKLLCJI>, IMessage<NECACKPMGPN>, IMessage, IEquatable<NECACKPMGPN>, IDeepCloneable<NECACKPMGPN>
{
	private static readonly MessageParser<NECACKPMGPN> MMNJJHHIGGP = new MessageParser<NECACKPMGPN>(() => new NECACKPMGPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EGFBNKLLCJI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EGFBNKLLCJI.IDHIIDONIOL);

	private readonly RepeatedField<EGFBNKLLCJI> LOMMLHFDEBO = new RepeatedField<EGFBNKLLCJI>();

	[DebuggerNonUserCode]
	public static MessageParser<NECACKPMGPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialPageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EGFBNKLLCJI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EGFBNKLLCJI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NECACKPMGPN(NECACKPMGPN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NECACKPMGPN);
	}

	[DebuggerNonUserCode]
	public bool Equals(NECACKPMGPN FAGMGGJEEDO)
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
	public void MergeFrom(NECACKPMGPN FAGMGGJEEDO)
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
	public NECACKPMGPN Clone()
	{
		return new NECACKPMGPN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NECACKPMGPN()
	{
	}
}
