using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFCAAEMFAHB : global::LINLNMOMNGG<IPCFDFNBLDJ>, IMessage<DFCAAEMFAHB>, IMessage, IEquatable<DFCAAEMFAHB>, IDeepCloneable<DFCAAEMFAHB>
{
	private static readonly MessageParser<DFCAAEMFAHB> MMNJJHHIGGP = new MessageParser<DFCAAEMFAHB>(() => new DFCAAEMFAHB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPCFDFNBLDJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPCFDFNBLDJ.IDHIIDONIOL);

	private readonly RepeatedField<IPCFDFNBLDJ> LOMMLHFDEBO = new RepeatedField<IPCFDFNBLDJ>();

	[DebuggerNonUserCode]
	public static MessageParser<DFCAAEMFAHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameParamReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPCFDFNBLDJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DFCAAEMFAHB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DFCAAEMFAHB Clone()
	{
		return new DFCAAEMFAHB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFCAAEMFAHB FAGMGGJEEDO)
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

	public override RepeatedField<IPCFDFNBLDJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DFCAAEMFAHB(DFCAAEMFAHB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFCAAEMFAHB);
	}

	[DebuggerNonUserCode]
	public bool Equals(DFCAAEMFAHB FAGMGGJEEDO)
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
}
