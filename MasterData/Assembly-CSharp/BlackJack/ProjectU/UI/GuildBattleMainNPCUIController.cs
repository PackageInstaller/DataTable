using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainNPCUIController : MonoBehaviour
{
	private Action<int, string> m_itemClickCb;

	public CommonUIStateController m_groupCtrl;

	public Text m_valueTxt;

	public Image m_pveIcon;

	public Image m_pvePng1;

	public Image m_pvePng2;

	public Transform m_fxParent;

	public static List<string> m_itemPngPaths = new List<string> { "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/EmenyIcon/Guanka_01.png@Guanka_01", "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/EmenyIcon/Guanka_02.png@Guanka_02", "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/EmenyIcon/Guanka_03.png@Guanka_03", "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/EmenyIcon/Guanka_04.png@Guanka_04", "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/EmenyIcon/Guanka_05.png@Guanka_05" };

	public static List<string> m_itemFxPaths = new List<string> { "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_EmenyIcon1_01.prefab", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_EmenyIcon2_01.prefab", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_EmenyIcon3_01.prefab", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_EmenyIcon4_01.prefab", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_EmenyIcon5_01.prefab" };

	public static List<string> m_itemFxNames = new List<string> { "FX_EmenyIcon1_01", "FX_EmenyIcon2_01", "FX_EmenyIcon3_01", "FX_EmenyIcon4_01", "FX_EmenyIcon5_01" };

	public static List<string> m_firstItemPngPaths = new List<string> { "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/EmenyIcon/Guanka_06.png@Guanka_06", "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/EmenyIcon/Guanka_07.png@Guanka_07" };

	public static List<string> m_firstItemFxPaths = new List<string> { "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_EmenyIcon6_01.prefab", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_EmenyIcon4_01.prefab" };

	public static List<string> m_firstItemFxNames = new List<string> { "FX_EmenyIcon6_01", "FX_EmenyIcon4_01" };

	public int LibraryId
	{
		get
		{
			int childCount = transform.parent.childCount;
			float num = 0f;
			for (int i = 0; i < childCount; i++)
			{
				num += transform.parent.GetChild(i).GetComponent<RectTransform>().anchoredPosition.y;
			}
			if (childCount <= 0)
			{
				return 1;
			}
			if (!(GetComponent<RectTransform>().anchoredPosition.y > num / (float)childCount))
			{
				return 2;
			}
			return 1;
		}
	}

	private void Awake()
	{
		gameObject.GetComponent<ButtonEx>().OnClick.AddListener(OnItemClick);
		m_groupCtrl = GetComponent<CommonUIStateController>();
		m_valueTxt = transform.Find("ValueText").GetComponent<Text>();
		m_pveIcon = transform.Find("ModeHintGroup/ModeImage").GetComponent<Image>();
		m_pvePng1 = transform.Find("LightGroup/EmenyIcon6").GetComponent<Image>();
		m_pvePng2 = transform.Find("LightGroup/EmenyIcon6/EmenyIcon6_1").GetComponent<Image>();
		m_fxParent = transform.Find("LightGroup/EmenyIcon6/FX_Dummy");
	}

	public void UpdateView(Action<int, string> _1, int _1)
	{
		m_groupCtrl.SetToUIStateExtra("Normal", false, false);
		bool flag = transform.GetSiblingIndex() == 0;
		_1 = ((_1 < m_itemPngPaths.Count) ? _1 : 0);
		_1 = (flag ? (_1 % 2) : _1);
		string text = (flag ? m_firstItemPngPaths.get_Item(_1) : m_itemPngPaths.get_Item(_1));
		string text2 = (flag ? m_firstItemFxPaths.get_Item(_1) : m_itemFxPaths.get_Item(_1));
		string value = (flag ? m_firstItemFxNames.get_Item(_1) : m_itemFxNames.get_Item(_1));
		if (m_fxParent.childCount > 0)
		{
			GameObject gameObject = m_fxParent.GetChild(0).gameObject;
			if (!gameObject.transform.name.Contains(value))
			{
				m_fxParent.DetachChildren();
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		if (m_fxParent.childCount <= 0)
		{
			GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(text2), m_fxParent);
		}
		m_pvePng1.sprite = AssetUtility.GetSprite(text);
		m_pvePng2.sprite = AssetUtility.GetSprite(text);
		m_pvePng1.SetNativeSize();
		m_pvePng2.SetNativeSize();
		ConfigDataGuildBattlePveLevelInfo pVEBattleLevelByLibraryId = GuildBattleMainUIUtil.GetPVEBattleLevelByLibraryId(LibraryId);
		m_valueTxt.text = " X" + ((pVEBattleLevelByLibraryId != null) ? pVEBattleLevelByLibraryId.SuccessScore.ToString() : "0");
		m_itemClickCb = _1;
	}

	private void OnItemClick()
	{
		m_groupCtrl.SetToUIStateExtra("OnClick");
		if (m_itemClickCb != null)
		{
			m_itemClickCb(LibraryId, transform.name);
		}
	}
}
