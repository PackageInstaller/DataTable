using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.Examples;

public class SimpleLOD : MonoBehaviour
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

	private DynamicCharacterAvatar _avatar;

	private AvatarData _avatarData;

	private Transform _cameraTransform;

	private bool initialized;

	private List<string> m_removeSubSlot = new List<string>();

	private List<string> m_newSubSlot = new List<string>();

	public int CurrentLOD => _currentLOD - lodOffset;

	public void SetSwapSlots(bool swapSlots, int lodOffset)
	{
		this.lodOffset = lodOffset;
		this.swapSlots = swapSlots;
		if (ProcessRecipe(_currentLOD))
		{
			_avatarData.Dirty(dnaDirty: true, textureDirty: false, meshDirty: true, additionalSkeletonDirty: true);
		}
	}

	public void Awake()
	{
		_currentLOD = -1;
	}

	public void OnEnable()
	{
		if (TryGetComponent<DynamicCharacterAvatar>(out _avatar))
		{
			_avatar.CharacterBegun.AddListener(CharacterBegun);
		}
		else if (TryGetComponent<AvatarData>(out _avatarData))
		{
			_avatarData.CharacterCreated.AddListener(CharacterCreated);
		}
		if (_cameraTransform == null)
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
	}

	public void SetCamera(Camera camera, int lodDistance)
	{
		_cameraTransform = camera.transform;
		this.lodDistance = lodDistance;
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
		if (_avatarData == null)
		{
			_avatarData = gameObject.GetComponent<AvatarData>();
		}
		if (_avatarData == null || _avatarData.umaRecipe == null || lodDistance < 0f)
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
		int num2 = 0;
		while (lodDistance != 0f && magnitude > num)
		{
			num *= 2f;
			num2++;
		}
		if (_currentLOD != num2 && num2 <= maxLOD)
		{
			lastDist = magnitude;
			_currentLOD = num2;
			if (ProcessRecipe(num2))
			{
				_avatarData.Dirty(dnaDirty: true, textureDirty: true, meshDirty: true, additionalSkeletonDirty: true);
			}
		}
		if (_avatarData.isMeshDirty && ProcessRecipe(num2))
		{
			_avatarData.Dirty(dnaDirty: true, textureDirty: true, meshDirty: true, additionalSkeletonDirty: true);
		}
	}

	private bool ProcessRecipe(int currentLevel)
	{
		bool result = false;
		if (_avatarData.umaRecipe.slotDataList == null)
		{
			return false;
		}
		m_removeSubSlot.Clear();
		m_newSubSlot.Clear();
		for (int i = 0; i < _avatarData.umaRecipe.slotDataList.Length; i++)
		{
			SlotData slotData = _avatarData.umaRecipe.slotDataList[i];
			if (!(slotData != null) || slotData.asset.subMeshIndex != 0)
			{
				continue;
			}
			if (useSlotDropping)
			{
				if (slotData.MaxLod > -1 && _currentLOD > slotData.MaxLod)
				{
					if (!slotData.Suppressed)
					{
						result = true;
					}
					slotData.Suppressed = true;
				}
				else
				{
					if (slotData.Suppressed)
					{
						result = true;
					}
					slotData.Suppressed = false;
				}
			}
			bool flag = false;
			int num = currentLevel - lodOffset;
			while (num >= 0)
			{
				if (num != slotData.lod)
				{
					string text = string.Format(slotData.slotLodFillName, num);
					if (slotData.slotName != text && ContextBase.Instance.HasSlot(text))
					{
						string text2 = string.Format(slotData.slotOverlayLodFillName, num);
						List<OverlayData> list = new List<OverlayData>();
						if (!ContextBase.Instance.HasOverlay(text2))
						{
							break;
						}
						list.Add(ContextBase.Instance.InstantiateOverlay(text2));
						SlotData slotData2 = ContextBase.Instance.InstantiateSlot(text, list);
						_avatarData.umaRecipe.slotDataList[i] = slotData2;
						if (slotData.asset.subMeshIndex == 0)
						{
							for (int num2 = slotData.asset.meshData.subMeshCount - 1; num2 > 0; num2--)
							{
								m_removeSubSlot.Add(string.Format(slotData.slotGroupFill, num2, slotData.lod));
							}
							for (int num3 = slotData2.asset.meshData.subMeshCount - 1; num3 > 0; num3--)
							{
								m_newSubSlot.Add(string.Format(slotData.slotGroupFill, num3, num));
							}
						}
						flag = true;
						result = true;
						break;
					}
					num--;
					continue;
				}
				flag = true;
				break;
			}
			if (flag)
			{
				continue;
			}
			for (int j = currentLevel - lodOffset + 1; j <= maxLOD && j != slotData.lod; j++)
			{
				string text3 = string.Format(slotData.slotLodFillName, j);
				if (!(slotData.slotName != text3) || !ContextBase.Instance.HasSlot(text3))
				{
					continue;
				}
				string text4 = string.Format(slotData.slotOverlayLodFillName, j.ToString());
				List<OverlayData> list2 = new List<OverlayData>();
				list2.Add(ContextBase.Instance.InstantiateOverlay(text4));
				SlotData slotData3 = ContextBase.Instance.InstantiateSlot(text3, list2);
				_avatarData.umaRecipe.slotDataList[i] = slotData3;
				if (slotData.asset.subMeshIndex == 0)
				{
					for (int num4 = slotData.asset.meshData.subMeshCount - 1; num4 >= 0; num4--)
					{
						m_removeSubSlot.Add(string.Format(slotData.slotGroupFill, num4, slotData.lod));
					}
					for (int num5 = slotData3.asset.meshData.subMeshCount - 1; num5 >= 0; num5--)
					{
						m_newSubSlot.Add(string.Format(slotData.slotGroupFill, num5, j));
					}
				}
				result = true;
				break;
			}
		}
		if (m_removeSubSlot.Count > 0)
		{
			List<SlotData> list3 = new List<SlotData>();
			for (int num6 = _avatarData.umaRecipe.slotDataList.Length - 1; num6 >= 0; num6--)
			{
				SlotData slotData4 = _avatarData.umaRecipe.slotDataList[num6];
				bool flag2 = false;
				for (int num7 = m_removeSubSlot.Count - 1; num7 >= 0; num7--)
				{
					if (slotData4 != null && slotData4.slotName == m_removeSubSlot.get_Item(num7))
					{
						result = true;
						flag2 = true;
					}
				}
				if (!flag2)
				{
					list3.Add(slotData4);
				}
			}
			_avatarData.umaRecipe.slotDataList = list3.ToArray();
			m_removeSubSlot.Clear();
		}
		if (m_newSubSlot.Count > 0)
		{
			List<SlotData> list4 = new List<SlotData>();
			list4.AddRange(_avatarData.umaRecipe.slotDataList);
			for (int num8 = m_newSubSlot.Count - 1; num8 >= 0; num8--)
			{
				bool flag3 = false;
				for (int num9 = _avatarData.umaRecipe.slotDataList.Length - 1; num9 >= 0; num9--)
				{
					SlotData slotData5 = _avatarData.umaRecipe.slotDataList[num9];
					if (slotData5 != null && slotData5.slotName == m_newSubSlot.get_Item(num8))
					{
						flag3 = true;
					}
				}
				if (!flag3)
				{
					string text5 = m_newSubSlot.get_Item(num8);
					if (ContextBase.Instance.HasSlot(text5))
					{
						SlotData slotData6 = ContextBase.Instance.InstantiateSlot(text5);
						string text6 = string.Format(slotData6.slotOverlayLodFillName, slotData6.lod);
						List<OverlayData> list5 = new List<OverlayData>();
						list5.Add(ContextBase.Instance.InstantiateOverlay(text6));
						slotData6.AddOverlayList(list5);
						list4.Add(slotData6);
						result = true;
					}
				}
			}
			_avatarData.umaRecipe.slotDataList = list4.ToArray();
			m_newSubSlot.Clear();
		}
		return result;
	}
}
