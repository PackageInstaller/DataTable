using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropertySuHunCtrl : UIControllerBase
{
	private List<Image> m_propImgList = new List<Image>();

	private List<CommonUIStateController> m_propCtrlList = new List<CommonUIStateController>();

	[AutoBind("./SuHunPropGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_suhunGroup;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	protected override void OnBindFiledsCompleted()
	{
		Transform child = m_suhunGroup.GetChild(0);
		for (int i = 0; i < 4; i++)
		{
			Transform transform = ((i >= m_suhunGroup.childCount) ? GameObjectUtility.CloneGameObject(child.gameObject, m_suhunGroup).transform : m_suhunGroup.GetChild(i));
			m_propImgList.Add(transform.Find("IconImage").GetComponent<Image>());
			m_propCtrlList.Add(transform.GetComponent<CommonUIStateController>());
		}
	}

	public static void SuHunItemFillPropGroup(CommonItemIconUIController _1, List<int> _1, List<int> _1, bool _1 = false)
	{
		if (null == _1)
		{
			return;
		}
		_1.m_suHunDummy.SetActiveSafely(_1: true);
		if (_1.BagItem is SoulItemInfo soulItemInfo && !(null == _1.m_suHunDummy))
		{
			PropertySuHunCtrl propertySuHunCtrl = _1.m_suHunDummy.GetComponentInChildren<PropertySuHunCtrl>();
			if (null == propertySuHunCtrl)
			{
				Transform transform = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SuHunItemIconUIPrefab.prefab"), _1.m_suHunDummy.transform).transform;
				transform.localScale = Vector3.one;
				RectTransform obj = transform as RectTransform;
				obj.pivot = new Vector2(0.5f, 0.5f);
				obj.anchorMin = Vector2.zero;
				obj.anchorMax = Vector2.one;
				obj.offsetMin = Vector2.zero;
				obj.offsetMax = Vector2.zero;
				propertySuHunCtrl = GameObjectUtility.AddControllerToGameObject<PropertySuHunCtrl>(transform.gameObject);
			}
			propertySuHunCtrl.UpdateInfo(soulItemInfo, _1, _1, _1);
		}
	}

	private void UpdateInfo(SoulItemInfo _1, List<int> _1, List<int> _1, bool _1 = false)
	{
		m_selectObj.SetActiveSafely(_1);
		for (int i = 0; i < _1.AdvanceProperties.Count && i < m_propCtrlList.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _1.AdvanceProperties.get_Item(i);
			bool flag = _1?.Contains((int)commonPropertyInfo.Id) ?? false;
			bool flag2 = _1?.Contains((int)commonPropertyInfo.Id) ?? false;
			UIUtility.SetCharacterPropImg(m_propImgList.get_Item(i), commonPropertyInfo.Id);
			CommonUIStateController commonUIStateController = m_propCtrlList.get_Item(i);
			string text;
			if (flag)
			{
				text = "Light";
			}
			else
			{
				text = (flag2 ? "Blue" : "Normal");
			}
			commonUIStateController.SetToUIStateExtra(text);
		}
	}
}
