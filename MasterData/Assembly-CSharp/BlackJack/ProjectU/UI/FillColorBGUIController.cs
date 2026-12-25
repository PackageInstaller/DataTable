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
		m_wallPaintingUIControllers.get_Item(1).SetActiveSafely(p2: false);
		m_wallPaintingUIControllers.get_Item(2).SetActiveSafely(p2: false);
	}

	public void Init(FillColorWallPaintingUIController.MuralMode p1)
	{
		m_muralMode = p1;
		if (m_hasInit)
		{
			return;
		}
		Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>> muralRegionInfoDic = DunHuangHelper.GetMuralRegionInfoDic();
		for (int i = 0; i < m_wallPaintingUIControllers.Count; i++)
		{
			int p2 = DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).get_Item(i);
			m_wallPaintingUIControllers.get_Item(i).Init(p2, p1, muralRegionInfoDic);
			m_wallPaintingUIControllers.get_Item(i).AllRegionComplete(p1: true);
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

	public void ShowMuralArea(int p1, bool p2 = false)
	{
		Debug.Log($"ShowMuralArea  muralAreaId:{p1} immediate: {p2}");
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1);
		ChangeToMuralArea(p1, configDataDunHuangMuralPaintInfo.BelongBigMuralId(), p2);
	}

	public void ShowBigMural(int p1, bool p2 = false)
	{
		Debug.Log($"ShowBigMural  muralId:{p1} immediate: {p2}");
		ChangeToBigMural(p1, p2);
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

	private void ChangeToBigMural(int p1, bool p2)
	{
		Debug.Log($"ChangeToBigMural  bigMuralId:{p1} immediate: {p2}");
		int bigMuralIndex = DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(p1) + 1;
		int num = ((m_currentMuralId == -1) ? 1 : (DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(m_currentMuralId) + 1));
		Debug.Log($"bigMuralIndex:{bigMuralIndex} currentMuralIndex:{num} m_currentMuralId:{m_currentMuralId}");
		if (m_muralMode != FillColorWallPaintingUIController.MuralMode.ChapterPreview)
		{
			if (m_currentMuralId != p1)
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).RefreshAreaColor();
				m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(p1: false, p2);
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(p1: true, p2);
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, p2);
			}
			else
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).RefreshAreaColor();
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, p2);
			}
		}
		else if (m_currentMuralId != p1)
		{
			StopAllFillColorAnim();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(p1: false, p2);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(p1: true, p2);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, p2, (bool flag) =>
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowBigMuralWithFillColorAnim();
			});
		}
		else
		{
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(FillColorWallPaintingUIController.MuralAreaPos.All, p2, (bool flag) =>
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowBigMuralWithFillColorAnim();
			});
		}
		m_currentMuralId = p1;
		m_currentMuralAreaId = 0;
		m_isShowBigMural = true;
	}

	private void ChangeToMuralArea(int p1, int p2, bool p3)
	{
		int bigMuralIndex = DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(p2) + 1;
		int num = ((m_currentMuralId == -1) ? 1 : (DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()).IndexOf(m_currentMuralId) + 1));
		ConfigDataDunHuangMuralPaintInfo muralAreaConfig = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1);
		if (m_muralMode != FillColorWallPaintingUIController.MuralMode.ChapterPreview)
		{
			if (m_currentMuralId != p2)
			{
				m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(p1: false, p3);
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(p1: true, p3);
			}
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).RefreshAreaColor();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(muralAreaConfig.GetMuralState(), p3 || m_currentMuralId != p2);
		}
		else if (m_currentMuralId != p2)
		{
			StopAllFillColorAnim();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(num - 1).ShowOrHideMural(p1: false, p3);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(muralAreaConfig.GetMuralState(), p2: true);
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowOrHideMural(p1: true, p3, (bool flag) =>
			{
				if (m_muralMode == FillColorWallPaintingUIController.MuralMode.ChapterPreview)
				{
					m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuraArealWithFillColorAnim(muralAreaConfig.GetMuralState());
				}
			});
		}
		else if (m_currentMuralAreaId != p1)
		{
			StopAllFillColorAnim();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ReSetAllAreaToNoColor();
			m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuralArea(muralAreaConfig.GetMuralState(), p2: false, (bool flag) =>
			{
				m_wallPaintingUIControllers.get_Item(bigMuralIndex - 1).ShowMuraArealWithFillColorAnim(muralAreaConfig.GetMuralState());
			});
		}
		m_currentMuralId = p2;
		m_currentMuralAreaId = p1;
		m_isShowBigMural = false;
	}

	private void RefreshDebug()
	{
		UseDebug = m_UseDebug;
		DrawTimeLimit = m_DrawTimeLimit;
		DrawTimeOnce = m_DrawTimeOnce;
	}
}
