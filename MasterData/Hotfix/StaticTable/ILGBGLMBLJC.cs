using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILGBGLMBLJC : global::LINLNMOMNGG<HMIGFBMFPCN>, IMessage<ILGBGLMBLJC>, IMessage, IEquatable<ILGBGLMBLJC>, IDeepCloneable<ILGBGLMBLJC>
{
	private static readonly MessageParser<ILGBGLMBLJC> MMNJJHHIGGP = new MessageParser<ILGBGLMBLJC>(() => new ILGBGLMBLJC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMIGFBMFPCN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMIGFBMFPCN.IDHIIDONIOL);

	private readonly RepeatedField<HMIGFBMFPCN> LOMMLHFDEBO = new RepeatedField<HMIGFBMFPCN>();

	[DebuggerNonUserCode]
	public static MessageParser<ILGBGLMBLJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioFoleyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMIGFBMFPCN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HMIGFBMFPCN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ILGBGLMBLJC(ILGBGLMBLJC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(ILGBGLMBLJC FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILGBGLMBLJC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILGBGLMBLJC FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public ILGBGLMBLJC Clone()
	{
		return new ILGBGLMBLJC(this);
	}

	[DebuggerNonUserCode]
	public ILGBGLMBLJC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
