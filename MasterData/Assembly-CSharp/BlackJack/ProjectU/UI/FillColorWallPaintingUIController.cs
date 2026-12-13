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
		m_switchState.SetToUIStateExtra("UpToAll", true);
	}

	public void Init(int _1, MuralMode _1, Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>> _1)
	{
		m_bigMuralId = _1;
		m_muralMode = _1;
		ConfigDataDunHuangMuralInfo configDataDunHuangMuralInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(_1);
		if (_1 == MuralMode.Share)
		{
			ShowFxEffect(_1: false);
		}
		if (configDataDunHuangMuralInfo.PaintList.Count == 0)
		{
			Debug.LogError("muralConfig.PaintList.Count==0  bigMuralId:" + _1);
			return;
		}
		int num = configDataDunHuangMuralInfo.PaintList.get_Item(0);
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(num);
		Transform transform = m_colorBlock.Find(configDataDunHuangMuralPaintInfo.PrefabLabel);
		m_upMuralAreaUI = GameObjectUtility.AddControllerToGameObject<FillColorMuralAreaUI>(transform.gameObject);
		m_upMuralAreaUI.InitMuralAreaUI(num, _1, _1, base.transform.Find("DetailPainting/Line/LineImage1"));
		if (configDataDunHuangMuralInfo.PaintList.Count == 2)
		{
			int num2 = configDataDunHuangMuralInfo.PaintList.get_Item(1);
			ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo2 = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(num2);
			Transform transform2 = m_colorBlock.Find(configDataDunHuangMuralPaintInfo2.PrefabLabel);
			m_downMuralAreaUI = GameObjectUtility.AddControllerToGameObject<FillColorMuralAreaUI>(transform2.gameObject);
			m_downMuralAreaUI.InitMuralAreaUI(num2, _1, _1, base.transform.Find("DetailPainting/Line/LineImage2"));
		}
	}

	public void ShowOrHideMural(bool _1, bool _1 = false, Action<bool> _1 = null)
	{
		m_mainUIState.SetToUIStateExtra(_1 ? "Appear" : "Disappear", _1, _1: true, _1);
	}

	public void ShowBigMuralWithFillColorAnim()
	{
		if (m_upMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_upMuralAreaUI.m_muralAreaId, out var ))
		{
			m_upMuralAreaUI.ShowFillColorAnim();
		}
		if (m_downMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_downMuralAreaUI.m_muralAreaId, out var _2))
		{
			m_downMuralAreaUI.ShowFillColorAnim(_2);
		}
	}

	public void ShowMuraArealWithFillColorAnim(MuralAreaPos _1)
	{
		switch (_1)
		{
		case MuralAreaPos.Up:
		{
			if (m_upMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_upMuralAreaUI.m_muralAreaId, out var _3))
			{
				m_upMuralAreaUI.ShowFillColorAnim(_3);
			}
			break;
		}
		case MuralAreaPos.Down:
		{
			if (m_downMuralAreaUI != null && DunHuangHelper.HasFillColorHistory(m_downMuralAreaUI.m_muralAreaId, out var _2))
			{
				m_downMuralAreaUI.ShowFillColorAnim(_2);
			}
			break;
		}
		case MuralAreaPos.All:
			Debug.LogError("ShowMuraArealWithFillColorAnim error");
			break;
		}
	}

	public void ShowMuralArea(MuralAreaPos _1, bool _1 = false, Action<bool> _1 = null)
	{
		switch (_1)
		{
		case MuralAreaPos.All:
			if (m_muralAreaPos == MuralAreaPos.Up)
			{
				m_switchState.SetToUIStateExtra("UpToAll", _1, _1: true, _1);
			}
			else if (m_muralAreaPos == MuralAreaPos.Down)
			{
				m_switchState.SetToUIStateExtra("DownToAll", _1, _1: true, _1);
			}
			m_muralAreaPos = _1;
			break;
		case MuralAreaPos.Up:
			if (m_muralMode == MuralMode.InPaint)
			{
				m_switchState.SetToUIStateExtra("UpBig", _1, _1: true, _1);
			}
			else if (m_muralAreaPos == MuralAreaPos.All)
			{
				m_switchState.SetToUIStateExtra("ShowUp", _1, _1: true, _1);
			}
			else if (m_muralAreaPos == MuralAreaPos.Down)
			{
				m_switchState.SetToUIStateExtra("DownToUp", _1, _1: true, _1);
			}
			m_muralAreaPos = _1;
			break;
		case MuralAreaPos.Down:
			if (m_muralMode == MuralMode.InPaint)
			{
				m_switchState.SetToUIStateExtra("DownBig", _1, _1: true, _1);
			}
			else if (m_muralAreaPos == MuralAreaPos.Up)
			{
				m_switchState.SetToUIStateExtra("UpToDown", _1, _1: true, _1);
			}
			else if (m_muralAreaPos == MuralAreaPos.All)
			{
				m_switchState.SetToUIStateExtra("ShowDown", _1, _1: true, _1);
			}
			m_muralAreaPos = _1;
			break;
		}
	}

	public void AllRegionComplete(bool _1)
	{
		if (m_upMuralAreaUI != null)
		{
			m_upMuralAreaUI.AllRegionComplete(_1);
		}
		if (m_downMuralAreaUI != null)
		{
			m_downMuralAreaUI.AllRegionComplete(_1);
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

	private void ShowFxEffect(bool _1)
	{
		m_fXObj.SetActiveSafely(_1);
	}
}
