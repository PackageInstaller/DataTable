using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class BattleSceneEclipse : MonoBehaviour
{
	private static readonly string msGrayColorProperty = "_GrayAddColor";

	private static readonly string msGrayProperty = "_GrayParameter";

	private static readonly string msGrayPosProperty = "_GrayParamPos";

	public float mfEclipseRatio;

	public float mfEclipseType;

	public Vector2 mfEclipseWH;

	public Vector4 mEclipseParam;

	[ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
	public Color mEclipseColor = Color.white;

	public GameObject mEclipseEfx;

	public List<EclipseParamInfo> m_eclipseParamInfos = new List<EclipseParamInfo>();

	[SerializeField]
	private bool mbEnable;

	[ReadOnly]
	private int m_style;

	private bool mbDirty;

	public float EclipseRatio
	{
		get
		{
			return mfEclipseRatio;
		}
		set
		{
			mfEclipseRatio = value;
			mbDirty = true;
		}
	}

	public float EclipseType
	{
		get
		{
			return mfEclipseType;
		}
		set
		{
			mfEclipseType = value;
			mbDirty = true;
		}
	}

	public Vector2 EclipseWH
	{
		get
		{
			return mfEclipseWH;
		}
		set
		{
			mfEclipseWH = value;
			mbDirty = true;
		}
	}

	public void UpdateSceneEclipseWithCircle(bool p1, int p2, Vector3 p3, float p4)
	{
		mbEnable = p1;
		m_style = p2;
		mEclipseParam = p3;
		mEclipseParam.w = p4;
		mfEclipseType = 0f;
		Refresh();
	}

	public void UpdateSceneEclipseWithRect(bool p1, int p2, Vector3 p3, Vector2 p4)
	{
		mbEnable = p1;
		m_style = p2;
		mEclipseParam = p3;
		mfEclipseWH = p4;
		mfEclipseType = 1f;
		Refresh();
	}

	private void Start()
	{
		Refresh();
	}

	public void SetEnable(bool p1)
	{
		mbEnable = p1;
		Refresh();
	}

	public void Refresh()
	{
		if (mbEnable)
		{
			Color value = Color.white;
			if (m_style <= 1)
			{
				value = mEclipseColor;
			}
			else if (m_eclipseParamInfos.Count > m_style - 2)
			{
				EclipseParamInfo eclipseParamInfo = m_eclipseParamInfos.get_Item(m_style - 2);
				value = eclipseParamInfo.m_eclipseColor;
				if (eclipseParamInfo.m_eclipseType > -1)
				{
					mfEclipseType = eclipseParamInfo.m_eclipseType;
				}
				if (!eclipseParamInfo.m_eclipseParam.Equals(Vector4.zero))
				{
					mEclipseParam = eclipseParamInfo.m_eclipseParam;
				}
			}
			Shader.SetGlobalColor(msGrayColorProperty, value);
			Shader.SetGlobalVector(msGrayProperty, new Vector4(mfEclipseRatio, mfEclipseType, mfEclipseWH.x, mfEclipseWH.y));
			Shader.SetGlobalVector(msGrayPosProperty, mEclipseParam);
		}
		else
		{
			Shader.SetGlobalVector(msGrayProperty, new Vector4(0f, mfEclipseType, 0f, 0f));
		}
		ShowOrHideEclipseEffect();
	}

	private void ShowOrHideEclipseEffect()
	{
		if (mbEnable)
		{
			bool flag = mfEclipseType < 0.5f;
			if (m_style <= 1)
			{
				mEclipseEfx.SetActiveSafely(flag);
			}
			else if (m_eclipseParamInfos.Count > m_style - 2)
			{
				m_eclipseParamInfos.get_Item(m_style - 2).SetActive(flag);
			}
			return;
		}
		mEclipseEfx.SetActiveSafely(p2: false);
		foreach (EclipseParamInfo eclipseParamInfo in m_eclipseParamInfos)
		{
			eclipseParamInfo.SetActive(p1: false);
		}
	}

	public static void ClearEclipseShader()
	{
		Shader.SetGlobalVector(msGrayProperty, Vector4.zero);
	}

	private void Update()
	{
		if (mbDirty)
		{
			mbDirty = false;
			Refresh();
		}
	}

	public void SetEclipseCenter(Vector3 p1)
	{
		mEclipseParam.x = p1.x;
		mEclipseParam.y = p1.y;
		mEclipseParam.z = p1.z;
		Shader.SetGlobalVector(msGrayPosProperty, mEclipseParam);
	}

	public Vector3 GetEclipseCenter()
	{
		return new Vector3(mEclipseParam.x, mEclipseParam.y, mEclipseParam.z);
	}

	public void SetEclipseRadius(float p1)
	{
		mEclipseParam.w = p1;
		Shader.SetGlobalVector(msGrayPosProperty, mEclipseParam);
	}

	public float GetEclipseRadius()
	{
		return mEclipseParam.w;
	}
}
