using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorChangeMaterial : MonoBehaviour
{
	private static bool _InitShader;

	private static int _Progress;

	private static int _ColorHH;

	public Renderer mMeshRenderer;

	private Material mDefaultMat;

	public Material mOnSelMaterial;

	public Material mFadeMaterial;

	public Material mDissolveMaterial;

	private Color m_fadeColor;

	private Color m_normalColor;

	private Color mOnHitColor;

	private readonly Color mcHealColor = new Color(0.392f, 0.913f, 0.09f, 0.686f);

	private readonly Color m_actionEndGrayColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	private readonly Color mcDamageColor = new Color(0.859f, 0.153f, 0.153f, 0.686f);

	private readonly Color m_outBattleGrayColor = new Color(0.25f, 0.25f, 0.25f, 1f);

	private float mfDissolveProcess;

	private Tweener mOnHitTweener;

	private Tweener m_defaultTweener;

	private SceneActorMaterialHandle.ActorMaterialType m_oldMaterialState;

	private SceneActorMaterialHandle.ActorMaterialType m_curMaterialState;

	private float TransparentValue
	{
		get
		{
			if (SceneActor == null)
			{
				return 1f;
			}
			if (SceneActor.SceneActorMaterialHandle == null)
			{
				return 1f;
			}
			return SceneActor.SceneActorMaterialHandle.TransparentValue;
		}
	}

	private ActorBase SceneActor { get; set; }

	public void Init(ActorBase _1)
	{
		SceneActor = _1;
		if (mMeshRenderer == null)
		{
			mMeshRenderer = GetComponent<Renderer>();
		}
		if (mMeshRenderer != null)
		{
			mDefaultMat = mMeshRenderer.material;
			if (mDefaultMat == null)
			{
				Debug.LogError($"[SceneActor] 角色初始材质为空，Name: {((SceneActor != null) ? SceneActor.name : name)}");
				return;
			}
			m_normalColor = mDefaultMat.color;
			m_fadeColor = Color.white;
			if (SceneActor != null)
			{
				SceneActor.SceneActorMaterialHandle.EventOnValueChange += EventOnChangeMaterial;
			}
			ToTransparent(0f);
		}
		else
		{
			Debug.LogError("[Error] 角色不存在MeshRender组件：" + name);
		}
	}

	public void UnInit()
	{
		if (SceneActor != null && SceneActor.SceneActorMaterialHandle != null)
		{
			SceneActor.SceneActorMaterialHandle.EventOnValueChange -= EventOnChangeMaterial;
		}
		ImmediatelyToNormal();
		EnableMeshRender();
	}

	public void EventOnChangeMaterial(SceneActorMaterialHandle.ActorMaterialType _1, float _1, params object[] _1)
	{
		m_oldMaterialState = m_curMaterialState;
		m_curMaterialState = _1;
		switch (_1)
		{
		case SceneActorMaterialHandle.ActorMaterialType.Normal:
			if (m_oldMaterialState == SceneActorMaterialHandle.ActorMaterialType.Transparent)
			{
				ExitTransprent(_1, ImmediatelyToNormal);
			}
			else
			{
				ImmediatelyToNormal();
			}
			break;
		case SceneActorMaterialHandle.ActorMaterialType.ActionEndGray:
			if (m_oldMaterialState == SceneActorMaterialHandle.ActorMaterialType.Transparent)
			{
				ExitTransprent(_1, ImmediatelyToActionEndGray);
			}
			else
			{
				ImmediatelyToActionEndGray();
			}
			break;
		case SceneActorMaterialHandle.ActorMaterialType.OutBattleGray:
			ImmediatelyToOutBattleGray();
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Skill_Common:
			ImmediatelyToSkillSelect(Color.blue);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Skill_Good:
			ImmediatelyToSkillSelect(mcHealColor);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Skill_Bad:
			ImmediatelyToSkillSelect(mcDamageColor);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Summon:
			ToSummon(_1);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Retreat:
			ToRetreat(_1);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.DeadDissolve:
			ToDeadDissolve(_1);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Transparent:
			if (_1.Length != 0)
			{
				float num = (float)_1[0];
				SetTransparentAlpha(num, _1: true, _1);
			}
			else
			{
				ToTransparent(_1);
			}
			break;
		case SceneActorMaterialHandle.ActorMaterialType.OnHit:
			ImmediatelyToOnHit((ActorSign)_1[0], _1);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Black:
			ToBlack(_1);
			break;
		}
		Singleton<EventManager>.Instance._0024RNb(EventID.Character_Materail_Change);
	}

	public void SetTransparentAlpha(float _1, bool _1 = false, float _1 = 0f, Action _1 = null)
	{
		ResetTweener(m_defaultTweener);
		float a = mMeshRenderer.material.color.a;
		if (_1)
		{
			mMeshRenderer.material = mFadeMaterial;
			Singleton<EventManager>.Instance._0024RNb(EventID.Character_Materail_Change);
		}
		if (_1 > float.Epsilon)
		{
			m_fadeColor = m_normalColor;
			if (SceneActor != null)
			{
				SceneActorMaterialHandle sceneActorMaterialHandle = SceneActor.SceneActorMaterialHandle;
				if (sceneActorMaterialHandle != null && sceneActorMaterialHandle.IsActionEnd)
				{
					m_fadeColor = m_actionEndGrayColor;
				}
			}
			m_fadeColor.a = a;
			mMeshRenderer.material.color = m_fadeColor;
			m_defaultTweener = mMeshRenderer.material.DOFade(_1, _1).SetEase(Ease.InCubic).OnComplete(() =>
			{
				EnableMeshRender();
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			m_fadeColor.a = _1;
			mMeshRenderer.material.color = m_fadeColor;
			if (_1 != null)
			{
				_1();
			}
		}
		EnableMeshRender();
	}

	private void ImmediatelyToNormal()
	{
		ResetTweener(m_defaultTweener);
		RefreshMaterialAndColor(mDefaultMat, m_normalColor);
		EnableMeshRender();
		Singleton<EventManager>.Instance._0024RNb(EventID.Character_Materail_Change);
	}

	private void ImmediatelyToTransparent()
	{
		ResetTweener(m_defaultTweener);
		mMeshRenderer.material = mFadeMaterial;
		m_fadeColor.a = TransparentValue;
		mMeshRenderer.material.color = m_fadeColor;
		EnableMeshRender();
	}

	private void ImmediatelyToActionEndGray()
	{
		ResetTweener(m_defaultTweener);
		RefreshMaterialAndColor(mDefaultMat, m_actionEndGrayColor);
		EnableMeshRender();
		Singleton<EventManager>.Instance._0024RNb(EventID.Character_Materail_Change);
	}

	private void ImmediatelyToOutBattleGray()
	{
		ResetTweener(m_defaultTweener);
		RefreshMaterialAndColor(mDefaultMat, m_outBattleGrayColor);
		EnableMeshRender();
	}

	private void RefreshMaterialAndColor(Material _1, Color _1)
	{
		float transparentValue = TransparentValue;
		if (transparentValue > float.Epsilon && transparentValue < 1f)
		{
			m_fadeColor = _1;
			m_fadeColor.a = transparentValue;
			mMeshRenderer.material = mFadeMaterial;
			mMeshRenderer.material.color = m_fadeColor;
		}
		else
		{
			mMeshRenderer.material = _1;
			mMeshRenderer.material.color = _1;
		}
	}

	private void ToTransparent(float _1)
	{
		ResetTweener(m_defaultTweener, _1: true);
		m_fadeColor = ((m_oldMaterialState == SceneActorMaterialHandle.ActorMaterialType.ActionEndGray) ? m_actionEndGrayColor : m_normalColor);
		mMeshRenderer.material = mFadeMaterial;
		mMeshRenderer.material.color = m_fadeColor;
		m_fadeColor.a = 0f;
		if (_1 > 0f)
		{
			m_defaultTweener = mMeshRenderer.material.DOFade(0f, _1).SetEase(Ease.InCubic).OnComplete(DisableMeshRender);
			return;
		}
		mMeshRenderer.material.color = m_fadeColor;
		DisableMeshRender();
	}

	private void ExitTransprent(float _1, TweenCallback _1)
	{
		ResetTweener(m_defaultTweener, _1: true);
		mMeshRenderer.material = mFadeMaterial;
		mMeshRenderer.material.color = m_fadeColor;
		float transparentValue = TransparentValue;
		m_fadeColor.a = transparentValue;
		EnableMeshRender();
		if (_1 > 0f)
		{
			m_defaultTweener = mMeshRenderer.material.DOFade(transparentValue, _1).SetEase(Ease.InCubic).OnComplete(_1);
			return;
		}
		mMeshRenderer.material.color = m_fadeColor;
		_1?.Invoke();
	}

	private void ToSummon(float _1)
	{
		ResetTweener(m_defaultTweener, _1: true);
		mMeshRenderer.material = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Summon.mat");
		m_defaultTweener = mMeshRenderer.material.DOFade(0.5f, _1).SetEase(Ease.InCubic).OnComplete(ImmediatelyToNormal);
	}

	private void ToRetreat(float _1)
	{
		ResetTweener(m_defaultTweener, _1: true);
		mMeshRenderer.material = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Summon.mat");
		m_defaultTweener = mMeshRenderer.material.DOFade(1f, _1).SetEase(Ease.InCubic).OnComplete(DisableMeshRender);
	}

	private void ImmediatelyToSkillSelect(Color _1)
	{
		mMeshRenderer.material = mOnSelMaterial;
		mMeshRenderer.material.color = _1;
	}

	private void ToDeadDissolve(float _1)
	{
		if (mDissolveMaterial == null)
		{
			Debug.LogError($"[SceneActor] 角色死亡溶解材质为空 Name: {SceneActor.name}");
			return;
		}
		mMeshRenderer.material = mDissolveMaterial;
		ResetTweener(m_defaultTweener);
		m_defaultTweener = DOTween.To(() => mfDissolveProcess, (float num) =>
		{
			mfDissolveProcess = num;
		}, 1f, _1).OnUpdate(() =>
		{
			mMeshRenderer.material.SetFloat(_Progress, mfDissolveProcess);
		});
		mfDissolveProcess = 0f;
	}

	private void ToBlack(float _1)
	{
		ResetTweener(m_defaultTweener);
		mMeshRenderer.material = mDefaultMat;
		mMeshRenderer.material.color = Color.black;
		EnableMeshRender();
	}

	private void ImmediatelyToOnHit(ActorSign _1, float _1)
	{
		Material resource;
		switch (_1)
		{
		case ActorSign.ActorSign_Ice:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Ice.mat");
			break;
		case ActorSign.ActorSign_Fire:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Fire.mat");
			break;
		case ActorSign.ActorSign_Electricity:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Thunder.mat");
			break;
		case ActorSign.ActorSign_Light:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Light.mat");
			break;
		case ActorSign.ActorSign_Shadow:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Dark.mat");
			break;
		case ActorSign.ActorSign_Dusk:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Dusk.mat");
			break;
		case ActorSign.ActorSign_God:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Aacred.mat");
			break;
		case ActorSign.ActorSign_Demon:
			resource = Singleton<LoaderManager>.Instance.GetResource<Material>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Material_Effect_Demon.mat");
			break;
		default:
			return;
		}
		mOnHitColor = resource.GetColor(_ColorHH);
		mOnHitColor.a = 1f;
		mMeshRenderer.material = resource;
		mMeshRenderer.material.SetColor(_ColorHH, mOnHitColor);
		ResetTweener(mOnHitTweener);
		mOnHitTweener = DOTween.ToAlpha(() => mOnHitColor, (Color color) =>
		{
			mOnHitColor = color;
		}, 0.5f, _1).SetEase(Ease.InCubic).OnUpdate(() =>
		{
			mMeshRenderer.material.SetColor(_ColorHH, mOnHitColor);
		})
			.OnComplete(OnHitCompletedResetToPreState);
	}

	private void OnHitCompletedResetToPreState()
	{
		switch (m_oldMaterialState)
		{
		case SceneActorMaterialHandle.ActorMaterialType.Normal:
			ImmediatelyToNormal();
			break;
		case SceneActorMaterialHandle.ActorMaterialType.ActionEndGray:
			ImmediatelyToActionEndGray();
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Black:
			ToBlack(0f);
			break;
		default:
			ImmediatelyToNormal();
			break;
		}
		m_curMaterialState = m_oldMaterialState;
	}

	private void EnableMeshRender()
	{
		if (mMeshRenderer != null)
		{
			mMeshRenderer.gameObject.SetActiveSafely(_1: true);
		}
	}

	private void DisableMeshRender()
	{
		if (mMeshRenderer != null)
		{
			mMeshRenderer.gameObject.SetActiveSafely(_1: false);
		}
	}

	private void ResetTweener(Tweener _1, bool _1 = false)
	{
		if (_1 != null && _1.active && _1.IsPlaying())
		{
			_1.Kill(_1);
		}
	}

	private void OnEnable()
	{
		InitShaderID();
	}

	private static void InitShaderID()
	{
		if (!_InitShader)
		{
			_InitShader = true;
			_Progress = Shader.PropertyToID("_Progress");
			_ColorHH = Shader.PropertyToID("_ColorHH");
		}
	}
}
