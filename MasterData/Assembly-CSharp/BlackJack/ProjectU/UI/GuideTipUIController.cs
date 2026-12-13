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
		this.SetActiveSafely(_1: false);
	}

	public void UpdateView(int _1, int _1, int _1)
	{
		ShowTipInternal(_1, _1, _1);
		m_nextShowPosId = -1;
		m_nextShowStrId = -1;
		m_nextShowStyleId = 0;
	}

	public void ShowTipNextClick(int _1, int _1, int _1)
	{
		m_nextShowPosId = _1;
		m_nextShowStrId = _1;
		m_nextShowStyleId = _1;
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
			m_showStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				this.SetActiveSafely(_1: false);
			});
		}
		m_nextShowStrId = -1;
		m_nextShowPosId = -1;
		m_nextShowStyleId = 0;
	}

	private int GetInventoryId(int _1)
	{
		return _1 - 1;
	}

	private void ShowTipInternal(int _1, int _1, int _1)
	{
		GameObject gameObject = m_posInventory.Get(GetInventoryId(_1));
		if (gameObject != null)
		{
			this.SetActiveSafely(_1: true);
			m_showStateCtrl.SetToUIStateExtra("Show", false, false);
			ConfigDataUserGuideTipStr configDataUserGuideTipStr = ConfigDataLoader.Instance.GetConfigDataUserGuideTipStr(_1);
			List<GameObject> list = new List<GameObject>(m_root.GetChildren());
			for (int i = 0; i < Enumerable.Count(list); i++)
			{
				if (i == _1)
				{
					list.get_Item(i).SetActiveSafely(_1: true);
					list.get_Item(i).GetComponentInChildren<Text>().text = ((configDataUserGuideTipStr != null) ? configDataUserGuideTipStr.Desc : string.Empty);
				}
				else
				{
					list.get_Item(i).SetActiveSafely(_1: false);
				}
			}
			m_root.transform.position = gameObject.transform.position;
		}
		else
		{
			this.SetActiveSafely(_1: false);
		}
	}
}
