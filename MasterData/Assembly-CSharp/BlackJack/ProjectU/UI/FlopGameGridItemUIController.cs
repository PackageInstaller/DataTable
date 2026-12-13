using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameGridItemUIController : FlopGameGridItemUIBaseController
{
	public Image m_image;

	public Image m_openImage;

	public GameObject m_openAni;

	public bool m_eventShow;

	public System.Random m_random;

	public List<GridMatInfo> m_preListMat = new List<GridMatInfo>();

	[AutoBind("./ImageGrass", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageGrass;

	[AutoBind("./Event", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_event;

	[AutoBind("./Event/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_eventIcon;

	[AutoBind("./Event/MoveState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_moveState;

	[AutoBind("./RangeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rangeImage;

	[AutoBind("./RangeImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rangeImageLight;

	public override void ShowOpenAni(Action _1 = null)
	{
		m_isShowOpenAni = true;
		m_panelState.SetToUIStateExtra("OpenAni", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
			m_isShowOpenAni = false;
		});
	}

	public void ShowEventDisAppear(Action _1)
	{
		if (!m_event.gameObject.activeSelf)
		{
			return;
		}
		m_event.SetToUIStateExtra("Stay", _1: false, _1: true, delegate
		{
			m_event.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public override void ShowGridChooseSel(bool _1, bool _1)
	{
		if (!_1)
		{
			m_rangeImage.SetActiveSafely(_1: false);
			m_rangeImageLight.SetActiveSafely(_1: false);
			return;
		}
		FlopGameUtils.ResetTween(m_rangeImage.gameObject);
		FlopGameUtils.ResetTween(m_rangeImageLight.gameObject);
		m_rangeImage.SetActiveSafely(!_1);
		m_rangeImageLight.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_image = UIUtility.FindChildComponent<Image>(gameObject, "ImageCover/Image", _1: false);
		m_openImage = UIUtility.FindChildComponent<Image>(gameObject, "OpenAni/Image", _1: false);
		m_openAni = UIUtility.FindChildGameObject(gameObject, "OpenAni", _1: false);
	}

	protected override void ShowInternal()
	{
		m_gateState = m_gridInfo.GridState;
		m_canReveal = GameStaticVar.gamePlayer._0024JWD(m_gridInfo.Pos, out var );
		if (m_gateState == TearlessGateGridState.Init)
		{
			string text = (( == 12705) ? "CannotOpenLock" : "CannotOpen");
			m_panelState.SetToUIStateExtra(m_canReveal ? "CanOpen" : text, true);
		}
		else if (m_gateState == TearlessGateGridState.Reveal)
		{
			m_panelState.SetToUIStateExtra("Opened", true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Opened", true);
		}
		if (GameStaticVar.gamePlayer._0024fyd().GameConfId == 1)
		{
			m_openImage.sprite = AssetUtility.GetSprite(FlopGameUtils.GetRandomIconBg(m_gridInfo.Pos));
			m_image.sprite = AssetUtility.GetSprite(FlopGameUtils.GetRandomIconBg(m_gridInfo.Pos));
		}
		else
		{
			m_openImage.sprite = AssetUtility.GetSprite(FlopGameUtils.GetRandomIconBg2(m_gridInfo.Pos));
			m_image.sprite = AssetUtility.GetSprite(FlopGameUtils.GetRandomIconBg2(m_gridInfo.Pos));
		}
		UpdateEvent();
		UpdateImageGrass();
	}

	private void UpdateImageGrass()
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = GameStaticVar.gamePlayer._0024Fyd();
		RepeatedField<GridMatInfo> gridMaterial = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelInfo(tearlessGateLevelInfo.LevelConfId).GridMaterial;
		if (gridMaterial == null || gridMaterial.Count == 0 || (m_random != null && gridMaterial.Equals(m_preListMat)))
		{
			return;
		}
		m_random = new System.Random(m_gridInfo.Pos._0024WEb());
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (GridMatInfo item in gridMaterial)
		{
			dictionary.Add(item.Id, item.Weight);
		}
		int randomBumberByAccumulateWeight = m_random.GetRandomBumberByAccumulateWeight(dictionary);
		ConfigDataTearlessGateLevelGridBg configDataTearlessGateLevelGridBg = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelGridBg(randomBumberByAccumulateWeight);
		if (configDataTearlessGateLevelGridBg != null && !string.IsNullOrEmpty(configDataTearlessGateLevelGridBg.Res))
		{
			m_imageGrass.sprite = AssetUtility.GetSprite(configDataTearlessGateLevelGridBg.Res);
		}
		m_preListMat = gridMaterial;
	}

	private void UpdateEvent()
	{
		m_event.SetActiveSafely(_1: false);
		if (m_gridInfo.GridType != TearlessGateGridType.Battle && m_gateEventInfoConf != null && m_gridInfo.EventId > 0 && m_gridInfo.GridState != TearlessGateGridState.Init && m_gridInfo.GridState != TearlessGateGridState.Complete)
		{
			float num = (float)((m_gateEventInfoConf.EventIconScale <= 0) ? 100 : m_gateEventInfoConf.EventIconScale) / 100f;
			m_event.SetActiveSafely(_1: false);
			m_event.transform.localScale = new Vector3(num, num, num);
			if (!string.IsNullOrEmpty(m_gateEventInfoConf.EventImage) && m_gridInfo.EventId > 0)
			{
				m_event.SetActiveSafely(_1: true);
				string text = (string.IsNullOrEmpty(m_gateEventInfoConf.EventState) ? "Float" : m_gateEventInfoConf.EventState);
				m_moveState.SetToUIStateExtra(text);
				m_eventIcon.sprite = AssetUtility.GetSprite(m_gateEventInfoConf.EventImage);
			}
		}
	}
}
