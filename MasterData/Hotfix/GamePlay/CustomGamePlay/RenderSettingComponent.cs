using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class RenderSettingComponent : BaseComponent
{
	public IVisibleProxy.VisibleState VisibleState;

	public bool ShowShadow = true;

	public bool ShowOutline = true;

	public bool ShowHealthBar = true;

	public int CullingLOD;

	public override void OnReset()
	{
		VisibleState = IVisibleProxy.VisibleState.Visible;
		ShowShadow = true;
		ShowOutline = true;
		ShowHealthBar = true;
		CullingLOD = 0;
	}
}
