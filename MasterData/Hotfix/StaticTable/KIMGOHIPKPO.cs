using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIMGOHIPKPO : global::LINLNMOMNGG<PPEELGIAONO>, IMessage<KIMGOHIPKPO>, IMessage, IEquatable<KIMGOHIPKPO>, IDeepCloneable<KIMGOHIPKPO>
{
	private static readonly MessageParser<KIMGOHIPKPO> MMNJJHHIGGP = new MessageParser<KIMGOHIPKPO>(() => new KIMGOHIPKPO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPEELGIAONO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPEELGIAONO.IDHIIDONIOL);

	private readonly RepeatedField<PPEELGIAONO> LOMMLHFDEBO = new RepeatedField<PPEELGIAONO>();

	[DebuggerNonUserCode]
	public static MessageParser<KIMGOHIPKPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookPropertyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPEELGIAONO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PPEELGIAONO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KIMGOHIPKPO(KIMGOHIPKPO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIMGOHIPKPO);
	}

	[DebuggerNonUserCode]
	public KIMGOHIPKPO Clone()
	{
		return new KIMGOHIPKPO(this);
	}

	[DebuggerNonUserCode]
	public KIMGOHIPKPO()
	{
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIMGOHIPKPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KIMGOHIPKPO FAGMGGJEEDO)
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
