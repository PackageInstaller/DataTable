using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FillColorBGUIController : UIControllerBase
{
	public List<FillColorWallPaintingUIController> m_wallPaintingUIControllers = new List<FillColorWallPaintingUIController>();

	public Dictionary<int, FillColorMuralAreaUI> m_fillColorMuralAreaUIDic = new Dictionary<int, FillColorMuralAreaUI>();

	public int m_currentMuralId = -1;

	public int m_currentMuralAreaId;

	public bool m_isShowBigMural = true;

	public bool m_hasInit;

	public FillColorWallPaintingUIController.MuralMode m_muralMode;

	[AutoBind("./Detail/PaintingGroup/WallPainting03", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wallPainting03;

	[AutoBind("./Detail/PaintingGroup/WallPainting02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wallPainting02;

	[AutoBind("./Detail/PaintingGroup/WallPainting01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wallPainting01;

	public static int DrawTimeLimit;

	public static int DrawTimeOnce;

	public static bool UseDebug;

	public int m_DrawTimeLimit;

	public int m_DrawTimeOnce;

	public bool m_UseDebug;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_wallPaintingUIControllers.Add(GameObjectUtility.AddControllerToGameObject<FillColorWallPaintingUIController>(m_wallPainting01));
		m_wallPaintingUIControllers.Add(GameObjectUtility.AddControllerToGameObject<FillColorWallPaintingUIController>(m_wallPainting02));
		m_wallPaintingUIControllers.Add(GameObjectUtility.AddControllerToGameObject<FillColorWallPaintingUIController>(m_wallPainting03));
		m_wallPaintingUIControllers.get_Item(1).SetActiveSafely(_1: false);
		m_wallPaintingUIControllers.get_Item(2).SetActiveSafely(_1: false);
	}

	public void Init(FillColorWallPaintingUIController.MuralMode _1)
	{
		m_muralMode = _1;
		if (m_hasInit)
		{
			return;
		}
		Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>> muralRegionInfoDic = DunHuangHelper.GetMuralRegionInfoDic();
		for (int i = 0; i < m_wallPaintingUIControllers.Count; i++)
		{
			int num = DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).get_Item(i);
			m_wallPaintingUIControllers.get_Item(i).Init(num, _1, muralRegionInfoDic);
			m_wallPaintingUIControllers.get_Item(i).AllRegionComplete(_1: true);
			FillColorMuralAreaUI upMuralAreaUI = m_wallPaintingUIControllers.get_Item(i).m_upMuralAreaUI;
			FillColorMuralAreaUI downMuralAreaUI = m_wallPaintingUIControllers.get_Item(i).m_downMuralAreaUI;
			if (upMuralAreaUI != null)
			{
				m_fillColorMuralAreaUIDic.Add(upMuralAreaUI.m_muralAreaId, upMuralAreaUI);
			}
			if (downMuralAreaUI != null)
			{
				m_fillColorMuralAreaUIDic.Add(downMuralAreaUI.m_muralAreaId, downMuralAreaUI);
			}
		}
		m_hasInit = true;
	}

	public void ShowMuralArea(int _1, bool _1 = false)
	{
		Debug.Log($"ShowMuralArea  muralAreaId:{_1} immediate: {_1}");
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		ChangeToMuralArea(_1, configDataDunHuangMuralPaintInfo.BelongBigMuralId(), _1);
	}

	public void ShowBigMural(int _1, bool _1 = false)
	{
		Debug.Log($"ShowBigMural  muralId:{_1} immediate: {_1}");
		ChangeToBigMural(_1, _1);
	}

	public void StopAllFillColorAnim()
	{
		foreach (FillColorMuralAreaUI value in m_fillColorMuralAreaUIDic.Values)
		{
			value.StopFillColorAnim();
		}
	}

	public FillColorMuralAreaUI GetCurrentMuralAreaUI()
	{
		FillColorMuralAreaUI value = null;
		m_fillColorMuralAreaUIDic.TryGetValue(m_currentMuralAreaId, out value);
		return value;
	}

	public void PlayCurrentMuralFillColorAnim()
	{
		StopAllFillColorAnim();
		int num = ((m_currentMuralId == -1) ? 1 : (DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(m_currentMuralId) + 1));
		m_wallPaintingUIControllers.get_Item(num - 1).ReSetAllAreaToNoColor();
		m_wallPaintingUIControllers.get_Item(num - 1).ShowBigMuralWithFillColorAnim();
	}

	private void ChangeToBigMural(int _1, bool _1)
	{
		Debug.Log($"ChangeToBigMural  bigMuralId:{_1} immediate: {_1}");
		int bigMuralIndex = DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(_1) + 1;
		int num = ((m_currentMuralId == -1) ? 1 : (DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(m_currentMuralId) + 1));
		Debug.Log($"bigMuralIndex:{bigMuralIndex} currentMuralIndex:{num} m_currentMuralId:{m_currentMuralId}");
		if (m_muralMode != FillColorWallPaintingUIController.MuralMode.ChapterPreview)
		{
			if (m_currentMuralId != _1)
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).RefreshAreaColor();
				m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(_1: false, _1);
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(_1: true, _1);
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, _1);
			}
			else
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).RefreshAreaColor();
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, _1);
			}
		}
		else if (m_currentMuralId != _1)
		{
			StopAllFillColorAnim();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(_1: false, _1);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(_1: true, _1);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, _1, delegate
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowBigMuralWithFillColorAnim();
			});
		}
		else
		{
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, _1, delegate
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowBigMuralWithFillColorAnim();
			});
		}
		m_currentMuralId = _1;
		m_currentMuralAreaId = 0;
		m_isShowBigMural = true;
	}

	private void ChangeToMuralArea(int _1, int _1, bool _1)
	{
		int bigMuralIndex = DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(_1) + 1;
		int num = ((m_currentMuralId == -1) ? 1 : (DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(m_currentMuralId) + 1));
		ConfigDataDunHuangMuralPaintInfo muralAreaConfig = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		if (m_muralMode != FillColorWallPaintingUIController.MuralMode.ChapterPreview)
		{
			if (m_currentMuralId != _1)
			{
				m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(_1: false, _1);
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(_1: true, _1);
			}
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).RefreshAreaColor();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(muralAreaConfig.GetMuralState(), _1 || m_currentMuralId != _1);
		}
		else if (m_currentMuralId != _1)
		{
			StopAllFillColorAnim();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(_1: false, _1);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(muralAreaConfig.GetMuralState(), true);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(_1: true, _1, delegate
			{
				if (m_muralMode == FillColorWallPaintingUIController.MuralMode.ChapterPreview)
				{
					m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuraArealWithFillColorAnim(muralAreaConfig.GetMuralState());
				}
			});
		}
		else if (m_currentMuralAreaId != _1)
		{
			StopAllFillColorAnim();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(muralAreaConfig.GetMuralState(), _1: false, delegate
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuraArealWithFillColorAnim(muralAreaConfig.GetMuralState());
			});
		}
		m_currentMuralId = _1;
		m_currentMuralAreaId = _1;
		m_isShowBigMural = false;
	}

	private void RefreshDebug()
	{
		UseDebug = m_UseDebug;
		DrawTimeLimit = m_DrawTimeLimit;
		DrawTimeOnce = m_DrawTimeOnce;
	}
}
