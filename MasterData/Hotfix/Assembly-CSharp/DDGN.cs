using System;
using UnityEngine;
using XNode;

public abstract class DDGN : Node
{
	private static readonly string _NAME_OUTPUT_PORT = "Out";

	[HideInInspector]
	public EnumDDGN MyType;

	[HideInInspector]
	public int UseCountLimit = 1;

	[NonSerialized]
	public int UseCount;

	protected DungeonDesignGraph _ddg;

	public abstract void Enable(DungeonDesignGraph mo_ddg, bool in_enable);

	public abstract void ExecuteMe();

	public abstract bool UpdateMe();

	public virtual NodePort GetOutputPort()
	{
		return GetPort(_NAME_OUTPUT_PORT);
	}
}
