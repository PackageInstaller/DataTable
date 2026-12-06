using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMOOCCFBLDA : global::LINLNMOMNGG<KOJGIONEDJJ>, IMessage<OMOOCCFBLDA>, IMessage, IEquatable<OMOOCCFBLDA>, IDeepCloneable<OMOOCCFBLDA>
{
	private static readonly MessageParser<OMOOCCFBLDA> MMNJJHHIGGP = new MessageParser<OMOOCCFBLDA>(() => new OMOOCCFBLDA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOJGIONEDJJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOJGIONEDJJ.IDHIIDONIOL);

	private readonly RepeatedField<KOJGIONEDJJ> LOMMLHFDEBO = new RepeatedField<KOJGIONEDJJ>();

	[DebuggerNonUserCode]
	public static MessageParser<OMOOCCFBLDA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModAspectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOJGIONEDJJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OMOOCCFBLDA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMOOCCFBLDA FAGMGGJEEDO)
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
	public OMOOCCFBLDA Clone()
	{
		return new OMOOCCFBLDA(this);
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
	public OMOOCCFBLDA(OMOOCCFBLDA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMOOCCFBLDA);
	}

	[DebuggerNonUserCode]
	public bool Equals(OMOOCCFBLDA FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KOJGIONEDJJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
