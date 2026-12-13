using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointEnergyUIController : UIControllerBase
{
	public int m_originLevel;

	public int m_curLevel;

	private int m_minLevel;

	private int m_maxLevel;

	private int m_hasFishMaxCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/Content/Item/Group/Text (3)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fishCountText;

	[AutoBind("./Detail/Content/Item (1)/Group/Text (3)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useFishText;

	[AutoBind("./Detail/Content/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./Detail/Content/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/Content/Icon/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCostText;

	[AutoBind("./Detail/Content/AddGroup/Minus", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minus;

	[AutoBind("./Detail/Content/AddGroup/Add", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_add;

	[AutoBind("./Detail/Content/AddGroup/WinPointGroup/SliderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_sliderGroup;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public int MaxVal
	{
		get
		{
			int num = m_hasFishMaxCount + m_originLevel;
			if (num <= m_maxLevel)
			{
				return num;
			}
			return m_maxLevel;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		InitData();
		UpdateBar();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EventTriggerDragListener orAddComponent = m_sliderGroup.gameObject.GetOrAddComponent<EventTriggerDragListener>();
		if (orAddComponent != null)
		{
			orAddComponent.onEndDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(orAddComponent.onEndDrag, new EventTriggerDragListener.VoidDelegate(OnSliderEndDrag));
		}
		m_sliderGroup.onValueChanged.AddListener(OnProgressCb);
		m_minLevel = 0;
		m_maxLevel = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_AppointEnergyFishMaxAddCount);
		m_minus.onClick.AddListener(OnMinusCb);
		m_add.onClick.AddListener(OnAddCb);
	}

	private void UpdateBarIntent()
	{
		m_fishCountText.text = (m_hasFishMaxCount + m_originLevel - m_curLevel).ToString();
		m_useFishText.text = m_curLevel.ToString();
	}

	private void UpdateBar()
	{
		float value = (float)(m_curLevel - m_minLevel) / (float)(m_maxLevel - m_minLevel);
		m_sliderGroup.value = value;
		UpdateBarIntent();
	}

	private void OnSliderEndDrag(GameObject _1, PointerEventData _1)
	{
	}

	private void OnMinusCb()
	{
		m_curLevel--;
		m_curLevel = Mathf.Max(m_curLevel, m_minLevel);
		UpdateBar();
	}

	private void OnAddCb()
	{
		if (m_curLevel < MaxVal)
		{
			m_curLevel++;
			m_curLevel = Mathf.Min(m_curLevel, m_maxLevel);
			UpdateBar();
		}
	}

	private void OnProgressCb(float _1)
	{
		int num = m_minLevel + Mathf.RoundToInt(_1 * (float)(m_maxLevel - m_minLevel));
		if (num != m_curLevel && num <= MaxVal)
		{
			m_curLevel = num;
			UpdateBarIntent();
		}
		float value = (float)(m_curLevel - m_minLevel) / (float)(m_maxLevel - m_minLevel);
		m_sliderGroup.value = value;
	}

	private void InitData()
	{
		m_minLevel = 0;
		m_originLevel = GameStaticVar.gamePlayer._0024xod();
		m_curLevel = m_originLevel;
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_EngeryFishItemId);
		m_hasFishMaxCount = GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Item);
	}
}
