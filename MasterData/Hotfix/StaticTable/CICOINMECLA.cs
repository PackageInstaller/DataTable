using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CICOINMECLA : global::LINLNMOMNGG<ILGMKPCFIKA>, IMessage<CICOINMECLA>, IMessage, IEquatable<CICOINMECLA>, IDeepCloneable<CICOINMECLA>
{
	private static readonly MessageParser<CICOINMECLA> MMNJJHHIGGP = new MessageParser<CICOINMECLA>(() => new CICOINMECLA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ILGMKPCFIKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ILGMKPCFIKA.IDHIIDONIOL);

	private readonly RepeatedField<ILGMKPCFIKA> LOMMLHFDEBO = new RepeatedField<ILGMKPCFIKA>();

	[DebuggerNonUserCode]
	public static MessageParser<CICOINMECLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityGachaGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ILGMKPCFIKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CICOINMECLA Clone()
	{
		return new CICOINMECLA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<ILGMKPCFIKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CICOINMECLA);
	}

	[DebuggerNonUserCode]
	public CICOINMECLA(CICOINMECLA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CICOINMECLA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CICOINMECLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CICOINMECLA FAGMGGJEEDO)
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
}
