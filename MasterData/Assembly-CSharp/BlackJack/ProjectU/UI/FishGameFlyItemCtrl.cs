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

	public void Show(Transform _1, ConfigDataFishInfo _1, Action _1)
	{
		m_image.sprite = AssetUtility.GetSprite(_1.Icon);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform rectTransform = gameObject.transform as RectTransform;
		Vector2 vector = UIUtility.WorldToLocalPosition(_1.position, uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera);
		m_item.from = vector;
		m_ctrl.SetToUIStateExtra("FishFly", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
