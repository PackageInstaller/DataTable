using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismUIController : UIControllerBase
{
	private class CostItemUICtrl : UIControllerBase
	{
		private int m_itemId;

		[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_image;

		[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_text;

		[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_button;

		public event Action<int, GameObject> EventOnButtonClick;

		public void Init()
		{
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
			EventOnButtonClick = null;
		}

		public void UpdateItem(int p1)
		{
			m_itemId = p1;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
			if (configDataItemInfo == null)
			{
				gameObject.SetActiveSafely(p2: false);
				return;
			}
			gameObject.SetActiveSafely(p2: true);
			m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_text.text = ((configDataItemInfo.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ckD((CurrencyType)configDataItemInfo.ID).ToString() : GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType).ToString());
		}

		private void OnButtonClick()
		{
			if (EventOnButtonClick != null)
			{
				EventOnButtonClick(m_itemId, gameObject);
			}
		}
	}

	private float m_fgrigTimeScroll;

	private bool m_isGearScrollingSoundPlaying;

	private List<CostItemUICtrl> m_costItemCtrlList = new List<CostItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabStateCtrl;

	[AutoBind("./TopInfoGroup/Root/UnlockInfo/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_organUnlockText;

	[AutoBind("./FontGroup/LeftPart/LeftTab/BookTab", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_organSurgeryTabButton;

	[AutoBind("./FontGroup/LeftPart/LeftTab/OrganTab", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_organTabButton;

	[AutoBind("./FontGroup/LeftPart/LeftTab/BookTab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_organSurgeryTabStateCtrl;

	[AutoBind("./FontGroup/LeftPart/LeftTab/OrganTab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_organTabStateCtrl;

	[AutoBind("./WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	[AutoBind("./FontGroup/LeftPart/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TopInfoGroup/Root/PointInfo2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costItem1;

	[AutoBind("./TopInfoGroup/Root/PointInfo1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costItem2;

	[AutoBind("./TopInfoGroup/Root/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	public event Action<int, GameObject> EventOnCostItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EnableWheel(p1: false);
		m_costItemCtrlList.Clear();
		m_costItemCtrlList.Add(GameObjectUtility.AddControllerToGameObject<CostItemUICtrl>(m_costItem1));
		m_costItemCtrlList.Add(GameObjectUtility.AddControllerToGameObject<CostItemUICtrl>(m_costItem2));
		foreach (CostItemUICtrl costItemCtrl in m_costItemCtrlList)
		{
			costItemCtrl.Init();
			costItemCtrl.EventOnButtonClick += OnCostItemClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1, string p2 = null)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? (p2 + "Show") : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1, string p2, int p3, int p4, HashSet<int> p5)
	{
		m_tabStateCtrl.SetToUIStateExtra(p2, p1, p3: false);
		m_organSurgeryTabStateCtrl.SetToUIStateExtra((p2 == "OrganSurgery") ? "Select" : "Unselect", p2: false, p3: false);
		m_organTabStateCtrl.SetToUIStateExtra((p2 == "Organ") ? "Select" : "Unselect", p2: false, p3: false);
		m_organUnlockText.text = $"<size=46>{p3}/</size>{p4}";
		List<int> list = p5.ToList();
		foreach (CostItemUICtrl costItemCtrl in m_costItemCtrlList)
		{
			int num = m_costItemCtrlList.IndexOf(costItemCtrl);
			if (list.IsIndexValid(num))
			{
				costItemCtrl.UpdateItem(list.get_Item(num));
			}
			else
			{
				costItemCtrl.UpdateItem(0);
			}
		}
	}

	public void UpdateWheel()
	{
		if (m_tweenAnimator != null && m_fgrigTimeScroll > 0f)
		{
			m_fgrigTimeScroll -= Time.deltaTime;
			if (m_fgrigTimeScroll < 0f)
			{
				EnableWheel(p1: false);
			}
		}
	}

	public void TriggerWheelGroup(Vector2 p1)
	{
		EnableWheel(p1: true, p1.y);
		m_fgrigTimeScroll = 0.2f;
	}

	private void EnableWheel(bool p1, float p2 = 0f)
	{
		if (m_tweenAnimator == null)
		{
			return;
		}
		if (!p1)
		{
			m_tweenAnimator.StopPlayback();
			m_tweenAnimator.enabled = false;
			AudioPlayUtility.Stop3DSound("", m_tweenAnimator.gameObject, 300);
			m_isGearScrollingSoundPlaying = false;
			AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", 0f, m_tweenAnimator.gameObject);
			return;
		}
		m_tweenAnimator.enabled = true;
		m_tweenAnimator.StartPlayback();
		float num = Mathf.Clamp(p2 / 800f, -3f, 3f);
		m_tweenAnimator.speed = num;
		if ((double)Mathf.Abs(num) < 0.1)
		{
			if (m_isGearScrollingSoundPlaying)
			{
				AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(num), m_tweenAnimator.gameObject);
				AudioPlayUtility.Stop3DSound("", m_tweenAnimator.gameObject, 300);
				m_isGearScrollingSoundPlaying = false;
			}
		}
		else
		{
			if (!m_isGearScrollingSoundPlaying)
			{
				AudioPlayUtility.Play3DSound("UI_Jiaoyi_GearWheel_Scroll", m_tweenAnimator.gameObject);
				m_isGearScrollingSoundPlaying = true;
			}
			AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(num), m_tweenAnimator.gameObject);
		}
	}

	private void OnCostItemClick(int p1, GameObject p2)
	{
		if (EventOnCostItemClick != null)
		{
			EventOnCostItemClick(p1, p2);
		}
	}
}
