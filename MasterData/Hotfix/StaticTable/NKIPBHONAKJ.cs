using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NKIPBHONAKJ : global::LINLNMOMNGG<AGCFEGAAFHJ>, IMessage<NKIPBHONAKJ>, IMessage, IEquatable<NKIPBHONAKJ>, IDeepCloneable<NKIPBHONAKJ>
{
	private static readonly MessageParser<NKIPBHONAKJ> MMNJJHHIGGP = new MessageParser<NKIPBHONAKJ>(() => new NKIPBHONAKJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AGCFEGAAFHJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AGCFEGAAFHJ.IDHIIDONIOL);

	private readonly RepeatedField<AGCFEGAAFHJ> LOMMLHFDEBO = new RepeatedField<AGCFEGAAFHJ>();

	[DebuggerNonUserCode]
	public static MessageParser<NKIPBHONAKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AGCFEGAAFHJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(NKIPBHONAKJ FAGMGGJEEDO)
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
	public NKIPBHONAKJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKIPBHONAKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NKIPBHONAKJ Clone()
	{
		return new NKIPBHONAKJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NKIPBHONAKJ(NKIPBHONAKJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<AGCFEGAAFHJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKIPBHONAKJ);
	}
}
