using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationNameGroupUIController : UIControllerBase
{
	private List<BotGameFormationNameItemUIController> m_nameItemList = new List<BotGameFormationNameItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameRoot;

	public static BotGameFormationNameGroupUIController CreatePrefab(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuNameGroupPrefab.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<BotGameFormationNameGroupUIController>(gameObject);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nameItemList.Clear();
		foreach (GameObject child in m_nameRoot.GetChildren())
		{
			BotGameFormationNameItemUIController item = GameObjectUtility.AddControllerToGameObject<BotGameFormationNameItemUIController>(child);
			m_nameItemList.Add(item);
		}
	}

	public void UpdatePanel(List<int> p1, ICollection<int> p2 = null)
	{
		for (int i = 0; i < m_nameItemList.Count; i++)
		{
			int num = ((i < p1.Count) ? p1.get_Item(i) : 0);
			m_nameItemList.get_Item(i).UpdateItem((p2 == null || !p2.Contains(num)) ? num : 0);
		}
	}

	public void UpdatePanel(List<CharSimplestInfo> p1, ICollection<int> p2 = null)
	{
		for (int i = 0; i < m_nameItemList.Count; i++)
		{
			CharSimplestInfo charSimplestInfo = ((i < p1.Count) ? p1.get_Item(i) : null);
			m_nameItemList.get_Item(i).UpdateItem((charSimplestInfo != null && p2 != null && p2.Contains(charSimplestInfo.CharId)) ? null : charSimplestInfo);
		}
	}
}
