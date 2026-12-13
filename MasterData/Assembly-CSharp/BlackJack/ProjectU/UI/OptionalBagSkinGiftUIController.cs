using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OptionalBagSkinGiftUIController : UIControllerBase
{
	public class ComparerTreasureId : IComparer<int>
	{
		public int Compare(int _1, int _1)
		{
			ConfigDataOptionalSkinTreasuresTag configDataOptionalSkinTreasuresTag = ConfigDataLoader.Instance.GetConfigDataOptionalSkinTreasuresTag(_1);
			ConfigDataOptionalSkinTreasuresTag configDataOptionalSkinTreasuresTag2 = ConfigDataLoader.Instance.GetConfigDataOptionalSkinTreasuresTag(_1);
			int num = configDataOptionalSkinTreasuresTag.SortId - configDataOptionalSkinTreasuresTag2.SortId;
			if (num != 0)
			{
				return num;
			}
			bool flag = IsSkinCoupon(configDataOptionalSkinTreasuresTag.CharacterSkinId);
			bool flag2 = IsSkinCoupon(configDataOptionalSkinTreasuresTag2.CharacterSkinId);
			if (flag && !flag2)
			{
				return -1;
			}
			if (!flag & flag2)
			{
				return 1;
			}
			return configDataOptionalSkinTreasuresTag.ID - configDataOptionalSkinTreasuresTag2.ID;
		}

		private bool IsSkinCoupon(int _1)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo != null)
			{
				return configDataItemInfo.ItemType == ItemType.ItemType_Currency;
			}
			return false;
		}
	}

	public Action ActionOnClose;

	public Action<List<int>> ActionOnConfirm;

	public Action<ConfigDataCharacterSkinInfo> ActionOnPreView;

	public Action<ConfigDataCharacterSkillEffectInfo> ActionOnPreViewSkillEffect;

	private bool m_readOnlyMode;

	private bool m_resetPos;

	private BagItem m_treasureBoxBagItem;

	private ConfigDataTreasureBoxItemInfo m_treasureBoxItemInfo;

	private Dictionary<int, int> m_skinId2ItemId = new Dictionary<int, int>();

	private Dictionary<string, HashSet<int>> m_selectSkinMap = new Dictionary<string, HashSet<int>>();

	private Dictionary<string, List<int>> m_skinTagMap = new Dictionary<string, List<int>>();

	private Dictionary<string, UTuple<int, Vector2>> m_skinTagScrollPosMap = new Dictionary<string, UTuple<int, Vector2>>();

	private GameObjectPool<SkinItemTagUIController> m_tagCtrlPool = new GameObjectPool<SkinItemTagUIController>();

	private GameObjectPool<CharacterSkinItemUIController> m_skinItemCtrlPool;

	private GameObjectPool<BagSkinGiftMoneyItemUIController> m_moneyItemCtrlPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmBtnState;

	[AutoBind("./Detail/SelectGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectCountText;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_skinItemsRoot;

	[AutoBind("./Detail/ToggleScrollView/Viewport/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tagItemRoot;

	[AutoBind("./Detail/ToggleScrollView/Viewport/ToggleGroup/AnniversaryToggle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tagItemProto;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectCountTip;

	[AutoBind("./Detail/SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectGroup;

	private int TotalSelectedCount => m_selectSkinMap.Values.SelectMany((HashSet<int> result) => result).Count();

	private SkinItemTagUIController SelectTagCtrl => m_tagCtrlPool.GetList().FirstOrDefault((SkinItemTagUIController skinItemTagUIController) => skinItemTagUIController.IsSelect);

	private GameObjectPool<CharacterSkinItemUIController> SkinItemCtrlPool
	{
		get
		{
			if (m_skinItemCtrlPool == null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterSkinItemResPath);
				m_skinItemCtrlPool = new GameObjectPool<CharacterSkinItemUIController>();
				m_skinItemCtrlPool.Setup(asset, m_skinItemsRoot.parent.gameObject);
			}
			return m_skinItemCtrlPool;
		}
	}

	private GameObjectPool<BagSkinGiftMoneyItemUIController> MoneyItemCtrlPool
	{
		get
		{
			if (m_moneyItemCtrlPool == null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterSkinCurrencyItemResPath);
				m_moneyItemCtrlPool = new GameObjectPool<BagSkinGiftMoneyItemUIController>();
				m_moneyItemCtrlPool.Setup(asset, m_skinItemsRoot.parent.gameObject);
			}
			return m_moneyItemCtrlPool;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tagCtrlPool.Setup(m_tagItemProto, m_tagItemRoot);
		m_tagItemProto.SetActiveSafely(_1: false);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_bgBtn.AddClickListener(OnCloseBtnClick);
		m_confirmBtn.AddClickListener(OnConfirmBtnClick);
	}

	public void ShowUI(BagItem _1, bool _1, bool _1)
	{
		if (_1 == null)
		{
			Debug.LogError("treasureBoxBagItem == null:");
			return;
		}
		m_treasureBoxItemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(_1.m_itemId);
		if (m_treasureBoxItemInfo == null)
		{
			Debug.LogError("treasureBoxItemCfg == null:" + _1.m_itemId);
			return;
		}
		m_readOnlyMode = _1;
		if (_1)
		{
			m_selectSkinMap.Clear();
		}
		m_selectCountTip.SetTextSafely(string.Format(StringTableId.StringTableId_SkinGiftTip1.GetString(), m_treasureBoxItemInfo.SelectCount));
		bool flag = _1 || (m_treasureBoxBagItem != null && _1.m_itemId != m_treasureBoxBagItem.m_itemId);
		if (flag)
		{
			m_selectSkinMap.Clear();
			m_skinTagScrollPosMap.Clear();
			m_tagCtrlPool.GetList().ForEach((SkinItemTagUIController skinItemTagUIController2) =>
			{
				skinItemTagUIController2.UpdateSelectState(_1: false);
			});
		}
		m_treasureBoxBagItem = _1;
		m_skinId2ItemId.Clear();
		m_skinTagMap.Clear();
		List<string> list = new List<string>();
		int[] optionalSkinTreasureTags = ((ClientConfigDataLoader)ConfigDataLoader.Instance).GetOptionalSkinTreasureTags(_1.m_itemId);
		if (optionalSkinTreasureTags != null && optionalSkinTreasureTags.Length != 0)
		{
			foreach (int item in optionalSkinTreasureTags.OrderBy((int result) => result, new ComparerTreasureId()))
			{
				ConfigDataOptionalSkinTreasuresTag configDataOptionalSkinTreasuresTag = ConfigDataLoader.Instance.GetConfigDataOptionalSkinTreasuresTag(item);
				if (configDataOptionalSkinTreasuresTag == null)
				{
					continue;
				}
				if (m_skinTagMap.ContainsKey(configDataOptionalSkinTreasuresTag.TagName))
				{
					m_skinTagMap.get_Item(configDataOptionalSkinTreasuresTag.TagName).Add(configDataOptionalSkinTreasuresTag.CharacterSkinId);
				}
				else
				{
					list.Add(configDataOptionalSkinTreasuresTag.TagName);
					m_skinTagMap.Add(configDataOptionalSkinTreasuresTag.TagName, new List<int> { configDataOptionalSkinTreasuresTag.CharacterSkinId });
				}
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataOptionalSkinTreasuresTag.CharacterSkinId);
				if (configDataItemInfo != null && configDataItemInfo.FunParams.Count > 0 && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin)
				{
					ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataItemInfo.FunParams.get_Item(0));
					if (configDataCharacterSkinInfo != null)
					{
						m_skinId2ItemId.set_Item(configDataCharacterSkinInfo.ID, configDataOptionalSkinTreasuresTag.CharacterSkinId);
					}
					else
					{
						Debug.LogError("confSkin == null for itemId:" + configDataOptionalSkinTreasuresTag.CharacterSkinId);
					}
				}
			}
		}
		else
		{
			Debug.LogError("optionalTagCfgIds == null || optionalTagCfgIds.Length == 0:" + _1.m_itemId);
		}
		string text = ((SelectTagCtrl != null) ? SelectTagCtrl.TagName : list.get_Item(0));
		m_tagCtrlPool.Deactive();
		foreach (string item2 in list)
		{
			SkinItemTagUIController skinItemTagUIController = m_tagCtrlPool.Allocate();
			m_selectSkinMap.TryGetValue(item2, out var value);
			skinItemTagUIController.UpdateTag(value?.Count ?? 0, text == item2, item2);
			skinItemTagUIController.ActionOnTagSelect = OnTagToggleSwitch;
		}
		RectTransform component = m_tagItemRoot.GetComponent<RectTransform>();
		component.anchoredPosition = (flag ? new Vector2(0f, component.anchoredPosition.y) : component.anchoredPosition);
		m_resetPos |= _1;
		m_skinTagScrollPosMap.TryGetValue(text, out var value2);
		UpdateSkinItems(text, value2, m_resetPos);
		UpdateSelectCountText();
		m_resetPos = false;
		m_mainState.SetToUIStateExtra("Show");
		m_confirmBtn.SetActiveSafely(!_1);
		m_selectGroup.SetActiveSafely(!_1);
	}

	public void CloseUI(Action _1 = null)
	{
		m_selectSkinMap.Clear();
		m_skinTagScrollPosMap.Clear();
		m_skinId2ItemId.Clear();
		m_skinTagMap.Clear();
		m_tagCtrlPool.GetList().ForEach((SkinItemTagUIController skinItemTagUIController) =>
		{
			skinItemTagUIController.UpdateSelectState(_1: false);
		});
		m_resetPos = true;
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnTagToggleSwitch(string _1)
	{
		if (!m_skinTagScrollPosMap.TryGetValue(SelectTagCtrl.TagName, out var value))
		{
			m_skinTagScrollPosMap.Add(SelectTagCtrl.TagName, new UTuple<int, Vector2>(0, m_skinItemsRoot.anchoredPosition));
		}
		else
		{
			m_skinTagScrollPosMap.set_Item(SelectTagCtrl.TagName, new UTuple<int, Vector2>(0, m_skinItemsRoot.anchoredPosition));
		}
		foreach (SkinItemTagUIController item in m_tagCtrlPool.GetList())
		{
			if (item.isActiveAndEnabled)
			{
				if (item.TagName == _1)
				{
					item.UpdateSelectState(_1: true);
				}
				else
				{
					item.UpdateSelectState(_1: false);
				}
			}
		}
		m_skinTagScrollPosMap.TryGetValue(_1, out value);
		UpdateSkinItems(_1, value);
	}

	private void UpdateSkinItems(string _1, UTuple<int, Vector2> _1, bool _1 = false)
	{
		if (!m_skinTagMap.TryGetValue(_1, out var value))
		{
			Debug.LogError("m_skinTagMap not contain " + _1);
			return;
		}
		m_selectSkinMap.TryGetValue(SelectTagCtrl.TagName, out var value2);
		SkinItemCtrlPool.Deactive();
		MoneyItemCtrlPool.Deactive();
		for (int i = 0; i < value.Count; i++)
		{
			int itemId = value.get_Item(i);
			bool flag = value2?.Contains(itemId) ?? false;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemId);
			if (configDataItemInfo == null)
			{
				continue;
			}
			ItemInfo itemInfo = m_treasureBoxItemInfo.Items.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == itemId);
			if (itemInfo == null)
			{
				continue;
			}
			bool _2;
			if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
			{
				BagSkinGiftMoneyItemUIController bagSkinGiftMoneyItemUIController = MoneyItemCtrlPool.Allocate(out _2, m_skinItemsRoot.gameObject);
				if (_2)
				{
					bagSkinGiftMoneyItemUIController.EventOnItemClick += OnMoneyItemCtrlOnEventOnItemClick;
					bagSkinGiftMoneyItemUIController.EventOnWatchClick += OnWatchSkillEffectItem;
				}
				BagItem bagItem = new BagItem
				{
					m_type = itemInfo.ItemType,
					m_itemId = itemInfo.ItemId,
					m_count = itemInfo.Count
				};
				bagSkinGiftMoneyItemUIController.ShowView(bagItem);
				bagSkinGiftMoneyItemUIController.SetSelect(flag);
			}
			else
			{
				if (configDataItemInfo.FunParams.Count <= 0)
				{
					continue;
				}
				if (configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin)
				{
					ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataItemInfo.FunParams.get_Item(0));
					if (configDataCharacterSkinInfo != null)
					{
						CharacterSkinItemUIController characterSkinItemUIController = SkinItemCtrlPool.Allocate(out _2, m_skinItemsRoot.gameObject);
						if (_2)
						{
							characterSkinItemUIController.EventOnItemClick += OnSelectSkinItem;
							characterSkinItemUIController.EventOnWatchClick += OnPreviewSkinItem;
						}
						bool flag2 = false;
						bool flag3 = false;
						IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(configDataCharacterSkinInfo.OwnCharShowInfo.OwnerCharId);
						flag2 = GameStaticVar.gamePlayer._0024MhD(configDataCharacterSkinInfo.ID);
						if (staticActor != null)
						{
							flag3 = staticActor._0024ReC() == configDataCharacterSkinInfo.ID;
						}
						characterSkinItemUIController.ShowGiftItem(configDataCharacterSkinInfo, flag2, flag3);
						characterSkinItemUIController.SetSelect2(flag);
					}
				}
				else
				{
					if (configDataItemInfo.FunType != ItemFunType.ItemFunType_AddSkillEffect)
					{
						continue;
					}
					ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(configDataItemInfo.FunParams.get_Item(0));
					if (configDataCharacterSkillEffectInfo == null)
					{
						Debug.LogError("GetConfigDataCharacterSkillEffectInfo failed for FunParams:" + configDataItemInfo.FunParams.get_Item(0) + " itemId:" + itemId);
						continue;
					}
					BagSkinGiftMoneyItemUIController bagSkinGiftMoneyItemUIController2 = MoneyItemCtrlPool.Allocate(out _2, m_skinItemsRoot.gameObject);
					if (_2)
					{
						bagSkinGiftMoneyItemUIController2.EventOnItemClick += OnMoneyItemCtrlOnEventOnItemClick;
						bagSkinGiftMoneyItemUIController2.EventOnWatchClick += OnWatchSkillEffectItem;
					}
					BagItem bagItem2 = new BagItem
					{
						m_type = itemInfo.ItemType,
						m_itemId = itemInfo.ItemId,
						m_count = itemInfo.Count
					};
					bagSkinGiftMoneyItemUIController2.ShowSkillEffectView(bagItem2, configDataCharacterSkillEffectInfo);
					bagSkinGiftMoneyItemUIController2.SetSelect(flag);
				}
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_skinItemsRoot);
		m_skinItemsRoot.anchoredPosition = ((!_1 && _1 != null) ? _1.Item2 : new Vector2(0f, m_skinItemsRoot.anchoredPosition.y));
	}

	private void UpdateSelectCountText()
	{
		int num = m_skinTagMap.Values.SelectMany((List<int> result) => result).Count();
		m_selectCountText.SetTextSafely($"{TotalSelectedCount}/{num}");
		bool flag = TotalSelectedCount == m_treasureBoxItemInfo.SelectCount;
		m_confirmBtn.interactable = flag;
		m_confirmBtnState.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnClose != null)
		{
			ActionOnClose();
		}
	}

	private void OnMoneyItemCtrlOnEventOnItemClick(BagSkinGiftMoneyItemUIController _1)
	{
		if (!m_readOnlyMode && m_treasureBoxItemInfo != null)
		{
			if (!m_selectSkinMap.ContainsKey(SelectTagCtrl.TagName))
			{
				m_selectSkinMap.Add(SelectTagCtrl.TagName, new HashSet<int>());
			}
			if (_1.IsSelect)
			{
				_1.SetSelect(_1: false);
				m_selectSkinMap.get_Item(SelectTagCtrl.TagName).Remove(_1.m_bagItem.m_itemId);
			}
			else if (TotalSelectedCount < m_treasureBoxItemInfo.SelectCount)
			{
				m_selectSkinMap.get_Item(SelectTagCtrl.TagName).Add(_1.m_bagItem.m_itemId);
				_1.SetSelect(_1: true);
			}
			if (SelectTagCtrl != null)
			{
				SelectTagCtrl.UpdateSelectCount(m_selectSkinMap.get_Item(SelectTagCtrl.TagName).Count);
			}
			UpdateSelectCountText();
		}
	}

	private void OnSelectSkinItem(CharacterSkinItemUIController _1)
	{
		if (_1.IsGet || m_readOnlyMode || m_treasureBoxItemInfo == null)
		{
			return;
		}
		if (!m_selectSkinMap.ContainsKey(SelectTagCtrl.TagName))
		{
			m_selectSkinMap.Add(SelectTagCtrl.TagName, new HashSet<int>());
		}
		int num = (m_skinId2ItemId.ContainsKey(_1.SkinConf.ID) ? m_skinId2ItemId.get_Item(_1.SkinConf.ID) : 0);
		if (num == 0)
		{
			Debug.LogError("itemId == 0 for skinId:" + _1.SkinConf.ID);
			return;
		}
		if (_1.IsSelect)
		{
			_1.SetSelect2(_1: false);
			m_selectSkinMap.get_Item(SelectTagCtrl.TagName).Remove(num);
		}
		else if (TotalSelectedCount < m_treasureBoxItemInfo.SelectCount)
		{
			m_selectSkinMap.get_Item(SelectTagCtrl.TagName).Add(num);
			_1.SetSelect2(_1: true);
		}
		if (SelectTagCtrl != null)
		{
			SelectTagCtrl.UpdateSelectCount(m_selectSkinMap.get_Item(SelectTagCtrl.TagName).Count);
		}
		UpdateSelectCountText();
	}

	private void OnPreviewSkinItem(CharacterSkinItemUIController _1)
	{
		if (!m_skinTagScrollPosMap.TryGetValue(SelectTagCtrl.TagName, out var _))
		{
			m_skinTagScrollPosMap.Add(SelectTagCtrl.TagName, new UTuple<int, Vector2>(0, m_skinItemsRoot.anchoredPosition));
		}
		else
		{
			m_skinTagScrollPosMap.set_Item(SelectTagCtrl.TagName, new UTuple<int, Vector2>(0, m_skinItemsRoot.anchoredPosition));
		}
		if (ActionOnPreView != null)
		{
			ActionOnPreView(_1.SkinConf);
		}
	}

	private void OnWatchSkillEffectItem(BagSkinGiftMoneyItemUIController _1)
	{
		if (!m_skinTagScrollPosMap.TryGetValue(SelectTagCtrl.TagName, out var _))
		{
			m_skinTagScrollPosMap.Add(SelectTagCtrl.TagName, new UTuple<int, Vector2>(0, m_skinItemsRoot.anchoredPosition));
		}
		else
		{
			m_skinTagScrollPosMap.set_Item(SelectTagCtrl.TagName, new UTuple<int, Vector2>(0, m_skinItemsRoot.anchoredPosition));
		}
		if (ActionOnPreViewSkillEffect != null)
		{
			ActionOnPreViewSkillEffect(_1.SkillEffectConf);
		}
	}

	private void OnConfirmBtnClick()
	{
		if (ActionOnConfirm == null)
		{
			return;
		}
		List<int> idxList = new List<int>();
		List<int> list = m_selectSkinMap.Values.SelectMany((HashSet<int> result) => result).ToList();
		foreach (int itemId in list)
		{
			int item = m_treasureBoxItemInfo.Items.FindIndex((ItemInfo itemInfo) => itemInfo.ItemId == itemId);
			idxList.Add(item);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item2 in list)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2);
			if (configDataItemInfo == null)
			{
				continue;
			}
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin && configDataItemInfo.FunParams.Count > 0)
			{
				ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataItemInfo.FunParams.get_Item(0));
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCharacterSkinInfo.OwnCharShowInfo.OwnerCharId);
				stringBuilder.Append((configDataCharacterInfo != null) ? configDataCharacterInfo.Name : " ");
				stringBuilder.Append("<color=red>");
				stringBuilder.Append(configDataItemInfo.ItemName);
				stringBuilder.Append("</color>");
				stringBuilder.Append("、");
			}
			else if (configDataItemInfo.FunType == ItemFunType.ItemFunType_AddSkillEffect && configDataItemInfo.FunParams.Count > 0)
			{
				ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(configDataItemInfo.FunParams.get_Item(0));
				if (configDataCharacterSkillEffectInfo != null)
				{
					ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCharacterSkillEffectInfo.CharId);
					stringBuilder.Append((configDataCharacterInfo2 != null) ? configDataCharacterInfo2.Name : " ");
				}
				else
				{
					Debug.LogError("GetConfigDataCharacterSkillEffectInfo failed for FunParams:" + configDataItemInfo.FunParams.get_Item(0) + " itemId:" + item2);
				}
				stringBuilder.Append("<color=red>");
				stringBuilder.Append(configDataItemInfo.ItemName);
				stringBuilder.Append("</color>");
				stringBuilder.Append("、");
			}
			else
			{
				stringBuilder.Append("<color=red>");
				stringBuilder.Append(configDataItemInfo.ItemName);
				stringBuilder.Append("</color>");
				stringBuilder.Append("、");
			}
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		MessageBox.Show(string.Format(StringTableId.StringTableId_OptionalBagSkinConfirmTip.GetString(), stringBuilder), () =>
		{
			ActionOnConfirm(idxList);
		}, null);
	}
}
