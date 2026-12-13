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

	public static TravelLogAchievementItem Create(GameObject _1, Transform _1)
	{
		TravelLogAchievementItem travelLogAchievementItem = GameObjectUtility.AddControllerToGameObject<TravelLogAchievementItem>(GameObjectInstanteUtil.Instantiate(_1, _1));
		travelLogAchievementItem.Initlize("TravelLogAchievementItem", _1: true);
		return travelLogAchievementItem;
	}

	public static TravelLogAchievementItem Create(GameObject _1, Transform _1, List<TravelLogAchievementItem> _1)
	{
		TravelLogAchievementItem travelLogAchievementItem = Create(_1, _1);
		_1?.Add(travelLogAchievementItem);
		return travelLogAchievementItem;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void Inflate(string _1, bool _1)
	{
		m_txtName.SetTextSafely(_1);
		m_imgNew.SetActiveSafely(_1);
	}
}
