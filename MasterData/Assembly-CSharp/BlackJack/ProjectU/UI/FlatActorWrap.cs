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

	public void Init(FlatActor _1)
	{
		m_staticActors = _1;
		m_staticActors.SetActiveSafely(_1: false);
		m_live2DLayer = LayerMask.NameToLayer("UI");
		if (m_btn != null)
		{
			m_btn.onClick.AddListener(OnClick);
		}
	}

	public void InitSpine(SpineActor _1)
	{
		m_flatActor = _1;
		m_flatActor.Init();
		if (m_btn != null)
		{
			m_btn.onClick.AddListener(OnClick);
		}
	}

	public void UpdateSpineBlur(bool _1)
	{
		SpineActor spineActor = m_flatActor as SpineActor;
		if (spineActor != null)
		{
			spineActor.Blur(_1);
		}
	}

	public void SetActor(int _1, EFlatActorRootType _1, EFlatActorResourceType _1 = EFlatActorResourceType.Character, EFlatActorType _1 = EFlatActorType.None)
	{
		needInvert = false;
		string _2 = string.Empty;
		bool flag = false;
		Vector3 zero = Vector3.zero;
		Vector3 one = Vector3.one;
		switch (_1)
		{
		case EFlatActorResourceType.Picture:
			if (!CheckAndGetSpineInfoByCharacterPicture(_1, ref _1, out _2))
			{
				return;
			}
			break;
		case EFlatActorResourceType.CharacterShow:
			if (!CheckAndGetSpineInfoByCharacterShowInfo(_1, ref _1, out _2))
			{
				return;
			}
			break;
		case EFlatActorResourceType.Character:
			if (!CheckAndGetSpineInfoByCharacterInfo(_1, ref _1, out _2))
			{
				return;
			}
			break;
		}
		if (_1 == m_actorId && _1 == m_actorType)
		{
			UpdatePosition(flag, zero, one);
			return;
		}
		SetActorInternal(_1, _2, _1, _1, flag, zero, one);
		if (m_flatActor != null && (_1 == EFlatActorRootType.DialogLarge || _1 == EFlatActorRootType.DialogSmall))
		{
			m_flatActor.Play("idle_Dialog_Normal", "idle_Dialog_Normal", 0f, _1: true);
		}
	}

	public void SetCharacterActor(int _1, int _1, EFlatActorRootType _1)
	{
		EFlatActorType _2 = EFlatActorType.None;
		if (CheckAndGetSpineInfoByCharacterShowInfo(_1, ref _2, out var _3))
		{
			bool flag = false;
			Vector3 zero = Vector3.zero;
			Vector3 one = Vector3.one;
			SetActorInternal(_1, _3, _1, _2, flag, zero, one);
			if (m_flatActor != null && (_1 == EFlatActorRootType.DialogLarge || _1 == EFlatActorRootType.DialogSmall))
			{
				m_flatActor.Play("idle_Dialog_Normal", "idle_Dialog_Normal", 0f, _1: true);
			}
		}
	}

	private bool CheckAndGetSpineInfoByCharacterPicture(int _1, ref EFlatActorType _1, out string _1)
	{
		ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(_1);
		if (configDataCharacterPicture != null && (_1 == EFlatActorType.Spine || (_1 == EFlatActorType.None && !string.IsNullOrEmpty(configDataCharacterPicture.Spine))))
		{
			_1 = EFlatActorType.Spine;
			_1 = configDataCharacterPicture.Spine;
			needInvert = configDataCharacterPicture.SpineInverted != 0;
			return true;
		}
		_1 = string.Empty;
		return false;
	}

	private bool CheckAndGetSpineInfoByCharacterInfo(int _1, ref EFlatActorType _1, out string _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null && CheckAndGetSpineInfoByCharacterShowInfo(configDataCharacterInfo.CharacterShowId, ref _1, out _1))
		{
			return true;
		}
		_1 = string.Empty;
		return false;
	}

	private bool CheckAndGetSpineInfoByCharacterShowInfo(int _1, ref EFlatActorType _1, out string _1)
	{
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
		if (configDataCharacterShowInfo != null && (_1 == EFlatActorType.Spine || (_1 == EFlatActorType.None && !string.IsNullOrEmpty(configDataCharacterShowInfo.Spine))))
		{
			_1 = EFlatActorType.Spine;
			_1 = configDataCharacterShowInfo.Spine;
			if (CharacterUtil.IsSkinNotHX(_1) && !string.IsNullOrEmpty(configDataCharacterShowInfo.SpineNHX))
			{
				_1 = configDataCharacterShowInfo.SpineNHX;
			}
			needInvert = configDataCharacterShowInfo.SpineInverted != 0;
			return true;
		}
		_1 = string.Empty;
		return false;
	}

	private void SetActorInternal(int _1, string _1, EFlatActorRootType _1, EFlatActorType _1, bool _1, Vector3 _1, Vector3 _1)
	{
		EFlatActorType actorType = m_actorType;
		FlatActor flatActor = m_flatActor;
		m_actorType = _1;
		m_actorId = _1;
		UnityEngine.Object obj = null;
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		switch (_1)
		{
		case EFlatActorType.Static:
			obj = ResourceManager.Instance.LoadAssetSync<Sprite>(_1);
			break;
		default:
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(_1);
			if (gameObject == null)
			{
				Debug.LogErrorFormat("找不到{0}立绘（spine）的资源路径:{1}", _1, _1);
				return;
			}
			Transform transform = MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn(_1, gameObject.transform, base.transform, CharResType.Spine);
			if (transform == null)
			{
				Debug.LogErrorFormat("无法Spawn {0}立绘（spine）的资源路径:{1}", _1, _1);
				return;
			}
			GameObject gameObject2 = transform.gameObject;
			FlatActor component = gameObject2.GetComponent<FlatActor>();
			component.Init();
			switch (_1)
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
			switch (_1)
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
				UpdatePosition(_1, _1, _1);
				m_flatActor.SetActiveSafely(_1: true);
				m_flatActor.StartEyeBlink();
			}
		}
		else
		{
			m_staticActors.SetActiveSafely(_1: false);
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
				m_flatActor.SetActiveSafely(_1: false);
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

	private void DeSpawn(FlatActor _1)
	{
		if (_1 != null)
		{
			_1.Stop(0f);
			_1.SetNormalColor();
			MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(_1.transform);
		}
	}

	private void UpdatePosition(bool _1, Vector3 _1, Vector3 _1)
	{
		if (m_actorType == EFlatActorType.Static || m_actorType == EFlatActorType.None)
		{
			return;
		}
		FlatActor flatActor = m_flatActor;
		if (!(null == flatActor) && !(null == flatActor.transform))
		{
			if (_1)
			{
				flatActor.transform.localScale = _1;
				flatActor.transform.localPosition = _1;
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

	public void SetColor(Color _1)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.SetColor(_1);
		}
	}

	public void SetDisableColor()
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.SetDisableColor();
		}
	}

	public void StartMouthOpenClose(float _1, bool _1)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.StartMouthOpenClose(0.23f, 1f, 0.3f, _1, _1);
		}
	}

	public void SetParticleActive(bool _1)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.SetParticleActive(_1);
		}
	}

	public void StopMouthOpenClose()
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.StopMouthOpenClose();
		}
	}

	public void Play(string _1, float _1 = 0f, bool _1 = false, Action _1 = null)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Play(_1, _1, _1, _1);
		}
	}

	public void Play(string _1, string _1, float _1 = 0f, bool _1 = false)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Play(_1, _1, _1, _1);
		}
	}

	public void Stop(float _1)
	{
		if (!(m_flatActor == null))
		{
			m_flatActor.Stop(_1);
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
