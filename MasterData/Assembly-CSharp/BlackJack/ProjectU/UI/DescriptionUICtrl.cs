using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class DescriptionUICtrl : UIControllerBase
{
	public EasyObjectPool m_itemPool;

	private const string m_strItemPoolName = "item";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProtype;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void UpdateView(int _1 = 0)
	{
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Close", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	public void ShowDesc(List<string> _1)
	{
		ClearItem();
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			string[] array = _1.get_Item(i).Split('|');
			if (array.Length != 0)
			{
				DescriptionItemCtrl descriptionItemCtrl = GameObjectUtility.AddControllerToGameObject<DescriptionItemCtrl>(m_itemPool.GetObjectFromPool("item"));
				descriptionItemCtrl.ShowData(array);
				descriptionItemCtrl.transform.SetParent(m_scrollRect.content);
			}
		}
	}

	private void ClearItem()
	{
		for (int num = m_scrollRect.content.childCount - 1; num >= 0; num--)
		{
			m_itemPool.ReturnObjectToPool(m_scrollRect.content.GetChild(num).gameObject);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_itemPool == null)
		{
			m_itemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 12,
						poolName = "item",
						prefab = m_itemProtype
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
		}
		m_itemProtype.SetActiveSafely(_1: false);
	}
}
