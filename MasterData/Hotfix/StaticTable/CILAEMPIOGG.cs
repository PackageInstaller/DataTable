using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CILAEMPIOGG : global::LINLNMOMNGG<APKGLCFDPGG>, IMessage<CILAEMPIOGG>, IMessage, IEquatable<CILAEMPIOGG>, IDeepCloneable<CILAEMPIOGG>
{
	private static readonly MessageParser<CILAEMPIOGG> MMNJJHHIGGP = new MessageParser<CILAEMPIOGG>(() => new CILAEMPIOGG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<APKGLCFDPGG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, APKGLCFDPGG.IDHIIDONIOL);

	private readonly RepeatedField<APKGLCFDPGG> LOMMLHFDEBO = new RepeatedField<APKGLCFDPGG>();

	[DebuggerNonUserCode]
	public static MessageParser<CILAEMPIOGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EthnicShowItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<APKGLCFDPGG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(CILAEMPIOGG FAGMGGJEEDO)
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
	public CILAEMPIOGG()
	{
	}

	[DebuggerNonUserCode]
	public CILAEMPIOGG Clone()
	{
		return new CILAEMPIOGG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CILAEMPIOGG FAGMGGJEEDO)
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

	public override RepeatedField<APKGLCFDPGG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CILAEMPIOGG(CILAEMPIOGG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CILAEMPIOGG);
	}
}
