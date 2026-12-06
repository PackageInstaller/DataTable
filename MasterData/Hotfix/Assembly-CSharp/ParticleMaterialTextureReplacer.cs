using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class ParticleMaterialTextureReplacer : MonoBehaviour
{
	private ParticleSystem _particle;

	private Material _mat;

	private float _startXScale;

	private void Awake()
	{
		_particle = GetComponent<ParticleSystem>();
		if (_particle != null)
		{
			_startXScale = _particle.main.startSizeX.constant;
			Renderer component = GetComponent<Renderer>();
			if (component != null)
			{
				_mat = component.sharedMaterial;
			}
		}
	}

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__changeMaterialTexture>(sig_Scenario__changeMaterialTexture);
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__changeMaterialTexture>(sig_Scenario__changeMaterialTexture);
	}

	private void sig_Scenario__changeMaterialTexture(Texture tex, float texWidth)
	{
		if (!(tex == null) && !(_mat == null) && !(_particle == null) && !(texWidth <= 0f))
		{
			_mat.mainTexture = tex;
			ParticleSystem.MainModule main = _particle.main;
			main.startSizeX = new ParticleSystem.MinMaxCurve(_startXScale * (texWidth / GUIRoot.BASE_PIXEL_X));
		}
	}
}
