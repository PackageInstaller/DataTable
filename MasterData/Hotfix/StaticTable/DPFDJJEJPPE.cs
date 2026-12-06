using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DPFDJJEJPPE : global::LINLNMOMNGG<GKAFHNNNOMC>, IMessage<DPFDJJEJPPE>, IMessage, IEquatable<DPFDJJEJPPE>, IDeepCloneable<DPFDJJEJPPE>
{
	private static readonly MessageParser<DPFDJJEJPPE> MMNJJHHIGGP = new MessageParser<DPFDJJEJPPE>(() => new DPFDJJEJPPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GKAFHNNNOMC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GKAFHNNNOMC.IDHIIDONIOL);

	private readonly RepeatedField<GKAFHNNNOMC> LOMMLHFDEBO = new RepeatedField<GKAFHNNNOMC>();

	[DebuggerNonUserCode]
	public static MessageParser<DPFDJJEJPPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormPathpointReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GKAFHNNNOMC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DPFDJJEJPPE()
	{
	}

	[DebuggerNonUserCode]
	public DPFDJJEJPPE Clone()
	{
		return new DPFDJJEJPPE(this);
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

	public override RepeatedField<GKAFHNNNOMC> GHMPEKMPECH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPFDJJEJPPE);
	}

	[DebuggerNonUserCode]
	public DPFDJJEJPPE(DPFDJJEJPPE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPFDJJEJPPE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DPFDJJEJPPE FAGMGGJEEDO)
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
}
