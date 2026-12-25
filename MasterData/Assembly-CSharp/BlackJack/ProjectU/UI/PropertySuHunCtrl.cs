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

	public static void SuHunItemFillPropGroup(CommonItemIconUIController p1, List<int> p2, List<int> p3, bool p4 = false)
	{
		if (null == p1)
		{
			return;
		}
		p1.m_suHunDummy.SetActiveSafely(p2: true);
		if (p1.BagItem is SoulItemInfo p5 && !(null == p1.m_suHunDummy))
		{
			PropertySuHunCtrl propertySuHunCtrl = p1.m_suHunDummy.GetComponentInChildren<PropertySuHunCtrl>();
			if (null == propertySuHunCtrl)
			{
				Transform transform = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SuHunItemIconUIPrefab.prefab"), p1.m_suHunDummy.transform).transform;
				transform.localScale = Vector3.one;
				RectTransform obj = transform as RectTransform;
				obj.pivot = new Vector2(0.5f, 0.5f);
				obj.anchorMin = Vector2.zero;
				obj.anchorMax = Vector2.one;
				obj.offsetMin = Vector2.zero;
				obj.offsetMax = Vector2.zero;
				propertySuHunCtrl = GameObjectUtility.AddControllerToGameObject<PropertySuHunCtrl>(transform.gameObject);
			}
			propertySuHunCtrl.UpdateInfo(p5, p2, p3, p4);
		}
	}

	private void UpdateInfo(SoulItemInfo p1, List<int> p2, List<int> p3, bool p4 = false)
	{
		m_selectObj.SetActiveSafely(p4);
		for (int i = 0; i < p1.AdvanceProperties.Count && i < m_propCtrlList.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = p1.AdvanceProperties.get_Item(i);
			bool flag = p2?.Contains((int)commonPropertyInfo.Id) ?? false;
			bool flag2 = p3?.Contains((int)commonPropertyInfo.Id) ?? false;
			UIUtility.SetCharacterPropImg(m_propImgList.get_Item(i), commonPropertyInfo.Id);
			CommonUIStateController commonUIStateController = m_propCtrlList.get_Item(i);
			string p5;
			if (flag)
			{
				p5 = "Light";
			}
			else
			{
				p5 = (flag2 ? "Blue" : "Normal");
			}
			commonUIStateController.SetToUIStateExtra(p5);
		}
	}
}
