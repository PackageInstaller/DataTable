using Framework.Helper;
using Framework.Signal;
using GameLogic;
using XNode;

public class DDGN_endDungeon : DDGN
{
	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public int In;

	public bool Win = true;

	protected override void Init()
	{
		base.Init();
		MyType = EnumDDGN.EndDungeon;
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
		Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndEvent>()?.Invoke(Win ? DungeonEndEvent.DDGWin : DungeonEndEvent.DDGFail);
	}

	public override bool UpdateMe()
	{
		return false;
	}
}
