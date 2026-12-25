using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuideTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectInventory m_posInventory;

	[AutoBind("./TipRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_root;

	[AutoBind("./TipRoot", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_showStateCtrl;

	private int m_nextShowPosId = -1;

	private int m_nextShowStrId = -1;

	private int m_nextShowStyleId = -1;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		this.SetActiveSafely(p2: false);
	}

	public void UpdateView(int p1, int p2, int p3)
	{
		ShowTipInternal(p1, p2, p3);
		m_nextShowPosId = -1;
		m_nextShowStrId = -1;
		m_nextShowStyleId = 0;
	}

	public void ShowTipNextClick(int p1, int p2, int p3)
	{
		m_nextShowPosId = p1;
		m_nextShowStrId = p2;
		m_nextShowStyleId = p3;
	}

	public void ShowCachedTip()
	{
		if (m_nextShowPosId >= 0)
		{
			ShowTipInternal(m_nextShowPosId, m_nextShowStrId, m_nextShowStyleId);
		}
	}

	public void HideTip()
	{
		if (gameObject.activeSelf)
		{
			m_showStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				this.SetActiveSafely(p2: false);
			});
		}
		m_nextShowStrId = -1;
		m_nextShowPosId = -1;
		m_nextShowStyleId = 0;
	}

	private int GetInventoryId(int p1)
	{
		return p1 - 1;
	}

	private void ShowTipInternal(int p1, int p2, int p3)
	{
		GameObject gameObject = m_posInventory.Get(GetInventoryId(p1));
		if (gameObject != null)
		{
			this.SetActiveSafely(p2: true);
			m_showStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
			ConfigDataUserGuideTipStr configDataUserGuideTipStr = ConfigDataLoader.Instance.GetConfigDataUserGuideTipStr(p2);
			List<GameObject> list = new List<GameObject>(m_root.GetChildren());
			for (int i = 0; i < Enumerable.Count(list); i++)
			{
				if (i == p3)
				{
					list.get_Item(i).SetActiveSafely(p2: true);
					list.get_Item(i).GetComponentInChildren<Text>().text = ((configDataUserGuideTipStr != null) ? configDataUserGuideTipStr.Desc : string.Empty);
				}
				else
				{
					list.get_Item(i).SetActiveSafely(p2: false);
				}
			}
			m_root.transform.position = gameObject.transform.position;
		}
		else
		{
			this.SetActiveSafely(p2: false);
		}
	}
}
