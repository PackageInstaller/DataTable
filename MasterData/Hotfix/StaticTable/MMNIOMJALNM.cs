using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMNIOMJALNM : global::LINLNMOMNGG<HNLHAAPBHEI>, IMessage<MMNIOMJALNM>, IMessage, IEquatable<MMNIOMJALNM>, IDeepCloneable<MMNIOMJALNM>
{
	private static readonly MessageParser<MMNIOMJALNM> MMNJJHHIGGP = new MessageParser<MMNIOMJALNM>(() => new MMNIOMJALNM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HNLHAAPBHEI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HNLHAAPBHEI.IDHIIDONIOL);

	private readonly RepeatedField<HNLHAAPBHEI> LOMMLHFDEBO = new RepeatedField<HNLHAAPBHEI>();

	[DebuggerNonUserCode]
	public static MessageParser<MMNIOMJALNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableFrfrReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HNLHAAPBHEI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MMNIOMJALNM Clone()
	{
		return new MMNIOMJALNM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public MMNIOMJALNM(MMNIOMJALNM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MMNIOMJALNM FAGMGGJEEDO)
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
	public void MergeFrom(MMNIOMJALNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MMNIOMJALNM()
	{
	}

	public override RepeatedField<HNLHAAPBHEI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMNIOMJALNM);
	}
}
