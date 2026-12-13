using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class ULRCollectActorBase : PrefabControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public GameObject m_hud;

	public float m_deltSpeed = 1f;

	public float m_maxScale = 2f;

	public float m_minScale = 0.5f;

	public int m_maxRotateY = 90;

	public int m_minRotateY = -90;

	public Animator m_animator;

	public ULRCollectSlotSetting m_slotSetting;

	private ConfigDataULRBoxOtherInfo m_otherInfo;

	private ConfigDataULRBoxInfo m_confInfo;

	public CinemachineVirtualCamera m_virtualCamera;

	public string m_idleAni = "Idle";

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_redpoint;

	public ULRBoxPosIndex PosIndex => m_slotSetting.m_type;

	public static ULRCollectActorBase CreateActor(ULRCollectSlotSetting _1, string _1, ConfigDataULRBoxOtherInfo _1, ConfigDataULRBoxInfo _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			return null;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(_1), _1.transform);
		if (gameObject == null)
		{
			return null;
		}
		ULRCollectActorBase uLRCollectActorBase = GameObjectUtility.AddControllerToGameObject<ULRCollectActorBase>(gameObject);
		uLRCollectActorBase.InitData(_1, _1, _1);
		return uLRCollectActorBase;
	}

	public void InitData(ULRCollectSlotSetting _1, ConfigDataULRBoxOtherInfo _1, ConfigDataULRBoxInfo _1)
	{
		m_slotSetting = _1;
		m_otherInfo = _1;
		m_confInfo = _1;
		m_maxScale = 2f;
		m_minScale = 0.5f;
		m_minRotateY = m_otherInfo.MinRaotate;
		m_maxRotateY = 360 - m_otherInfo.MinRaotate;
		OnInit();
	}

	public virtual void Stop()
	{
		OnUnIt();
		Object.DestroyImmediate(gameObject);
	}

	public void Tick()
	{
		OnTick();
	}

	protected virtual void OnInit()
	{
		m_animator = gameObject.GetComponentInChildren<Animator>();
		m_virtualCamera = m_slotSetting.GetComponentInChildren<CinemachineVirtualCamera>();
		m_slotSetting.m_relationObj.SetActiveSafely(_1: true);
		if (m_slotSetting.m_type == ULRBoxPosIndex.ULRBoxPosIndex_EntryBox)
		{
			m_idleAni = "DianCang01_Chest_01_Idle";
		}
		PlayAnimation(m_idleAni);
		if (m_slotSetting.m_type == ULRBoxPosIndex.ULRBoxPosIndex_EntryBox)
		{
			m_redpoint.SetActiveSafely(ULRCollectUtils.IsBoxRed(m_confInfo.ID));
		}
	}

	public void PlayOpenAni()
	{
		if (m_slotSetting.m_type == ULRBoxPosIndex.ULRBoxPosIndex_EntryBox)
		{
			PlayAnimation("DianCang01_Chest_01_open");
		}
	}

	protected virtual void OnUnIt()
	{
		EnableVirtualCamera(_1: false);
		m_animator = null;
		m_slotSetting = null;
		m_virtualCamera = null;
	}

	protected virtual void OnTick()
	{
	}

	public void OnPointerClick(PointerEventData _1)
	{
		PointClick();
	}

	public GameObject HudRoot()
	{
		if (m_hud != null)
		{
			return m_hud;
		}
		GameObject gameObject = UIUtility.FindChildGameObject(base.gameObject, "");
		if (gameObject != null)
		{
			m_hud = gameObject.gameObject;
			Debug.LogError("in hudRoot dummy is ~~~~ ");
			return m_hud;
		}
		return base.gameObject;
	}

	public void ResetRotationAndScale()
	{
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
	}

	public void UpdateRotation(Vector3 _1)
	{
		float num = gameObject.transform.localEulerAngles.y - _1.x * m_deltSpeed * Time.deltaTime;
		if (m_minRotateY > 0)
		{
			if (_1.x > 0f && gameObject.transform.localEulerAngles.y >= 270f)
			{
				num = Mathf.Max(m_maxRotateY, num);
				gameObject.transform.localEulerAngles = new Vector3(0f, num, 0f);
			}
			else if (_1.x < 0f && gameObject.transform.localEulerAngles.y <= 90f)
			{
				num = Mathf.Min(m_minRotateY, num);
				gameObject.transform.localEulerAngles = new Vector3(0f, num, 0f);
			}
			else
			{
				Quaternion localRotation = Quaternion.Euler(0f, num, 0f);
				gameObject.transform.localRotation = localRotation;
			}
		}
		else
		{
			Quaternion localRotation2 = Quaternion.Euler(0f, num, 0f);
			gameObject.transform.localRotation = localRotation2;
		}
	}

	public void UpdateScale(float _1)
	{
		float b = gameObject.transform.localScale.x + _1 * Time.deltaTime;
		b = Mathf.Max(m_minScale, b);
		b = Mathf.Min(b, m_maxScale);
		Vector3 localScale = Vector3.one * b;
		gameObject.transform.localScale = localScale;
	}

	public bool EnableVirtualCamera(bool _1)
	{
		bool result = false;
		if (m_virtualCamera != null)
		{
			m_virtualCamera.enabled = _1;
			result = true;
		}
		return result;
	}

	public virtual void PointClick()
	{
		PlayClickAnimation();
		Singleton<EventManager>.Instance._0024wNb(EventID.ULR_Type_Click, m_slotSetting.m_type, 0);
	}

	public virtual void PlayClickAnimation()
	{
		float num = PlayAnimation(m_slotSetting.m_clickAnimationName);
		if (num > 0f)
		{
			Singleton<TimerManager>.Instance.Start(num, () =>
			{
				PlayAnimation(m_idleAni);
			});
		}
	}

	public float PlayAnimation(string _1, bool _1 = true)
	{
		if (m_animator == null)
		{
			return 0f;
		}
		if (string.IsNullOrEmpty(_1))
		{
			return 0f;
		}
		if (_1)
		{
			m_animator.CrossFade(_1, 0.2f);
			m_animator.Update(0f);
			return m_animator.GetNextAnimatorStateInfo(0).length + 0.7f;
		}
		m_animator.Play(_1);
		return m_animator.GetCurrentAnimatorStateInfo(0).length + 0.8f;
	}
}
