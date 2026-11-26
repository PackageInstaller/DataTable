using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class FollowTarget : SubEffectBase, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	[HideInInspector]
	public GameObject characterRoot;

	public bool followMainCamera;

	[HideInInspector]
	public Transform target;

	public string targetName;

	[HideInInspector]
	public DynamicCharacterAvatar dynamicAvatar;

	[HideInInspector]
	public ModelControl model;

	[HideInInspector]
	public string pathToTargetRoot = string.Empty;

	[HideInInspector]
	public string targetRootIdentify = string.Empty;

	public bool positionFollow = true;

	public Vector3 positionOffset;

	public bool rotationFollow = true;

	public Vector3 rotationOffset;

	public UpdateMethod updateMode = UpdateMethod.LateUpdate;

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (characterRoot != null)
			{
				return characterRoot.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.FollowTarget;

	public void ReTarget(GameObject newTarget)
	{
		characterRoot = newTarget;
		target = (characterRoot ? characterRoot.transform.FindChildRecursive(targetName) : null);
	}

	public void ManualUpdate()
	{
		UpdatePosition();
	}

	public GameObject GetCharacterRoot()
	{
		return characterRoot;
	}

	protected override void Bind(IModel model)
	{
		target = model?.GetTransform(targetName);
	}

	protected override void UnBind()
	{
		UnInit();
	}

	private void Awake()
	{
		Init();
		UpdatePosition();
	}

	public void Init()
	{
		if (dynamicAvatar != null && Define.projectType == EProjectType.Bundle)
		{
			dynamicAvatar.CharacterUpdated.RemoveListener(CharacterUpdated);
			dynamicAvatar.CharacterUpdated.AddListener(CharacterUpdated);
		}
	}

	public void UnInit()
	{
		if (dynamicAvatar != null && Define.projectType == EProjectType.Bundle)
		{
			dynamicAvatar.CharacterUpdated.RemoveListener(CharacterUpdated);
		}
	}

	private void OnDestroy()
	{
		UnInit();
	}

	private Transform FindTran(string tranName, Transform parent)
	{
		if (parent == null)
		{
			return null;
		}
		if (parent.name == tranName)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindTran(tranName, parent.GetChild(i));
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public void CharacterUpdated(AvatarData data)
	{
		if (model == null)
		{
			target = null;
			return;
		}
		target = ((IModel)model).Get(targetName);
		if (target == null)
		{
			target = FindTran(targetName, model.transform);
		}
	}

	private void Update()
	{
		if (updateMode == UpdateMethod.Update)
		{
			UpdatePosition();
		}
	}

	private void LateUpdate()
	{
		if (updateMode == UpdateMethod.LateUpdate)
		{
			UpdatePosition();
		}
	}

	private void FixedUpdate()
	{
		if (updateMode == UpdateMethod.FixedUpdate)
		{
			UpdatePosition();
		}
	}

	private void UpdatePosition()
	{
		if ((bool)target)
		{
			Transform transform = base.transform;
			if (positionFollow)
			{
				transform.position = target.position + transform.rotation * positionOffset;
			}
			if (rotationFollow)
			{
				transform.rotation = target.rotation * Quaternion.Euler(rotationOffset);
			}
		}
		else
		{
			if (!followMainCamera)
			{
				return;
			}
			if (!Application.isPlaying)
			{
				Camera main = Camera.main;
				if (main == null)
				{
					MJLog.LogError("请在场景中添加主相机");
				}
				else
				{
					target = main.transform;
				}
			}
			else
			{
				Camera main = CameraManager.mainCamera;
				if (main == null)
				{
					target = Camera.main.transform;
				}
				else
				{
					target = main.transform;
				}
			}
		}
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if ((bool)target)
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = target
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform newTarget)
	{
		if (slot == 0)
		{
			target = newTarget;
		}
	}
}
