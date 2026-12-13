using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterAddExpUIController : UIControllerBase
{
	private Coroutine m_coroutine;

	private CharacterShowInfo m_characterShowInfo;

	private List<HeroExpItemUIController> m_itemLst = new List<HeroExpItemUIController>();

	private HeroExpItemUIController m_curExpBagItemCtrl;

	public int m_preUsedCount;

	private bool m_isShow;

	private int m_totalUseExpItemCount;

	private int m_heroLastLevel;

	private bool m_isFirstAddToLevelMax;

	private float m_heroLastPercent;

	private List<BagItem> m_curBagItems = new List<BagItem>();

	private Dictionary<BagItem, int> m_oneConsumeItems = new Dictionary<BagItem, int>();

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./Detail/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_expBarImage;

	[AutoBind("./Detail/ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expNumText;

	[AutoBind("./Detail/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvNumText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/LevelUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lvUpStateCtrl;

	[AutoBind("./Detail/ItemDummy1/ItemIconUI", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIcon1;

	[AutoBind("./Detail/ItemDummy2/ItemIconUI", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIcon2;

	[AutoBind("./Detail/ItemDummy3/ItemIconUI", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIcon3;

	[AutoBind("./Detail/ItemDummy4/ItemIconUI", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIcon4;

	[AutoBind("./Detail/OneLevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oneLevelUpButton;

	[AutoBind("./Detail/OneTimeUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oneTimeUpButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnReturn;

	public event Action<int, BagItem, int, Action> EventOnHeroAddExp;

	public event Action<int, List<BagItem>, Action> EventOnHeroBatchAddExp;

	public event Action<ItemType, int, int> EventOnShowItem;

	public void UpdateAddExpView(CharacterShowInfo _1)
	{
		m_characterShowInfo = _1;
		if (_1 == null)
		{
			Debug.LogError("in UpdateAddExpView, the info is null");
			return;
		}
		if (!m_isShow)
		{
			m_panelStateCtrl.SetToUIStateExtra("Show");
		}
		m_isShow = true;
		UpdateBasicInfo();
		m_heroLastLevel = m_characterShowInfo.m_info._0024fbC();
		int num = m_playerContext.GamePlayer._0024gPd(m_characterShowInfo.m_info._0024QeC());
		m_heroLastPercent = ((num != 0) ? ((float)m_characterShowInfo.m_info._0024bGd() / (float)num) : 0f);
		m_expBarImage.fillAmount = m_heroLastPercent;
		m_lvUpStateCtrl.SetActiveSafely(_1: false);
		ShowItemList();
	}

	public void UpdateAftExpAdd(CharacterShowInfo _1, bool _1 = true)
	{
		m_characterShowInfo = _1;
		if (_1 == null)
		{
			Debug.LogError("in UpdateAddExpView, the info is null");
			return;
		}
		if (m_characterShowInfo.m_info._0024fbC() - m_heroLastLevel > 0)
		{
			AudioPlayUtility.PlaySoundIndependently(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_UseHeroExpItemSound));
		}
		UpdateBasicInfo();
		int num = m_playerContext.GamePlayer._0024gPd(m_characterShowInfo.m_info._0024QeC());
		float num2 = ((num != 0) ? ((float)m_characterShowInfo.m_info._0024bGd() / (float)num) : 0f);
		if (gameObject.activeSelf & _1)
		{
			if (m_coroutine != null)
			{
				StopCoroutine(m_coroutine);
			}
			int num3 = m_characterShowInfo.m_info._0024fbC() - m_heroLastLevel;
			num3 = ((num3 < 5) ? num3 : 5);
			m_coroutine = StartCoroutine(UIUtility.AddProgressBar(m_expBarImage, m_heroLastPercent, num2, num3, 0.15f, ShowLevelUpEff));
		}
		else
		{
			m_expBarImage.fillAmount = m_heroLastPercent;
		}
		CheckIsFirstAddToLevelMa();
		m_heroLastLevel = m_characterShowInfo.m_info._0024fbC();
		m_heroLastPercent = num2;
		ShowItemList();
	}

	private void UpdateBasicInfo()
	{
		m_nameText.text = ConfigDataUtils._0024kGb(m_characterShowInfo.m_confInfo.NameStrKey);
		m_lvNumText.text = $"<size=75>{m_characterShowInfo.m_info._0024fbC()}</size>/{m_playerContext.GamePlayer._0024hPd(m_characterShowInfo.m_info._0024QeC())}";
		m_expNumText.text = m_characterShowInfo.m_info._0024bGd() + "/" + m_playerContext.GamePlayer._0024gPd(m_characterShowInfo.m_info._0024QeC());
		m_headIcon.sprite = AssetUtility.GetSprite(m_characterShowInfo.m_confInfo.GetCharacterHeadIconPath());
		m_oneLevelUpButton.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterAddExpLevelUP, _1: false));
		m_oneTimeUpButton.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterAddExpLevelUPMax, _1: false));
	}

	private void ShowItemList()
	{
		Dictionary<int, ConfigDataItemInfo>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().Values;
		List<ConfigDataItemInfo> list = new List<ConfigDataItemInfo>();
		foreach (ConfigDataItemInfo item in values)
		{
			if (item.FunType == ItemFunType.ItemFunType_AddCharacterExp)
			{
				list.Add(item);
			}
		}
		list.Sort((ConfigDataItemInfo configDataItemInfo2, ConfigDataItemInfo configDataItemInfo3) => configDataItemInfo2.Rarity - configDataItemInfo3.Rarity);
		m_curBagItems.Clear();
		GameObject[] array = new GameObject[4] { m_itemIcon1, m_itemIcon2, m_itemIcon3, m_itemIcon4 };
		for (int num = 0; num < array.Length; num++)
		{
			GameObject gameObject = array[num];
			if (num < list.Count)
			{
				gameObject.SetActiveSafely(_1: true);
				HeroExpItemUIController heroExpItemUIController = null;
				if (num < m_itemLst.Count)
				{
					heroExpItemUIController = m_itemLst.get_Item(num);
				}
				else
				{
					heroExpItemUIController = GameObjectUtility.AddControllerToGameObject<HeroExpItemUIController>(gameObject);
					heroExpItemUIController.OnItemPointDown += OnExpItemDown;
					heroExpItemUIController.OnItemPointUp += ItemPointUp;
					heroExpItemUIController.EventOnLongPress += LongAddExpTick;
					m_itemLst.Add(heroExpItemUIController);
				}
				ConfigDataItemInfo configDataItemInfo = list.get_Item(num);
				BagItem bagItem = m_playerContext.GamePlayer._0024KcD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
				heroExpItemUIController.InitItem(configDataItemInfo.ID, configDataItemInfo.ItemType, bagItem);
				if (bagItem != null)
				{
					m_curBagItems.Add(bagItem);
				}
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	private void ShowLevelUpEff()
	{
		m_lvUpStateCtrl.SetToUIStateExtra("Show");
	}

	public void SetCurBagItemCtrlUp()
	{
		foreach (HeroExpItemUIController item in m_itemLst)
		{
			item.m_isPointDown = false;
		}
	}

	private void CheckIsFirstAddToLevelMa()
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = m_characterShowInfo.m_info._0024fbC();
		int num2 = obj.GamePlayer._0024hPd(m_characterShowInfo.m_info._0024QeC());
		if (num2 == num && m_heroLastLevel < num2)
		{
			m_isFirstAddToLevelMax = true;
		}
	}

	private void ItemPointUp(HeroExpItemUIController _1, int _1)
	{
		if (!(m_curExpBagItemCtrl != _1))
		{
			OnAddExpFinishedSendReq(_1);
		}
	}

	private void LongAddExpTick(HeroExpItemUIController _1, int _1)
	{
		if (!Singleton<GuideManager>.Instance.isGuiding)
		{
			if (m_isFirstAddToLevelMax)
			{
				_1.SetDelayTime(1.5f);
				m_isFirstAddToLevelMax = false;
			}
			else
			{
				OnAddExpFinishedSendReq(_1, _1: true);
			}
		}
	}

	private void OnExpItemDown(HeroExpItemUIController _1)
	{
		m_isFirstAddToLevelMax = false;
		m_preUsedCount = 0;
		if (!(m_curExpBagItemCtrl != null) || !m_curExpBagItemCtrl.m_isPointDown || !(m_curExpBagItemCtrl != _1))
		{
			m_curExpBagItemCtrl = _1;
		}
	}

	private void OnAddExpFinishedSendReq(int _1, bool _1 = false)
	{
		m_totalUseExpItemCount = _1;
		if (m_curExpBagItemCtrl == null)
		{
			SetCurBagItemCtrlUp();
		}
		else if (m_curExpBagItemCtrl.BagItem == null || m_curExpBagItemCtrl.BagItem.m_count == 0)
		{
			SetCurBagItemCtrlUp();
			if (EventOnShowItem != null && m_preUsedCount == 0)
			{
				EventOnShowItem(m_curExpBagItemCtrl.ItemType, m_curExpBagItemCtrl.ItemId, 1);
			}
			m_preUsedCount = 0;
		}
		else
		{
			CheckItemUse();
			m_preUsedCount = m_totalUseExpItemCount;
			if (!CanExpItemUse(m_characterShowInfo.m_info._0024fbC(), m_characterShowInfo.m_info._0024bGd()))
			{
				SetCurBagItemCtrlUp();
			}
			else
			{
				OnHerAddExp();
			}
		}
	}

	private void CheckItemUse()
	{
		if (m_curExpBagItemCtrl == null)
		{
			return;
		}
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(m_characterShowInfo.m_info._0024QeC());
		int  = 0;
		if (staticActor._0024HGd(out ))
		{
			while (m_totalUseExpItemCount > 1 && staticActor._0024GGd(m_curExpBagItemCtrl.BagItem.m_type, m_curExpBagItemCtrl.BagItem.m_itemId, m_totalUseExpItemCount))
			{
				m_totalUseExpItemCount--;
			}
		}
	}

	private void OnHerAddExp()
	{
		if (EventOnHeroAddExp != null)
		{
			EventOnHeroAddExp(m_characterShowInfo.m_info._0024QeC(), m_curExpBagItemCtrl.BagItem, m_totalUseExpItemCount, () =>
			{
			});
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_quitButton.onClick.AddListener(CloseAddExpPanel);
		m_oneLevelUpButton.onClick.AddListener(OnOneLevelUpCb);
		m_oneTimeUpButton.onClick.AddListener(OnOneTimeUCb);
	}

	private void CloseAddExpPanel()
	{
		UIUtility.SetUIStatePlay(m_panelStateCtrl, "Close", () =>
		{
			if (EventOnReturn != null)
			{
				EventOnReturn();
			}
		}, _1: true);
		if (m_coroutine != null)
		{
			StopCoroutine(m_coroutine);
		}
		m_isShow = false;
		m_curExpBagItemCtrl = null;
		m_isFirstAddToLevelMax = false;
	}

	private bool CanExpItemUse(int _1, int _1)
	{
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(m_characterShowInfo.m_info._0024QeC());
		if (CanAddExp())
		{
			if (staticActor._0024GGd(m_curExpBagItemCtrl.BagItem.m_type, m_curExpBagItemCtrl.BagItem.m_itemId, m_totalUseExpItemCount))
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Character_AddExp_tip1), OnHerAddExp, null);
				return false;
			}
			return true;
		}
		m_totalUseExpItemCount = 1;
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterAddExpTip1), OnHerAddExp, null);
		return false;
	}

	private bool CanAddExp(bool _1 = false)
	{
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(m_characterShowInfo.m_info._0024QeC());
		int _2 = 0;
		bool flag = staticActor._0024HGd(out _2);
		if (!flag & _1)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterFullLevel));
		}
		return flag;
	}

	private void OnOneLevelUpCb()
	{
		if (CanAddExp(_1: true))
		{
			int num = m_playerContext.GamePlayer._0024gPd(m_characterShowInfo.m_info._0024QeC()) - m_characterShowInfo.m_info._0024bGd();
			GetLevelUpExp(num, ref m_oneConsumeItems);
			BatchHeroExp();
		}
	}

	private void OnOneTimeUCb()
	{
		if (CanAddExp(_1: true))
		{
			int fullLevelExp = GetFullLevelExp();
			GetLevelUpExp(fullLevelExp, ref m_oneConsumeItems);
			BatchHeroExp();
		}
	}

	private void BatchHeroExp()
	{
		if (m_characterShowInfo.m_info._0024hGd() == m_characterShowInfo.m_info._0024fbC())
		{
			CommonUtility.ShowErrorCodeStringInfo(3234);
			return;
		}
		List<BagItem> list = new List<BagItem>();
		foreach (KeyValuePair<BagItem, int> oneConsumeItem in m_oneConsumeItems)
		{
			BagItem bagItem = oneConsumeItem.Key._0024bCd();
			bagItem.m_count = oneConsumeItem.Value;
			list.Add(bagItem);
		}
		if (EventOnHeroBatchAddExp != null)
		{
			EventOnHeroBatchAddExp(m_characterShowInfo.m_info._0024QeC(), list, null);
		}
	}

	private int GetFullLevelExp()
	{
		int num = m_characterShowInfo.m_info._0024hGd();
		int num2 = m_playerContext.GamePlayer._0024gPd(m_characterShowInfo.m_info._0024QeC()) - m_characterShowInfo.m_info._0024bGd();
		m_playerContext.GamePlayer._0024hPd(m_characterShowInfo.m_info._0024QeC());
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo())
		{
			if (item.Value.ID > m_characterShowInfo.m_info._0024fbC() && item.Value.ID < num)
			{
				num2 += item.Value.Exp;
			}
		}
		return num2;
	}

	private void GetLevelUpExp(int _1, ref Dictionary<BagItem, int> _1)
	{
		_1.Clear();
		foreach (BagItem curBagItem in m_curBagItems)
		{
			int oneItemExp = GetOneItemExp(curBagItem.ItemConfig, curBagItem.m_count);
			if (_1 < oneItemExp)
			{
				int oneItemExp2 = GetOneItemExp(curBagItem.ItemConfig);
				int value = _1 / oneItemExp2 + 1;
				_1.Add(curBagItem, value);
				break;
			}
			_1.Add(curBagItem, curBagItem.m_count);
			_1 -= oneItemExp;
		}
	}

	private int GetOneItemExp(ConfigDataItemInfo _1, int _1 = 1)
	{
		if (_1.FunParams.Count == 0)
		{
			return 0;
		}
		return _1.FunParams.get_Item(0) * _1;
	}
}
