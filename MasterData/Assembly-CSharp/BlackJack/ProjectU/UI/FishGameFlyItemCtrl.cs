using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FishGameFlyItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_ctrl;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	private TweenPos2 m_item;

	[AutoBind("./Light", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_light;

	[AutoBind("./Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	public void Show(Transform p1, ConfigDataFishInfo p2, Action p3)
	{
		m_image.sprite = AssetUtility.GetSprite(p2.Icon);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform p4 = gameObject.transform as RectTransform;
		Vector2 vector = UIUtility.WorldToLocalPosition(p1.position, uiSceneGroup1Camera, p4, uiSceneGroup1Camera);
		m_item.from = vector;
		m_ctrl.SetToUIStateExtra("FishFly", p2: false, p3: true, (bool flag) =>
		{
			if (p3 != null)
			{
				p3();
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
