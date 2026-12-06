using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONDGGGFMGPC : global::LINLNMOMNGG<LKIGGIKILNI>, IMessage<ONDGGGFMGPC>, IMessage, IEquatable<ONDGGGFMGPC>, IDeepCloneable<ONDGGGFMGPC>
{
	private static readonly MessageParser<ONDGGGFMGPC> MMNJJHHIGGP = new MessageParser<ONDGGGFMGPC>(() => new ONDGGGFMGPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKIGGIKILNI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKIGGIKILNI.IDHIIDONIOL);

	private readonly RepeatedField<LKIGGIKILNI> LOMMLHFDEBO = new RepeatedField<LKIGGIKILNI>();

	[DebuggerNonUserCode]
	public static MessageParser<ONDGGGFMGPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2CustomerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKIGGIKILNI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LKIGGIKILNI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONDGGGFMGPC);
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
	public ONDGGGFMGPC(ONDGGGFMGPC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ONDGGGFMGPC()
	{
	}

	[DebuggerNonUserCode]
	public ONDGGGFMGPC Clone()
	{
		return new ONDGGGFMGPC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ONDGGGFMGPC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONDGGGFMGPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
