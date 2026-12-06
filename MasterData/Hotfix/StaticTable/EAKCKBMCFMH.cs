using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EAKCKBMCFMH : global::LINLNMOMNGG<JCLDELJBGOK>, IMessage<EAKCKBMCFMH>, IMessage, IEquatable<EAKCKBMCFMH>, IDeepCloneable<EAKCKBMCFMH>
{
	private static readonly MessageParser<EAKCKBMCFMH> MMNJJHHIGGP = new MessageParser<EAKCKBMCFMH>(() => new EAKCKBMCFMH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JCLDELJBGOK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JCLDELJBGOK.IDHIIDONIOL);

	private readonly RepeatedField<JCLDELJBGOK> LOMMLHFDEBO = new RepeatedField<JCLDELJBGOK>();

	[DebuggerNonUserCode]
	public static MessageParser<EAKCKBMCFMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlotDormParagraphReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JCLDELJBGOK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EAKCKBMCFMH Clone()
	{
		return new EAKCKBMCFMH(this);
	}

	public override RepeatedField<JCLDELJBGOK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EAKCKBMCFMH(EAKCKBMCFMH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAKCKBMCFMH);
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
	public bool Equals(EAKCKBMCFMH FAGMGGJEEDO)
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
	public EAKCKBMCFMH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EAKCKBMCFMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
