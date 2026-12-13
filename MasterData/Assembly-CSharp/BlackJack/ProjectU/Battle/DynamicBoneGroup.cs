using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class DynamicBoneGroup : MonoBehaviour, IQualityInterface
{
	public enum E_LOD
	{
		E_HIGH,
		E_MIDDLE,
		E_LOW,
		E_AUTO,
		E_MAX
	}

	public E_LOD meLod = E_LOD.E_AUTO;

	private DynamicBone[] mDynamicBones;

	private Transform mCacheTrm;

	private static float[] msfDistance = new float[4] { 10f, 15f, 20f, 30f };

	private static float[] msfFrame = new float[4] { 60f, 30f, 15f, 0f };

	private const float mcfDeadZone = 10f;

	private float mfFrameRatio = 1f;

	private Camera m_MainCamera;

	public Camera MainCamera
	{
		get
		{
			if (m_MainCamera == null)
			{
				m_MainCamera = Camera.main;
			}
			return m_MainCamera;
		}
	}

	public void SetLod(E_LOD _1)
	{
		if (meLod == _1)
		{
			return;
		}
		meLod = _1;
		if (meLod == E_LOD.E_AUTO)
		{
			InvokeRepeating("AutoAdjustFrame", Random.Range(0f, 1f), 1f);
			return;
		}
		CancelInvoke("AutoAdjustFrame");
		float frame = GetFrame((int)meLod);
		DynamicBone[] array = mDynamicBones;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].m_UpdateRate = frame;
		}
	}

	private void Start()
	{
		mDynamicBones = gameObject.GetComponents<DynamicBone>();
		mCacheTrm = transform;
		RegisterQualityChange();
		ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		if (meLod == E_LOD.E_AUTO)
		{
			InvokeRepeating("AutoAdjustFrame", Random.Range(0f, 1f), 1f);
		}
	}

	private void OnDestroy()
	{
		RemoveQualityChange();
	}

	private void AutoAdjustFrame()
	{
		Transform transform = MainCamera.transform;
		if (!(MainCamera != null) || !gameObject.activeInHierarchy || mDynamicBones == null || mDynamicBones.Length == 0)
		{
			return;
		}
		if (IsInFrustum())
		{
			float num = Vector3.Dot(transform.position - mCacheTrm.position, transform.forward);
			float num2 = num * num;
			int i;
			for (i = 0; i < msfDistance.Length && !(num2 < msfDistance[i] * msfDistance[i]); i++)
			{
			}
			float frame = GetFrame(i);
			DynamicBone[] array = mDynamicBones;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].m_UpdateRate = frame;
			}
		}
		else
		{
			DynamicBone[] array = mDynamicBones;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].m_UpdateRate = 0f;
			}
		}
	}

	private bool IsInFrustum()
	{
		bool result = false;
		Vector3 vector = MainCamera.WorldToScreenPointByScreenSize(mCacheTrm.position);
		if (vector.x > -10f && vector.x < (float)Screen.width + 10f && vector.y > -10f && vector.y < (float)Screen.height + 10f)
		{
			result = true;
		}
		return result;
	}

	private float GetFrame(int _1)
	{
		return mfFrameRatio * msfFrame[_1];
	}

	public void ChangeQuality(int _1)
	{
		switch (_1)
		{
		case 0:
			mfFrameRatio = 0.5f;
			break;
		case 1:
			mfFrameRatio = 0.75f;
			break;
		case 2:
			mfFrameRatio = 1f;
			break;
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.Quality_Change, ChangeQuality);
	}
}
