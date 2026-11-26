using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.Examples;

public class SiMonsterSimpleLODmpleLOD : MonoBehaviour
{
	[Tooltip("The distance to step to another LOD")]
	[Range(0.01f, 100f)]
	public float lodDistance = 5f;

	[Tooltip("Look for LOD slots in the library.")]
	public bool swapSlots;

	[Tooltip("This value is subtracted from the slot LOD counter.")]
	public int lodOffset;

	[Tooltip("This is the max LOD to search for if the current LOD can't be found.")]
	public int maxLOD = 3;

	[Tooltip("The maximum scale reduction (8 means the texture can be reduced in half 8 times)")]
	public int maxReduction = 8;

	[Tooltip("Allow the system to drop slots based on the SlotDataAsset MaxLOD")]
	public bool useSlotDropping;

	[Tooltip("How much of a movement buffer before triggering an LOD change again. This is to stop thrashing at edges 4.99->5.0->4.99, etc")]
	public float BufferZone = 0.5f;

	private int _currentLOD = -1;

	private float lastDist;

	private float NextTime;

	[Tooltip("How much time must pass before this is checked again. Default = 0.5 seconds")]
	public float MinCheck = 0.5f;

	[Tooltip("Random Variance in time (added to MinCheck) so that everything doesn't trigger at the same time. Default = 0.25 seconds")]
	public float CheckRange = 0.25f;

	private Transform _cameraTransform;

	private bool initialized;

	public int CurrentLOD => _currentLOD - lodOffset;

	public void SetSwapSlots(bool swapSlots, int lodOffset)
	{
		this.lodOffset = lodOffset;
		this.swapSlots = swapSlots;
		ProcessRecipe(_currentLOD);
	}

	public void Awake()
	{
		_currentLOD = -1;
	}

	public void OnEnable()
	{
		if (SingletonMono<CameraManager>.isInstanced)
		{
			_cameraTransform = CameraManager.mainCamera.transform;
		}
		else if (Camera.main != null)
		{
			_cameraTransform = Camera.main.transform;
		}
	}

	public void CharacterCreated(AvatarData avatarData)
	{
		if (!_cameraTransform)
		{
			if (SingletonMono<CameraManager>.isInstanced)
			{
				_cameraTransform = CameraManager.mainCamera.transform;
			}
			else if (Camera.main != null)
			{
				_cameraTransform = Camera.main.transform;
			}
			if (!_cameraTransform)
			{
				Debug.LogError("Unable to find main camera!!!");
				return;
			}
		}
		initialized = true;
	}

	public void CharacterBegun(AvatarData avatarData)
	{
		if (!_cameraTransform)
		{
			if (SingletonMono<CameraManager>.isInstanced)
			{
				_cameraTransform = CameraManager.mainCamera.transform;
			}
			else if (Camera.main != null)
			{
				_cameraTransform = Camera.main.transform;
			}
			if (!_cameraTransform)
			{
				Debug.LogError("Unable to find main camera!!!");
				return;
			}
		}
		initialized = true;
		PerformLodCheck();
	}

	public void Update()
	{
		if (initialized && Time.time > NextTime)
		{
			PerformLodCheck();
			NextTime = Time.time + MinCheck;
			if (CheckRange > 0f)
			{
				NextTime += Random.Range(0f, CheckRange);
			}
		}
	}

	private void PerformLodCheck()
	{
		if (lodDistance < 0f)
		{
			return;
		}
		if (!_cameraTransform)
		{
			if (SingletonMono<CameraManager>.isInstanced)
			{
				_cameraTransform = CameraManager.mainCamera.transform;
			}
			else if (Camera.main != null)
			{
				_cameraTransform = Camera.main.transform;
			}
			if (!_cameraTransform)
			{
				Debug.LogError("Unable to find main camera!");
				return;
			}
		}
		float magnitude = (transform.position - _cameraTransform.position).magnitude;
		float num = lodDistance;
		float num2 = 1f;
		int num3 = 0;
		float num4 = 1f / (float)maxReduction;
		while (lodDistance != 0f && magnitude > num)
		{
			num *= 2f;
			num2 *= 0.5f;
			num3++;
		}
		if (_currentLOD != num3)
		{
			lastDist = magnitude;
			_currentLOD = num3;
		}
		if (num2 < num4)
		{
			num2 = num4;
		}
		ProcessRecipe(num3);
	}

	private bool ProcessRecipe(int currentLevel)
	{
		bool result = false;
		if (_currentLOD == currentLevel)
		{
			return false;
		}
		_ = _currentLOD;
		_ = maxLOD;
		return result;
	}
}
