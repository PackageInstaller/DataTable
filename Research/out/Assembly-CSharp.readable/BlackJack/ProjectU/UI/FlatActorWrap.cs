using System;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlatActorWrap : MonoBehaviour
{
	[SerializeField]
	private Button m_btn;

	[SerializeField]
	private bool m_isHalf;

	[SerializeField]
	private bool m_isFull;

	[SerializeField]
	private bool m_isBust;

	[SerializeField]
	private bool m_isDisplay;

	[SerializeField]
	private float m_staticScale = 1f;

	[SerializeField]
	private float m_spineScale = 1f;

	[SerializeField]
	private float m_l2dScale = 1f;

	private FlatActor m_staticActors;

	private FlatActor m_flatActor;

	private int m_actorId;

	private EFlatActorType m_actorType;

	private int m_live2DLayer;

	private bool needInvert;

	public Action<FlatActorWrap> actionOnClick;

	public bool isLooping
	{
		get
		{
			if (m_flatActor != null)
			{
				return m_flatActor.isLooping;
			}
			return false;
		}
	}

	public bool isWatingPlayAnimEnd
	{
		get
		{
			if (m_flatActor != null)
			{
				return m_flatActor.isWatingPlayAnimEnd;
			}
			return false;
		}
	}

	public void Init(FlatActor p1)
	{
		m_staticActors = p1;
		m_staticActors.SetActiveSafely(p2: false);
		m_live2DLayer = LayerMask.NameToLayer("UI");
		if (m_btn != null)
		{
			m_btn.onClick.AddListener(OnClick);
		}
	}

	public void InitSpine(SpineActor p1)
	{
		m_flatActor = p1;
		m_flatActor.Init();
		if (m_btn != null)
		{
			m_btn.onClick.AddListener(OnClick);
		}
	}

	public void UpdateSpineBlur(bool p1)
	{
		SpineActor spineActor = m_flatActor as SpineActor;
		if (spineActor != null)
		{
			spineActor.Blur(p1);
		}
	}

	public void SetActor(int p1, EFlatActorRootType p2, EFlatActorResourceType p3 = EFlatActorResourceType.Character, EFlatActorType p4 = EFlatActorType.None)
	{
		needInvert = false;
		string p5 = string.Empty;
		bool flag = false;
		Vector3 zero = Vector3.zero;
		Vector3 one = Vector3.one;
		switch (p3)
		{
		case EFlatActorResourceType.Picture:
			if (!CheckAndGetSpineInfoByCharacterPicture(p1, ref p4, out p5))
			{
				return;
			}
			break;
		case EFlatActorResourceType.CharacterShow:
			if (!CheckAndGetSpineInfoByCharacterShowInfo(p1, ref p4, out p5))
			{
				return;
			}
			break;
		case EFlatActorResourceType.Character:
			if (!CheckAndGetSpineInfoByCharacterInfo(p1, ref p4, out p5))
			{
				return;
			}
			break;
		}
		if (p1 == m_actorId && p4 == m_actorType)
		{
			UpdatePosition(flag, zero, one);
			return;
		}
		SetActorInternal(p1, p5, p2, p4, flag, zero, one);
		if (m_flatActor != null && (p2 == EFlatActorRootType.DialogLarge || p2 == EFlatActorRootType.DialogSmall))
		{
			m_flatActor.Play("idle_Dialog_Normal", "idle_Dialog_Normal", 0f, p4: true);
		}
	}

	public void SetCharacterActor(int p1, int p2, EFlatActorRootType p3)
	{
		EFlatActorType p4 = EFlatActorType.None;
		if (CheckAndGetSpineInfoByCharacterShowInfo(p2, ref p4, out var p5))
		{
			bool p6 = false;
			Vector3 zero = Vector3.zero;
			Vector3 one = Vector3.one;
			SetActorInternal(p1, p5, p3, p4, p6, zero, one);
			if (m_flatActor != null && (p3 == EFlatActorRootType.DialogLarge || p3 == EFlatActorRootType.DialogSmall))
			{
				m_flatActor.Play("idle_Dialog_Normal", "idle_Dialog_Normal", 0f, p4: true);
			}
		}
	}

	private bool CheckAndGetSpineInfoByCharacterPicture(int p1, ref EFlatActorType p2, out string p3)
	{
		ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(p1);
		if (configDataCharacterPicture != null && (p2 == EFlatActorType.Spine || (p2 == EFlatActorType.None && !string.IsNullOrEmpty(configDataCharacterPicture.Spine))))
		{
			p2 = EFlatActorType.Spine;
			p3 = configDataCharacterPicture.Spine;
			needInvert = configDataCharacterPicture.SpineInverted != 0;
			return true;
		}
		p3 = string.Empty;
		return false;
	}

	private bool CheckAndGetSpineInfoByCharacterInfo(int p1, ref EFlatActorType p2, out string p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null && CheckAndGetSpineInfoByCharacterShowInfo(configDataCharacterInfo.CharacterShowId, ref p2, out p3))
		{
			return true;
		}
		p3 = string.Empty;
		return false;
	}

	private bool CheckAndGetSpineInfoByCharacterShowInfo(int p1, ref EFlatActorType p2, out string p3)
	{
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1);
		if (configDataCharacterShowInfo != null && (p2 == EFlatActorType.Spine || (p2 == EFlatActorType.None && !string.IsNullOrEmpty(configDataCharacterShowInfo.Spine))))
		{
			p2 = EFlatActorType.Spine;
			p3 = configDataCharacterShowInfo.Spine;
			if (CharacterUtil.IsSkinNotHX(p1) && !string.IsNullOrEmpty(configDataCharacterShowInfo.SpineNHX))
			{
				p3 = configDataCharacterShowInfo.SpineNHX;
			}
			needInvert = configDataCharacterShowInfo.SpineInverted != 0;
			return true;
		}
		p3 = string.Empty;
		return false;
	}

	private void SetActorInternal(int p1, string p2, EFlatActorRootType p3, EFlatActorType p4, bool p5, Vector3 p6, Vector3 p7)
	{
		EFlatActorType actorType = m_actorType;
		FlatActor flatActor = m_flatActor;
		m_actorType = p4;
		m_actorId = p1;
		UnityEngine.Object obj = null;
		if (string.IsNullOrEmpty(p2))
		{
			return;
		}
		switch (p4)
		{
		case EFlatActorType.Static:
			obj = ResourceManager.Instance.LoadAssetSync<Sprite>(p2);
			break;
		default:
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p2);
			if (gameObject == null)
			{
				Debug.LogErrorFormat("找不到{0}立绘（spine）的资源路径:{1}", p1, p2);
				return;
			}
			Transform transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(p2, gameObject.transform, base.transform, CharResType.Spine);
			if (transform == null)
			{
				Debug.LogErrorFormat("无法Spawn {0}立绘（spine）的资源路径:{1}", p1, p2);
				return;
			}
			GameObject gameObject2 = transform.gameObject;
			FlatActor component = gameObject2.GetComponent<FlatActor>();
			component.Init();
			switch (p4)
			{
			case EFlatActorType.Spine:
				gameObject2.transform.localScale = Vector3.one * m_spineScale;
				break;
			case EFlatActorType.Static2:
				gameObject2.transform.localScale = Vector3.one * m_staticScale;
				break;
			}
			if (needInvert)
			{
				gameObject2.transform.localScale = new Vector3(0f - gameObject2.transform.localScale.x, gameObject2.transform.localScale.y, gameObject2.transform.localScale.z);
			}
			gameObject2.transform.localEulerAngles = Vector3.zero;
			Transform[] componentsInChildren = gameObject2.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = m_live2DLayer;
			}
			obj = component;
			break;
		}
		case EFlatActorType.None:
			break;
		}
		if (obj != null)
		{
			switch (p4)
			{
			case EFlatActorType.Static2:
			case EFlatActorType.Spine:
				m_flatActor = obj as FlatActor;
				break;
			case EFlatActorType.Static:
				m_flatActor = m_staticActors;
				m_flatActor.SetRes(obj);
				break;
			}
			if (m_flatActor != null)
			{
				UpdatePosition(p5, p6, p7);
				m_flatActor.SetActiveSafely(p2: true);
				m_flatActor.StartEyeBlink();
			}
		}
		else
		{
			m_staticActors.SetActiveSafely(p2: false);
		}
		if (actorType != EFlatActorType.Static && actorType != EFlatActorType.None)
		{
			DeSpawn(flatActor);
		}
	}

	public void SetEmpty()
	{
		if (m_flatActor != null)
		{
			m_flatActor.Stop(0f);
			switch (m_actorType)
			{
			case EFlatActorType.Static:
				m_flatActor.SetActiveSafely(p2: false);
				break;
			case EFlatActorType.Static2:
			case EFlatActorType.Spine:
				DeSpawn(m_flatActor);
				break;
			}
		}
		m_flatActor = null;
		m_actorId = -1;
		m_actorType = EFlatActorType.None;
	}

	private void OnClick()
	{
		if (actionOnClick != null)
		{
			actionOnClick(this);
		}
	}

	public void ClearCachedRes()
	{
		SetEmpty();
	}

	private void DeSpawn(FlatActor p1)
	{
		if (p1 != null)
		{
			p1.Stop(0f);
			p1.SetNormalColor();
			MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(p1.transform);
		}
	}

	private void UpdatePosition(bool p1, Vector3 p2, Vector3 p3)
	{
		if (m_actorType == EFlatActorType.Static || m_actorType == EFlatActorType.None)
		{
			return;
		}
		FlatActor flatActor = m_flatActor;
		if (!(null == flatActor) && !(null == flatActor.transform))
		{
			if (p1)
			{
				flatActor.transform.localScale = p3;
				flatActor.transform.localPosition = p2;
			}
			else if (m_isHalf)
			{
				flatActor.UpdateScale(flatActor.halfScale);
				flatActor.UpdatePos(flatActor.halfPivot);
			}
			else if (m_isFull)
			{
				flatActor.UpdateScale(flatActor.fullScale);
				flatActor.UpdatePos(flatActor.fullPivot);
			}
			else if (m_isBust)
			{
				flatActor.UpdateScale(flatActor.bustScale);
				flatActor.UpdatePos(flatActor.bustPivot);
			}
			else if (m_isDisplay)
			{
				flatActor.UpdateScale(flatActor.displayScale);
				flatActor.UpdatePos(flatActor.displayPivot);
			}
			else
			{
				flatActor.UpdateScale(Vector3.one);
				flatActor.UpdatePos(Vector3.zero);
			}
		}
	}

	public void SetNormalColor()
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.SetNormalColor();
		}
	}

	public void SetColor(Color p1)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.SetColor(p1);
		}
	}

	public void SetDisableColor()
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.SetDisableColor();
		}
	}

	public void StartMouthOpenClose(float p1, bool p2)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.StartMouthOpenClose(0.23f, 1f, 0.3f, p1, p2);
		}
	}

	public void SetParticleActive(bool p1)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.SetParticleActive(p1);
		}
	}

	public void StopMouthOpenClose()
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.StopMouthOpenClose();
		}
	}

	public void Play(string p1, float p2 = 0f, bool p3 = false, Action p4 = null)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Play(p1, p2, p3, p4);
		}
	}

	public void Play(string p1, string p2, float p3 = 0f, bool p4 = false)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Play(p1, p2, p3, p4);
		}
	}

	public void Stop(float p1)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Stop(p1);
		}
	}

	public void Pause()
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Pause();
		}
	}

	public void Resume()
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Resume();
		}
	}

	public void SetIsFull()
	{
		m_isFull = true;
		m_isHalf = false;
		m_isBust = false;
	}

	public void SetIsHalf()
	{
		m_isFull = false;
		m_isHalf = true;
		m_isBust = false;
	}

	public void SetIsBust()
	{
		m_isFull = false;
		m_isHalf = false;
		m_isBust = true;
	}

	private void OnDestroy()
	{
		ClearCachedRes();
	}
}
