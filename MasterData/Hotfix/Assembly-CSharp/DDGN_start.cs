using UnityEngine;
using XNode;

public class DDGN_start : DDGN
{
	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int Out;

	[HideInInspector]
	public GraphSceneObject Collider = new GraphSceneObject();

	protected override void Init()
	{
		base.Init();
		MyType = EnumDDGN.Start;
	}

	public override object GetValue(NodePort port)
	{
		return null;
	}

	public override void Enable(DungeonDesignGraph mo_ddg, bool in_enable)
	{
		_ddg = mo_ddg;
	}

	public override void ExecuteMe()
	{
	}

	public override bool UpdateMe()
	{
		return false;
	}
}
