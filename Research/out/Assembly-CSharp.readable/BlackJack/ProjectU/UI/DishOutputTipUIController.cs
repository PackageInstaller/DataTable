using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DishOutputTipUIController : UIControllerBase
{
	private GameObjectPool<DishOutputTipItemController> m_itemPool = new GameObjectPool<DishOutputTipItemController>();

	private int m_currPlantLevel;

	private int m_currCookingLevel;

	private int m_maxPlantLevel;

	private const float ScrollTimeInterval = 0.3f;

	[Header("主UI状态控制器")]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[Header("返回按钮")]
	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[FormerlySerializedAs("scrollRect")]
	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[Header("Item挂载Content")]
	[AutoBind("./Detail/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_content;

	[Header("菜肴产出效率条目")]
	[AutoBind("./Detail/ScrollRect/ViewPort/Content/DishItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dishItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dishItem.SetActive(value: false);
		m_itemPool.Setup(m_dishItem, m_content.gameObject);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1, int p2, int p3)
	{
		m_currPlantLevel = p1;
		m_currCookingLevel = p2;
		m_maxPlantLevel = p3;
		m_itemPool.Deactive();
		for (int i = 1; i <= p3; i++)
		{
			m_itemPool.Allocate().UpdateInfo(i, m_currPlantLevel, m_currCookingLevel);
		}
	}

	public IEnumerator ScrollToCurrentLevel()
	{
		Vector2 currentLevelPos = GetCurrentLevelPos();
		yield return ScrollToPosCoroutine(currentLevelPos);
	}

	private IEnumerator ScrollToPosCoroutine(Vector2 p1)
	{
		Vector2 startPosition = m_content.anchoredPosition;
		float elapsed = 0f;
		while (elapsed < 0.3f)
		{
			m_content.anchoredPosition = Vector2.Lerp(startPosition, p1, elapsed / 0.3f);
			elapsed += Time.deltaTime;
			yield return null;
		}
		m_content.anchoredPosition = p1;
	}

	private Vector2 GetCurrentLevelPos()
	{
		float spacing = m_content.GetComponent<VerticalLayoutGroup>().spacing;
		float minHeight = m_dishItem.GetComponent<LayoutElement>().minHeight;
		int num = (int)((m_scrollRect.viewport.rect.height + spacing) / (minHeight + spacing));
		float y = (float)(((m_currPlantLevel > m_maxPlantLevel - num) ? (m_maxPlantLevel - num + 1) : m_currPlantLevel) - 1) * (minHeight + spacing) - spacing;
		return new Vector2(0f, y);
	}
}
