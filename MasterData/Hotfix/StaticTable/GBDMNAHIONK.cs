using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBDMNAHIONK : global::LINLNMOMNGG<MIFEONEIAMC>, IMessage<GBDMNAHIONK>, IMessage, IEquatable<GBDMNAHIONK>, IDeepCloneable<GBDMNAHIONK>
{
	private static readonly MessageParser<GBDMNAHIONK> MMNJJHHIGGP = new MessageParser<GBDMNAHIONK>(() => new GBDMNAHIONK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MIFEONEIAMC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MIFEONEIAMC.IDHIIDONIOL);

	private readonly RepeatedField<MIFEONEIAMC> LOMMLHFDEBO = new RepeatedField<MIFEONEIAMC>();

	[DebuggerNonUserCode]
	public static MessageParser<GBDMNAHIONK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivitySheetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MIFEONEIAMC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GBDMNAHIONK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GBDMNAHIONK FAGMGGJEEDO)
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
	public GBDMNAHIONK(GBDMNAHIONK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBDMNAHIONK);
	}

	[DebuggerNonUserCode]
	public GBDMNAHIONK Clone()
	{
		return new GBDMNAHIONK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBDMNAHIONK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<MIFEONEIAMC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
