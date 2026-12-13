using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalResultUIController : UIControllerBase
{
	public int maxShowRes = 20;

	private float movespdpart = 0.6f;

	public bool focusstart;

	private UIItemList<StarCrystalRandomItemUIController> m_crystalRandomLst = new UIItemList<StarCrystalRandomItemUIController>();

	private StarCrystalRandomItemUIController m_selCtrl;

	public int m_iResID;

	public int m_iConsumeItemID;

	public int m_iProgress;

	public StarCrystalResultItemInfoUIController m_OldItem;

	public StarCrystalResultItemInfoUIController m_NewItem;

	public bool m_bInteract;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_skipButton;

	[AutoBind("./Detail/ChooseGroup/BGImages/FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goFrame;

	[AutoBind("./Detail/ChooseGroup/BGImages/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateQualityFrame;

	[AutoBind("./Detail/ChooseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_pgAnimator;

	[AutoBind("./Detail/ChooseGroup/BGImages/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_resScroll;

	[AutoBind("./Detail/ChooseGroup/BGImages/ScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rcviewport;

	[AutoBind("./Detail/ChooseGroup/BGImages/ScrollView/Viewport/Center", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_viewportcenter;

	[AutoBind("./Detail/ChooseGroup/BGImages/ScrollView/Viewport/CondensationResultGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_condensationResultGroup;

	[AutoBind("./Detail/ChooseGroup/BGImages/ScrollView/Viewport/CondensationResultGroup/IconImageDi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gocrystal;

	[AutoBind("./Detail/ChooseGroup/ValueProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_valueProgressBar;

	[AutoBind("./Detail/ChooseGroup/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_valueGroup;

	[AutoBind("./Detail/ChooseGroup/ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/ChooseGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/CondensationAgainGroup/ResourcesGroup/MoneyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_moneyGroup;

	[AutoBind("./Detail/CondensationAgainGroup/ResourcesGroup/MoneyGroup/MoneyIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moneyIconImage1;

	[AutoBind("./Detail/CondensationAgainGroup/ResourcesGroup/MoneyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moneyValueText1;

	[AutoBind("./Detail/CondensationAgainGroup/ResourcesGroup/StarCrystalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystalGroup;

	[AutoBind("./Detail/CondensationAgainGroup/ResourcesGroup/StarCrystalGroup/MoneyIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moneyIconImage2;

	[AutoBind("./Detail/CondensationAgainGroup/ResourcesGroup/StarCrystalGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moneyValueText2;

	[AutoBind("./Detail/CondensationAgainGroup/CondensationAgainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_condensationAgainButton;

	[AutoBind("./Detail/CondensationAgainGroup/MaintainTheStatusButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./Detail/SaveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./Detail/SaveGroup/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_saveButton;

	[AutoBind("./Detail/SaveGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/SaveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNew;

	[AutoBind("./Detail/SaveGroup/ItemInfoGroup/BGImages/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgSlot;

	[AutoBind("./Detail/CondensationAgainGroup/ItemInfoGroup/BGImages/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgOriSlot;

	[AutoBind("./Detail/CondensationAgainGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goOld;

	[AutoBind("./FX", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiFxState;

	[AutoBind("./FX/ItemState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiRestate;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_showEndButton;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnAgain;

	public event Action EventOnSave;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Show(int _1, int _1, ref int _1, int _1, bool _1)
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(_1);
		m_skipButton.isOn = LocalUserConfig.Instance.Data.StarCrystalCondenseResultSkipAnim;
		ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf = ArtifactUtils.GetUnitLevelConf(_1, _1);
		if (unitLevelConf != null)
		{
			Sprite sprite = AssetUtility.GetSprite(unitLevelConf.OutIcon);
			m_imgSlot.SetSpriteSafely(sprite);
			m_imgOriSlot.SetSpriteSafely(sprite);
		}
		m_crystalRandomLst.ClearItem();
		List<int> list = ((_1 > 0) ? PlayerContext.GamePlayer._0024VnD(_1, _1, _1) : new List<int>());
		int num = list.IndexOf(_1);
		if (num >= 0)
		{
			list.RemoveAt(num);
		}
		if (list.Count > 0)
		{
			while (list.Count < maxShowRes)
			{
				list.Add(list.get_Item(Time.frameCount % list.Count));
			}
		}
		num = ((list.Count > 0) ? list.LastIndexOf(_1) : (-1));
		if (num < 0)
		{
			list.Add(_1);
			num = list.Count - 1;
		}
		int num2 = list.Count - 4;
		if (num2 >= 0)
		{
			int value = list.get_Item(num2);
			list.set_Item(num, value);
			list.set_Item(num2, _1);
			num = num2;
		}
		for (int i = 0; i < list.Count; i++)
		{
			StarCrystalRandomItemUIController starCrystalRandomItemUIController = m_crystalRandomLst.CreateItem();
			starCrystalRandomItemUIController.ShowCrystal(list.get_Item(i));
			starCrystalRandomItemUIController.SetRes(_1: false);
			if (i == num)
			{
				m_selCtrl = starCrystalRandomItemUIController;
			}
		}
		m_resScroll.horizontalNormalizedPosition = 0f;
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(_1);
		if (staticActor != null)
		{
			m_iResID = staticActor._0024Wmd(_1);
			m_iProgress = staticActor._0024Xmd((int)configDataDivineWeaponEnhanceUnitInfo.SlotType);
			if (m_iProgress == 0)
			{
				m_valueProgressBar.fillAmount = 1f;
				m_valueText.text = $"{100}%";
			}
			else
			{
				m_valueProgressBar.fillAmount = (float)m_iProgress / 100f;
				m_valueText.text = $"{m_iProgress}%";
			}
			int num3 = staticActor._0024eOC(_1);
			m_OldItem.ShowInfo(num3);
			if (m_OldItem.m_CrystalCfg != null)
			{
				m_levelText.text = m_OldItem.m_CrystalCfg.Level.ToString();
			}
			else
			{
				m_levelText.text = "0";
			}
		}
		else
		{
			m_iResID = _1;
		}
		m_iConsumeItemID = _1;
		ConfigDataItemInfo configDataItemInfo = (_1 ? ConfigDataLoader.Instance.GetConfigDataItemInfo(_1) : null);
		if (configDataItemInfo != null)
		{
			m_moneyGroup.SetActiveSafely(_1: true);
			m_starCrystalGroup.SetActiveSafely(_1: true);
			m_condensationAgainButton.gameObject.SetActiveSafely(_1: true);
			m_cancelButton.SetActiveSafely(_1: false);
			ConfigDataStarCrystalCondense configDataStarCrystalCondense = GameStaticVar.gamePlayer._0024wnD(_1, configDataDivineWeaponEnhanceUnitInfo.SlotType, _1);
			if (configDataStarCrystalCondense != null)
			{
				for (int j = 0; j < configDataStarCrystalCondense.NeedItems.Count; j++)
				{
					if (configDataStarCrystalCondense.NeedItems.get_Item(j).ItemType == ItemType.ItemType_Currency)
					{
						int count = configDataStarCrystalCondense.NeedItems.get_Item(j).Count;
						long num4 = PlayerContext.GamePlayer._0024ajD((CurrencyType)configDataStarCrystalCondense.NeedItems.get_Item(j).ItemId);
						if (count <= num4)
						{
							m_moneyValueText1.text = count.ToString();
						}
						else
						{
							m_moneyValueText1.text = UIUtility.AddColorTag(count.ToString(), Color.red);
						}
						break;
					}
				}
			}
			m_moneyIconImage2.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			int num5 = PlayerContext.GamePlayer._0024Qtd(_1, ItemType.ItemType_Material);
			if (num5 > 0)
			{
				m_moneyValueText2.text = $"{num5}/1";
			}
			else
			{
				m_moneyValueText2.text = string.Format("{0}/{1}", UIUtility.AddColorTag(num5.ToString(), Color.red), "1");
			}
		}
		else
		{
			m_moneyGroup.SetActiveSafely(_1: false);
			m_starCrystalGroup.SetActiveSafely(_1: false);
			m_condensationAgainButton.gameObject.SetActiveSafely(_1: false);
			m_cancelButton.SetActiveSafely(_1: true);
		}
		m_NewItem.ShowInfo(0);
		for (int k = 0; k < m_uiFxState.gameObject.transform.childCount; k++)
		{
			m_uiFxState.gameObject.transform.GetChild(k).SetActiveSafely(_1: false);
		}
		m_pgAnimator.enabled = false;
	}

	public void EnableInteract(bool _1)
	{
		if (_1)
		{
			if (m_condensationAgainButton.isActiveAndEnabled)
			{
				m_condensationAgainButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
			}
			if (m_cancelButton.isActiveAndEnabled)
			{
				m_cancelButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
			}
			m_saveButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
		}
		else
		{
			if (m_condensationAgainButton.isActiveAndEnabled)
			{
				m_condensationAgainButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Grey");
			}
			if (m_cancelButton.isActiveAndEnabled)
			{
				m_cancelButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Grey");
			}
			m_saveButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Grey");
		}
		m_bInteract = _1;
	}

	public void SetFocusState(ConfigDataStarCrystalInfo _1)
	{
		m_levelText.text = _1.Level.ToString();
		if (_1.Rarity == Rarity.Rarity_SSR)
		{
			m_stateQualityFrame.SetToUIStateExtra("SSR");
		}
		else if (_1.Rarity == Rarity.Rarity_SR)
		{
			m_stateQualityFrame.SetToUIStateExtra("SR");
		}
		else
		{
			m_stateQualityFrame.SetToUIStateExtra("R");
		}
	}

	public void InitialShow()
	{
		m_condensationResultGroup.GetComponent<CanvasGroup>().alpha = 0f;
		m_bInteract = true;
	}

	public IEnumerator StartShowProcess()
	{
		bool levelUp = false;
		if (m_iProgress == 0)
		{
			levelUp = true;
		}
		bool num = m_skipButton.isOn || m_iConsumeItemID <= 0 || m_crystalRandomLst.m_ItemList.Count <= 1;
		focusstart = true;
		EnableInteract(_1: false);
		if (levelUp)
		{
			m_valueProgressBar.fillAmount = 1f;
			m_valueText.text = "100%";
		}
		if (!num)
		{
			m_condensationResultGroup.GetComponent<CanvasGroup>().alpha = 1f;
			while (focusstart)
			{
				UpdateResPos(Time.smoothDeltaTime);
				yield return 0;
			}
		}
		else
		{
			yield return 0;
			RectTransform component = m_selCtrl.GetComponent<RectTransform>();
			RectTransform component2 = m_condensationResultGroup.GetComponent<RectTransform>();
			_ = component.rect.width;
			Vector3 position = component2.TransformPoint(component.localPosition);
			float x = m_rcviewport.InverseTransformPoint(position).x - m_viewportcenter.localPosition.x;
			component2.localPosition -= new Vector3(x, 0f, 0f);
			m_selCtrl.SetRes(_1: true);
			SetFocusState(m_selCtrl.mCfg);
			m_condensationResultGroup.GetComponent<CanvasGroup>().alpha = 1f;
			focusstart = false;
		}
		if (levelUp)
		{
			m_pgAnimator.enabled = true;
			m_uiFxState.SetToUIStateExtra("LevelUp");
			m_valueProgressBar.fillAmount = 1f;
		}
		else
		{
			m_uiFxState.SetToUIStateExtra("SelectedNormal");
			m_valueProgressBar.fillAmount = (float)m_iProgress / 100f;
			m_valueText.text = $"{m_iProgress}%";
		}
		yield return new WaitForSeconds(1f);
		m_selCtrl.ShowCrystal(m_iResID);
		SetFocusState(m_selCtrl.mCfg);
		m_valueText.text = $"{m_iProgress}%";
		m_showEndButton.SetActiveSafely(_1: true);
		if (levelUp)
		{
			m_uiRestate.SetToUIStateExtra("ItemUp");
		}
		else
		{
			m_uiRestate.SetToUIStateExtra("ItemNormal");
			m_valueProgressBar.fillAmount = (float)m_iProgress / 100f;
		}
		m_NewItem.ShowInfo(m_iResID);
		yield return new WaitForSeconds(0.5f);
		EnableInteract(_1: true);
		m_showEndButton.SetActiveSafely(_1: false);
		yield return 0;
	}

	private void OnShowEndCb()
	{
		m_uiFxState.SetActiveSafely(_1: false);
		m_showEndButton.SetActiveSafely(_1: false);
		EnableInteract(_1: true);
	}

	private void OnSkipAnimToggleValueChanged(bool _1)
	{
		if (LocalUserConfig.Instance.Data.StarCrystalCondenseResultSkipAnim != _1)
		{
			LocalUserConfig.Instance.Data.StarCrystalCondenseResultSkipAnim = _1;
			LocalUserConfig.Instance.Save();
		}
	}

	private void LateUpdate()
	{
	}

	public void UpdateResPos(float _1)
	{
		RectTransform component = m_condensationResultGroup.GetComponent<RectTransform>();
		foreach (StarCrystalRandomItemUIController item in m_crystalRandomLst.m_ItemList)
		{
			RectTransform component2 = item.GetComponent<RectTransform>();
			_ = component2.rect.width;
			Vector3 position = component.TransformPoint(component2.localPosition);
			float num = m_rcviewport.InverseTransformPoint(position).x - m_viewportcenter.localPosition.x;
			if (item == m_selCtrl)
			{
				float num2 = Mathf.Min(8f + Mathf.Abs(num) / movespdpart, 1400f) * _1;
				if (Mathf.Abs(num) < num2)
				{
					focusstart = false;
					component.localPosition -= new Vector3(num, 0f, 0f);
				}
				else if (num > 0f)
				{
					component.localPosition -= new Vector3(num2, 0f, 0f);
				}
				else
				{
					component.localPosition += new Vector3(num2, 0f, 0f);
				}
			}
			if (Mathf.Abs(num) < m_viewportcenter.rect.width)
			{
				item.SetRes(_1: true);
				SetFocusState(item.mCfg);
			}
			else
			{
				item.SetRes(_1: false);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_showEndButton.SetActiveSafely(_1: false);
		m_showEndButton.onClick.AddListener(OnShowEndCb);
		m_crystalRandomLst.Create(m_condensationResultGroup, m_condensationResultGroup.transform, m_gocrystal, 12);
		m_OldItem = GameObjectUtility.AddControllerToGameObject<StarCrystalResultItemInfoUIController>(m_goOld);
		m_NewItem = GameObjectUtility.AddControllerToGameObject<StarCrystalResultItemInfoUIController>(m_goNew);
		m_skipButton.onValueChanged.AddListener(OnSkipAnimToggleValueChanged);
	}
}
