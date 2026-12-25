using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelLogAchievementItem : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ImageNew", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_imgNew;

	[AutoBind("./ImageBg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBg;

	public static TravelLogAchievementItem Create(GameObject p1, Transform p2)
	{
		TravelLogAchievementItem travelLogAchievementItem = GameObjectUtility.AddControllerToGameObject<TravelLogAchievementItem>(GameObjectInstanteUtil.Instantiate(p1, p2));
		travelLogAchievementItem.Initlize("TravelLogAchievementItem", p2: true);
		return travelLogAchievementItem;
	}

	public static TravelLogAchievementItem Create(GameObject p1, Transform p2, List<TravelLogAchievementItem> p3)
	{
		TravelLogAchievementItem travelLogAchievementItem = Create(p1, p2);
		p3?.Add(travelLogAchievementItem);
		return travelLogAchievementItem;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void Inflate(string p1, bool p2)
	{
		m_txtName.SetTextSafely(p1);
		m_imgNew.SetActiveSafely(p2);
	}
}
