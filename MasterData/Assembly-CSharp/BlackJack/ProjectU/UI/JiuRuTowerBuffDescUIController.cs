using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerBuffDescUIController : UIControllerBase
{
	private GameObjectPool<JiuRuTowerAffixInfoItemUIController> m_descItemPool = new GameObjectPool<JiuRuTowerAffixInfoItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_closeButtonRect;

	[AutoBind("./Detail/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descPrefab;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerAffixInfoItemUIController>(m_descPrefab);
		m_descItemPool.Setup(m_descPrefab, m_descRoot);
		m_descPrefab.SetActiveSafely(_1: false);
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<int> _1, GameObject _1)
	{
		m_descItemPool.Deactive();
		foreach (int item in _1)
		{
			m_descItemPool.Allocate(out var _).UpdateItem(item);
		}
		if (_1 == null)
		{
			return;
		}
		Transform transform = _1.transform;
		if (!(transform == null))
		{
			Vector3 position = transform.position;
			gameObject.transform.position = new Vector3(position.x, position.y, gameObject.transform.position.z);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			Rect rect = base.transform.parent.gameObject.GetComponent<RectTransform>().rect;
			float num = component.rect.height / 2f;
			if (component.anchoredPosition.y + num > rect.height * 1f / 2f)
			{
				component.anchoredPosition = new Vector2(component.anchoredPosition.x, rect.height * 1f / 2f - num);
			}
			else if (component.anchoredPosition.y - num < (0f - rect.height) * 1f / 2f)
			{
				component.anchoredPosition = new Vector2(component.anchoredPosition.x, (0f - rect.height) * 1f / 2f + num);
			}
			m_closeButtonRect.anchoredPosition = new Vector2(0f - component.anchoredPosition.x, 0f - component.anchoredPosition.y);
		}
	}
}
