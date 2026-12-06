using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHOFBFEPNCO : global::LINLNMOMNGG<GLKFPNOPMLB>, IMessage<FHOFBFEPNCO>, IMessage, IEquatable<FHOFBFEPNCO>, IDeepCloneable<FHOFBFEPNCO>
{
	private static readonly MessageParser<FHOFBFEPNCO> MMNJJHHIGGP = new MessageParser<FHOFBFEPNCO>(() => new FHOFBFEPNCO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GLKFPNOPMLB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GLKFPNOPMLB.IDHIIDONIOL);

	private readonly RepeatedField<GLKFPNOPMLB> LOMMLHFDEBO = new RepeatedField<GLKFPNOPMLB>();

	[DebuggerNonUserCode]
	public static MessageParser<FHOFBFEPNCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsLoadingTipsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GLKFPNOPMLB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(FHOFBFEPNCO FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FHOFBFEPNCO Clone()
	{
		return new FHOFBFEPNCO(this);
	}

	[DebuggerNonUserCode]
	public FHOFBFEPNCO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHOFBFEPNCO);
	}

	public override RepeatedField<GLKFPNOPMLB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FHOFBFEPNCO(FHOFBFEPNCO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHOFBFEPNCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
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
}
