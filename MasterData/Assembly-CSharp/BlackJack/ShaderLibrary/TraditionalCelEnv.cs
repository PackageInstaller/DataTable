using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ShaderLibrary;

[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(BattleSceneOverlay))]
public class TraditionalCelEnv : MonoBehaviour
{
	[Serializable]
	public class DirectionalLight
	{
		public Color color = Color.white;

		public Vector3 position = Vector3.zero;

		public float intensity = 1f;
	}

	[Serializable]
	public struct CharacterLightProfile : IEquatable<CharacterLightProfile>
	{
		public string curSelectedProfileName = "";

		public bool Equals(CharacterLightProfile _1)
		{
			return GetHashCode() == _1.GetHashCode();
		}

		public CharacterLightProfile(bool _1 = false)
		{
		}
	}

	public Vector3 lightEulerAngles = Vector3.zero;

	public Quaternion lightRotation = Quaternion.identity;

	public DirectionalLight directionalLight = new DirectionalLight();

	public bool directionalLightAni;

	public Color directionalLightColor = Color.white;

	public Vector3 directionalLightPosition = Vector3.zero;

	public float directionalLightIntensity = 1f;

	public float pointLightAttenuationMax = 0.2f;

	public float pointLightDynamicIntensityMax;

	public float pointLightDynamicIntensityMin = 1f;

	public float pointLightExtraSaturate = 0.32f;

	public GameObject focus;

	public bool overrideCharacterLightProfile;

	public CharacterLightProfile characterLightProfile = new CharacterLightProfile(_1: true);

	private static TraditionalCelEnv sInstanceCache;

	private static List<TraditionalCelEnv> sInstances = new List<TraditionalCelEnv>();

	private static List<TraditionalCelEnv> sGlobalCharacterLightProfileEnv = new List<TraditionalCelEnv>();

	private GameObject mPrevFocus;

	private BattleSceneOverlay mLightCompo;

	public Vector3 characterLightDir { get; set; }

	public CharacterLightProfile workingCharacterLightProfile
	{
		get
		{
			if ((bool)focus && overrideCharacterLightProfile)
			{
				return characterLightProfile;
			}
			if (sGlobalCharacterLightProfileEnv.Count > 0)
			{
				return sGlobalCharacterLightProfileEnv.get_Item(sGlobalCharacterLightProfileEnv.Count - 1).characterLightProfile;
			}
			return new CharacterLightProfile(_1: true);
		}
	}

	public static TraditionalCelEnv GetGlobalInstance(Scene _1)
	{
		if ((bool)sInstanceCache && sInstanceCache.gameObject.scene == _1)
		{
			return sInstanceCache;
		}
		sInstances.RemoveAll((TraditionalCelEnv traditionalCelEnv2) => !traditionalCelEnv2);
		TraditionalCelEnv traditionalCelEnv = null;
		if (sInstances.Count > 0)
		{
			int num = sInstances.Count - 1;
			while ((!traditionalCelEnv || !traditionalCelEnv.isActiveAndEnabled || (bool)traditionalCelEnv.focus || traditionalCelEnv.gameObject.scene != _1) && num >= 0)
			{
				traditionalCelEnv = sInstances.get_Item(num);
				num--;
			}
		}
		if ((bool)traditionalCelEnv)
		{
			sInstanceCache = traditionalCelEnv;
		}
		return traditionalCelEnv;
	}

	public static TraditionalCelEnv GetShadingEnvFor(GameObject _1)
	{
		for (int i = 0; i < sInstances.Count; i++)
		{
			if ((bool)sInstances.get_Item(i) && sInstances.get_Item(i).isActiveAndEnabled && (bool)sInstances.get_Item(i).focus && _1.transform.IsChildOf(sInstances.get_Item(i).focus.transform) && sInstances.get_Item(i).gameObject.scene == _1.scene)
			{
				return sInstances.get_Item(i);
			}
		}
		return GetGlobalInstance(_1.scene);
	}

	private void Awake()
	{
		mLightCompo = UnityEngine.Object.FindObjectOfType<BattleSceneOverlay>();
	}

	private void OnEnable()
	{
		sInstances.Add(this);
		sInstanceCache = null;
		if (overrideCharacterLightProfile && focus == null)
		{
			sGlobalCharacterLightProfileEnv.Add(this);
		}
		UpdateDirectionalLight();
	}

	private void OnDisable()
	{
		sInstances.Remove(this);
		sGlobalCharacterLightProfileEnv.Remove(this);
		sInstanceCache = null;
	}

	private void Update()
	{
		UpdateDirectionalLight();
	}

	private void UpdateDirectionalLight()
	{
		if (mLightCompo != null)
		{
			characterLightDir = mLightCompo.mLightTrm.forward.normalized;
		}
	}

	public Quaternion GetLightQuaternion()
	{
		return lightRotation;
	}

	public Quaternion GetFaceLightQuaternion()
	{
		return Quaternion.LookRotation(GetFaceLight());
	}

	public Vector3 GetFaceLight()
	{
		return new Vector3(characterLightDir.y, 0f - characterLightDir.x, characterLightDir.z);
	}

	public void SetPointLightParam(float _1, float _1, float _1, float _1)
	{
		pointLightAttenuationMax = _1;
		pointLightDynamicIntensityMax = _1;
		pointLightDynamicIntensityMin = _1;
		pointLightExtraSaturate = _1;
	}

	public void SetLightRotation(Quaternion _1)
	{
		lightEulerAngles = _1.eulerAngles;
		lightRotation = _1;
	}

	public void CopyFrom(TraditionalCelEnv _1)
	{
		lightRotation = _1.lightRotation;
	}
}
