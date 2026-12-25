using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoStrengthSlideUIController : UIControllerBase
{
	public Action<int, int, int> ActionOnConfirm;

	public Action ActionOnClose;

	public int m_fabaoId;

	public int m_slotId;

	public bool m_isMaxLevel;

	public int m_currentFaBaoLevel;

	public int m_currentSlotLevel;

	public int m_faBaoLevelLimit;

	public int m_maxSlideLevelLimit;

	public int m_costItemCountInBag;

	private int[] m_costRrefixSum;

	private IFaBaoActor m_fabaoActor;

	private Dictionary<int, IFaBaoActor> m_faBaoActors = new Dictionary<int, IFaBaoActor>();

	private List<Text> m_propList = new List<Text>();

	private ConfigDataGDTribulationFabaoStrengthInfo m_fabaoStrengthConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/PanelGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upgradeStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Root/PanelGroup/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelBeforeText;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelAfterText;

	[AutoBind("./Root/PanelGroup/Detail/DownGroup/SureButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Root/PanelGroup/Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costIcon;

	[AutoBind("./Root/PanelGroup/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./Root/PanelGroup/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGo;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/QiXueItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemHP;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/WuGongItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemAD;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/FaGongItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemMag;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/WuFangItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemDef;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/FaFangItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemMD;

	[AutoBind("./Root/PanelGroup/Detail/DownGroup/ContinuousSweepGroup/TimesGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_countSlider;

	[AutoBind("./Root/PanelGroup/Detail/DownGroup/ContinuousSweepGroup/TimesGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusBtn;

	[AutoBind("./Root/PanelGroup/Detail/DownGroup/ContinuousSweepGroup/TimesGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addBtn;

	[AutoBind("./Root/PanelGroup/Detail/DownGroup/ContinuousSweepGroup/TimesGroup/MinusText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_minText;

	[AutoBind("./Root/PanelGroup/Detail/DownGroup/ContinuousSweepGroup/TimesGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxText;

	[AutoBind("./Root/PanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fullState;

	[AutoBind("./Root/PanelGroup/Detail/FulGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fullText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_countSlider.wholeNumbers = true;
		m_countSlider.onValueChanged.AddListener(OnSliderValueChange);
		m_minusBtn.AddClickListener(OnMinusBtnClick);
		m_addBtn.AddClickListener(OnAddBtnClick);
		m_confirmBtn.AddClickListener(OnConfirmBtnClick);
		m_bgBtn.AddClickListener(OnBgBtnClick);
		Text[] array = new Text[5] { m_itemHP, m_itemAD, m_itemMag, m_itemDef, m_itemMD };
		foreach (Text item in array)
		{
			m_propList.Add(item);
		}
	}

	public void ShowUI(int p1, int p2, int p3, bool p4 = true)
	{
		if (p4)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
		else
		{
			m_upgradeStateCtrl.SetToUIStateExtra("UpGrade");
		}
		m_fabaoStrengthConf = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(p2);
		if (m_fabaoStrengthConf == null)
		{
			return;
		}
		m_titleText.SetTextSafely(m_fabaoStrengthConf.Name);
		if (m_costRrefixSum == null)
		{
			int[] p5 = m_fabaoStrengthConf.LevelInfos.Select((FaBaoStrengthLevelInfo faBaoStrengthLevelInfo) => faBaoStrengthLevelInfo.NeedPoints).ToArray();
			InitCostPrefixSum(p5);
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
		if (configDataItemInfo != null && !string.IsNullOrEmpty(configDataItemInfo.ItemIcon))
		{
			m_costIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		m_faBaoActors.Clear();
		if (((GamePlayer)GameStaticVar.gamePlayer)._0024Cyd(p1, out var p6, out var p7, out var p8))
		{
			m_fabaoId = p6;
			m_currentFaBaoLevel = p7;
			m_slotId = p8.FirstOrDefault().Key;
			if (m_slotId == 0)
			{
				ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p6);
				m_slotId = configDataFaBaoInfo.GetSoulSlotInfo(0)?.ID ?? 0;
			}
			m_currentSlotLevel = p8.FirstOrDefault().Value;
			if (!m_faBaoActors.ContainsKey(p7))
			{
				IFaBaoActor value = ((GamePlayer)GameStaticVar.gamePlayer)._0024Jxd(p6, p7, p8);
				m_faBaoActors.Add(m_currentSlotLevel, value);
			}
		}
		int valueOrDefault = (m_fabaoStrengthConf.LevelInfos?.LastOrDefault()?.EffectNum).GetValueOrDefault();
		m_isMaxLevel = m_currentSlotLevel >= valueOrDefault;
		m_costItemCountInBag = GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType);
		m_maxSlideLevelLimit = m_currentSlotLevel;
		for (int num = m_currentSlotLevel; num < m_costRrefixSum.Length && m_costRrefixSum[num] - m_costRrefixSum[m_currentSlotLevel] <= m_costItemCountInBag; num++)
		{
			m_maxSlideLevelLimit = valueOrDefault;
		}
		m_faBaoLevelLimit = m_currentSlotLevel;
		foreach (FaBaoStrengthLevelInfo levelInfo in m_fabaoStrengthConf.LevelInfos)
		{
			if (levelInfo.Level > m_currentSlotLevel && levelInfo.FaBaoLevel <= m_currentFaBaoLevel && m_faBaoLevelLimit < levelInfo.Level)
			{
				m_faBaoLevelLimit = levelInfo.Level;
			}
		}
		m_maxSlideLevelLimit = Mathf.Min(m_maxSlideLevelLimit, m_faBaoLevelLimit);
		m_maxSlideLevelLimit = Mathf.Max(m_maxSlideLevelLimit, m_currentSlotLevel + 1);
		if (m_isMaxLevel)
		{
			m_fullText.SetTextSafely(m_currentSlotLevel);
			m_fullState.SetToUIStateExtra("Full");
		}
		else
		{
			m_levelBeforeText.SetTextSafely(m_currentSlotLevel);
			m_levelAfterText.SetTextSafely(m_currentSlotLevel + 1);
			m_fullState.SetToUIStateExtra(CanUpGrade(m_currentSlotLevel + 1) ? "Common" : "Grey");
		}
		m_countSlider.minValue = 0f;
		m_countSlider.maxValue = valueOrDefault;
		m_countSlider.value = (m_isMaxLevel ? valueOrDefault : (m_currentSlotLevel + 1));
		m_minText.SetTextSafely(m_countSlider.minValue.ToString());
		m_maxText.SetTextSafely(m_countSlider.maxValue.ToString());
		UpdateProps((int)m_countSlider.value);
		UpdateCost(m_isMaxLevel);
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	public void UpdateProps(int p1)
	{
		if (!m_faBaoActors.ContainsKey(p1))
		{
			IFaBaoActor value = ((GamePlayer)GameStaticVar.gamePlayer)._0024Jxd(m_fabaoId, m_currentFaBaoLevel, new Dictionary<int, int> { { m_slotId, p1 } });
			m_faBaoActors.Add(p1, value);
		}
		if (!m_faBaoActors.ContainsKey(0))
		{
			IFaBaoActor value2 = ((GamePlayer)GameStaticVar.gamePlayer)._0024Jxd(m_fabaoId, m_currentFaBaoLevel, new Dictionary<int, int> { { m_slotId, 0 } });
			m_faBaoActors.Add(0, value2);
		}
		PropertiesId[] array = new PropertiesId[5]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_MagicDefend_F
		};
		for (int i = 0; i < array.Length; i++)
		{
			PropertiesId p2 = array[i];
			Text text = m_propList.get_Item(i);
			Fix64 fix = m_faBaoActors.get_Item(p1)._0024LGC(p2);
			Fix64 fix2 = m_faBaoActors.get_Item(0)._0024LGC(p2);
			string propertyValueById = CharacterUtil.GetPropertyValueById((int)p2, (int)(long)(fix - fix2));
			text.text = propertyValueById;
		}
	}

	private void UpdateCost(bool p1 = false)
	{
		if (p1)
		{
			m_costGo.SetActiveSafely(p2: false);
			return;
		}
		int num = (int)m_countSlider.value;
		SetCostNum(m_costRrefixSum[num] - m_costRrefixSum[m_currentSlotLevel], m_costItemCountInBag);
		m_costGo.SetActiveSafely(p2: true);
		m_fullState.SetToUIStateExtra(CanUpGrade(num) ? "Common" : "Grey");
	}

	public void SetCostNum(int p1, int p2)
	{
		if (p1 <= p2)
		{
			m_costText.text = $"{p2}/{p1}";
		}
		else
		{
			m_costText.text = $"<color=#FF0000>{p2}</color>/{p1}";
		}
	}

	private void OnConfirmBtnClick()
	{
		int num = (int)m_countSlider.value;
		if (num > 0)
		{
			ActionOnConfirm?.Invoke((int)m_fabaoStrengthConf.SType, num, m_fabaoStrengthConf.ID);
		}
	}

	private void OnSliderValueChange(float p1)
	{
		if (!m_isMaxLevel)
		{
			if (p1 < (float)m_currentSlotLevel)
			{
				p1 = m_currentSlotLevel;
			}
			else if (p1 > (float)m_maxSlideLevelLimit)
			{
				p1 = m_maxSlideLevelLimit;
			}
			else if (p1 < (float)(m_currentSlotLevel + 1))
			{
				p1 = m_currentSlotLevel + 1;
			}
		}
		else
		{
			p1 = (m_fabaoStrengthConf.LevelInfos?.LastOrDefault()?.EffectNum).GetValueOrDefault();
		}
		if ((int)m_countSlider.value != (int)p1)
		{
			m_countSlider.value = (int)p1;
			return;
		}
		m_levelAfterText.SetTextSafely((int)p1);
		UpdateProps((int)p1);
		UpdateCost();
	}

	public bool CanUpGrade(int p1)
	{
		if (m_costRrefixSum[p1] - m_costRrefixSum[m_currentSlotLevel] <= m_costItemCountInBag)
		{
			return p1 <= m_faBaoLevelLimit;
		}
		return false;
	}

	private void OnMinusBtnClick()
	{
		if (m_countSlider.value > (float)(m_currentSlotLevel + 1))
		{
			m_countSlider.value--;
		}
	}

	private void OnAddBtnClick()
	{
		if (m_countSlider.value < m_countSlider.maxValue)
		{
			if (m_countSlider.value + 1f > (float)m_faBaoLevelLimit)
			{
				TipWindowUITask.ShowTipWindow(15290, TipWindowUITask.TipType.Normal);
			}
			m_countSlider.value++;
		}
	}

	private void OnBgBtnClick()
	{
		ActionOnClose?.Invoke();
	}

	private void InitCostPrefixSum(int[] p1)
	{
		if (p1 == null || p1.Length == 0)
		{
			throw new ArgumentException("数组不能为空");
		}
		m_costRrefixSum = new int[p1.Length + 1];
		m_costRrefixSum[0] = p1[0];
		for (int i = 1; i < p1.Length; i++)
		{
			m_costRrefixSum[i] = m_costRrefixSum[i - 1] + p1[i];
		}
	}
}
