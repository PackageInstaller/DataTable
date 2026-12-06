using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CDHLBJKGBLC : global::LINLNMOMNGG<FEJPFCACMMI>, IMessage<CDHLBJKGBLC>, IMessage, IEquatable<CDHLBJKGBLC>, IDeepCloneable<CDHLBJKGBLC>
{
	private static readonly MessageParser<CDHLBJKGBLC> MMNJJHHIGGP = new MessageParser<CDHLBJKGBLC>(() => new CDHLBJKGBLC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FEJPFCACMMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FEJPFCACMMI.IDHIIDONIOL);

	private readonly RepeatedField<FEJPFCACMMI> LOMMLHFDEBO = new RepeatedField<FEJPFCACMMI>();

	[DebuggerNonUserCode]
	public static MessageParser<CDHLBJKGBLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupplyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FEJPFCACMMI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CDHLBJKGBLC Clone()
	{
		return new CDHLBJKGBLC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CDHLBJKGBLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDHLBJKGBLC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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

	[DebuggerNonUserCode]
	public bool Equals(CDHLBJKGBLC FAGMGGJEEDO)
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
	public CDHLBJKGBLC(CDHLBJKGBLC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CDHLBJKGBLC()
	{
	}

	public override RepeatedField<FEJPFCACMMI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
