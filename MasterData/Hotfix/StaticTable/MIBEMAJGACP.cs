using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MIBEMAJGACP : global::LINLNMOMNGG<KAEJGGLMMFD>, IMessage<MIBEMAJGACP>, IMessage, IEquatable<MIBEMAJGACP>, IDeepCloneable<MIBEMAJGACP>
{
	private static readonly MessageParser<MIBEMAJGACP> MMNJJHHIGGP = new MessageParser<MIBEMAJGACP>(() => new MIBEMAJGACP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KAEJGGLMMFD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KAEJGGLMMFD.IDHIIDONIOL);

	private readonly RepeatedField<KAEJGGLMMFD> LOMMLHFDEBO = new RepeatedField<KAEJGGLMMFD>();

	[DebuggerNonUserCode]
	public static MessageParser<MIBEMAJGACP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonMissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KAEJGGLMMFD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MIBEMAJGACP Clone()
	{
		return new MIBEMAJGACP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MIBEMAJGACP FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MIBEMAJGACP(MIBEMAJGACP FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIBEMAJGACP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KAEJGGLMMFD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MIBEMAJGACP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIBEMAJGACP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
