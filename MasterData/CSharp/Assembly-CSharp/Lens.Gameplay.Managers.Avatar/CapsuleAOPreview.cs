using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.Avatar;

[ExecuteAlways]
public class CapsuleAOPreview : MonoBehaviour
{
	public BiologyAvatar _biologyData;

	public CapsuleRD[] _capsuleRds = new CapsuleRD[0];

	private CapsuleDataManager _capsuleDataManager = new CapsuleDataManager();

	private void Awake()
	{
		TryGetComponent<BiologyAvatar>(out _biologyData);
		if (CapsuleDataManager.Instance == null)
		{
			new CapsuleDataManager();
		}
	}

	public void RefreshCapsules()
	{
		_capsuleRds = GetComponentsInChildren<CapsuleRD>();
		_capsuleDataManager.CapsuleAOIntensity = _biologyData.capsuleAOIntensity;
		_capsuleDataManager.CapsuleCompress = _biologyData.capsuleCompress;
		_capsuleDataManager.InitData(_capsuleRds);
		_capsuleDataManager.UpdateCapsuleData(transform.position);
	}

	[ContextMenu("RefreshCapsulesInEditor")]
	public void RefreshCapsulesInEditor()
	{
		Shader.SetGlobalFloat("_CapsuleAOIntensity", _biologyData.capsuleAOIntensity);
		Shader.SetGlobalFloat("_CapsuleCompress", _biologyData.capsuleCompress);
	}

	private void Update()
	{
		if (_capsuleRds != null && _capsuleRds.Length != 0)
		{
			_capsuleDataManager.CapsuleAOIntensity = _biologyData.capsuleAOIntensity;
			_capsuleDataManager.CapsuleCompress = _biologyData.capsuleCompress;
			_capsuleDataManager.UpdateCapsuleData(transform.position);
		}
	}

	private void OnDestroy()
	{
		CapsuleDataManager.Instance.OnBreak();
	}
}
