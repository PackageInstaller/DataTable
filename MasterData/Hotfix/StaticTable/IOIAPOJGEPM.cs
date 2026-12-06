using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IOIAPOJGEPM : global::LINLNMOMNGG<KDBMMHFJHPO>, IMessage<IOIAPOJGEPM>, IMessage, IEquatable<IOIAPOJGEPM>, IDeepCloneable<IOIAPOJGEPM>
{
	private static readonly MessageParser<IOIAPOJGEPM> MMNJJHHIGGP = new MessageParser<IOIAPOJGEPM>(() => new IOIAPOJGEPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDBMMHFJHPO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDBMMHFJHPO.IDHIIDONIOL);

	private readonly RepeatedField<KDBMMHFJHPO> LOMMLHFDEBO = new RepeatedField<KDBMMHFJHPO>();

	[DebuggerNonUserCode]
	public static MessageParser<IOIAPOJGEPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioModelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDBMMHFJHPO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IOIAPOJGEPM(IOIAPOJGEPM FAGMGGJEEDO)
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
	public bool Equals(IOIAPOJGEPM FAGMGGJEEDO)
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
	public IOIAPOJGEPM()
	{
	}

	public override RepeatedField<KDBMMHFJHPO> GHMPEKMPECH()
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
		return Equals(FAGMGGJEEDO as IOIAPOJGEPM);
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
	public IOIAPOJGEPM Clone()
	{
		return new IOIAPOJGEPM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IOIAPOJGEPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
