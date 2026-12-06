using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NOJAGFIBKDG : global::LINLNMOMNGG<NGLCEGFOEPB>, IMessage<NOJAGFIBKDG>, IMessage, IEquatable<NOJAGFIBKDG>, IDeepCloneable<NOJAGFIBKDG>
{
	private static readonly MessageParser<NOJAGFIBKDG> MMNJJHHIGGP = new MessageParser<NOJAGFIBKDG>(() => new NOJAGFIBKDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGLCEGFOEPB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGLCEGFOEPB.IDHIIDONIOL);

	private readonly RepeatedField<NGLCEGFOEPB> LOMMLHFDEBO = new RepeatedField<NGLCEGFOEPB>();

	[DebuggerNonUserCode]
	public static MessageParser<NOJAGFIBKDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InteractionItemCreationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGLCEGFOEPB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(NOJAGFIBKDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
		return Equals(FAGMGGJEEDO as NOJAGFIBKDG);
	}

	[DebuggerNonUserCode]
	public NOJAGFIBKDG(NOJAGFIBKDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NOJAGFIBKDG()
	{
	}

	public override RepeatedField<NGLCEGFOEPB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NOJAGFIBKDG FAGMGGJEEDO)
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
	public NOJAGFIBKDG Clone()
	{
		return new NOJAGFIBKDG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
}
