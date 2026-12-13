using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldWorldClassicRewardPopPanelUICtrl : UIControllerBase
{
	private PointDescComponent m_pointDesc;

	private List<CommonUIStateController> m_contentItems = new List<CommonUIStateController>(4);

	private List<BagItem> m_bagItems = new List<BagItem>();

	[AutoBind("./Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Content/Item_01", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_item_01;

	[AutoBind("./Content/Item_02", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_item_02;

	[AutoBind("./Content/Item_03", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_item_03;

	[AutoBind("./Content/Item_04", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_item_04;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.SetActiveSafely(_1: false);
		m_contentItems.Add(m_item_01);
		m_contentItems.Add(m_item_02);
		m_contentItems.Add(m_item_03);
		m_contentItems.Add(m_item_04);
	}

	public void Show(GameObject _1, GameFunctionType _1)
	{
		if (!(_1 == null))
		{
			UpdateContent(_1);
			gameObject.SetActiveSafely(_1: true);
			RectTransform rectTransform = gameObject.transform as RectTransform;
			if (rectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
			UpdatePos(_1);
			if (m_pointDesc == null)
			{
				m_pointDesc = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
				m_pointDesc.SetGameObject(gameObject, _1: true, null, gameObject);
				m_pointDesc.EventOnClose += Hide;
			}
			m_pointDesc.ShowReturnBgImage(_1: true);
		}
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
		if (m_pointDesc != null)
		{
			m_pointDesc.ShowReturnBgImage(_1: false);
		}
	}

	private void UpdatePos(GameObject _1)
	{
		RectTransform component = _1.GetComponent<RectTransform>();
		RectTransform rectTransform = gameObject.transform as RectTransform;
		if (!(rectTransform == null) && !(component == null))
		{
			rectTransform.position = component.position;
			float num = component.rect.height * 0.5f;
			float height = rectTransform.rect.height;
			float width = rectTransform.rect.width;
			float y = num + 10f + rectTransform.pivot.y * height;
			float y2 = num + 10f + (1f - rectTransform.pivot.y) * height;
			Vector2 anchoredPosition = rectTransform.anchoredPosition + new Vector2(0f, y);
			RectTransform rectTransform2 = rectTransform.parent as RectTransform;
			float num2 = ((rectTransform2 != null) ? (rectTransform2.rect.height * 0.5f) : 540f);
			float num3 = ((rectTransform2 != null) ? (rectTransform2.rect.width * 0.5f) : 960f);
			if (anchoredPosition.y + (1f - rectTransform.pivot.y) * height > num2)
			{
				anchoredPosition = rectTransform.anchoredPosition - new Vector2(0f, y2);
			}
			if (anchoredPosition.y - rectTransform.pivot.y * height < 0f - num2)
			{
				anchoredPosition.y = 0f - num2 + rectTransform.pivot.y * height;
			}
			if (anchoredPosition.x - rectTransform.pivot.x * width < 0f - num3)
			{
				anchoredPosition.x = 0f - num3 + rectTransform.pivot.x * width;
			}
			if (anchoredPosition.x + (1f - rectTransform.pivot.x) * width > num3)
			{
				anchoredPosition.x = num3 - (1f - rectTransform.pivot.x) * width;
			}
			rectTransform.anchoredPosition = anchoredPosition;
		}
	}

	private void UpdateContent(GameFunctionType _1)
	{
		if (m_content == null)
		{
			return;
		}
		ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)_1);
		m_bagItems.Clear();
		if (configDataOldWorldClassicWeeklyRewardInfo != null)
		{
			foreach (int item in configDataOldWorldClassicWeeklyRewardInfo.TreasureBox)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBaseImp(item, m_bagItems, _1: false);
			}
		}
		for (int i = 0; i < m_contentItems.Count; i++)
		{
			CommonUIStateController commonUIStateController = m_contentItems.get_Item(i);
			CommonItemIconUIController commonItemIconUIController = commonUIStateController.GetComponentInChildren<CommonItemIconUIController>(includeInactive: true);
			if (commonItemIconUIController == null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
				if (asset != null)
				{
					Transform transform = commonUIStateController.transform.Find("Dummy");
					GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, transform);
					PrefabControllerCreater.CreateAllControllers(gameObject);
					commonItemIconUIController = gameObject.GetComponent<CommonItemIconUIController>();
					RectTransform rectTransform = commonItemIconUIController.transform as RectTransform;
					float num = (transform as RectTransform).rect.width / rectTransform.rect.width;
					commonItemIconUIController.transform.localScale = new Vector3(num, num, num);
				}
			}
			if (!(commonItemIconUIController == null))
			{
				if (i < m_bagItems.Count)
				{
					commonItemIconUIController.SetItemInfo(m_bagItems.get_Item(i), m_bagItems.get_Item(i).m_count > 0);
					commonItemIconUIController.RegisterDefaultItemClick();
					commonUIStateController.SetToUIStateExtra("Have");
				}
				else
				{
					commonUIStateController.SetToUIStateExtra("None");
				}
			}
		}
	}
}
