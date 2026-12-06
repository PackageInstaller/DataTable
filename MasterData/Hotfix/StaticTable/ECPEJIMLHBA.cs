using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECPEJIMLHBA : global::LINLNMOMNGG<JDKDNHKCDMF>, IMessage<ECPEJIMLHBA>, IMessage, IEquatable<ECPEJIMLHBA>, IDeepCloneable<ECPEJIMLHBA>
{
	private static readonly MessageParser<ECPEJIMLHBA> MMNJJHHIGGP = new MessageParser<ECPEJIMLHBA>(() => new ECPEJIMLHBA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JDKDNHKCDMF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JDKDNHKCDMF.IDHIIDONIOL);

	private readonly RepeatedField<JDKDNHKCDMF> LOMMLHFDEBO = new RepeatedField<JDKDNHKCDMF>();

	[DebuggerNonUserCode]
	public static MessageParser<ECPEJIMLHBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LevelPropertyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JDKDNHKCDMF> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JDKDNHKCDMF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ECPEJIMLHBA(ECPEJIMLHBA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ECPEJIMLHBA Clone()
	{
		return new ECPEJIMLHBA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECPEJIMLHBA FAGMGGJEEDO)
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
	public bool Equals(ECPEJIMLHBA FAGMGGJEEDO)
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
	public ECPEJIMLHBA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECPEJIMLHBA);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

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
}
