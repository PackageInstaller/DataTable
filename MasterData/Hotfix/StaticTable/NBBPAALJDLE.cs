using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBBPAALJDLE : global::LINLNMOMNGG<OPEHAHIEAIG>, IMessage<NBBPAALJDLE>, IMessage, IEquatable<NBBPAALJDLE>, IDeepCloneable<NBBPAALJDLE>
{
	private static readonly MessageParser<NBBPAALJDLE> MMNJJHHIGGP = new MessageParser<NBBPAALJDLE>(() => new NBBPAALJDLE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OPEHAHIEAIG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OPEHAHIEAIG.IDHIIDONIOL);

	private readonly RepeatedField<OPEHAHIEAIG> LOMMLHFDEBO = new RepeatedField<OPEHAHIEAIG>();

	[DebuggerNonUserCode]
	public static MessageParser<NBBPAALJDLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneClientConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OPEHAHIEAIG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NBBPAALJDLE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(NBBPAALJDLE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBBPAALJDLE);
	}

	[DebuggerNonUserCode]
	public NBBPAALJDLE Clone()
	{
		return new NBBPAALJDLE(this);
	}

	[DebuggerNonUserCode]
	public NBBPAALJDLE(NBBPAALJDLE FAGMGGJEEDO)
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
	public void MergeFrom(NBBPAALJDLE FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OPEHAHIEAIG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
