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

	public void UpdateSceneEclipseWithCircle(bool _1, int _1, Vector3 _1, float _1)
	{
		mbEnable = _1;
		m_style = _1;
		mEclipseParam = _1;
		mEclipseParam.w = _1;
		mfEclipseType = 0f;
		Refresh();
	}

	public void UpdateSceneEclipseWithRect(bool _1, int _1, Vector3 _1, Vector2 _1)
	{
		mbEnable = _1;
		m_style = _1;
		mEclipseParam = _1;
		mfEclipseWH = _1;
		mfEclipseType = 1f;
		Refresh();
	}

	private void Start()
	{
		Refresh();
	}

	public void SetEnable(bool _1)
	{
		mbEnable = _1;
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
		mEclipseEfx.SetActiveSafely(_1: false);
		foreach (EclipseParamInfo eclipseParamInfo in m_eclipseParamInfos)
		{
			eclipseParamInfo.SetActive(_1: false);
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

	public void SetEclipseCenter(Vector3 _1)
	{
		mEclipseParam.x = _1.x;
		mEclipseParam.y = _1.y;
		mEclipseParam.z = _1.z;
		Shader.SetGlobalVector(msGrayPosProperty, mEclipseParam);
	}

	public Vector3 GetEclipseCenter()
	{
		return new Vector3(mEclipseParam.x, mEclipseParam.y, mEclipseParam.z);
	}

	public void SetEclipseRadius(float _1)
	{
		mEclipseParam.w = _1;
		Shader.SetGlobalVector(msGrayPosProperty, mEclipseParam);
	}

	public float GetEclipseRadius()
	{
		return mEclipseParam.w;
	}
}
