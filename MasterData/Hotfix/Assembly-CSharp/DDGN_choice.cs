using Framework.Helper;
using UnityEngine;
using XNode;

public class DDGN_choice : DDGN
{
	private static readonly string _NAME_OUTPUT_PORT_YES = "Out_yes";

	private static readonly string _NAME_OUTPUT_PORT_NO = "Out_no";

	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int In;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int Out_yes;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int Out_no;

	[HideInInspector]
	public string Limit = "";

	protected override void Init()
	{
		base.Init();
		MyType = EnumDDGN.Choice;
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
		UseCount++;
	}

	public override bool UpdateMe()
	{
		return false;
	}

	public override NodePort GetOutputPort()
	{
		bool flag = true;
		if (!Limit.IsNullOrEmpty())
		{
			string[] array = Limit.Split(' ');
			if (array.Length >= 2 && int.TryParse(array[1], out var result))
			{
				flag = Misc.IntCompare(array[0], UseCount, result);
			}
		}
		if (flag)
		{
			UseCount = 0;
			return GetPort(_NAME_OUTPUT_PORT_YES);
		}
		return GetPort(_NAME_OUTPUT_PORT_NO);
	}
}
