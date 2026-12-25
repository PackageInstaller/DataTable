using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HeroExpItemUIController : UIControllerBase, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
{
	public bool m_isPointDown;

	private int usedCount;

	private float m_delay;

	private float m_lastInvokeTime;

	private bool m_isDragging;

	private GameObject m_draggingGo;

	private float m_startPressTime;

	[AutoBind("./Detail/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./Detail/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/Quailty", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage;

	public BagItem BagItem { get; private set; }

	public ItemType ItemType { get; private set; }

	public int ItemId { get; private set; }

	public float Interval { private get; set; }

	public float Delay { private get; set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<HeroExpItemUIController, int> OnItemPointUp;

	public event Action<HeroExpItemUIController> OnItemPointDown;

	public event Action<HeroExpItemUIController, int> EventOnLongPress;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void InitItem(int p1, ItemType p2, BagItem p3)
	{
		UIUtility.SetItemIcon(m_iconImage, p1, p2);
		UIUtility.SetItemRarityIcon(m_frameImage, p1, p2);
		ItemId = p1;
		ItemType = p2;
		BagItem = p3;
		m_countText.text = ((p3 != null) ? p3.m_count.ToString() : "0");
		Interval = 0.18f;
		Delay = 0.5f;
		if (p3 != null && p3.m_count > 0)
		{
			UIUtility.SetImageDefault(gameObject);
		}
		else
		{
			UIUtility.SetImageGray(gameObject);
		}
	}

	public void OnPointerDown(PointerEventData p1)
	{
		m_isPointDown = true;
		m_delay = Delay;
		usedCount = 0;
		m_startPressTime = 0f;
		if (OnItemPointDown != null)
		{
			OnItemPointDown(this);
		}
	}

	public void OnPointerUp(PointerEventData p1)
	{
		m_isPointDown = false;
		if (OnItemPointUp != null && !m_isDragging && usedCount == 0)
		{
			OnItemPointUp(this, 1);
		}
		usedCount = 0;
		m_startPressTime = 0f;
	}

	private void Update()
	{
		if (Singleton<GuideManager>.Instance.isGuiding || !m_isPointDown || m_isDragging || (m_delay -= Time.deltaTime) > 0f)
		{
			return;
		}
		if (m_startPressTime == 0f)
		{
			m_startPressTime = Time.time;
		}
		else if (Time.time - m_startPressTime >= 1f)
		{
			m_startPressTime = float.MaxValue;
		}
		if (!(Time.time - m_lastInvokeTime > Interval))
		{
			return;
		}
		if (EventOnLongPress != null)
		{
			usedCount++;
			if (BagItem != null && BagItem.m_count < usedCount)
			{
				usedCount = BagItem.m_count;
			}
			EventOnLongPress(this, usedCount);
			if ((BagItem != null && BagItem.m_count <= 0) || !m_isPointDown)
			{
				m_isPointDown = false;
				return;
			}
		}
		m_lastInvokeTime = Time.time;
	}

	public void SetDelayTime(float p1)
	{
		m_delay = p1;
	}
}
