using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class KiboDuelAreaLevelConterView : BubbleIcon
{
	private Transform m_reddotTran;

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		m_reddotTran = gameObject.transform.Find("reddot");
		if (m_reddotTran != null)
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer("KiboDuel_MapNodeDisplay", new RedDotRenderConfig(m_reddotTran.gameObject));
			AzurWorld.RedDotMgr.RefreshRedDot("KiboDuel_MapNodeDisplay");
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_reddotTran != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer("KiboDuel_MapNodeDisplay");
		}
		m_reddotTran = null;
	}

	protected override WorldHudDefine.EWorldHudType GetHudType()
	{
		return WorldHudDefine.EWorldHudType.ArealLevelConter;
	}
}
