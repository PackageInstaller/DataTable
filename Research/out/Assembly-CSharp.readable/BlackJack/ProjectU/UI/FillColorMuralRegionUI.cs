using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FillColorMuralRegionUI : UIControllerBase
{
	public struct Vector4Int(int p1, int p2, int p3, int p4)
	{
		public int x = p1;

		public int y = p2;

		public int z = p3;

		public int w = p4;

		public bool Equals(Vector4Int p1)
		{
			if (x == p1.x && y == p1.y && z == p1.z)
			{
				return w == p1.w;
			}
			return false;
		}

		public override string ToString()
		{
			return $"x:{x} y:{y} z:{z} w:{w}";
		}
	}

	public bool m_isFillToFinalColor;

	public Vector4Int m_configInitColor;

	public Vector4Int m_configFinalColor;

	public bool m_isStartPainting;

	public int m_selectColorConfigId;

	public Vector4Int m_colorValue;

	public Vector4 m_fillColorValuePerSecond;

	public float m_paintingTime;

	public float m_lastPaintingTIme;

	public float m_paintOnceTime;

	public Vector4 m_paintingStartColor;

	public CommonUIStateController m_mainUIState;

	public Image m_areaImage;

	public int m_regionId;

	[AutoBind("./SinnyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sinnyImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_areaImage = GetComponent<Image>();
	}

	public void Init(int p1)
	{
		m_regionId = p1;
	}

	public void ShowCompleteUI(bool p1)
	{
		m_mainUIState.SetToUIStateExtra("completed", p1, p3: false);
	}

	public void ShowNoneUI(bool p1)
	{
		m_mainUIState.SetToUIStateExtra("None", p1, p3: false);
	}

	public void ShowSelectUI()
	{
		m_mainUIState.SetToUIStateExtra("Selected");
	}

	public void SetColor(int p1, int p2, int p3, int p4)
	{
		m_colorValue = new Vector4Int(p1, p2, p3, p4);
		Image areaImage = m_areaImage;
		Color color = (m_sinnyImage.color = new Color((float)p1 / 255f, (float)p2 / 255f, (float)p3 / 255f, (float)p4 / 255f));
		areaImage.color = color;
	}

	public void SetColor(DunHuangPaintColorRGBInfo p1, int p2)
	{
		SetColor(p1.P1, p1.P2, p1.P3, p2);
	}

	public void ReSetToNoColor()
	{
		SetColor(255, 255, 255, 0);
		m_selectColorConfigId = 0;
	}

	public void ReSetToDefaultColor()
	{
		RepeatedField<int> defaultRGB = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralRegionInfo(m_regionId).DefaultRGB;
		SetColor(defaultRGB.get_Item(0), defaultRGB.get_Item(1), defaultRGB.get_Item(2), 255);
	}

	public bool IsDiffColor(DunHuangPaintColorRGBInfo p1)
	{
		if (p1.P1 == m_colorValue.x && p1.P2 == m_colorValue.y && p1.P3 == m_colorValue.z)
		{
			return p1.P4 != m_colorValue.w;
		}
		return true;
	}

	public void Painting(float p1)
	{
		m_paintingTime += p1;
		if (!(m_paintingTime - m_lastPaintingTIme < m_paintOnceTime))
		{
			m_lastPaintingTIme = m_paintingTime;
			Vector4 vector = m_paintingStartColor + m_fillColorValuePerSecond * m_paintingTime;
			Vector4Int vector4Int = new Vector4Int((int)vector.x, (int)vector.y, (int)vector.z, (int)vector.w);
			if (Math.Abs(vector4Int.x - m_configInitColor.x) >= Math.Abs(m_configFinalColor.x - m_configInitColor.x))
			{
				m_isFillToFinalColor = true;
				vector4Int = m_configFinalColor;
			}
			SetColor(vector4Int.x, vector4Int.y, vector4Int.z, vector4Int.w);
		}
	}

	public void PaintingStart(int p1)
	{
		if (!m_isStartPainting)
		{
			ConfigDataDunHuangMuralColorInfo configDataDunHuangMuralColorInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralColorInfo(p1);
			if (p1 != m_selectColorConfigId)
			{
				m_selectColorConfigId = p1;
				SetColor(configDataDunHuangMuralColorInfo.RGBInitial.get_Item(0), configDataDunHuangMuralColorInfo.AlphaInitial);
			}
			int num;
			if (FillColorBGUIController.UseDebug)
			{
				num = FillColorBGUIController.DrawTimeLimit;
				m_paintOnceTime = (float)FillColorBGUIController.DrawTimeOnce / 1000f;
			}
			else
			{
				num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DunHuangDrawTimeLimit);
				m_paintOnceTime = (float)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DunHuangDrawTimeOnce) / 1000f;
			}
			m_configInitColor = new Vector4Int(configDataDunHuangMuralColorInfo.RGBInitial.get_Item(0).P1, configDataDunHuangMuralColorInfo.RGBInitial.get_Item(0).P2, configDataDunHuangMuralColorInfo.RGBInitial.get_Item(0).P3, configDataDunHuangMuralColorInfo.AlphaInitial);
			m_fillColorValuePerSecond = new Vector4(configDataDunHuangMuralColorInfo.RGBFinal.get_Item(0).P1 - configDataDunHuangMuralColorInfo.RGBInitial.get_Item(0).P1, configDataDunHuangMuralColorInfo.RGBFinal.get_Item(0).P2 - configDataDunHuangMuralColorInfo.RGBInitial.get_Item(0).P2, configDataDunHuangMuralColorInfo.RGBFinal.get_Item(0).P3 - configDataDunHuangMuralColorInfo.RGBInitial.get_Item(0).P3, configDataDunHuangMuralColorInfo.AlphaFinal - configDataDunHuangMuralColorInfo.AlphaInitial) / ((float)num / 1000f);
			m_configFinalColor = new Vector4Int(configDataDunHuangMuralColorInfo.RGBFinal.get_Item(0).P1, configDataDunHuangMuralColorInfo.RGBFinal.get_Item(0).P2, configDataDunHuangMuralColorInfo.RGBFinal.get_Item(0).P3, configDataDunHuangMuralColorInfo.AlphaFinal);
			m_paintingTime = 0f;
			m_lastPaintingTIme = 0f;
			m_isStartPainting = true;
			m_paintingStartColor = new Vector4(m_colorValue.x, m_colorValue.y, m_colorValue.z, m_colorValue.w);
			m_isFillToFinalColor = false;
			Debug.Log($"m_configInitColor:{m_configInitColor}  m_configFinalColor:{m_configFinalColor} m_fillColorValuePerSecond:{m_fillColorValuePerSecond}");
		}
	}

	public void PaintingEnd()
	{
		Debug.Log("PaintingEnd");
		m_paintingTime = 0f;
		m_isStartPainting = false;
	}

	public bool HasColor()
	{
		return !m_colorValue.Equals(new Vector4Int(255, 255, 255, 0));
	}

	public bool IsFillToFinalColor()
	{
		return m_isFillToFinalColor;
	}
}
