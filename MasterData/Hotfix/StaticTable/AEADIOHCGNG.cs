using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AEADIOHCGNG : global::LINLNMOMNGG<DHHMIOLJNMD>, IMessage<AEADIOHCGNG>, IMessage, IEquatable<AEADIOHCGNG>, IDeepCloneable<AEADIOHCGNG>
{
	private static readonly MessageParser<AEADIOHCGNG> MMNJJHHIGGP = new MessageParser<AEADIOHCGNG>(() => new AEADIOHCGNG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DHHMIOLJNMD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DHHMIOLJNMD.IDHIIDONIOL);

	private readonly RepeatedField<DHHMIOLJNMD> LOMMLHFDEBO = new RepeatedField<DHHMIOLJNMD>();

	[DebuggerNonUserCode]
	public static MessageParser<AEADIOHCGNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModRefineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DHHMIOLJNMD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AEADIOHCGNG Clone()
	{
		return new AEADIOHCGNG(this);
	}

	[DebuggerNonUserCode]
	public AEADIOHCGNG(AEADIOHCGNG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEADIOHCGNG);
	}

	[DebuggerNonUserCode]
	public bool Equals(AEADIOHCGNG FAGMGGJEEDO)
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
	public AEADIOHCGNG()
	{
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

	public override RepeatedField<DHHMIOLJNMD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEADIOHCGNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
