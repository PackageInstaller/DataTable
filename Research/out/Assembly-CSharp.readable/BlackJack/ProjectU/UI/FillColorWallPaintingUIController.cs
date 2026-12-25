using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FillColorWallPaintingUIController : UIControllerBase
{
	public enum MuralAreaPos
	{
		All,
		Up,
		Down
	}

	public enum MuralMode
	{
		ChapterPreview,
		InPaint,
		Share,
		FillColorPreview
	}

	public CommonUIStateController m_mainUIState;

	public MuralAreaPos m_muralAreaPos;

	public FillColorMuralAreaUI m_upMuralAreaUI;

	public FillColorMuralAreaUI m_downMuralAreaUI;

	public MuralMode m_muralMode;

	public int m_bigMuralId;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./DetailPainting/ColorBlock", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_colorBlock;

	[AutoBind("./DetailPainting/FX", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fXObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_switchState.SetToUIStateExtra("UpToAll", p2: true);
	}

	public void Init(int p1, MuralMode p2, Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>> p3)
	{
		m_bigMuralId = p1;
		m_muralMode = p2;
		ConfigDataDunHuangMuralInfo configDataDunHuangMuralInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(p1);
		if (p2 == MuralMode.Share)
		{
			ShowFxEffect(p1: false);
		}
		if (configDataDunHuangMuralInfo.PaintList.Count == 0)
		{
			Debug.LogError("muralConfig.PaintList.Count==0  bigMuralId:" + p1);
			return;
		}
		int p4 = configDataDunHuangMuralInfo.PaintList.get_Item(0);
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p4);
		Transform transform = m_colorBlock.Find(configDataDunHuangMuralPaintInfo.PrefabLabel);
		m_upMuralAreaUI = GameObjectUtility.AddControllerToGameObject<FillColorMuralAreaUI>(transform.gameObject);
		m_upMuralAreaUI.InitMuralAreaUI(p4, p3, p2, base.transform.Find("DetailPainting/Line/LineImage1"));
		if (configDataDunHuangMuralInfo.PaintList.Count == 2)
		{
			int p5 = configDataDunHuangMuralInfo.PaintList.get_Item(1);
			ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo2 = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p5);
			Transform transform2 = m_colorBlock.Find(configDataDunHuangMuralPaintInfo2.PrefabLabel);
			m_downMuralAreaUI = GameObjectUtility.AddControllerToGameObject<FillColorMuralAreaUI>(transform2.gameObject);
			m_downMuralAreaUI.InitMuralAreaUI(p5, p3, p2, base.transform.Find("DetailPainting/Line/LineImage2"));
		}
	}

	public void ShowOrHideMural(bool p1, bool p2 = false, Action<bool> p3 = null)
	{
		m_mainUIState.SetToUIStateExtra(p1 ? "Appear" : "Disappear", p2, p3: true, p3);
	}

	public void ShowBigMuralWithFillColorAnim()
	{
		if (m_upMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_upMuralAreaUI.m_muralAreaId, out var p))
		{
			m_upMuralAreaUI.ShowFillColorAnim(p);
		}
		if (m_downMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_downMuralAreaUI.m_muralAreaId, out var p2))
		{
			m_downMuralAreaUI.ShowFillColorAnim(p2);
		}
	}

	public void ShowMuraArealWithFillColorAnim(MuralAreaPos p1)
	{
		switch (p1)
		{
		case MuralAreaPos.Up:
		{
			if (m_upMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_upMuralAreaUI.m_muralAreaId, out var p3))
			{
				m_upMuralAreaUI.ShowFillColorAnim(p3);
			}
			break;
		}
		case MuralAreaPos.Down:
		{
			if (m_downMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_downMuralAreaUI.m_muralAreaId, out var p2))
			{
				m_downMuralAreaUI.ShowFillColorAnim(p2);
			}
			break;
		}
		case MuralAreaPos.All:
			Debug.LogError("ShowMuraArealWithFillColorAnim error");
			break;
		}
	}

	public void ShowMuralArea(MuralAreaPos p1, bool p2 = false, Action<bool> p3 = null)
	{
		switch (p1)
		{
		case MuralAreaPos.All:
			if (m_muralAreaPos == MuralAreaPos.Up)
			{
				m_switchState.SetToUIStateExtra("UpToAll", p2, p3: true, p3);
			}
			else if (m_muralAreaPos == MuralAreaPos.Down)
			{
				m_switchState.SetToUIStateExtra("DownToAll", p2, p3: true, p3);
			}
			m_muralAreaPos = p1;
			break;
		case MuralAreaPos.Up:
			if (m_muralMode == MuralMode.InPaint)
			{
				m_switchState.SetToUIStateExtra("UpBig", p2, p3: true, p3);
			}
			else if (m_muralAreaPos == MuralAreaPos.All)
			{
				m_switchState.SetToUIStateExtra("ShowUp", p2, p3: true, p3);
			}
			else if (m_muralAreaPos == MuralAreaPos.Down)
			{
				m_switchState.SetToUIStateExtra("DownToUp", p2, p3: true, p3);
			}
			m_muralAreaPos = p1;
			break;
		case MuralAreaPos.Down:
			if (m_muralMode == MuralMode.InPaint)
			{
				m_switchState.SetToUIStateExtra("DownBig", p2, p3: true, p3);
			}
			else if (m_muralAreaPos == MuralAreaPos.Up)
			{
				m_switchState.SetToUIStateExtra("UpToDown", p2, p3: true, p3);
			}
			else if (m_muralAreaPos == MuralAreaPos.All)
			{
				m_switchState.SetToUIStateExtra("ShowDown", p2, p3: true, p3);
			}
			m_muralAreaPos = p1;
			break;
		}
	}

	public void AllRegionComplete(bool p1)
	{
		if (m_upMuralAreaUI != null)
		{
			m_upMuralAreaUI.AllRegionComplete(p1);
		}
		if (m_downMuralAreaUI != null)
		{
			m_downMuralAreaUI.AllRegionComplete(p1);
		}
	}

	public void ReSetAllAreaToNoColor()
	{
		if (m_upMuralAreaUI != null)
		{
			m_upMuralAreaUI.ReSetAllRegionToNoColor();
		}
		if (m_downMuralAreaUI != null)
		{
			m_downMuralAreaUI.ReSetAllRegionToNoColor();
		}
	}

	public void RefreshAreaColor()
	{
		if (m_upMuralAreaUI != null)
		{
			m_upMuralAreaUI.RefreshColor();
		}
		if (m_downMuralAreaUI != null)
		{
			m_downMuralAreaUI.RefreshColor();
		}
	}

	private void ShowFxEffect(bool p1)
	{
		m_fXObj.SetActiveSafely(p1);
	}
}
